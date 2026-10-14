using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace AE.MatX.Model.Enums
{
    /*****************************************************************************
    ///类名称:    ActionType
    ///功能描述:  定义动作类型的可选取值
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 定义动作类型的可选取值
    /// </summary>
    public enum ActionType
    {
        /// <summary>
        /// 表示前往回原点选项
        /// </summary>
        GoHome = 1,
        /// <summary>
        /// 表示停止选项
        /// </summary>
        Stop = 2,
        /// <summary>
        /// 表示绝对位置选项
        /// </summary>
        AbsPosition = 3,
        /// <summary>
        /// 表示设置速度选项
        /// </summary>
        SetVelocity = 4,
        /// <summary>
        /// 表示设置位置选项
        /// </summary>
        SetPosition = 5,
        /// <summary>
        /// 表示前往回原点状态选项
        /// </summary>
        GoHomeState = 6,
        /// <summary>
        /// 表示实际位置选项
        /// </summary>
        RealPosition = 7,
        /// <summary>
        /// 表示绝对位置状态选项
        /// </summary>
        AbsPositionState=8
    }
}
