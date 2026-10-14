using SqlSugar;

namespace AE.MatX.Model.Entities
{
    /*****************************************************************************
    ///类名称:    UserEntity
    ///功能描述:  用户表
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 用户表
    /// </summary>
    [SugarTable("User")]
    public class UserEntity
    {
        /// <summary>
        /// 初始化用户实体的新实例
        /// </summary>
        public UserEntity()
        {
            Id = Guid.NewGuid().ToString().Replace("-", "");
            UpdateTime = DateTime.Now;
            CreateTime = CreateTime ?? UpdateTime;
        }

        /// <summary>
        /// 保存或提供标识
        /// </summary>
        [SugarColumn(IsPrimaryKey = true, Length = 64, ColumnDescription = "用户ID")]
        public string Id { get; set; }
        /// <summary>
        /// 获取或设置用户名称
        /// </summary>
        [SugarColumn(Length = 55, ColumnDescription = "用户名")]
        public string UserName { get; set; }
        /// <summary>
        /// 获取或设置密码
        /// </summary>
        [SugarColumn(Length = 255, ColumnDescription = "密码")]
        public string Password { get; set; }

        /// <summary>
        /// 获取或设置创建时间
        /// </summary>
        [SugarColumn(ColumnDescription = "创建时间", SerializeDateTimeFormat = "yyyy-MM-dd HH:mm:ss.fff")]
        public DateTime? CreateTime { get; set; }

        /// <summary>
        /// 获取或设置更新时间
        /// </summary>
        [SugarColumn(ColumnDescription = "更新时间", SerializeDateTimeFormat = "yyyy-MM-dd HH:mm:ss.fff")]
        public DateTime? UpdateTime { get; set; }

        /// <summary>
        /// 获取或设置删除时间
        /// </summary>
        [SugarColumn(ColumnDescription = "删除时间", SerializeDateTimeFormat = "yyyy-MM-dd HH:mm:ss.fff", IsNullable = true)]
        public DateTime? DeleteTime { get; set; }
        /// <summary>
        /// 保存状态
        /// </summary>
        private UserStatus _status;

        /// <summary>
        /// 状态 0正常 1删除
        /// </summary>
        [SugarColumn(ColumnDescription = "状态 0正常 1删除", SerializeDateTimeFormat = "yyyy-MM-dd HH:mm:ss.fff",
            DefaultValue = "0")]
        public UserStatus Status
        {
            get => _status;
            set
            {
                if (value == UserStatus.Delete)
                {
                    DeleteTime = DateTime.Now;
                }
                _status = value;
            }
        }

    }
    /*****************************************************************************
    ///类名称:    UserStatus
    ///功能描述:  定义用户状态的可选取值
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 定义用户状态的可选取值
    /// </summary>
    public enum UserStatus
    {
        /// <summary>
        /// 表示用户处于正常状态
        /// </summary>
        Normal = 0,
        /// <summary>
        /// 表示删除选项
        /// </summary>
        Delete = 1
    }
}
