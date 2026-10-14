using Newtonsoft.Json;

namespace WindowBusiness.Model
{
    /*****************************************************************************
    ///类名称:    VariableModel
    ///功能描述:  提供变量模型的模型的数据与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供变量模型的模型的数据与状态
    /// </summary>
    public class VariableModel : BindableBase, ICloneable
    {

        #region 属性

        /// <summary>
        /// 保存或提供唯一标识
        /// </summary>
        [JsonIgnore]
        public string Uid { get; private set; } = Guid.NewGuid().ToString();
        /// <summary>
        /// 保存名称
        /// </summary>
        private string name;

        /// <summary>
        /// 保存或提供名称
        /// </summary>
        public string Name
        {
            get => name;
            set { SetProperty(ref name, value); }
        }

        /// <summary>
        /// 保存类型
        /// </summary>
        private VariableType type;

        /// <summary>
        /// 保存或提供类型
        /// </summary>
        public VariableType Type
        {
            get => type;
            set { SetProperty(ref type, value); }
        }

        /// <summary>
        /// 保存值
        /// </summary>
        private string value_;

        /// <summary>
        /// 保存或提供值
        /// </summary>
        public string Value
        {
            get => value_;
            set { SetProperty(ref value_, value); }
        }

        /// <summary>
        /// 保存备注
        /// </summary>
        private string remark;

        /// <summary>
        /// 保存或提供备注
        /// </summary>
        public string Remark
        {
            get => remark;
            set { SetProperty(ref remark, value); }

        }

        #endregion

        #region 主要函数

        /// <summary>
        /// 创建当前对象的浅表副本
        /// </summary>
        public object Clone()
        {
            return this.MemberwiseClone();
        }
        /// <summary>
        /// 重新生成对象的唯一标识
        /// </summary>
        public VariableModel ChangeUid()
        {
            Uid = Guid.NewGuid().ToString();
            return this;
        }

        #endregion

    }

    /*****************************************************************************
    ///类名称:    VariableType
    ///功能描述:  定义变量类型的可选取值
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 定义变量类型的可选取值
    /// </summary>
    public enum VariableType
    {
        /// <summary>
        /// 表示整数选项
        /// </summary>
        Int,
        /// <summary>
        /// 表示双击选项
        /// </summary>
        Double,
        /// <summary>
        /// 表示字符串选项
        /// </summary>
        String,
        /// <summary>
        /// 表示布尔值选项
        /// </summary>
        Bool
    }

    /*****************************************************************************
    ///类名称:    VariableOperation
    ///功能描述:  定义变量操作的可选取值
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 定义变量操作的可选取值
    /// </summary>
    public enum VariableOperation
    {
        /// <summary>
        /// 表示新建选项
        /// </summary>
        New,
        /// <summary>
        /// 表示编辑选项
        /// </summary>
        Edit
    }
}
