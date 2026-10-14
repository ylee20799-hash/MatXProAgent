using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace AE.MatX.Model.Interface
{
    /*****************************************************************************
    ///类名称:    IMultipleInstance
    ///功能描述:  定义多个实例接口的操作约定
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 定义多个实例接口的操作约定
    /// </summary>
    public interface IMultipleInstance
    {
        /// <summary>
        /// 是否多实例初始化
        /// </summary>
        public bool IsMultipleInstance { get; }
        /// <summary>
        /// 切换实例
        /// </summary>
        /// <param name="instanceNumber"></param>
        /// <returns></returns>
        protected bool SwitchInstance(InstanceNumber instanceNumber);
        /// <summary>
        /// 释放资源
        /// </summary>
        public void ReleaseAction();
    }
    /*****************************************************************************
    ///类名称:    InstanceNumber
    ///功能描述:  定义实例编号的可选取值
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 定义实例编号的可选取值
    /// </summary>
    public enum InstanceNumber
    {
        /// <summary>
        /// 表示实例1选项
        /// </summary>
        Instance1 = 1,
        /// <summary>
        /// 表示实例2选项
        /// </summary>
        Instance2 = 2,
        /// <summary>
        /// 表示实例3选项
        /// </summary>
        Instance3 = 3,
        /// <summary>
        /// 表示实例4选项
        /// </summary>
        Instance4 = 4,
        /// <summary>
        /// 表示实例5选项
        /// </summary>
        Instance5 = 5,
        /// <summary>
        /// 表示实例6选项
        /// </summary>
        Instance6 = 6,
        /// <summary>
        /// 表示实例7选项
        /// </summary>
        Instance7 = 7,
        /// <summary>
        /// 表示实例8选项
        /// </summary>
        Instance8 = 8,
        /// <summary>
        /// 表示实例9选项
        /// </summary>
        Instance9 = 9,
        /// <summary>
        /// 表示实例10选项
        /// </summary>
        Instance10 = 10
    }
}
