using AE.MatX.Model.Enums;
using AE.MatX.Common.DataCenter;

namespace AE.MatX.Common.Helper
{
    /*****************************************************************************
    ///类名称:    SiemensPLCS7DBHelper
    ///功能描述:  提供西门子可编程控制器7数据库辅助工具的辅助操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供西门子可编程控制器7数据库辅助工具的辅助操作
    /// </summary>
    public class SiemensPLCS7DBHelper
    {

        /// <summary>
        /// 前往回原点
        /// </summary>
        /// <param name="canId">总线标识</param>
        public static string GoHome(int canId)
        {
            return AppSession.Instance[0]
    .PLCS7DBContext
    .S7SendDBParam
    .FirstOrDefault(x =>
        x.DeviceId == canId &&
        x.ActionName == ActionType.GoHome).Address;
        }
        /// <summary>
        /// 停止
        /// </summary>
        /// <param name="canId">总线标识</param>
        public static string Stop(int canId)
        {
            return AppSession.Instance[0]
    .PLCS7DBContext
    .S7SendDBParam
    .FirstOrDefault(x =>
        x.DeviceId == canId &&
        x.ActionName == ActionType.Stop).Address;
        }
        /// <summary>
        /// 绝对位置
        /// </summary>
        /// <param name="canId">总线标识</param>
        public static string AbsPosition(int canId)
        {
            return AppSession.Instance[0]
    .PLCS7DBContext
    .S7SendDBParam
    .FirstOrDefault(x =>
        x.DeviceId == canId &&
        x.ActionName == ActionType.AbsPosition).Address;
        }
        /// <summary>
        /// 设置速度
        /// </summary>
        /// <param name="canId">总线标识</param>
        public static string SetVelocity(int canId)
        {
            return AppSession.Instance[0]
    .PLCS7DBContext
    .S7SendDBParam
    .FirstOrDefault(x =>
        x.DeviceId == canId &&
        x.ActionName == ActionType.SetVelocity).Address;
        }
        /// <summary>
        /// 设置位置
        /// </summary>
        /// <param name="canId">总线标识</param>
        public static string SetPosition(int canId)
        {
            return AppSession.Instance[0]
    .PLCS7DBContext
    .S7SendDBParam
    .FirstOrDefault(x =>
        x.DeviceId == canId &&
        x.ActionName == ActionType.SetPosition).Address;
        }
        /// <summary>
        /// 获取是否回原点
        /// </summary>
        /// <param name="canId">总线标识</param>
        public static string GetIsHome(int canId)
        {
            return AppSession.Instance[0]
    .PLCS7DBContext
    .S7ReceiveDBParam
    .FirstOrDefault(x =>
        x.DeviceId == canId &&
        x.ActionName == ActionType.GoHomeState).Address;
        }
        /// <summary>
        /// 实际位置
        /// </summary>
        /// <param name="canId">总线标识</param>
        public static string RealPosition(int canId)
        {
            return AppSession.Instance[0]
    .PLCS7DBContext
    .S7ReceiveDBParam
    .FirstOrDefault(x =>
        x.DeviceId == canId &&
        x.ActionName == ActionType.RealPosition).Address;
        }
        /// <summary>
        /// 绝对位置状态
        /// </summary>
        /// <param name="canId">总线标识</param>
        public static string AbsPositionState(int canId)
        {
            return AppSession.Instance[0]
    .PLCS7DBContext
    .S7ReceiveDBParam
    .FirstOrDefault(x =>
        x.DeviceId == canId &&
        x.ActionName == ActionType.AbsPositionState).Address;
        }
        /// <summary>
        /// 获取吸头命令的执行逻辑
        /// </summary>
        /// <param name="canId">总线标识</param>
        public static Tuple<string,string> GetTipCommand(int canId)
        {
            Tuple<string, string> tuple;
            switch (canId)
            {
                case 20:
                    tuple = new Tuple<string, string>("DB31.DBX241.0", "DB31.DBX541.0");
                    return tuple;
                case 21:
                    tuple = new Tuple<string, string>("DB31.DBX271.0", "DB31.DBX571.0");
                    return tuple;
                    break;
                case 22:
                    tuple = new Tuple<string, string>("DB31.DBX301.0", "DB31.DBX601.0");
                    return tuple;
                    break;
                case 23:
                    tuple = new Tuple<string, string>("DB31.DBX331.0", "DB31.DBX631.0");
                    return tuple;
                    break;
                case 24:
                    tuple = new Tuple<string, string>("DB31.DBX361.0", "DB31.DBX661.0");
                    return tuple;
                    break;
                case 25:
                    tuple = new Tuple<string, string>("DB31.DBX391.0", "DB31.DBX691.0");
                    return tuple;
                    break;
                case 26:
                    tuple = new Tuple<string, string>("DB31.DBX421.0", "DB31.DBX721.0");
                    return tuple;
                    break;
                case 27:
                    tuple = new Tuple<string, string>("DB31.DBX451.0", "DB31.DBX751.0");
                    return tuple;

                default:
                    tuple = new Tuple<string, string>("DB31.DBX481.0", "DB31.DBX781.0");
                    return tuple;
            }
        }
    }
}
