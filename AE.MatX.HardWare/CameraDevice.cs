using System.Drawing;
using AE.MatX.Communicate;
using AE.MatX.Model.Enums;
using AE.MatX.Model.Models;
using AE.MatX.Common.Helper;
using System.Drawing.Imaging;
using AE.MatX.Model.Interface;
using System.Runtime.InteropServices;

namespace AE.MatX.HardWare
{

    /*****************************************************************************
    ///类名称:    CameraDevice
    ///功能描述:  提供相机设备的设备控制与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供相机设备的设备控制与状态
    /// </summary>
    public class CameraDevice : ICameraDevice
    {

        /// <summary>
        /// 复制内存
        /// </summary>
        /// <param name="dest">目标</param>
        /// <param name="src">来源</param>
        /// <param name="count">数量</param>
        [DllImport("kernel32.dll", EntryPoint = "RtlMoveMemory", SetLastError = false)]
        private static extern void CopyMemory(IntPtr dest, IntPtr src, uint count);
        /// <summary>
        /// 初始化相机设备的新实例
        /// </summary>
        public CameraDevice()
        {
            try
            {
                //m_CameraHelper = new CameraHelper();
                //m_stFrameInfo = new CameraHelper.MV_FRAME_OUT_INFO_EX();
                //BufForDriverLock = new object();
                //m_stDeviceList = new CameraHelper.MV_CC_DEVICE_INFO_LIST();
                //nRet = CameraHelper.MV_CC_EnumDevices_NET(CameraHelper.MV_GIGE_DEVICE | CameraHelper.MV_USB_DEVICE, ref m_stDeviceList);
                //device = (CameraHelper.MV_CC_DEVICE_INFO)Marshal.PtrToStructure(m_stDeviceList.pDeviceInfo[0], typeof(CameraHelper.MV_CC_DEVICE_INFO));
                //gigeInfo = (CameraHelper.MV_GIGE_DEVICE_INFO)CameraHelper.ByteToStruct(device.stSpecialInfo.stGigEInfo, typeof(CameraHelper.MV_GIGE_DEVICE_INFO));
            }
            catch (Exception e)
            {
                MyLogHelper.Device($"连接失败{e}", $"相机", LoggerTypeEnum.Error);
            }
            MethodResult<List<IDeviceBase>> result = CommunicateService.Instance.GetDevicesByType(DeviceType.CameraLight);
            if (result.IsSuccessful && result.Data.Any())
            {
                CameraLight1 = result.Data[0];
                CameraLight1.ConnectFailedCallback = (key, msg) =>
                {
                    MyLogHelper.Device($"连接失败{msg}", $"拍照灯|{key}", LoggerTypeEnum.Error);
                };
                CameraLight1?.Connect();

                if (result.Data.Count > 1)
                {
                    CameraLight2 = result.Data[1];
                    CameraLight2.ConnectFailedCallback = (key, msg) =>
                    {
                        MyLogHelper.Device($"连接失败{msg}", $"拍照灯|{key}", LoggerTypeEnum.Error);
                    };
                    CameraLight2?.Connect();
                }
            }
        }

        #region 属性

        /// <summary>
        /// 保存数量相机辅助工具
        /// </summary>
        CameraHelper m_CameraHelper;
        /// <summary>
        /// 保存数量返回值
        /// </summary>
        int nRet;
        /// <summary>
        /// 保存数量状态帧信息
        /// </summary>
        CameraHelper.MV_FRAME_OUT_INFO_EX m_stFrameInfo;
        /// <summary>
        /// 保存缓冲区用于驱动锁定
        /// </summary>
        private Object BufForDriverLock;
        /// <summary>
        /// 保存千兆以太网信息
        /// </summary>
        CameraHelper.MV_GIGE_DEVICE_INFO gigeInfo;
        /// <summary>
        /// 保存数量状态设备列表
        /// </summary>
        CameraHelper.MV_CC_DEVICE_INFO_LIST m_stDeviceList;
        /// <summary>
        /// 保存设备
        /// </summary>
        CameraHelper.MV_CC_DEVICE_INFO device;
        /// <summary>
        /// 保存数量数量缓冲区大小用于驱动
        /// </summary>
        UInt32 m_nBufSizeForDriver = 0;
        /// <summary>
        /// 保存数量缓冲区用于驱动
        /// </summary>
        IntPtr m_BufForDriver = IntPtr.Zero;
        /// <summary>
        /// 获取或设置相机光源1
        /// </summary>
        internal IDeviceBase CameraLight1 { get; private set; }
        /// <summary>
        /// 获取或设置相机光源2
        /// </summary>
        internal IDeviceBase CameraLight2 { get; private set; }
        // ch:Bitmap及其像素格式 | en:Bitmap and Pixel Format
        /// <summary>
        /// 保存数量位图
        /// </summary>
        Bitmap m_bitmap = null;
        /// <summary>
        /// 保存数量位图像素格式
        /// </summary>
        PixelFormat m_bitmapPixelFormat = PixelFormat.DontCare;
        /// <summary>
        /// 保存数量转换目标缓冲区
        /// </summary>
        IntPtr m_ConvertDstBuf = IntPtr.Zero;
        /// <summary>
        /// 保存数量数量转换目标缓冲区长度
        /// </summary>
        UInt32 m_nConvertDstBufLen = 0;
        /// <summary>
        /// 保存数量标志取图
        /// </summary>
        bool m_bGrabbing = false;

        #endregion

        #region 主要函数

        /// <summary>
        /// 获取照片
        /// </summary>
        /// <param name="path">路径</param>
        public MethodResult<bool> TakePhoto(string path)
        {
            //System.GC.Collect();
            //m_stDeviceList.nDeviceNum = 0;
            //int nRet = CameraHelper.MV_CC_EnumDevices_NET(CameraHelper.MV_GIGE_DEVICE | CameraHelper.MV_USB_DEVICE, ref m_stDeviceList);
            ////打开设备
            //nRet = m_CameraHelper.MV_CC_CreateDevice_NET(ref device);
            //if (CameraHelper.MV_OK != nRet)
            //{
            //    return MethodResult<bool>.Fail(ShowErrorMsg("Create device fail!", nRet));
            //}
            //nRet = m_CameraHelper.MV_CC_OpenDevice_NET();
            //if (CameraHelper.MV_OK != nRet)
            //{
            //    m_CameraHelper.MV_CC_DestroyDevice_NET();
            //    return MethodResult<bool>.Fail(ShowErrorMsg("Device open fail!", nRet));
            //}
            ////设置为软件触发模式
            //m_CameraHelper.MV_CC_SetEnumValue_NET("TriggerMode", (uint)CameraHelper.MV_CAM_TRIGGER_MODE.MV_TRIGGER_MODE_ON);

            //m_CameraHelper.MV_CC_SetEnumValue_NET("TriggerSource", (uint)CameraHelper.MV_CAM_TRIGGER_SOURCE.MV_TRIGGER_SOURCE_SOFTWARE);
            ////采集设置
            //nRet = NecessaryOperBeforeGrab();
            //if (CameraHelper.MV_OK != nRet)
            //{
            //    Console.WriteLine("Start fail!");
            //}
            //// ch:标志位置true | en:Set position bit true
            //m_bGrabbing = true;

            //m_stFrameInfo.nFrameLen = 0;//取流之前先清除帧长度
            //m_stFrameInfo.enPixelType = CameraHelper.MvGvspPixelType.PixelType_Gvsp_Undefined;
            //var lightbyte = SerialMessageHelper.CameraTopLightSwitch(true);
            //CameraLight1?.Send(lightbyte);
            //// ch:开始采集 | en:Start Grabbing
            //nRet = m_CameraHelper.MV_CC_StartGrabbing_NET();
            //if (CameraHelper.MV_OK != nRet)
            //{
            //    m_bGrabbing = false;
            //    return MethodResult<bool>.Fail(ShowErrorMsg("Start Grabbing Fail!", nRet));
            //}
            ////采集一次
            //nRet = m_CameraHelper.MV_CC_SetCommandValue_NET("TriggerSoftware");
            //if (CameraHelper.MV_OK != nRet)
            //{
            //    return MethodResult<bool>.Fail(ShowErrorMsg("Trigger Software Fail!", nRet));
            //}
            //lightbyte = SerialMessageHelper.CameraTopLightSwitch(false);
            //CameraLight1?.Send(lightbyte);
            //var res = ReceiveImge();
            //if (!res.IsSuccessful)
            //{
            //    return MethodResult<bool>.Fail(ShowErrorMsg("Receive Image Fail!", 0));
            //}
            //int count = Directory.GetFiles(path, "*.jpg").Length;
            //string fileName = $"{count + 1}.jpg";
            //string fullPath = Path.Combine(path, fileName);

            //res = SaveBmp(fullPath);
            //if (!res.IsSuccessful)
            //{
            //    return MethodResult<bool>.Fail(ShowErrorMsg("Save Image Fail!", 0));
            //}

            //// 停止采集
            //// ch:标志位设为false | en:Set flag bit false
            //m_bGrabbing = false;

            //// ch:停止采集 | en:Stop Grabbing
            //nRet = m_CameraHelper.MV_CC_StopGrabbing_NET();
            //if (nRet != CameraHelper.MV_OK)
            //{
            //    return MethodResult<bool>.Fail(ShowErrorMsg("Stop Grabbing Fail!", nRet));
            //}
            //// 关闭设备
            //// ch:取流标志位清零 | en:Reset flow flag bit
            //if (m_bGrabbing == true)
            //{
            //    m_bGrabbing = false;
            //}
            //// ch:关闭设备 | en:Close Device
            //m_CameraHelper.MV_CC_CloseDevice_NET();
            //m_CameraHelper.MV_CC_DestroyDevice_NET();
            return MethodResult<bool>.Success();
        }

        #endregion

        #region 辅助函数

        /// <summary>
        /// 保存位图图像
        /// </summary>
        /// <param name="imag_path">图像路径</param>
        private MethodResult<bool> SaveBmp(string imag_path)
        {
            if (false == m_bGrabbing)
            {

                return MethodResult<bool>.Fail(ShowErrorMsg("Not Start Grabbing", 0));

            }

            CameraHelper.MV_SAVE_IMG_TO_FILE_PARAM stSaveFileParam = new CameraHelper.MV_SAVE_IMG_TO_FILE_PARAM();

            lock (BufForDriverLock)
            {
                if (m_stFrameInfo.nFrameLen == 0)
                {
                    return MethodResult<bool>.Fail(ShowErrorMsg("Save Bmp Fail!", 0));
                }
                stSaveFileParam.enImageType = CameraHelper.MV_SAVE_IAMGE_TYPE.MV_Image_Bmp;
                stSaveFileParam.enPixelType = m_stFrameInfo.enPixelType;
                stSaveFileParam.pData = m_BufForDriver;
                stSaveFileParam.nDataLen = m_stFrameInfo.nFrameLen;
                stSaveFileParam.nHeight = m_stFrameInfo.nHeight;
                stSaveFileParam.nWidth = m_stFrameInfo.nWidth;
                stSaveFileParam.iMethodValue = 2;
                stSaveFileParam.pImagePath = imag_path;
                int nRet = m_CameraHelper.MV_CC_SaveImageToFile_NET(ref stSaveFileParam);
                if (CameraHelper.MV_OK != nRet)
                {
                    return MethodResult<bool>.Fail(ShowErrorMsg("Save Bmp Fail!", nRet));
                }
            }

            return MethodResult<bool>.Success();
        }

        /// <summary>
        /// 接收图像
        /// </summary>
        public MethodResult<bool> ReceiveImge()
        {
            CameraHelper.MV_FRAME_OUT stFrameInfo = new CameraHelper.MV_FRAME_OUT();

            CameraHelper.MV_CC_PIXEL_CONVERT_PARAM stConvertInfo = new CameraHelper.MV_CC_PIXEL_CONVERT_PARAM();
            int nRet = CameraHelper.MV_OK;

            if (m_bGrabbing)
            {
                nRet = m_CameraHelper.MV_CC_GetImageBuffer_NET(ref stFrameInfo, 1000);
                if (nRet == CameraHelper.MV_OK)
                {

                    if (m_BufForDriver == IntPtr.Zero || stFrameInfo.stFrameInfo.nFrameLen > m_nBufSizeForDriver)
                    {
                        if (m_BufForDriver != IntPtr.Zero)
                        {
                            Marshal.Release(m_BufForDriver);
                            m_BufForDriver = IntPtr.Zero;
                        }

                        m_BufForDriver = Marshal.AllocHGlobal((Int32)stFrameInfo.stFrameInfo.nFrameLen);
                        if (m_BufForDriver == IntPtr.Zero)
                        {
                            return MethodResult<bool>.Fail(); ;
                        }
                        m_nBufSizeForDriver = stFrameInfo.stFrameInfo.nFrameLen;
                    }

                    m_stFrameInfo = stFrameInfo.stFrameInfo;
                    CopyMemory(m_BufForDriver, stFrameInfo.pBufAddr, stFrameInfo.stFrameInfo.nFrameLen);

                    // ch:转换像素格式 | en:Convert Pixel Format
                    stConvertInfo.nWidth = stFrameInfo.stFrameInfo.nWidth;
                    stConvertInfo.nHeight = stFrameInfo.stFrameInfo.nHeight;
                    stConvertInfo.enSrcPixelType = stFrameInfo.stFrameInfo.enPixelType;
                    stConvertInfo.pSrcData = stFrameInfo.pBufAddr;
                    stConvertInfo.nSrcDataLen = stFrameInfo.stFrameInfo.nFrameLen;
                    stConvertInfo.pDstBuffer = m_ConvertDstBuf;
                    stConvertInfo.nDstBufferSize = m_nConvertDstBufLen;
                    if (PixelFormat.Format8bppIndexed == m_bitmap.PixelFormat)
                    {
                        stConvertInfo.enDstPixelType = CameraHelper.MvGvspPixelType.PixelType_Gvsp_Mono8;
                        m_CameraHelper.MV_CC_ConvertPixelType_NET(ref stConvertInfo);
                    }
                    else
                    {
                        stConvertInfo.enDstPixelType = CameraHelper.MvGvspPixelType.PixelType_Gvsp_BGR8_Packed;
                        m_CameraHelper.MV_CC_ConvertPixelType_NET(ref stConvertInfo);
                    }

                    // ch:保存Bitmap数据 | en:Save Bitmap Data
                    BitmapData bitmapData = m_bitmap.LockBits(new Rectangle(0, 0, stConvertInfo.nWidth, stConvertInfo.nHeight), ImageLockMode.ReadWrite, m_bitmap.PixelFormat);
                    CopyMemory(bitmapData.Scan0, stConvertInfo.pDstBuffer, (UInt32)(bitmapData.Stride * m_bitmap.Height));
                    m_bitmap.UnlockBits(bitmapData);



                    m_CameraHelper.MV_CC_FreeImageBuffer_NET(ref stFrameInfo);
                    return MethodResult<bool>.Success();
                }
                else
                {
                    return MethodResult<bool>.Fail("Grab image fail!");
                }
            }
            return null;
        }

        /// <summary>
        /// 判断是否单色
        /// </summary>
        /// <param name="enPixelType">启用像素类型</param>
        private Boolean IsMono(UInt32 enPixelType)
        {
            switch (enPixelType)
            {
                case (UInt32)CameraHelper.MvGvspPixelType.PixelType_Gvsp_Mono1p:
                case (UInt32)CameraHelper.MvGvspPixelType.PixelType_Gvsp_Mono2p:
                case (UInt32)CameraHelper.MvGvspPixelType.PixelType_Gvsp_Mono4p:
                case (UInt32)CameraHelper.MvGvspPixelType.PixelType_Gvsp_Mono8:
                case (UInt32)CameraHelper.MvGvspPixelType.PixelType_Gvsp_Mono8_Signed:
                case (UInt32)CameraHelper.MvGvspPixelType.PixelType_Gvsp_Mono10:
                case (UInt32)CameraHelper.MvGvspPixelType.PixelType_Gvsp_Mono10_Packed:
                case (UInt32)CameraHelper.MvGvspPixelType.PixelType_Gvsp_Mono12:
                case (UInt32)CameraHelper.MvGvspPixelType.PixelType_Gvsp_Mono12_Packed:
                case (UInt32)CameraHelper.MvGvspPixelType.PixelType_Gvsp_Mono14:
                case (UInt32)CameraHelper.MvGvspPixelType.PixelType_Gvsp_Mono16:
                    return true;
                default:
                    return false;
            }
        }

        /// <summary>
        /// 必要操作之前取图
        /// </summary>
        private Int32 NecessaryOperBeforeGrab()
        {
            // ch:取图像宽 | en:Get Iamge Width
            CameraHelper.MVCC_INTVALUE_EX stWidth = new CameraHelper.MVCC_INTVALUE_EX();
            int nRet = m_CameraHelper.MV_CC_GetIntValueEx_NET("Width", ref stWidth);
            if (CameraHelper.MV_OK != nRet)
            {
                ShowErrorMsg("Get Width Info Fail!", nRet);
                return nRet;
            }
            // ch:取图像高 | en:Get Iamge Height
            CameraHelper.MVCC_INTVALUE_EX stHeight = new CameraHelper.MVCC_INTVALUE_EX();
            nRet = m_CameraHelper.MV_CC_GetIntValueEx_NET("Height", ref stHeight);
            if (CameraHelper.MV_OK != nRet)
            {
                ShowErrorMsg("Get Height Info Fail!", nRet);
                return nRet;
            }
            // ch:取像素格式 | en:Get Pixel Format
            CameraHelper.MVCC_ENUMVALUE stPixelFormat = new CameraHelper.MVCC_ENUMVALUE();
            nRet = m_CameraHelper.MV_CC_GetEnumValue_NET("PixelFormat", ref stPixelFormat);
            if (CameraHelper.MV_OK != nRet)
            {
                ShowErrorMsg("Get Pixel Format Fail!", nRet);
                return nRet;
            }

            // ch:设置bitmap像素格式，申请相应大小内存 | en:Set Bitmap Pixel Format, alloc memory
            if ((Int32)CameraHelper.MvGvspPixelType.PixelType_Gvsp_Undefined == stPixelFormat.nCurValue)
            {
                ShowErrorMsg("Unknown Pixel Format!", CameraHelper.MV_E_UNKNOW);
                return CameraHelper.MV_E_UNKNOW;
            }
            else if (IsMono(stPixelFormat.nCurValue))
            {
                m_bitmapPixelFormat = PixelFormat.Format8bppIndexed;

                if (IntPtr.Zero != m_ConvertDstBuf)
                {
                    Marshal.Release(m_ConvertDstBuf);
                    m_ConvertDstBuf = IntPtr.Zero;
                }

                // Mono8为单通道
                m_nConvertDstBufLen = (UInt32)(stWidth.nCurValue * stHeight.nCurValue);
                m_ConvertDstBuf = Marshal.AllocHGlobal((Int32)m_nConvertDstBufLen);
                if (IntPtr.Zero == m_ConvertDstBuf)
                {
                    ShowErrorMsg("Malloc Memory Fail!", CameraHelper.MV_E_RESOURCE);
                    return CameraHelper.MV_E_RESOURCE;
                }
            }
            else
            {
                m_bitmapPixelFormat = PixelFormat.Format24bppRgb;

                if (IntPtr.Zero != m_ConvertDstBuf)
                {
                    Marshal.FreeHGlobal(m_ConvertDstBuf);
                    m_ConvertDstBuf = IntPtr.Zero;
                }

                // RGB为三通道
                m_nConvertDstBufLen = (UInt32)(3 * stWidth.nCurValue * stHeight.nCurValue);
                m_ConvertDstBuf = Marshal.AllocHGlobal((Int32)m_nConvertDstBufLen);
                if (IntPtr.Zero == m_ConvertDstBuf)
                {
                    ShowErrorMsg("Malloc Memory Fail!", CameraHelper.MV_E_RESOURCE);
                    return CameraHelper.MV_E_RESOURCE;
                }
            }

            // 确保释放保存了旧图像数据的bitmap实例，用新图像宽高等信息new一个新的bitmap实例
            if (null != m_bitmap)
            {
                m_bitmap.Dispose();
                m_bitmap = null;
            }
            m_bitmap = new Bitmap((Int32)stWidth.nCurValue, (Int32)stHeight.nCurValue, m_bitmapPixelFormat);

            // ch:Mono8格式，设置为标准调色板 | en:Set Standard Palette in Mono8 Format
            if (PixelFormat.Format8bppIndexed == m_bitmapPixelFormat)
            {
                ColorPalette palette = m_bitmap.Palette;
                for (int i = 0; i < palette.Entries.Length; i++)
                {
                    palette.Entries[i] = Color.FromArgb(i, i, i);
                }
                m_bitmap.Palette = palette;
            }

            return CameraHelper.MV_OK;
        }

        /// <summary>
        /// 显示错误消息
        /// </summary>
        /// <param name="csMessage">片选消息</param>
        /// <param name="nErrorNum">数量错误数量</param>
        public string ShowErrorMsg(string csMessage, int nErrorNum)
        {
            string errorMsg;
            if (nErrorNum == 0)
            {
                errorMsg = csMessage;
            }
            else
            {
                errorMsg = csMessage + ": Error =" + String.Format("{0:X}", nErrorNum);
            }

            switch (nErrorNum)
            {
                case CameraHelper.MV_E_HANDLE: return errorMsg += " Error or invalid handle ";
                case CameraHelper.MV_E_SUPPORT: return errorMsg += " Not supported function ";
                case CameraHelper.MV_E_BUFOVER: return errorMsg += " Cache is full ";
                case CameraHelper.MV_E_CALLORDER: return errorMsg += " Function calling order error ";
                case CameraHelper.MV_E_PARAMETER: return errorMsg += " Incorrect parameter ";
                case CameraHelper.MV_E_RESOURCE: return errorMsg += " Applying resource failed ";
                case CameraHelper.MV_E_NODATA: return errorMsg += " No data ";
                case CameraHelper.MV_E_PRECONDITION: return errorMsg += " Precondition error, or running environment changed ";
                case CameraHelper.MV_E_VERSION: return errorMsg += " Version mismatches ";
                case CameraHelper.MV_E_NOENOUGH_BUF: return errorMsg += " Insufficient memory ";
                case CameraHelper.MV_E_UNKNOW: return errorMsg += " Unknown error ";
                case CameraHelper.MV_E_GC_GENERIC: return errorMsg += " General error ";
                case CameraHelper.MV_E_GC_ACCESS: return errorMsg += " Node accessing condition error ";
                case CameraHelper.MV_E_ACCESS_DENIED: return errorMsg += " No permission ";
                case CameraHelper.MV_E_BUSY: return errorMsg += " Device is busy, or network disconnected ";
                case CameraHelper.MV_E_NETER: return errorMsg += " Network error ";
                default: return errorMsg += " Unknown error code ";
            }

        }

        //[DllImport("kernel32.dll", EntryPoint = "RtlMoveMemory", SetLastError = false)]
        //private static extern void CopyMemory(IntPtr dest, IntPtr src, uint count);

        #endregion

    }
}
