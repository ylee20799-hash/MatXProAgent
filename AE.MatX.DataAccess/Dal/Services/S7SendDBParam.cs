using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AE.MatX.Model.Entities.PLC;
using System.Collections.Generic;
using AE.MatX.DataAccess.Dal.IServices;
using AE.MatX.Model.Entities.DeviceSettingEntites;

namespace AE.MatX.DataAccess.Dal.Services
{
    /*****************************************************************************
    ///类名称:    S7SendDBParam
    ///功能描述:  封装状态7发送数据库参数的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装状态7发送数据库参数的数据及相关操作
    /// </summary>
    public class S7SendDBParam : ServicesBase<S7SendDBParamEntity>, IS7SendDBParam
    {
    }
}
