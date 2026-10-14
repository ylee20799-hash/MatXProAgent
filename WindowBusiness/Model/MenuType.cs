namespace WindowBusiness.Model
{
    /*****************************************************************************
    ///类名称:    MenuType
    ///功能描述:  定义菜单类型的可选取值
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 定义菜单类型的可选取值
    /// </summary>
    public enum MenuType
    {
        /// <summary>
        /// 表示抬起移动选项
        /// </summary>
        UpMove,
        /// <summary>
        /// 表示按下移动选项
        /// </summary>
        DownMove,
        /// <summary>
        /// 表示删除选项
        /// </summary>
        Delete,
        /// <summary>
        /// 表示复制选项
        /// </summary>
        Copy,
        /// <summary>
        /// 表示粘贴选项
        /// </summary>
        Paste,
        /// <summary>
        /// 表示撤销选项
        /// </summary>
        Revoke,
    }
}
