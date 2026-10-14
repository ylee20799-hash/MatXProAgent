using SqlSugar;
using AE.MatX.Model.Models;
using AE.MatX.DataAccess.Dal.IServices;
using AE.MatX.Model.Entities.DeviceSettingEntites.RobotVectorsEntites;

namespace AE.MatX.DataAccess.Dal.Services
{
    /*****************************************************************************
    ///类名称:    LocationTypes
    ///功能描述:  封装位置类型的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装位置类型的数据及相关操作
    /// </summary>
    public class LocationTypes : ServicesBase<LocationTypesEntity>, ILocationTypes
    {
        /// <summary>
        /// 获取子项区域位置信息
        /// </summary>
        /// <param name="subAreaId">子项区域标识</param>
        public List<SubAreaLocationInfo> GetSubAreaLocationInfo(int subAreaId)
        {
            var query = db.Client.Queryable<LocationsEntity, CoordinatesEntity>((u, o) => new object[]
                {
                    JoinType.Left, u.LocationId == o.LocationId
                }).Where((u, o) => u.SubAreaId == subAreaId)
                .Select((u, o) => new SubAreaLocationInfo()
                {
                    LocationId = u.LocationId,
                    X = o.X,
                    Y = o.Y,
                    Z = o.Z,
                    R = o.R,
                    G1 = o.G1,
                    G2 = o.G2,
                    PositionIndex = u.PositionIndex,
                    type = u.LocationTypeId,
                    IsEnable = u.IsEnable
                }).ToList();
            return query;
        }
    }
}
