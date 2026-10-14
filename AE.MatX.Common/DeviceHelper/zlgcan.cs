using NLog;
using AE.MatX.Model;
using System.Drawing;
using AE.MatX.Model.Enums;
using AE.MatX.Common.Helper;
using System.Threading.Channels;
using System.Runtime.InteropServices;

namespace AE.MatX.Common.DeviceHelper
{
    /*****************************************************************************
    ///类名称:    ZCAN
    ///功能描述:  封装周立功总线的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装周立功总线的数据及相关操作
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct ZCAN
    {
        /// <summary>
        /// 保存接收验收代码
        /// </summary>
        public uint acc_code;
        /// <summary>
        /// 保存接收验收掩码
        /// </summary>
        public uint acc_mask;
        /// <summary>
        /// 保存保留字段
        /// </summary>
        public uint reserved;
        /// <summary>
        /// 保存接收过滤模式
        /// </summary>
        public byte filter;
        /// <summary>
        /// 保存总线位时序寄存器零的配置
        /// </summary>
        public byte timing0;
        /// <summary>
        /// 保存总线位时序寄存器一的配置
        /// </summary>
        public byte timing1;
        /// <summary>
        /// 保存模式
        /// </summary>
        public byte mode;
    };

    /*****************************************************************************
    ///类名称:    CANFD
    ///功能描述:  封装灵活数据速率总线的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装灵活数据速率总线的数据及相关操作
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct CANFD
    {
        /// <summary>
        /// 保存接收验收代码
        /// </summary>
        public uint acc_code;
        /// <summary>
        /// 保存接收验收掩码
        /// </summary>
        public uint acc_mask;
        /// <summary>
        /// 保存仲裁段位时序配置
        /// </summary>
        public uint abit_timing;
        /// <summary>
        /// 保存数据段位时序配置
        /// </summary>
        public uint dbit_timing;
        /// <summary>
        /// 保存波特率预分频
        /// </summary>
        public uint brp;
        /// <summary>
        /// 保存接收过滤模式
        /// </summary>
        public byte filter;
        /// <summary>
        /// 保存模式
        /// </summary>
        public byte mode;
        /// <summary>
        /// 保存填充位
        /// </summary>
        public UInt16 pad;
        /// <summary>
        /// 保存保留字段
        /// </summary>
        public uint reserved;
    };

    /*****************************************************************************
    ///类名称:    can_frame
    ///功能描述:  封装总线帧的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装总线帧的数据及相关操作
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct can_frame
    {
        /// <summary>
        /// 保存总线帧标识
        /// </summary>
        public uint can_id;  /* 32 bit MAKE_CAN_ID + EFF/RTR/ERR flags */
        /// <summary>
        /// 保存总线帧的数据长度
        /// </summary>
        public byte can_dlc; /* frame payload length in byte (0 .. CAN_MAX_DLEN) */
        /// <summary>
        /// 保存填充位
        /// </summary>
        public byte __pad;   /* padding */
        /// <summary>
        /// 保存保留位0
        /// </summary>
        public byte __res0;  /* reserved / padding */
        /// <summary>
        /// 保存保留位1
        /// </summary>
        public byte __res1;  /* reserved / padding */
        /// <summary>
        /// 保存数据
        /// </summary>
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
        public byte[] data/* __attribute__((aligned(8)))*/;
    };

    /*****************************************************************************
    ///类名称:    can_stepperframe
    ///功能描述:  封装总线步进电机帧的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装总线步进电机帧的数据及相关操作
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct can_stepperframe
    {
        /// <summary>
        /// 保存总线帧标识
        /// </summary>
        public uint can_id;
        /// <summary>
        /// 保存总线帧的数据长度
        /// </summary>
        public byte can_dlc;

        /// <summary>
        /// 保存数据
        /// </summary>
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
        public byte[] data;

        // 填充字节，使结构体大小与标准帧一致
        /// <summary>
        /// 保存填充位0
        /// </summary>
        public byte __pad0;
        /// <summary>
        /// 保存填充位1
        /// </summary>
        public byte __pad1;
        /// <summary>
        /// 保存填充位2
        /// </summary>
        public byte __pad2;
        /// <summary>
        /// 保存填充位3
        /// </summary>
        public byte __pad3;
        /// <summary>
        /// 保存填充位4
        /// </summary>
        public byte __pad4;
        /// <summary>
        /// 保存填充位5
        /// </summary>
        public byte __pad5;
        /// <summary>
        /// 保存保留位0
        /// </summary>
        public byte __res0;
        /// <summary>
        /// 保存保留位1
        /// </summary>
        public byte __res1;
    };
    /*****************************************************************************
    ///类名称:    canfd_frame
    ///功能描述:  封装灵活数据速率总线帧的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装灵活数据速率总线帧的数据及相关操作
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct canfd_frame
    {
        /// <summary>
        /// 保存总线帧标识
        /// </summary>
        public uint can_id;  /* 32 bit MAKE_CAN_ID + EFF/RTR/ERR flags */
        /// <summary>
        /// 保存长度
        /// </summary>
        public byte len;     /* frame payload length in byte */
        /// <summary>
        /// 保存标志
        /// </summary>
        public byte flags;   /* additional flags for CAN FD,i.e error code */
        /// <summary>
        /// 保存保留位0
        /// </summary>
        public byte __res0;  /* reserved / padding */
        /// <summary>
        /// 保存保留位1
        /// </summary>
        public byte __res1;  /* reserved / padding */
        /// <summary>
        /// 保存数据
        /// </summary>
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
        public byte[] data/* __attribute__((aligned(8)))*/;
    };

    /*****************************************************************************
    ///类名称:    ZCAN_CHANNEL_INIT_CONFIG
    ///功能描述:  封装周立功总线通道初始化配置的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装周立功总线通道初始化配置的数据及相关操作
    /// </summary>
    [StructLayout(LayoutKind.Explicit)]
    public struct ZCAN_CHANNEL_INIT_CONFIG
    {
        /// <summary>
        /// 保存总线类型
        /// </summary>
        [FieldOffset(0)]
        public uint can_type; //type:TYPE_CAN TYPE_CANFD

        /// <summary>
        /// 保存总线
        /// </summary>
        [FieldOffset(4)]
        public ZCAN can;

        /// <summary>
        /// 保存灵活数据速率总线
        /// </summary>
        [FieldOffset(4)]
        public CANFD canfd;
    };

    /*****************************************************************************
    ///类名称:    ZCAN_Transmit_Data
    ///功能描述:  封装周立功总线发送数据的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装周立功总线发送数据的数据及相关操作
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct ZCAN_Transmit_Data
    {
        /// <summary>
        /// 保存帧
        /// </summary>
        public can_frame frame;
        /// <summary>
        /// 保存步进电机帧
        /// </summary>
        public can_stepperframe stepperframe;
        /// <summary>
        /// 保存发送类型
        /// </summary>
        public uint transmit_type;
    };

    /*****************************************************************************
    ///类名称:    ZCAN_Receive_Data
    ///功能描述:  封装周立功总线接收数据的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装周立功总线接收数据的数据及相关操作
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct ZCAN_Receive_Data
    {
        /// <summary>
        /// 保存帧
        /// </summary>
        public can_frame frame;
       
        /// <summary>
        /// 保存时间戳
        /// </summary>
        public UInt64 timestamp;//us
    };

    /*****************************************************************************
    ///类名称:    ZCAN_TransmitFD_Data
    ///功能描述:  封装周立功总线发送灵活数据速率数据的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装周立功总线发送灵活数据速率数据的数据及相关操作
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct ZCAN_TransmitFD_Data
    {
        /// <summary>
        /// 保存帧
        /// </summary>
        public canfd_frame frame;
        /// <summary>
        /// 保存发送类型
        /// </summary>
        public uint transmit_type;
    };

    /*****************************************************************************
    ///类名称:    DeviceInfo
    ///功能描述:  封装设备信息的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装设备信息的数据及相关操作
    /// </summary>
    public struct DeviceInfo
    {
        /// <summary>
        /// 保存设备类型
        /// </summary>
        public uint device_type;  //设备类型
        /// <summary>
        /// 保存通道数量
        /// </summary>
        public uint channel_count;//设备的通道个数
        /// <summary>
        /// 初始化设备信息的新实例
        /// </summary>
        /// <param name="type">类型</param>
        /// <param name="count">数量</param>
        public DeviceInfo(uint type, uint count)
        {
            device_type = type;
            channel_count = count;
        }
    };

    /*****************************************************************************
    ///类名称:    ZCAN_ReceiveFD_Data
    ///功能描述:  封装周立功总线接收灵活数据速率数据的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装周立功总线接收灵活数据速率数据的数据及相关操作
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct ZCAN_ReceiveFD_Data
    {
        /// <summary>
        /// 保存帧
        /// </summary>
        public canfd_frame frame;
        /// <summary>
        /// 保存时间戳
        /// </summary>
        public UInt64 timestamp;//us
    };

    /*****************************************************************************
    ///类名称:    ZCAN_CHANNEL_ERROR_INFO
    ///功能描述:  封装周立功总线通道错误信息的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装周立功总线通道错误信息的数据及相关操作
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct ZCAN_CHANNEL_ERROR_INFO
    {
        /// <summary>
        /// 保存错误代码
        /// </summary>
        public uint error_code;
        /// <summary>
        /// 保存被动错误数据
        /// </summary>
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)]
        public byte[] passive_ErrData;
        /// <summary>
        /// 保存仲裁丢失错误数据
        /// </summary>
        public byte arLost_ErrData;
    };

    //for zlg cloud
    /*****************************************************************************
    ///类名称:    ZCLOUD_DEVINFO
    ///功能描述:  封装设备云平台设备信息的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装设备云平台设备信息的数据及相关操作
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct ZCLOUD_DEVINFO
    {
        /// <summary>
        /// 保存设备索引
        /// </summary>
        public int devIndex;
        /// <summary>
        /// 保存类型
        /// </summary>
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
        public char[] type;
        /// <summary>
        /// 保存标识
        /// </summary>
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
        public char[] id;
        /// <summary>
        /// 保存所属用户
        /// </summary>
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
        public char[] owner;
        /// <summary>
        /// 保存模型
        /// </summary>
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
        public char[] model;
        /// <summary>
        /// 保存固件版本
        /// </summary>
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
        public char[] fwVer;
        /// <summary>
        /// 保存硬件版本
        /// </summary>
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
        public char[] hwVer;
        /// <summary>
        /// 保存串口
        /// </summary>
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
        public char[] serial;
        /// <summary>
        /// 保存总线数量
        /// </summary>
        public byte canNum;
        /// <summary>
        /// 保存状态
        /// </summary>
        public int status;             // 0:online, 1:offline
        /// <summary>
        /// 保存标志总线上传
        /// </summary>
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
        public byte[] bCanUploads;   // each channel enable can upload
        /// <summary>
        /// 保存标志全局定位上传
        /// </summary>
        public byte bGpsUpload;
    };

    //[StructLayout(LayoutKind.Sequential)]
    //public struct ZCLOUD_DEV_GROUP_INFO
    //{
    //    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
    //    public char[] groupName;
    //    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
    //    public char[] desc;
    //    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
    //    public char[] groupId;
    //    //public ZCLOUD_DEVINFO *pDevices;
    //    public IntPtr pDevices;
    //    public uint devSize;
    //};

    /*****************************************************************************
    ///类名称:    ZCLOUD_USER_DATA
    ///功能描述:  封装设备云平台用户数据的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装设备云平台用户数据的数据及相关操作
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct ZCLOUD_USER_DATA
    {
        /// <summary>
        /// 保存用户名
        /// </summary>
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
        public char[] username;
        /// <summary>
        /// 保存移动
        /// </summary>
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
        public char[] mobile;
        //[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
        // public char[] email;
        // public IntPtr pDevGroups;
        // public uint devGroupSize;
        /// <summary>
        /// 保存设备
        /// </summary>
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 100)]
        public ZCLOUD_DEVINFO[] devices;
        /// <summary>
        /// 保存设备计数
        /// </summary>
        public uint devCnt;
    };

    //public enum CanBaudRate
    //{
    //    BaudRate1000 = 1000000,
    //    BaudRate800 = 800000,
    //    BaudRate500 = 500000,
    //    BaudRate250 = 250000,
    //    BaudRate125 = 125000,
    //    BaudRate100 = 100000,
    //    BaudRate50 = 50000,
    //    BaudRate20 = 20000,
    //    BaudRate10 = 10000,
    //    BaudRate5 = 5000,
    //}


    /*****************************************************************************
    ///类名称:    ZlgCanHelper
    ///功能描述:  提供周立功总线辅助工具的辅助操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供周立功总线辅助工具的辅助操作
    /// </summary>
    public class ZlgCanHelper : IDisposable
    {
        /// <summary>
        /// 保存接收任务令牌
        /// </summary>
        private CancellationTokenSource receiveTaskToken = null;
        /// <summary>
        /// 保存接收任务
        /// </summary>
        private Task receiveTask = null;

        /// <summary>
        /// 保存设备句柄
        /// </summary>
        private IntPtr deviceHandle;
        /// <summary>
        /// 保存通道句柄
        /// </summary>
        private IntPtr channelHandle;
        /// <summary>
        /// 保存属性整数指针
        /// </summary>
        private IntPtr propertyIntPtr;
        /// <summary>
        /// 保存属性
        /// </summary>
        private IProperty property;
        /// <summary>
        /// 保存总线波特率速率
        /// </summary>
        private CanBaudRate canBaudRate;
        /// <summary>
        /// 获取或设置定义类型
        /// </summary>
        public DefineType DefineType { get; }
        /// <summary>
        /// 获取或设置设备索引
        /// </summary>
        public uint DeviceIndex { get; }
        /// <summary>
        /// 获取或设置总线索引
        /// </summary>
        public uint CanIndex { get; }
        /// <summary>
        /// 获取或设置判断通信连接是否已建立
        /// </summary>
        public bool IsConnect { get; private set; } = false;

        /// <summary>
        /// 保存同步锁
        /// </summary>
        private static readonly object locker = new object();
        /// <summary>
        /// 通知接收数据时的回调事件的订阅者
        /// </summary>
        public event ReceiveCallback ReceiveCallback;
        /// <summary>
        /// 初始化周立功总线辅助工具的新实例
        /// </summary>
        /// <param name="defineType">定义类型</param>
        /// <param name="deviceIndex">设备索引</param>
        /// <param name="canIndex">总线索引</param>
        /// <param name="canBaudRate">总线波特率速率</param>
        public ZlgCanHelper(DefineType defineType, uint deviceIndex, uint canIndex, CanBaudRate canBaudRate)
        {
            DefineType = defineType;
            DeviceIndex = deviceIndex;
            CanIndex = canIndex;
            this.canBaudRate = canBaudRate;
        }
        /// <summary>
        /// 打开与连接
        /// </summary>
        public bool OpenAndConnect()
        {
            deviceHandle = ZlgCan.ZCAN_OpenDevice((uint)DefineType, DeviceIndex, 0);
            if (deviceHandle == IntPtr.Zero)
            {
                throw new Exception("设备打开失败");
            }
            uint device_type = (uint)DefineType;
            bool flag4 = device_type == 17u || device_type == 12u;
            bool flag5 = device_type == 38u || device_type == 39u || device_type == 40u;

            bool flag6 = device_type == 42u || device_type == 41u || device_type == 43u;
            bool flag7 = flag6 | flag5;
            Thread.Sleep(100);
            propertyIntPtr = ZlgCan.GetIProperty(deviceHandle);
            bool flag8 = (long)propertyIntPtr == 0;
            if (flag8)
            {
                throw new Exception("设置指定路径属性失败");
            }
            else
            {
                property = (IProperty)(Marshal.PtrToStructure((IntPtr)((long)(ulong)(propertyIntPtr)), typeof(IProperty)));
                bool flag9 = flag4;
                if (!flag9)
                {
                    bool flag10 = !flag7 && !this.SetBaudRate((uint)canBaudRate);
                    if (flag10)
                    {
                        throw new Exception("设置波特率失败");
                    }
                }
                ZCAN_CHANNEL_INIT_CONFIG structure = default(ZCAN_CHANNEL_INIT_CONFIG);
                structure.can_type = 0u;
                structure.can.timing0 = GetTiming0(canBaudRate);
                structure.can.timing1 = GetTiming1(canBaudRate);
                structure.can.filter = 0;
                structure.can.acc_code = 0u;
                structure.can.acc_mask = 4294967295u;
                IntPtr intPtr = Marshal.AllocHGlobal(Marshal.SizeOf<ZCAN_CHANNEL_INIT_CONFIG>(structure));
                Marshal.StructureToPtr<ZCAN_CHANNEL_INIT_CONFIG>(structure, intPtr, true);
                channelHandle = ZlgCan.ZCAN_InitCAN(deviceHandle, CanIndex, intPtr);
                Marshal.FreeHGlobal(intPtr);
                bool flag11 = (int)channelHandle == 0;
                if (flag11)
                {
                    throw new Exception("初始化失败");
                }
                if (ZlgCan.ZCAN_StartCAN(channelHandle) != 1)
                {
                    throw new Exception("启动CAN1失败");
                }
                IsConnect = true;
                if (receiveTask != null)
                {
                    receiveTaskToken?.Cancel();
                    Task.WaitAll(receiveTask);
                }
                receiveTaskToken = new CancellationTokenSource();
                receiveTask = ReceiveTask(receiveTaskToken.Token);

            }
            return true;
        }

        /// <summary>
        /// 获取是否连接
        /// </summary>
        public bool GetIsConnect()
        {
            return SendCan(0, new byte[8]);
        }
        /// <summary>
        /// 关闭
        /// </summary>
        public void Close()
        {
            if ((int)deviceHandle != 0)
            {
                receiveTaskToken?.Cancel();
                ZlgCan.ZCAN_CloseDevice(deviceHandle);
            }
        }
        /// <summary>
        /// 发送总线
        /// </summary>
        /// <param name="ID">数据接口</param>
        /// <param name="data">数据</param>
        public bool SendCan(UInt32 ID, byte[] data)
        {
            ZCAN_Transmit_Data can_data = new ZCAN_Transmit_Data();
            can_data.transmit_type = 0;

            if ( data.Length <= 2)
            {
                // 使用步进电机帧（2字节）
                can_data.stepperframe.can_id = ID;
                can_data.stepperframe.data = new byte[2];
                Array.Copy(data, 0, can_data.stepperframe.data, 0, Math.Min(data.Length, 2));
                can_data.stepperframe.can_dlc = (byte)Math.Min(data.Length, 2);
            }
            else
            {
                // 使用标准帧（8字节）
                can_data.frame.can_id = ID;
                can_data.frame.data = new byte[8];
                Array.Copy(data, 0, can_data.frame.data, 0, Math.Min(data.Length, 8));
                can_data.frame.can_dlc = (byte)Math.Min(data.Length, 8);
            }

            IntPtr ptr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(ZCAN_Transmit_Data)));
            try
            {
                Marshal.StructureToPtr(can_data, ptr, false);
                uint result = ZlgCan.ZCAN_Transmit(channelHandle, ptr, 1);

                if (result != 1)
                {
                    Console.WriteLine($"发送失败，错误码: {result}");
                    return false;
                }

               
                return true;
            }
            finally
            {
                Marshal.FreeHGlobal(ptr);
            }
            //uint result; //发送的帧数
            //ZCAN_Transmit_Data can_data = new ZCAN_Transmit_Data();
            //if (data.Length == 2)
            //{
            //    can_data.stepperframe.can_id = ID;
            //    can_data.stepperframe.data = new byte[data.Length];
            //    Array.Copy(data, 0, can_data.stepperframe.data, 0, data.Length);
            //    can_data.stepperframe.can_dlc = (byte)data.Length;
            //    can_data.transmit_type = 0;
            //    IntPtr ptr1 = Marshal.AllocHGlobal(Marshal.SizeOf(can_data));
            //    result = ZlgCan.ZCAN_Transmit(channelHandle, ptr1, 1);
            //    if (result != 1)
            //    {
            //        throw new Exception($"发送失败_错误编码：{result}");
            //    }
            //}
            //else
            //{
            //    can_data.frame.can_id = ID;
            //    can_data.frame.data = new byte[8];
            //    Array.Copy(data, 0, can_data.frame.data, 0, 8);

            //    can_data.frame.can_dlc = (byte)data.Length;
            //    can_data.transmit_type = 0;
            //    IntPtr ptr = Marshal.AllocHGlobal(Marshal.SizeOf(can_data));
            //    Marshal.StructureToPtr(can_data, ptr, true);
            //    result = ZlgCan.ZCAN_Transmit(channelHandle, ptr, 1);
            //    if (result != 1)
            //    {
            //        throw new Exception($"发送失败_错误编码：{result}");
            //    }
            //}
            //return true;
        }



        //private async Task ReceiveTask(CancellationToken token)
        //{
        //    ZCAN_Receive_Data[] can_data = new ZCAN_Receive_Data[10000];
        //    var semaphore = new SemaphoreSlim(1, 1); // 保证回调顺序

        //    while (!token.IsCancellationRequested)
        //    {
        //        List<(string id, byte[] data)> receivedMessages = new List<(string, byte[])>();

        //        // 接收数据（需要锁）
        //        lock (locker)
        //        {
        //            try
        //            {
        //                var len = ZlgCan.ZCAN_GetReceiveNum(channelHandle, 0);
        //                if (len > 0)
        //                {
        //                    int size = Marshal.SizeOf(typeof(ZCAN_Receive_Data));
        //                    IntPtr ptr = Marshal.AllocHGlobal((int)len * size);
        //                    len = ZlgCan.ZCAN_Receive(channelHandle, ptr, len, 50);

        //                    for (int i = 0; i < len; ++i)
        //                    {
        //                        var data = (ZCAN_Receive_Data)Marshal.PtrToStructure(
        //                            (IntPtr)((long)ptr + i * size), typeof(ZCAN_Receive_Data));
        //                        receivedMessages.Add((
        //                            data.frame.can_id.ToString("X2"),
        //                            data.frame.data
        //                        ));
        //                    }
        //                    Marshal.FreeHGlobal(ptr);
        //                }
        //            }
        //            catch (Exception e)
        //            {
        //                MyLogHelper.Error($"CAN接收异常: {e}");
        //            }
        //        }

        //        // 按顺序处理回调
        //        if (receivedMessages.Count > 0)
        //        {
        //            await semaphore.WaitAsync(token);
        //            try
        //            {
        //                foreach (var (id, data) in receivedMessages)
        //                {
        //                    try
        //                    {
        //                        ReceiveCallback?.Invoke(id, data);
        //                    }
        //                    catch (Exception e)
        //                    {
        //                        MyLogHelper.Error($"CAN回调执行异常: {e}");
        //                        // 单个回调失败不影响其他消息处理
        //                    }
        //                }
        //            }
        //            finally
        //            {
        //                semaphore.Release();
        //            }
        //        }

        //        await Task.Delay(1);
        //    }
        //}

        /// <summary>
        /// 接收任务
        /// </summary>
        /// <param name="token">令牌</param>
        private async Task ReceiveTask(CancellationToken token)
        {
            ZCAN_Receive_Data[] can_data = new ZCAN_Receive_Data[10000];
            while (token.IsCancellationRequested == false)
            {
                lock (locker)
                {
                    try
                    {
                        var len = ZlgCan.ZCAN_GetReceiveNum(channelHandle, 0);
                        if (len > 0)
                        {
                            int size = Marshal.SizeOf(typeof(ZCAN_Receive_Data));
                            IntPtr ptr = Marshal.AllocHGlobal((int)len * size);
                            len = ZlgCan.ZCAN_Receive(channelHandle, ptr, len, 50);
                            for (int i = 0; i < len; ++i)
                            {
                                can_data[i] = (ZCAN_Receive_Data)Marshal.PtrToStructure(
                                    (IntPtr)((long)ptr + i * size), typeof(ZCAN_Receive_Data));
                                ReceiveCallback?.Invoke(can_data[i].frame.can_id.ToString("X2"), can_data[i].frame.data);
                            }
                            Marshal.FreeHGlobal(ptr);
                        }
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine();
                    }

                }
                await Task.Delay(10);
            }
        }

        /// <summary>
        /// 设置波特率速率
        /// </summary>
        /// <param name="baud">波特率</param>
        private bool SetBaudRate(uint baud)
        {
            string path = CanIndex.ToString() + "/baud_rate";
            string value = baud.ToString();
            return 1 == this.property.SetValue(path, value);
        }
        /// <summary>
        /// 获取时序0
        /// </summary>
        /// <param name="canBaudRate">总线波特率速率</param>
        private byte GetTiming0(CanBaudRate canBaudRate)
        {
            return canBaudRate switch
            {
                CanBaudRate.BaudRate5 => 0xBF,
                CanBaudRate.BaudRate10 => 0x31,
                CanBaudRate.BaudRate20 => 0x18,
                CanBaudRate.BaudRate50 => 0x09,
                CanBaudRate.BaudRate100 => 0x04,
                CanBaudRate.BaudRate125 => 0x03,
                CanBaudRate.BaudRate250 => 0x01,
                CanBaudRate.BaudRate500 => 0x00,
                CanBaudRate.BaudRate800 => 0x00,
                CanBaudRate.BaudRate1000 => 0x00,
                _ => throw new NotImplementedException()
            };
        }
        /// <summary>
        /// 获取时序1
        /// </summary>
        /// <param name="canBaudRate">总线波特率速率</param>
        private byte GetTiming1(CanBaudRate canBaudRate)
        {
            return canBaudRate switch
            {
                CanBaudRate.BaudRate5 => 0xFF,
                CanBaudRate.BaudRate10 => 0x1C,
                CanBaudRate.BaudRate20 => 0x1C,
                CanBaudRate.BaudRate50 => 0x1C,
                CanBaudRate.BaudRate100 => 0x1C,
                CanBaudRate.BaudRate125 => 0x1C,
                CanBaudRate.BaudRate250 => 0x1C,
                CanBaudRate.BaudRate500 => 0x1C,
                CanBaudRate.BaudRate800 => 0x16,
                CanBaudRate.BaudRate1000 => 0x14,
                _ => throw new NotImplementedException()
            };
        }

        /// <summary>
        /// 释放对象占用的资源
        /// </summary>
        public void Dispose()
        {
            try
            {
                Close();
            }
            catch (Exception e)
            {

            }
            receiveTaskToken.Dispose();
            receiveTask.Dispose();
        }
    }
    /*****************************************************************************
    ///类名称:    ZlgCan
    ///功能描述:  封装周立功总线的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装周立功总线的数据及相关操作
    /// </summary>
    public class ZlgCan
    {
        /// <summary>
        /// 周立功总线打开设备
        /// </summary>
        /// <param name="device_type">设备类型</param>
        /// <param name="device_index">设备索引</param>
        /// <param name="reserved">保留字段</param>
        [DllImport("zlgcan.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern IntPtr ZCAN_OpenDevice(uint device_type, uint device_index, uint reserved);

        /// <summary>
        /// 周立功总线关闭设备
        /// </summary>
        /// <param name="device_handle">设备句柄</param>
        [DllImport("zlgcan.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern uint ZCAN_CloseDevice(IntPtr device_handle);

        /// <summary>
        /// 周立功总线初始化总线
        /// </summary>
        /// <param name="device_handle">设备句柄</param>
        /// <param name="can_index">总线索引</param>
        /// <param name="pInitConfig">参数初始化配置</param>
        [DllImport("zlgcan.dll", CallingConvention = CallingConvention.StdCall)]
        // pInitConfig -> ZCAN_CHANNEL_INIT_CONFIG
        public static extern IntPtr ZCAN_InitCAN(IntPtr device_handle, uint can_index, IntPtr pInitConfig);

        /// <summary>
        /// 周立功总线启动总线
        /// </summary>
        /// <param name="channel_handle">通道句柄</param>
        [DllImport("zlgcan.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern uint ZCAN_StartCAN(IntPtr channel_handle);

        /// <summary>
        /// 周立功总线重置总线
        /// </summary>
        /// <param name="channel_handle">通道句柄</param>
        [DllImport("zlgcan.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern uint ZCAN_ResetCAN(IntPtr channel_handle);

        /// <summary>
        /// 周立功总线发送
        /// </summary>
        /// <param name="channel_handle">通道句柄</param>
        /// <param name="pTransmit">参数发送</param>
        /// <param name="len">长度</param>
        [DllImport("zlgcan.dll", CallingConvention = CallingConvention.StdCall)]
        // pTransmit -> ZCAN_Transmit_Data
        public static extern uint ZCAN_Transmit(IntPtr channel_handle, IntPtr pTransmit, uint len);

        /// <summary>
        /// 周立功总线发送灵活数据速率
        /// </summary>
        /// <param name="channel_handle">通道句柄</param>
        /// <param name="pTransmit">参数发送</param>
        /// <param name="len">长度</param>
        [DllImport("zlgcan.dll", CallingConvention = CallingConvention.StdCall)]
        // pTransmit -> ZCAN_TransmitFD_Data
        public static extern uint ZCAN_TransmitFD(IntPtr channel_handle, IntPtr pTransmit, uint len);

        /// <summary>
        /// 周立功总线获取接收数量
        /// </summary>
        /// <param name="channel_handle">通道句柄</param>
        /// <param name="type">类型</param>
        [DllImport("zlgcan.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern uint ZCAN_GetReceiveNum(IntPtr channel_handle, byte type);

        /// <summary>
        /// 周立功总线接收
        /// </summary>
        /// <param name="channel_handle">通道句柄</param>
        /// <param name="data">数据</param>
        /// <param name="len">长度</param>
        /// <param name="wait_time">等待时间</param>
        [DllImport("zlgcan.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern uint ZCAN_Receive(IntPtr channel_handle, IntPtr data, uint len, int wait_time = -1);

        /// <summary>
        /// 周立功总线接收灵活数据速率
        /// </summary>
        /// <param name="channel_handle">通道句柄</param>
        /// <param name="data">数据</param>
        /// <param name="len">长度</param>
        /// <param name="wait_time">等待时间</param>
        [DllImport("zlgcan.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern uint ZCAN_ReceiveFD(IntPtr channel_handle, IntPtr data, uint len, int wait_time = -1);

        /// <summary>
        /// 周立功总线读取通道错误信息
        /// </summary>
        /// <param name="channel_handle">通道句柄</param>
        /// <param name="pErrInfo">参数错误信息</param>
        [DllImport("zlgcan.dll", CallingConvention = CallingConvention.StdCall)]
        // pErrInfo -> ZCAN_CHANNEL_ERROR_INFO
        public static extern uint ZCAN_ReadChannelErrInfo(IntPtr channel_handle, IntPtr pErrInfo);

        /// <summary>
        /// 获取索引属性
        /// </summary>
        /// <param name="device_handle">设备句柄</param>
        [DllImport("zlgcan.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern IntPtr GetIProperty(IntPtr device_handle);

        /// <summary>
        /// 设备云平台是否已连接
        /// </summary>
        [DllImport("zlgcan.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern bool ZCLOUD_IsConnected();

        /// <summary>
        /// 设备云平台设置服务器信息
        /// </summary>
        /// <param name="httpAddr">超文本传输协议地址</param>
        /// <param name="httpPort">超文本传输协议端口</param>
        /// <param name="mqttAddr">消息队列遥测协议地址</param>
        /// <param name="mqttPort">消息队列遥测协议端口</param>
        [DllImport("zlgcan.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern void ZCLOUD_SetServerInfo(string httpAddr, ushort httpPort,
            string mqttAddr, ushort mqttPort);

        /// <summary>
        /// 设备云平台连接服务器
        /// </summary>
        /// <param name="username">用户名</param>
        /// <param name="password">用户密码</param>
        [DllImport("zlgcan.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern uint ZCLOUD_ConnectServer(string username, string password);

        /// <summary>
        /// 设备云平台断开连接服务器
        /// </summary>
        [DllImport("zlgcan.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern uint ZCLOUD_DisconnectServer();

        /// <summary>
        /// 设备云平台获取用户数据
        /// </summary>
        [DllImport("zlgcan.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern IntPtr ZCLOUD_GetUserData();

    }

    /// <summary>
    /// 定义设置值函数
    /// </summary>
    /// <param name="path">路径</param>
    /// <param name="value">值</param>
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate int SetValueFunc(string path, string value);

    /// <summary>
    /// 定义获取值函数
    /// </summary>
    /// <param name="path">路径</param>
    /// <param name="value">值</param>
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate string GetValueFunc(string path, string value);

    /// <summary>
    /// 定义获取属性函数
    /// </summary>
    /// <param name="path">路径</param>
    /// <param name="value">值</param>
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate IntPtr GetPropertysFunc(string path, string value);

    /*****************************************************************************
    ///类名称:    IProperty
    ///功能描述:  封装属性接口的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装属性接口的数据及相关操作
    /// </summary>
    public struct IProperty
    {
        /// <summary>
        /// 保存设置值
        /// </summary>
        public SetValueFunc SetValue;
        /// <summary>
        /// 保存获取值
        /// </summary>
        public GetValueFunc GetValue;
        /// <summary>
        /// 保存获取属性
        /// </summary>
        public GetPropertysFunc GetPropertys;
    };
}
