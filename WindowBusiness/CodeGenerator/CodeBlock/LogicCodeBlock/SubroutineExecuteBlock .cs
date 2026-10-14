using System.Text;
using AE.MatX.Model.Enums;
using WindowBusiness.Model;
using WindowBusiness.Interfaces;
using System.Collections.ObjectModel;
using WindowBusiness.Model.LogicCommandsModel;

namespace WindowBusiness.CodeGenerator.CodeBlock.LogicCodeBlock
{
    /*****************************************************************************
    ///类名称:    SubroutineExecuteBlock
    ///功能描述:  封装子程序执行代码块的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装子程序执行代码块的数据及相关操作
    /// </summary>
    internal class SubroutineExecuteBlock : ICodeBlock
    {

        #region 属性

        /// <summary>
        /// 获取或设置是否允许包含子节点
        /// </summary>
        public bool CanHaveChildren { get; set; }
        /// <summary>
        /// 获取或设置索引
        /// </summary>
        private int index { get; set; }
        /// <summary>
        /// 保存子节点
        /// </summary>
        private readonly ObservableCollection<TreeNodeBase> children;

        #endregion

        #region 辅助函数

        /// <summary>
        /// 初始化子程序执行代码块的新实例
        /// </summary>
        /// <param name="_children">子节点</param>
        public SubroutineExecuteBlock(ObservableCollection<TreeNodeBase> _children)
        {
            children = _children;
            index = 0;
        }

        /// <summary>
        /// 根据树节点生成对应的脚本代码
        /// </summary>
        /// <param name="t">待处理的树节点对象</param>
        public string GenerateCode<T>(T t) where T : TreeNodeBase
        {
            if (t is SubroutineExecuteModel node)
            {

                StringBuilder sb = new();

                switch (node.SubroutineType)
                {
                    case SubroutineType.Running:
                        sb.AppendLine($"  Task {node.TaskName}1=new Task({node.TaskName});");
                        sb.AppendLine($"    {node.TaskName}1.Start();");
                        break;
                    case SubroutineType.Wait:
                        sb.AppendLine($"\t {node.TaskName}1.Wait();");
                        break;
                }
                return sb.ToString();
            }
            return null;
        }

        /// <summary>
        /// 创建当前对象的浅表副本
        /// </summary>
        public ICodeBlock? Clone()
        {
            return MemberwiseClone() as ICodeBlock;
        }

        #endregion

    }
}
