using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace AE.MatX.Model.Enums
{
    /*****************************************************************************
    ///类名称:    DataParamType
    ///功能描述:  定义数据参数类型的可选取值
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 定义数据参数类型的可选取值
    /// </summary>
    public enum DataParamType
    {
        /// <summary>
        /// 表示布尔值选项
        /// </summary>
        BOOL = 1,
        /// <summary>
        /// 表示类型接口选项
        /// </summary>
        INT = 2,
        /// <summary>
        /// 表示浮点数选项
        /// </summary>
        FLOAT = 3
    }
}
