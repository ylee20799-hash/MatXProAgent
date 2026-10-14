using System.Text;
using WindowBusiness.Model;
using WindowBusiness.Interfaces;
using WindowBusiness.Model.DeviceCommandsModel;

namespace WindowBusiness.CodeGenerator.CodeBlock.DeviceCodeBlock
{
    /*****************************************************************************
    ///类名称:    SealingFilmSettingCodeBlock
    ///功能描述:  封装封膜膜设置代码代码块的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装封膜膜设置代码代码块的数据及相关操作
    /// </summary>
    public class SealingFilmSettingCodeBlock : ICodeBlock
    {

        #region 属性

        /// <summary>
        /// 获取或设置是否允许包含子节点
        /// </summary>
        public bool CanHaveChildren { get; set; }

        #endregion

        #region 主要函数

        /// <summary>
        /// 根据树节点生成对应的脚本代码
        /// </summary>
        /// <param name="t">待处理的树节点对象</param>
        public string GenerateCode<T>(T t) where T : TreeNodeBase
        {
            if (t is SealingFilmSettingModel node)
            {
                StringBuilder sb = new();
                sb.Append($"DelegateCenter.SealingFilmSetting(\"{node.ToJson().Replace("\"", "\\\"")}\");");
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
