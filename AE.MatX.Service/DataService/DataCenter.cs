using AE.MatX.Model;
using AE.MatX.Utility;
using AE.MatX.Model.Enums;
using AE.MatX.Model.Models;
using AE.MatX.Common.Helper;
using AE.MatX.Model.Entities;
using System.Linq.Expressions;
using AE.MatX.Common.DataCenter;
using AE.MatX.DataAccess.Dal.Services;
using AE.MatX.DataAccess.Dal.IServices;
using AE.MatX.Model.Entities.DeviceSettingEntites;
using AE.MatX.Model.Entities.DeviceSettingEntites.PipettingVectors;
using AE.MatX.Model.Entities.DeviceSettingEntites.LiquidClassEntites;
using AE.MatX.Model.Entities.DeviceSettingEntites.RobotVectorsEntites;

namespace AE.MatX.Service.DataService
{
    /*****************************************************************************
    ///类名称:    DataCenter
    ///功能描述:  封装数据中心的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装数据中心的数据及相关操作
    /// </summary>
    public class DataCenter
    {
        /// <summary>
        /// 保存子项区域
        /// </summary>
        private readonly ISubAreas subAreas;
        /// <summary>
        /// 保存区域类型
        /// </summary>
        private readonly IAreaTypes areaTypes;
        /// <summary>
        /// 保存位置
        /// </summary>
        private readonly ILocations locations;
        /// <summary>
        /// 保存位置类型
        /// </summary>
        private readonly ILocationTypes locationTypes;
        /// <summary>
        /// 保存坐标
        /// </summary>
        private readonly ICoordinates coordinates;
        /// <summary>
        /// 保存移液坐标
        /// </summary>
        private readonly IPipettingCoordinate pipettingCoordinate;
        /// <summary>
        /// 保存子项区域参数
        /// </summary>
        private readonly ISubAreaParameter subAreaParameter;
        /// <summary>
        /// 保存脚本数据
        /// </summary>
        private readonly IScriptData scriptData;
        /// <summary>
        /// 保存液体
        /// </summary>
        private readonly ILiquid liquid;
        /// <summary>
        /// 保存工作表格
        /// </summary>
        private readonly IWorkTable workTable;
        /// <summary>
        /// 保存液体系数
        /// </summary>
        private readonly ILiquidCoefficient liquidCoefficient;
        /// <summary>
        /// 保存吸液配置
        /// </summary>
        private readonly IAspirationConfig aspirationConfig;
        /// <summary>
        /// 保存分液配置
        /// </summary>
        private readonly IDispenseConfig dispenseConfig;
        /// <summary>
        /// 保存状态7接收数据库参数
        /// </summary>
        private readonly IS7ReceiveDBParam s7ReceiveDBParam;
        /// <summary>
        /// 保存状态7发送数据库参数
        /// </summary>
        private readonly IS7SendDBParam s7SendDBParam;
        /// <summary>
        /// 初始化数据中心的新实例
        /// </summary>
        internal DataCenter()
        {
            locations = new Locations();
            subAreas = new SubAreas();
            coordinates = new Coordinates();
            locationTypes = new LocationTypes();
            pipettingCoordinate = new PipettingCoordinate();
            subAreaParameter = new SubAreaParameter();
            areaTypes = new AreaTypes();
            scriptData = new ScriptData();
            liquid = new Liquid();
            workTable=new WorkTable();
            liquidCoefficient = new LiquidCoefficient();
            aspirationConfig = new AspirationConfig();
            dispenseConfig = new DispenseConfig();
            s7ReceiveDBParam= new S7ReceiveDBParam();
            s7SendDBParam=new S7SendDBParam();
            PositionDataInit();
            PLCs7DataUpdate();
            try
            {
                LoadWorkTableLayout();
            }
            catch (Exception ex)
            {
                MyLogHelper.Error($"工作台布局加载失败，禁止耗材定位：{ex.Message}");
            }
        }

        /// <summary>
        /// 保存实例
        /// </summary>
        private static DataCenter Instance;
        /// <summary>
        /// 获取实例
        /// </summary>
        private static readonly object instanceLock = new();

        public static DataCenter GetInstance()
        {
            lock (instanceLock)
            {
                // 仅在构造完整成功后发布；异常不缓存，下次调用可以重试。
                return Instance ??= new DataCenter();
            }
        }

        /// <summary>
        /// 添加脚本数据
        /// </summary>
        /// <param name="name">名称</param>
        /// <param name="scriptType">脚本类型</param>
        /// <param name="content">内容</param>
        public bool AddScriptData(string name, ScriptType scriptType, string content)
        {

            ScriptEntity scriptEntity = new ScriptEntity();
            scriptEntity.ScriptType = scriptType;
            scriptEntity.ScriptContent = content;
            scriptEntity.ScriptName = name;
            return scriptData.Insert(scriptEntity);
        }

        /// <summary>
        /// 获取脚本
        /// </summary>
        /// <param name="id">标识</param>
        public ScriptEntity GetScript(int id)
        {
            List<ScriptEntity> scriptEntities = scriptData.GetList(i => i.Id == id && i.UserId.ToString() == AppSession.Instance.UserId);
            if (scriptEntities.Any())
            {
                return scriptEntities.First();
            }
            return null;
        }

        /// <summary>
        /// 获取页面脚本数据
        /// </summary>
        /// <param name="pageindex">页码</param>
        /// <param name="pageSize">页面大小</param>
        /// <param name="pageCount">页面数量</param>
        /// <param name="count">数量</param>
        /// <param name="name">名称</param>
        /// <param name="scriptType">脚本类型</param>
        public List<ScriptEntity> GetPageScriptData(int pageindex, int pageSize, out int pageCount, out int count, string name = "", ScriptType scriptType = ScriptType.None)
        {
            Expression<Func<ScriptEntity, bool>> whereLambda = null;
            List<LambdaBodyInfo<ScriptEntity, bool>> lambdaBodyInfos = new List<LambdaBodyInfo<ScriptEntity, bool>>();
            lambdaBodyInfos.Add(new LambdaBodyInfo<ScriptEntity, bool>
            {
                Lambda = info => info.UserId.ToString() == AppSession.Instance.UserId
            });
            if (!string.IsNullOrWhiteSpace(name))
            {
                lambdaBodyInfos.Add(new LambdaBodyInfo<ScriptEntity, bool>
                {
                    Lambda = info => info.ScriptName.Contains(name)
                });
            }
            switch (scriptType)
            {
                case ScriptType.SmallGlass:
                case ScriptType.LargeGlass:
                    if (!string.IsNullOrWhiteSpace(name))
                    {
                        lambdaBodyInfos.Add(new LambdaBodyInfo<ScriptEntity, bool>
                        {
                            Lambda = info => info.ScriptType == scriptType
                        });
                    }
                    break;
            }
            if (lambdaBodyInfos.Count > 0)
            {
                whereLambda = ExpressionHelper.CreateWhereLambda(lambdaBodyInfos);
            }
            return scriptData.GetPageList(pageindex, pageSize, out pageCount, out count, whereLambda, (s) => s.CreateTime, true);
        }
        /// <summary>
        /// 更新脚本数据
        /// </summary>
        /// <param name="scriptEntity">脚本实体</param>
        public bool UpdateScriptData(ScriptEntity scriptEntity)
        {
            return scriptData.Update(scriptEntity);
        }
        /// <summary>
        /// 获取子项区域
        /// </summary>
        /// <param name="areaName">区域名称</param>
        public List<SubAreasEntity> GetSubAreas(Area areaName)
        {
            return subAreas.GetList(info => info.AreaTypeId == (int)areaName).ToList();
        }
        /// <summary>
        /// 获取位置
        /// </summary>
        /// <param name="subAreaId">子项区域标识</param>
        public List<SubAreaLocationInfo> GetLocations(int subAreaId)
        {
            return locationTypes.GetSubAreaLocationInfo(subAreaId);
        }
        /// <summary>
        /// 获取移液位置
        /// </summary>
        /// <param name="subAreaId">子项区域标识</param>
        public PipettingCoordinateEntity GetPipettingLocations(int subAreaId)
        {
            return pipettingCoordinate.GetList(info => info.SubAreaId == subAreaId).FirstOrDefault();
        }
        /// <summary>
        /// 获取子项区域参数
        /// </summary>
        /// <param name="subAreaId">子项区域标识</param>
        public SubAreaParameterEntity GetSubAreaParameter(int subAreaId)
        {
            return subAreaParameter.GetList(info => info.SubAreaId == subAreaId).FirstOrDefault();
        }

        /// <summary>
        /// 设置子项区域参数
        /// </summary>
        /// <param name="entity">实体</param>
        public bool SetSubAreaParameter(SubAreaParameterEntity entity)
        {
            var subArea = subAreaParameter.GetList(s => s.Id == entity.Id).FirstOrDefault() ?? new SubAreaParameterEntity();
            if (subArea.ToJson() != entity.ToJson())
            {
                MyLogHelper.Info($"区域参数改变，原参数：{subArea.ToJson()}，修改为：{entity.ToJson()}");
            }
            return subAreaParameter.Update(entity);
        }
        /// <summary>
        /// 添加位置
        /// </summary>
        /// <param name="type">类型</param>
        /// <param name="index">索引</param>
        /// <param name="subAreaId">子项区域标识</param>
        /// <param name="isEnable">是否启用</param>
        public bool AddLocations(LocationSubtype type, int index, int subAreaId, bool isEnable = false)
        {
            LocationsEntity locationsEntity = new LocationsEntity();
            locationsEntity.LocationTypeId = (int)type;
            locationsEntity.PositionIndex = index;
            locationsEntity.SubAreaId = subAreaId;
            locationsEntity.IsEnable = isEnable;
            return locations.Insert(locationsEntity);
        }
        /// <summary>
        /// 更新工作表格
        /// </summary>
        /// <param name="entity">实体</param>
        public bool UpdateWorkTable(WorkTableEntites entity)
        {
            var context = AppSession.Instance[0];
            lock (context.WorkTableSyncRoot)
            {
                if (context.SystemStatus is not (SystemStatus.None or SystemStatus.Stop) || context.WorkTableActiveOperations != 0) return false;
                var plates = entity.WorkTableData.JsonToObject<System.Collections.ObjectModel.ObservableCollection<PlateModel>>();
                WorkTableLayoutSnapshot.PrepareLegacyLayout(plates);
                var snapshot = new WorkTableLayoutSnapshot(plates);
                var previous = GetWorkTableData(entity.WorkbenchType);
                if (entity.WorkbenchType == ScriptType.SmallGlass && previous != null)
                {
                    var oldPlates = previous.WorkTableData.JsonToObject<System.Collections.ObjectModel.ObservableCollection<PlateModel>>();
                    if (oldPlates != null && oldPlates.Count > 0 && oldPlates[0].LayoutVersion == WorkTableLayoutSnapshot.CurrentVersion)
                        EnsureFixedWorkTableItemsUnchanged(oldPlates, plates);
                }
                entity.WorkTableData = plates.ToJson();
                if (previous != null) entity.Id = previous.Id;
                bool success = previous == null ? workTable.Insert(entity) : workTable.Update(entity);
                if (!success) return false;

                if (entity.WorkbenchType == ScriptType.SmallGlass)
                {
                    context.PlateModels = plates;
                    context.WorkTableLayout = snapshot;
                }
                return true;
            }
        }

        private static void EnsureFixedWorkTableItemsUnchanged(IList<PlateModel> previous, IList<PlateModel> updated)
        {
            if (previous == null || updated == null || previous.Count < 2 || updated.Count < 2)
                throw new InvalidOperationException("固定台面布局不完整，不能保存。");
            for (int lane = 0; lane < 2; lane++)
            {
                var oldSlots = previous[lane].LabwareModels;
                var newSlots = updated[lane].LabwareModels;
                if (oldSlots == null || newSlots == null || oldSlots.Count != newSlots.Count)
                    throw new InvalidOperationException("不能更改工作台槽位数量。");
                for (int position = 0; position < oldSlots.Count; position++)
                {
                    var oldItem = oldSlots[position];
                    var newItem = newSlots[position];
                    if (oldItem == null || newItem == null) throw new InvalidOperationException("工作台槽位无效。");
                    bool canMove = lane == 0 && (oldItem.Type is "50µL" or "200µL" or "1000µL");
                    bool isEmptySlotFilled = lane == 0 && oldItem.Type == "Default"
                        && newItem.Type is "50µL" or "200µL" or "1000µL";
                    if (isEmptySlotFilled) continue;
                    if (!canMove && (oldItem.Type != newItem.Type || oldItem.LabwareInstanceId != newItem.LabwareInstanceId))
                        throw new InvalidOperationException("活动板2及非枪头盒耗材固定，不能移动或替换。");
                    if (canMove && newItem.Type != "Default" && (newItem.Type != oldItem.Type || newItem.LabwareInstanceId != oldItem.LabwareInstanceId)
                        && updated[0].LabwareModels.All(item => item.LabwareInstanceId != oldItem.LabwareInstanceId))
                        throw new InvalidOperationException("删除枪头盒后必须保留空槽，不能直接替换为其他耗材。");
                }
            }
        }

        public void LoadWorkTableLayout()
        {
            var context = AppSession.Instance[0];
            lock (context.WorkTableSyncRoot)
            {
                if (context.SystemStatus is not (SystemStatus.None or SystemStatus.Stop) || context.WorkTableActiveOperations != 0)
                    throw new InvalidOperationException("运行或暂停期间不能重新加载台面");
                var entity = GetWorkTableData(ScriptType.SmallGlass);
                if (entity == null || string.IsNullOrWhiteSpace(entity.WorkTableData))
                    throw new InvalidOperationException("未配置工作台布局");
                var plates = entity.WorkTableData.JsonToObject<System.Collections.ObjectModel.ObservableCollection<PlateModel>>();

                WorkTableLayoutSnapshot.PrepareLegacyLayout(plates);
                var snapshot = new WorkTableLayoutSnapshot(plates);
                context.PlateModels = plates;
                context.WorkTableLayout = snapshot;
            }
        }
        /// <summary>
        /// 添加工作表格数据
        /// </summary>
        /// <param name="workbenchType">工作台类型</param>
        /// <param name="workTableData">工作表格数据</param>
        public bool AddWorkTableData(ScriptType workbenchType, string workTableData)
        {
            return UpdateWorkTable(new WorkTableEntites
            {
                WorkbenchType = workbenchType,
                WorkTableData = workTableData
            });
        }
        /// <summary>
        /// 设置位置
        /// </summary>
        /// <param name="id">标识</param>
        /// <param name="isEnable">是否启用</param>
        public bool SetLocations(int id, bool isEnable)
        {
            var location = locations.GetList(i => i.LocationId == id).FirstOrDefault();
            if (location != null)
            {
                location.IsEnable = isEnable;
                return locations.Update(location);
            }
            return false;
        }

        /// <summary>
        /// 设置坐标
        /// </summary>
        /// <param name="localId">本地标识</param>
        /// <param name="coordinatesEntity">坐标实体</param>
        public bool SetCoordinates(int localId, CoordinatesEntity coordinatesEntity)
        {
            CoordinatesEntity coordinate = coordinates.GetList(info => info.LocationId == localId).FirstOrDefault();
            if (coordinate != null)
            {
                MyLogHelper.Info($"坐标修改，原坐标：{coordinate.ToJson()}，修改为：{coordinatesEntity.ToJson()}");
                coordinate.X = coordinatesEntity.X;
                coordinate.Y = coordinatesEntity.Y;
                coordinate.Z = coordinatesEntity.Z;
                coordinate.R = coordinatesEntity.R;
                coordinate.G1 = coordinatesEntity.G1;
                coordinate.G2 = coordinatesEntity.G2;
                return coordinates.Update(coordinate);
            }
            else
            {
                coordinatesEntity.LocationId = localId;
                return coordinates.Insert(coordinatesEntity);
            }
        }

        /// <summary>
        /// 设置移液位置
        /// </summary>
        /// <param name="subAreaId">子项区域标识</param>
        /// <param name="pipettingCoordinateEntity">移液坐标实体</param>
        public bool SetPipettingLocations(int subAreaId, PipettingCoordinateEntity pipettingCoordinateEntity)
        {
            PipettingCoordinateEntity coordinate = pipettingCoordinate.GetList(info => info.SubAreaId == subAreaId).FirstOrDefault();
            if (coordinate != null)
            {
                MyLogHelper.Info($"移液坐标修改，原坐标：{coordinate.ToJson()}，修改为：{pipettingCoordinateEntity.ToJson()}");
                coordinate.X = pipettingCoordinateEntity.X;
                coordinate.Y = pipettingCoordinateEntity.Y;
                coordinate.Z1 = pipettingCoordinateEntity.Z1;
                coordinate.Z2 = pipettingCoordinateEntity.Z2;
                coordinate.Z3 = pipettingCoordinateEntity.Z3;
                return pipettingCoordinate.Update(coordinate);
            }
            else
            {
                pipettingCoordinateEntity.SubAreaId = subAreaId;
                return pipettingCoordinate.Insert(pipettingCoordinateEntity);
            }
        }

        /// <summary>
        /// 添加液体类别
        /// </summary>
        /// <param name="liquidClassInfo">液体类别信息</param>
        public bool AddLiquidClass(LiquidClassInfo liquidClassInfo)
        {
            var liquidclass = new LiquidEntity
            {
                Name = liquidClassInfo.LiquidName,
                CreatedAt = DateTime.Now
            };
            var isSuccess = liquid.Insert(liquidclass);
            if (!isSuccess)
            {
                MyLogHelper.Error($"新建{liquidClassInfo.LiquidName}液体失败");
                return false;
            }
            var liquidId = liquid.GetList(info => info.Name == liquidClassInfo.LiquidName).FirstOrDefault()?.LiquidId ?? 0;

            var coefficient = new LiquidCoefficientEntity
            {
                LiquidId = liquidId,
            };
            if (liquidClassInfo.CurrentMode == InputMode.Single)
            {
                coefficient.IsUnified = true;
                coefficient.UnifiedValue = liquidClassInfo.Definition;
            }
            else if (liquidClassInfo.CurrentMode == InputMode.Multiple)
            {
                coefficient.IsUnified = false;
                coefficient.Ch1 = liquidClassInfo.Definitions[0];
                coefficient.Ch1 = liquidClassInfo.Definitions[1];
                coefficient.Ch1 = liquidClassInfo.Definitions[2];
                coefficient.Ch1 = liquidClassInfo.Definitions[3];
                coefficient.Ch1 = liquidClassInfo.Definitions[4];
                coefficient.Ch1 = liquidClassInfo.Definitions[5];
                coefficient.Ch1 = liquidClassInfo.Definitions[6];
                coefficient.Ch1 = liquidClassInfo.Definitions[7];
            }
            isSuccess = liquidCoefficient.Insert(coefficient);
            if (!isSuccess)
            {
                MyLogHelper.Error($"新建{liquidClassInfo.LiquidName}液体系数配置失败");
                return false;
            }
            // 3. 插入吸液配置
            var aspiration = new AspirationConfigEntity
            {
                LiquidId = liquidId,
                Delay = liquidClassInfo.AsDelay,
                ExcessVolume = liquidClassInfo.AsExcessVolume,
                LeadingAirgap = liquidClassInfo.AsLeadingAirgap,
                Speed = liquidClassInfo.AsSpeed,
                RetractOffset = liquidClassInfo.AsRetractOffset,
                TrailingAirgap = liquidClassInfo.AsTrailingAirgap,
                WetVolume = liquidClassInfo.AsConditioningVolume,
                EnableDetection = liquidClassInfo.AsIsLiquidLevelDetection,
                DetectionStartPosition = liquidClassInfo.AsDetectionPosition,
                DetectionSpeed = liquidClassInfo.AsDetectionSpeed,
                DetectionThreshold = liquidClassInfo.AsDetectionThreshold
            };
            isSuccess = aspirationConfig.Insert(aspiration);
            if (!isSuccess)
            {
                MyLogHelper.Error($"新建{liquidClassInfo.LiquidName}液体吸液参数失败");
                return false;
            }

            // 4. 插入分液配置
            var dispense = new DispenseConfigEntity
            {
                LiquidId = liquidId,
                Speed = liquidClassInfo.DispenseSpeed,
                Delay = liquidClassInfo.DsDelay,
                TrailingAirgap = liquidClassInfo.DsTrailingAirgap,
                DetectionStartPositiont = liquidClassInfo.DsDetectionPosition,
                EnableDetection = liquidClassInfo.DsIsLiquidLevelDetection,
                DetectionSpeed = liquidClassInfo.DsDetectionSpeed,
                DetectionThreshold = liquidClassInfo.DsDetectionThreshold
            };
            isSuccess = dispenseConfig.Insert(dispense);
            if (!isSuccess)
            {
                MyLogHelper.Error($"新建{liquidClassInfo.LiquidName}液体分液参数失败");
                return false;
            }
            MyLogHelper.Info($"新建{liquidClassInfo.LiquidName}液体成功");
            return true;
        }
        /// <summary>
        /// 更新液体类别
        /// </summary>
        /// <param name="liquidId">液体标识</param>
        /// <param name="liquidClassInfo">液体类别信息</param>
        public bool UpdataLiquidClass(int liquidId, LiquidClassInfo liquidClassInfo)
        {
            LiquidEntity liquidEntity = liquid.GetList(info => info.LiquidId == liquidId).FirstOrDefault();
            if (liquidEntity != null)
            {
                liquidEntity.Name = liquidClassInfo.LiquidName;
                liquidEntity.CreatedAt = DateTime.Now;
                var isSuccess = liquid.Update(liquidEntity);
                if (!isSuccess)
                {
                    MyLogHelper.Error($"修改{liquidClassInfo.LiquidName}液体失败");
                    return false;
                }
            }
            LiquidCoefficientEntity liquidCoefficientEntity = liquidCoefficient.GetList(info => info.LiquidId == liquidId).FirstOrDefault();
            if (liquidCoefficientEntity != null)
            {
                if (liquidClassInfo.CurrentMode == InputMode.Single)
                {
                    liquidCoefficientEntity.IsUnified = true;
                    liquidCoefficientEntity.UnifiedValue = liquidClassInfo.Definition;
                }
                else if (liquidClassInfo.CurrentMode == InputMode.Multiple)
                {
                    liquidCoefficientEntity.IsUnified = false;
                    liquidCoefficientEntity.Ch1 = liquidClassInfo.Definitions[0];
                    liquidCoefficientEntity.Ch2 = liquidClassInfo.Definitions[1];
                    liquidCoefficientEntity.Ch3 = liquidClassInfo.Definitions[2];
                    liquidCoefficientEntity.Ch4 = liquidClassInfo.Definitions[3];
                    liquidCoefficientEntity.Ch5 = liquidClassInfo.Definitions[4];
                    liquidCoefficientEntity.Ch6 = liquidClassInfo.Definitions[5];
                    liquidCoefficientEntity.Ch7 = liquidClassInfo.Definitions[6];
                    liquidCoefficientEntity.Ch8 = liquidClassInfo.Definitions[7];
                }
                var isSuccess = liquidCoefficient.Update(liquidCoefficientEntity);
                if (!isSuccess)
                {
                    MyLogHelper.Error($"修改{liquidClassInfo.LiquidName}液体系数配置失败");
                    return false;
                }
            }
            AspirationConfigEntity aspirationConfigEntity = aspirationConfig.GetList(info => info.LiquidId == liquidId).FirstOrDefault();
            if (aspirationConfigEntity != null)
            {
                aspirationConfigEntity.Delay = liquidClassInfo.AsDelay;
                aspirationConfigEntity.ExcessVolume = liquidClassInfo.AsExcessVolume;
                aspirationConfigEntity.LeadingAirgap = liquidClassInfo.AsLeadingAirgap;
                aspirationConfigEntity.Speed = liquidClassInfo.AsSpeed;
                aspirationConfigEntity.RetractOffset = liquidClassInfo.AsRetractOffset;
                aspirationConfigEntity.TrailingAirgap = liquidClassInfo.AsTrailingAirgap;
                aspirationConfigEntity.WetVolume = liquidClassInfo.AsConditioningVolume;
                aspirationConfigEntity.EnableDetection = liquidClassInfo.AsIsLiquidLevelDetection;
                aspirationConfigEntity.DetectionStartPosition = liquidClassInfo.AsDetectionPosition;
                aspirationConfigEntity.DetectionSpeed = liquidClassInfo.AsDetectionSpeed;
                aspirationConfigEntity.DetectionThreshold = liquidClassInfo.AsDetectionThreshold;
                var isSuccess = aspirationConfig.Update(aspirationConfigEntity);
                if (!isSuccess)
                {
                    MyLogHelper.Error($"修改{liquidClassInfo.LiquidName}液体吸液参数失败");
                    return false;
                }
            }
            DispenseConfigEntity dispenseConfigEntity = dispenseConfig.GetList(info => info.LiquidId == liquidId).FirstOrDefault();
            if (dispenseConfigEntity != null)
            {
                dispenseConfigEntity.Speed = liquidClassInfo.DispenseSpeed;
                dispenseConfigEntity.Delay = liquidClassInfo.DsDelay;
                dispenseConfigEntity.TrailingAirgap = liquidClassInfo.DsTrailingAirgap;
                dispenseConfigEntity.DetectionStartPositiont = liquidClassInfo.DsDetectionPosition;
                dispenseConfigEntity.EnableDetection = liquidClassInfo.DsIsLiquidLevelDetection;
                dispenseConfigEntity.DetectionSpeed = liquidClassInfo.DsDetectionSpeed;
                dispenseConfigEntity.DetectionThreshold = liquidClassInfo.DsDetectionThreshold;
                var isSuccess = dispenseConfig.Update(dispenseConfigEntity);
                if (!isSuccess)
                {
                    MyLogHelper.Error($"修改{liquidClassInfo.LiquidName}液体分液参数失败");
                    return false;
                }
            }
            MyLogHelper.Info($"修改{liquidClassInfo.LiquidName}液体成功");
            return true;
        }
        /// <summary>
        /// 获取液体类别
        /// </summary>
        /// <param name="liquidClassName">液体类别名称</param>
        public LiquidEntity GetLiquidClasses(string liquidClassName)
        {
            return liquid.GetList(info => info.Name == liquidClassName).FirstOrDefault();
        }
        /// <summary>
        /// 获取液体标识
        /// </summary>
        /// <param name="liquidClassName">液体类别名称</param>
        public int GetLiquidId(string liquidClassName)
        {
            return liquid.GetList(info => info.Name == liquidClassName)
                 .FirstOrDefault()?.LiquidId ?? 0;
        }
        /// <summary>
        /// 获取液体系数
        /// </summary>
        /// <param name="liquidId">液体标识</param>
        public LiquidCoefficientEntity GetLiquidCoefficient(int liquidId)
        {
            return liquidCoefficient.GetList(info => info.LiquidId == liquidId).FirstOrDefault();
        }
        /// <summary>
        /// 获取吸液配置
        /// </summary>
        /// <param name="liquidId">液体标识</param>
        public AspirationConfigEntity GetAspirationConfig(int liquidId)
        {
            return aspirationConfig.GetList(info => info.LiquidId == liquidId).FirstOrDefault();
        }
        /// <summary>
        /// 获取分液配置
        /// </summary>
        /// <param name="liquidId">液体标识</param>
        public DispenseConfigEntity GetDispenseConfig(int liquidId)
        {
            return dispenseConfig.GetList(info => info.LiquidId == liquidId).FirstOrDefault();
        }
        /// <summary>
        /// 获取工作表格数据
        /// </summary>
        /// <param name="workbenchType">工作台类型</param>
        public WorkTableEntites GetWorkTableData(ScriptType workbenchType)
        {
            return  workTable.GetList(info => info.WorkbenchType == workbenchType).FirstOrDefault();
        }
        /// <summary>
        /// 数据初始化
        /// </summary>
        internal void DataInit()
        {
            PositionDataInit();
        }
        /// <summary>
        /// 参数列表片选7数据更新
        /// </summary>
        public void PLCs7DataUpdate()
        {
            AppSession.Instance[0].PLCS7DBContext.S7SendDBParam = s7SendDBParam.GetList();
            AppSession.Instance[0].PLCS7DBContext.S7ReceiveDBParam = s7ReceiveDBParam.GetList();
        }
        /// <summary>
        /// 位置数据初始化
        /// </summary>
        private void PositionDataInit()
        {
            {
                AppSession.Instance[0].GripperContext.AreaTypes = areaTypes.GetList(info => info.Type == AreaTyp.Gripper);
                IEnumerable<int> aIds = AppSession.Instance[0].GripperContext.AreaTypes.Select(info => info.AreaTypeId);
                AppSession.Instance[0].GripperContext.SubAreas = subAreas.GetList(info => aIds.Contains(info.AreaTypeId));
                IEnumerable<int> sIds = AppSession.Instance[0].GripperContext.SubAreas.Select(info => info.SubAreaId);
                AppSession.Instance[0].GripperContext.Locations = locations.GetList(info => sIds.Contains(info.SubAreaId));
                IEnumerable<int> lIds = AppSession.Instance[0].GripperContext.Locations.Select(info => info.LocationId);
                AppSession.Instance[0].GripperContext.LocationTypes = locationTypes.GetList();
                AppSession.Instance[0].GripperContext.Coordinates = coordinates.GetList(info => lIds.Contains(info.LocationId));
            }

            {
                AppSession.Instance[0].LiquidContext.AreaTypes = areaTypes.GetList(info => info.Type == AreaTyp.Liquid);
                IEnumerable<int> aIds = AppSession.Instance[0].LiquidContext.AreaTypes.Select(info => info.AreaTypeId);
                AppSession.Instance[0].LiquidContext.SubAreas = subAreas.GetList(info => aIds.Contains(info.AreaTypeId));
                IEnumerable<int> sIds = AppSession.Instance[0].LiquidContext.SubAreas.Select(info => info.SubAreaId);
                AppSession.Instance[0].LiquidContext.Coordinates = pipettingCoordinate.GetList(info => sIds.Contains(info.SubAreaId));
                AppSession.Instance[0].LiquidContext.SubAreaParameters = subAreaParameter.GetList();
            }

            {
                // AppSession.Instance[0].LiquidClassContext.LiquidClass=liquid.GetList();
            }
        }
    }
}

