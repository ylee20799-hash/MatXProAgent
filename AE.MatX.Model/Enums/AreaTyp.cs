namespace AE.MatX.Model.Enums
{
    /*****************************************************************************
    ///类名称:    AreaTyp
    ///功能描述:  定义区域类型的可选取值
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 定义区域类型的可选取值
    /// </summary>
    public enum AreaTyp
    {
        /// <summary>
        /// 表示无选项
        /// </summary>
        None = 0,
        /// <summary>
        /// 表示夹爪选项
        /// </summary>
        Gripper = 1,
        /// <summary>
        /// 表示液体选项
        /// </summary>
        Liquid = 2,

    }
    /*****************************************************************************
    ///类名称:    Area
    ///功能描述:  定义区域的可选取值
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 定义区域的可选取值
    /// </summary>
    public enum Area
    {
        /// <summary>
        /// 表示无选项
        /// </summary>
        None = 0,
        /// <summary>
        /// 表示等待区域选项
        /// </summary>
        WaitArea = 1,
        /// <summary>
        /// 表示准备区域选项
        /// </summary>
        PreparationArea = 2,
        /// <summary>
        /// 表示转换区域选项
        /// </summary>
        TransitArea = 3,
        /// <summary>
        /// 表示加热阶段选项
        /// </summary>
        HeatStage = 4,
        /// <summary>
        /// 表示旋涂涂膜选项
        /// </summary>
        SpinCoat = 5,
        /// <summary>
        /// 表示获取照片选项
        /// </summary>
        TakePhoto = 6,
        /// <summary>
        /// 表示真空干燥选项
        /// </summary>
        VCD = 7,
        /// <summary>
        /// 表示吸头框选项
        /// </summary>
        TipBoxes = 8,
        /// <summary>
        /// 表示孔位96微孔板选项
        /// </summary>
        Well96Microplate = 9,
        /// <summary>
        /// 表示吸头框液体选项
        /// </summary>
        TipBoxesLiquid = 10,
        /// <summary>
        /// 表示管口孔板选项
        /// </summary>
        OrificePlate = 11,
        /// <summary>
        /// 表示旋涂涂膜液体选项
        /// </summary>
        SpinCoatLiquid = 12,
        /// <summary>
        /// 表示无用资源框选项
        /// </summary>
        GarbageBoxs = 13,
        /// <summary>
        /// 表示加热孔板液体选项
        /// </summary>
        HotPlateLiquid = 14,
        /// <summary>
        /// 表示新建选项
        /// </summary>
        New = 15,
        /// <summary>
        /// 表示编辑选项
        /// </summary>
        Edit = 16
    }
}
