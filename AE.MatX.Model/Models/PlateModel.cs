using System.Collections.ObjectModel;

namespace AE.MatX.Model.Models
{
    /*****************************************************************************
    ///类名称:    PlateModel
    ///功能描述:  提供孔板模型的模型的数据与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供孔板模型的模型的数据与状态
    /// </summary>
    public sealed class WorkTableReference
    {
        public int Lane { get; set; }
        public int Position { get; set; }
    }

    // 发布后只读；坐标基于原标定的参考槽位计算，不回写标定实体。
    public sealed class WorkTableLayoutSnapshot
    {
        public const int CurrentVersion = 2;
        public const float LaneSpacing = 150f;
        public const float SlotSpacing = 95f;
        private readonly Dictionary<string, WorkTableReference> references;
        private readonly List<(string Id, string Type, int Lane, int Position)> placements;
        private readonly string error;
        public static WorkTableLayoutSnapshot Empty { get; } = new("工作台布局尚未加载");

        private WorkTableLayoutSnapshot(string error)
        {
            this.error = error;
            references = new();
            placements = new();
        }

        public WorkTableLayoutSnapshot(IList<PlateModel> plates)
        {
            if (plates == null || plates.Count < 2 || plates.Any(p => p == null))
                throw new InvalidOperationException("工作台至少需要两条有效轨道");
            if (plates[0].LayoutVersion != CurrentVersion)
                throw new InvalidOperationException("工作台布局版本不受支持，请先确认并迁移旧布局");
            if (plates[0].CalibrationReferences == null || plates[0].CalibrationReferences.Any(p => p.Value == null))
                throw new InvalidOperationException("工作台标定参考为空");
            foreach (var plate in plates)
            {
                if (plate.LabwareModels == null || plate.LabwareModels.Any(p => p == null))
                    throw new InvalidOperationException("工作台存在无效槽位");
            }
            if (plates.Skip(2).Any(p => p.LabwareModels.Any(item => IsMovable(item.Type))))
                throw new InvalidOperationException("隐藏轨道存在有效可移动耗材，请先迁移到前两条轨道");
            references = plates[0].CalibrationReferences.ToDictionary(p => p.Key,
                p => new WorkTableReference { Lane = p.Value.Lane, Position = p.Value.Position });
            foreach (var reference in references)
            {
                if (reference.Value.Lane < 0 || reference.Value.Lane > 1 || reference.Value.Position < 0
                    || reference.Value.Position >= plates[reference.Value.Lane].LabwareModels.Count)
                    throw new InvalidOperationException($"耗材 {reference.Key} 的原标定参考槽位无效");
            }
            placements = new();
            var ids = new HashSet<string>(StringComparer.Ordinal);
            for (int lane = 0; lane < 2; lane++)
            {
                var slots = plates[lane].LabwareModels ?? throw new InvalidOperationException("工作台槽位为空");
                if (slots.Count == 0 || (lane == 1 && slots.Count != 5))
                    throw new InvalidOperationException("第二轨道必须包含五个槽位，第一轨道不能为空");
                for (int position = 0; position < slots.Count; position++)
                {
                    var item = slots[position] ?? throw new InvalidOperationException("工作台存在无效槽位");
                    if (item.Position != position) throw new InvalidOperationException("槽位序号与显示顺序不一致");
                    if (item.Type == "Default") continue;
                    if (!IsMovable(item.Type)) throw new InvalidOperationException($"未知耗材类型：{item.Type}");
                    if (string.IsNullOrWhiteSpace(item.LabwareInstanceId) || !ids.Add(item.LabwareInstanceId))
                        throw new InvalidOperationException("耗材实例ID缺失或重复");
                    if (!references.TryGetValue(item.Type, out var reference) || reference.Lane < 0 || reference.Position < 0)
                        throw new InvalidOperationException($"耗材 {item.Type} 缺少原标定参考槽位，不能推测其位置");
                    placements.Add((item.LabwareInstanceId, item.Type, lane, position));
                }
            }
        }

        public static bool IsMovable(string type) => type is "50µL" or "200µL" or "1000µL"
            or "4ml 96-well Microplate" or "6-well Reagent Rack" or "12-well Reagent Rack";

        public static void PrepareLegacyLayout(IList<PlateModel> plates,
            IReadOnlyDictionary<string, WorkTableReference> confirmedReferences = null)
        {
            if (plates == null || plates.Count < 2 || plates.Any(p => p == null))
                throw new InvalidOperationException("工作台布局不完整");
            if (plates[0].LayoutVersion < 0 || plates[0].LayoutVersion > CurrentVersion)
                throw new InvalidOperationException("工作台布局版本不受支持");
            if (plates[0].LayoutVersion == CurrentVersion && confirmedReferences == null) return;
            if (confirmedReferences == null)
                throw new InvalidOperationException("工作台标定参考未经确认，请在工作台重新指定原标定物理槽位后保存");
            foreach (var plate in plates)
            {
                if (plate.LabwareModels == null || plate.LabwareModels.Any(p => p == null))
                    throw new InvalidOperationException("工作台存在无效槽位");
            }
            if (confirmedReferences.Any(p => p.Value == null))
                throw new InvalidOperationException("工作台标定参考为空");
            var references = confirmedReferences.ToDictionary(p => p.Key,
                p => new WorkTableReference { Lane = p.Value.Lane, Position = p.Value.Position });
            var lanes = plates.Select(p => p.LabwareModels.ToList()).ToList();
            var legacyTypes = new HashSet<string>(StringComparer.Ordinal);
            foreach (var item in lanes.SelectMany(lane => lane).Where(item => IsMovable(item.Type)))
            {
                if (plates[0].LayoutVersion == 0 && !legacyTypes.Add(item.Type))
                    throw new InvalidOperationException($"旧布局中 {item.Type} 重复，无法确定标定参考位置");
                if (!references.ContainsKey(item.Type))
                    throw new InvalidOperationException($"耗材 {item.Type} 缺少原标定参考槽位，不能推测其位置");
            }
            var second = lanes[1];
            while (second.Count < 5) second.Add(new LabwareModel { Type = "Default", Position = second.Count });
            while (second.Count > 5)
            {
                var empty = second.LastOrDefault(p => p.Type == "Default");
                if (empty == null) throw new InvalidOperationException("第二轨道耗材超过五个，请先调整旧布局");
                second.Remove(empty);
            }
            if (lanes.Count > 2)
            {
                MoveLegacy("200µL", 0, 0);
                MoveLegacy("6-well Reagent Rack", 1, 1);
                MoveLegacy("12-well Reagent Rack", 1, 2);
                for (int lane = 2; lane < lanes.Count; lane++)
                {
                    for (int position = 0; position < lanes[lane].Count; position++)
                    {
                        if (IsMovable(lanes[lane][position].Type)) MoveToVisible(lane, position, -1, -1);
                    }
                }
            }
            var plannedPlates = lanes.Select(lane => new PlateModel
            {
                LayoutVersion = CurrentVersion,
                CalibrationReferences = references,
                LabwareModels = new ObservableCollection<LabwareModel>(lane.Select((item, position) => new LabwareModel
                {
                    Type = item.Type,
                    Position = position,
                    LabwareInstanceId = IsMovable(item.Type) && string.IsNullOrWhiteSpace(item.LabwareInstanceId)
                        ? Guid.NewGuid().ToString("N") : item.LabwareInstanceId
                }))
            }).ToList();
            _ = new WorkTableLayoutSnapshot(plannedPlates);
            for (int lane = 0; lane < lanes.Count; lane++)
            {
                plates[lane].LabwareModels.Clear();
                for (int position = 0; position < lanes[lane].Count; position++)
                {
                    var item = lanes[lane][position];
                    item.Position = position;
                    item.LabwareInstanceId = plannedPlates[lane].LabwareModels[position].LabwareInstanceId;
                    plates[lane].LabwareModels.Add(item);
                }
            }
            plates[0].CalibrationReferences = references;
            plates[0].LayoutVersion = CurrentVersion;

            void MoveLegacy(string type, int lane, int position)
            {
                int sourcePosition = lanes[2].FindIndex(p => p.Type == type);
                if (sourcePosition >= 0) MoveToVisible(2, sourcePosition, lane, position);
            }

            void MoveToVisible(int sourceLane, int sourcePosition, int targetLane, int targetPosition)
            {
                if (targetLane < 0 || targetPosition >= lanes[targetLane].Count
                    || lanes[targetLane][targetPosition].Type != "Default")
                {
                    targetLane = -1;
                    for (int lane = 0; lane < 2; lane++)
                    {
                        int empty = lanes[lane].FindIndex(p => p.Type == "Default");
                        if (empty < 0) continue;
                        targetLane = lane;
                        targetPosition = empty;
                        break;
                    }
                    if (targetLane < 0) throw new InvalidOperationException("前两条轨道空槽不足，无法保留全部耗材，请先调整旧布局");
                }
                lanes[targetLane][targetPosition] = lanes[sourceLane][sourcePosition];
                lanes[sourceLane][sourcePosition] = new LabwareModel { Type = "Default", Position = sourcePosition };
            }
        }

        private (string Id, string Type, int Lane, int Position)? Find(string name)
        {
            if (error != null) throw new InvalidOperationException(error);
            var byId = placements.Where(p => p.Id == name).ToList();
            var matches = byId.Count > 0 ? byId : placements.Where(p => p.Type == name).ToList();
            if (matches.Count > 1) throw new InvalidOperationException($"台面存在多个 {name}，请在流程中指定耗材实例ID");
            if (matches.Count == 1) return matches[0];
            if (IsMovable(name)) throw new InvalidOperationException($"台面未放置耗材：{name}");
            return null;
        }

        public string ResolveAreaName(string name) => Find(name)?.Type ?? name;
        public string ResolveStateKey(string name) => Find(name)?.Id ?? name;

        public AE.MatX.Model.Entities.DeviceSettingEntites.PipettingVectors.PipettingCoordinateEntity ResolveCoordinate(
            string name,
            IEnumerable<AE.MatX.Model.Entities.DeviceSettingEntites.SubAreasEntity> areas,
            IEnumerable<AE.MatX.Model.Entities.DeviceSettingEntites.PipettingVectors.PipettingCoordinateEntity> coordinates)
        {
            var placement = Find(name);
            string areaName = placement?.Type ?? name;
            var area = areas.SingleOrDefault(a => a.SubAreaName == areaName)
                ?? throw new InvalidOperationException($"未找到区域：{areaName}");
            var original = coordinates.SingleOrDefault(c => c.SubAreaId == area.SubAreaId)
                ?? throw new InvalidOperationException($"未找到区域坐标：{areaName}");
            float dx = 0, dy = 0;
            if (placement.HasValue)
            {
                var item = placement.Value;
                var reference = references[item.Type];
                dx = (item.Lane - reference.Lane) * LaneSpacing;
                dy = (item.Position - reference.Position) * SlotSpacing;
            }
            var result = new AE.MatX.Model.Entities.DeviceSettingEntites.PipettingVectors.PipettingCoordinateEntity
            {
                CoordinateId = original.CoordinateId, SubAreaId = original.SubAreaId,
                X = original.X + dx, Y = original.Y + dy,
                Z1 = original.Z1, Z2 = original.Z2, Z3 = original.Z3
            };
            if (!float.IsFinite(result.X) || !float.IsFinite(result.Y) || !float.IsFinite(result.Z1)
                || (result.Z2.HasValue && !float.IsFinite(result.Z2.Value))
                || (result.Z3.HasValue && !float.IsFinite(result.Z3.Value)))
                throw new InvalidOperationException($"耗材 {name} 的坐标无效");
            return result;
        }
    }

    public class PlateModel 
    {
       
        /// <summary>
        /// 保存或提供名称
        /// </summary>
        public string Name { get; set; }

        public int LayoutVersion { get; set; }

        // 标定参考槽位独立于耗材当前位置，删除/重新添加耗材也不能丢失。
        public Dictionary<string, WorkTableReference> CalibrationReferences { get; set; } = new();

        /// <summary>
        /// 获取或设置实验器皿模型
        /// </summary>
        public ObservableCollection<LabwareModel> LabwareModels { get; set; }

    }
}
