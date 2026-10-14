using AE.MatX.Model.Models;
using AE.MatX.Model.Entities.DeviceSettingEntites.RobotVectorsEntites;

namespace AE.MatX.DataAccess.Dal.IServices
{
    /*****************************************************************************
    ///类名称:    ILocationTypes
    ///功能描述:  定义位置类型接口的操作约定
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 定义位置类型接口的操作约定
    /// </summary>
    public interface ILocationTypes : IServicesBase<LocationTypesEntity>
    {
        /// <summary>
        /// 获取子项区域位置信息
        /// </summary>
        /// <param name="subAreaId">子项区域标识</param>
        public List<SubAreaLocationInfo> GetSubAreaLocationInfo(int subAreaId);
    }
}
