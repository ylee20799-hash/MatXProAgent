namespace WindowBusiness.Model.LogicCommandsModel
{
    /*****************************************************************************
    ///类名称:    UserInputDialogModel
    ///功能描述:  提供用户输入对话框模型的模型的数据与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供用户输入对话框模型的模型的数据与状态
    /// </summary>
    public class UserInputDialogModel
    {

        #region 属性

        /// <summary>
        /// 用户输入变量名
        /// </summary>
        public string InPutName { get; set; }

        /// <summary>
        /// 存储用户输入的值
        /// </summary>
        public string InPutValue { get; set; }

        #endregion

    }
}
