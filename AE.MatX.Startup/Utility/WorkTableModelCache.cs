using System.IO;
using System.Threading;
using System.Collections.Concurrent;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using AE.MatX.Common.Helper;
using HelixToolkit.Wpf;

namespace AE.MatX.Startup.Utility
{
    /*****************************************************************************
    ///类名称:    WorkTableModelCache
    ///功能描述:  提供3D台面模型的进程级缓存，避免每个页面重复解析STL
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供3D台面模型的进程级缓存，避免每个页面重复解析STL
    /// </summary>
    public static class WorkTableModelCache
    {
        /// <summary>
        /// 保存模型目录
        /// </summary>
        private const string ModelDirectory = "3D_Models";
        /// <summary>
        /// 保存台面模型名称
        /// </summary>
        private const string WorkTableModelName = "WorkTable2.stl";

        /// <summary>
        /// 保存已加载模型缓存，按模型完整路径区分
        /// </summary>
        private static readonly ConcurrentDictionary<string, Lazy<Model3DGroup>> modelCache =
            new(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// 获取台面模型，多个页面共享同一份已冻结的模型
        /// </summary>
        public static Model3DGroup GetWorkTableModel() => GetModel(WorkTableModelName);

        /// <summary>
        /// 获取指定名称的模型，多个页面共享同一份已冻结的模型
        /// </summary>
        /// <param name="modelName">模型名称</param>
        public static Model3DGroup GetModel(string modelName)
        {
            if (string.IsNullOrWhiteSpace(modelName))
            {
                return null;
            }

            string fullPath = Path.Combine(Directory.GetCurrentDirectory(), ModelDirectory, modelName);
            var lazyModel = modelCache.GetOrAdd(fullPath,
                path => new Lazy<Model3DGroup>(() => Load(path), LazyThreadSafetyMode.ExecutionAndPublication));

            try
            {
                return lazyModel.Value;
            }
            catch (Exception e)
            {
                // 加载失败时移除缓存，避免异常被缓存后续无法重试
                modelCache.TryRemove(fullPath, out _);
                MyLogHelper.Error($"3D模型加载失败：{fullPath}", e);
                return null;
            }
        }

        /// <summary>
        /// 加载并冻结模型
        /// </summary>
        /// <param name="fullName">模型完整路径</param>
        private static Model3DGroup Load(string fullName)
        {
            if (!File.Exists(fullName))
            {
                MyLogHelper.Error($"3D模型文件不存在：{fullName}");
                return null;
            }

            ModelImporter import = new ModelImporter();
            Model3DGroup link = import.Load(fullName);

            MaterialGroup materialGroup = new MaterialGroup();
            // 原逻辑先设为白色，再统一改成灰色
            materialGroup.Children.Add(new EmissiveMaterial(new SolidColorBrush(Colors.Gray)));
            materialGroup.Children.Add(new DiffuseMaterial(new SolidColorBrush(Colors.Gray)));
            materialGroup.Children.Add(new SpecularMaterial(new SolidColorBrush(Colors.White), 200));

            if (link.Children.Count > 0 && link.Children[0] is GeometryModel3D geometry)
            {
                geometry.Material = materialGroup;
                geometry.BackMaterial = materialGroup;
            }

            link.Transform = new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(1, 0, 0), 90),
                new Point3D(0, 0, 0));

            Model3DGroup workTable = new Model3DGroup();
            workTable.Children.Add(link);
            try
            {
                // 冻结后多个视口可共享同一份几何与渲染数据，也防止页面误改缓存内容
                workTable.Freeze();
            }
            catch (InvalidOperationException e)
            {
                // 冻结失败不影响显示，仅退化为多个视口各自持有一份引用
                MyLogHelper.Error("3D台面模型冻结失败", e);
            }
            return workTable;
        }
    }
}
