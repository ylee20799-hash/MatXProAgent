using AE.MatX.Model.Models;

namespace AE.MatX.Model.Interface
{
    /*****************************************************************************
    ///类名称:    ISpinCoaterDevice
    ///功能描述:  旋涂仪
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 旋涂仪
    /// </summary>
    public interface ISpinCoaterDevice : IDeviceBuildBase
    {

        /// <summary>
        /// 将参数转换为指令
        /// </summary>
        /// <returns></returns>
        public byte[][] ParamsToCmd(int?[] speed, int?[] times, int?[] acc);

        /// <summary>d
        /// 旋涂仪旋涂
        /// </summary>
        /// <returns></returns>
        public MethodResult<bool> SpinCoaterStart(int?[] speed, int?[] times, int?[] acc, int spinCoaterId);

        /// <summary>
        /// 旋涂仪初始化
        /// </summary>
        /// <returns></returns>
        public MethodResult<bool> SpinCoaterInit(int spinCoaterId);

    }
}
