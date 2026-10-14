using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AE.MatX.Model.Entities.PLC;
using System.Collections.Generic;
using AE.MatX.Model.Entities.DeviceSettingEntites;

namespace AE.MatX.DataAccess.Dal.IServices
{
    /*****************************************************************************
    ///类名称:    IS7ReceiveDBParam
    ///功能描述:  定义状态7接收数据库参数接口的操作约定
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 定义状态7接收数据库参数接口的操作约定
    /// </summary>
    public interface IS7ReceiveDBParam: IServicesBase<S7ReceiveDBParamEntity>
    {
    }
}
