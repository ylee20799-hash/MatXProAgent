using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace AE.MatX.Model.Enums
{
    /*****************************************************************************
    ///类名称:    ModbusParam
    ///功能描述:  定义工业通信协议参数的可选取值
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 定义工业通信协议参数的可选取值
    /// </summary>
    public enum ModbusParam
    {
        /// <summary>
        /// 表示切换选项
        /// </summary>
        Switch,
        /// <summary>
        /// 表示位置选项
        /// </summary>
        Position,
        /// <summary>
        /// 表示重置选项
        /// </summary>
        Reset,
        /// <summary>
        /// 表示频率选项
        /// </summary>
        HZ,
        /// <summary>
        /// 表示温度选项
        /// </summary>
        Temperature,
        /// <summary>
        /// 表示切换加热选项
        /// </summary>
        SwitchHeat,
        /// <summary>
        /// 表示时间选项
        /// </summary>
        Time,
        /// <summary>
        /// 表示初始化选项
        /// </summary>
        Init,
        /// <summary>
        /// 表示速度1选项
        /// </summary>
        Speed1,
        /// <summary>
        /// 表示速度2选项
        /// </summary>
        Speed2,
        /// <summary>
        /// 表示速度3选项
        /// </summary>
        Speed3,
        /// <summary>
        /// 表示速度4选项
        /// </summary>
        Speed4,
        /// <summary>
        /// 表示时间1选项
        /// </summary>
        Time1,
        /// <summary>
        /// 表示时间2选项
        /// </summary>
        Time2,
        /// <summary>
        /// 表示时间3选项
        /// </summary>
        Time3,
        /// <summary>
        /// 表示时间4选项
        /// </summary>
        Time4,
        /// <summary>
        /// 表示验收1选项
        /// </summary>
        Acc1,
        /// <summary>
        /// 表示验收2选项
        /// </summary>
        Acc2,
        /// <summary>
        /// 表示验收3选项
        /// </summary>
        Acc3,
        /// <summary>
        /// 表示验收4选项
        /// </summary>
        Acc4,
        /// <summary>
        /// 表示压力选项
        /// </summary>
        Pressure,
        /// <summary>
        /// 表示释放吸头选项
        /// </summary>
        DropTip,

    }
}
