using System.Diagnostics;
using AE.MatX.Model.Entities;

namespace AE.MatX.Common.DataCenter
{
    /*****************************************************************************
    ///类名称:    AppSession
    ///功能描述:  封装应用程序会话的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装应用程序会话的数据及相关操作
    /// </summary>
    public class AppSession
    {

        /// <summary>
        /// 初始化应用程序会话的新实例
        /// </summary>
        private AppSession()
        {
            matXList.Add(new MatXContext());
        }

        /// <summary>
        /// 获取或设置用户标识
        /// </summary>
        public string UserId { get; set; }
        /// <summary>
        /// 保存材料横向列表
        /// </summary>
        private List<MatXContext> matXList = new();
        /// <summary>
        /// 获取或设置实例
        /// </summary>
        public static AppSession Instance => lazy.Value;
        /// <summary>
        /// 获取或设置 索引器
        /// </summary>
        /// <param name="index">索引</param>
        public MatXContext this[int index] => matXList[index];
        /// <summary>
        /// 保存延迟初始化
        /// </summary>
        private static readonly Lazy<AppSession> lazy = new Lazy<AppSession>(() => new AppSession());
        /// <summary>
        /// 获取或设置当前用户
        /// </summary>
        public UserEntity CurrentlyUser { get; set; } = new UserEntity();

        /// <summary>
        /// 保存高级加密标准密码
        /// </summary>
        public string AesPassword = "d41d8cd98f00b204e9800998ecf8427e";
        /// <summary>
        /// 保存高级加密标准时隙十六进制
        /// </summary>
        public string AesSlatHex = "31 CB C8 57 9F 35 C7 1D A6 BA F8 DC 98 B1 70 43";
        /// <summary>
        /// 保存高级加密标准初始化向量十六进制
        /// </summary>
        public string AesIvHex = "7D 94 50 C8 83 0D 29 72 FC B1 E0 EC 76 D2 1A 39";

        /// <summary>
        /// 获取或设置设备上下文
        /// </summary>
        public DeviceContext DeviceContext { get; } = new DeviceContext();
        /// <summary>
        /// 获取或设置当前角色
        /// </summary>
        public List<RoleEntity> CurrentlyRoles { get; set; } = new List<RoleEntity>();


        /// <summary>
        /// 保存应用程序路径
        /// </summary>
        public string? AppPath = Path.GetDirectoryName(Process.GetCurrentProcess().MainModule.FileName);

        /// <summary>
        /// 保存配置路径
        /// </summary>
        public string? ConfigPath = $"{Path.GetDirectoryName(Process.GetCurrentProcess().MainModule.FileName)}\\Config.xml";

    }
}
