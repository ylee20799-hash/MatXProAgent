using AE.MatX.Model.Entities;
using AE.MatX.Model.Entities.PLC;
using AE.MatX.Model.DeviceSettingEntites;
using AE.MatX.Model.Entities.DeviceSettingEntites;
using AE.MatX.Model.Entities.DeviceSettingEntites.PipettingVectors;
using AE.MatX.Model.Entities.DeviceSettingEntites.LiquidClassEntites;
using AE.MatX.Model.Entities.DeviceSettingEntites.RobotVectorsEntites;

namespace AE.MatX.DataAccess.Dal
{
    /*****************************************************************************
    ///类名称:    DBAbstract
    ///功能描述:  封装数据库抽象的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装数据库抽象的数据及相关操作
    /// </summary>
    public class DBAbstract
    {
        /// <summary>
        /// 获取全部表
        /// </summary>
        public List<Type> GetAllTables()
        {
            List<Type> tableName = new List<Type>();
            tableName.Add(typeof(DeviceEntity));
            tableName.Add(typeof(CanConfigEntity));
            tableName.Add(typeof(CanDeviceEntity));
            tableName.Add(typeof(CommunicateConfigEntity));
            tableName.Add(typeof(SerialPortConfigEntity));
            tableName.Add(typeof(AreaTypesEntity));
            tableName.Add(typeof(CoordinatesEntity));
            tableName.Add(typeof(LocationsEntity));
            tableName.Add(typeof(LocationTypesEntity));
            tableName.Add(typeof(SubAreasEntity));
            tableName.Add(typeof(DeviceParameterEntity));
            tableName.Add(typeof(SubAreaParameterEntity));
            tableName.Add(typeof(PipettingCoordinateEntity));
            tableName.Add(typeof(LocationSubTypeEntity));
            tableName.Add(typeof(ScriptEntity));
            tableName.Add(typeof(UserEntity));
            tableName.Add(typeof(RoleEntity));
            tableName.Add(typeof(UserRoleRelationEntity));
            tableName.Add(typeof(DeviceFactoryEntity));
            tableName.Add(typeof(LiquidEntity));
            tableName.Add(typeof(AspirationConfigEntity));
            tableName.Add(typeof(DispenseConfigEntity));
            tableName.Add(typeof(LiquidCoefficientEntity));
            tableName.Add(typeof(ModbusParamEntity));
            tableName.Add(typeof(WorkTableEntites));
            tableName.Add(typeof(S7SendDBParamEntity));
            tableName.Add(typeof(S7ReceiveDBParamEntity));
            return tableName;
        }
    }
}
