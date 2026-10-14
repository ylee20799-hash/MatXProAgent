using AE.MatX.Model.Models;
using WindowBusiness.Enums;
using AE.MatX.Common.Helper;
using WindowBusiness.Interfaces;
using System.Collections.ObjectModel;
using WindowBusiness.CodeGenerator.CodeBlock.DeviceCodeBlock;

namespace WindowBusiness.Model.GRACommandsModel
{
    /*****************************************************************************
    ///类名称:    TransferModel
    ///功能描述:  提供转运模型的模型的数据与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供转运模型的模型的数据与状态
    /// </summary>
    public class TransferModel : TreeNodeBase
    {

        /// <summary>
        /// 初始化转运模型的新实例
        /// </summary>
        public TransferModel()
        {
            CanHaveChildren = false;
            CommandType = CommandsTypeEnum.Transfer;
            DataInit();
            EnumInit();
        }

        #region 属性

        /// <summary>
        /// 抓取类型
        /// </summary>
        private ShareProperty pickUpTypeId;
        /// <summary>
        /// 获取或设置抓取抬起类型标识
        /// </summary>
        public ShareProperty PickUpTypeId
        {
            get
            {
                return pickUpTypeId;
            }
            set
            {
                if (SetProperty(ref pickUpTypeId, value))
                {
                    if (PickUpTypeId != null)
                    {
                        UpdateGrabType();
                        UpdatePickUpPosition();
                    }
                }
            }
        }

        /// <summary>
        /// 保存抓取抬起类型列表
        /// </summary>
        private ObservableCollection<ShareProperty> pickUpTypeList;
        /// <summary>
        /// 获取或设置抓取抬起类型列表
        /// </summary>
        public ObservableCollection<ShareProperty> PickUpTypeList
        {
            get => pickUpTypeList;
            set => SetProperty(ref pickUpTypeList, value);
        }

        /// <summary>
        /// 放置类型
        /// </summary>
        private ShareProperty placementTypeId;
        /// <summary>
        /// 获取或设置放置类型标识
        /// </summary>
        public ShareProperty PlacementTypeId
        {
            get
            {
                return placementTypeId;
            }
            set { if (SetProperty(ref placementTypeId, value)) { UpdatePickUpPosition(); } }
            //set { SetProperty(ref placementTypeId, value); }
        }

        /// <summary>
        /// 保存放置类型列表
        /// </summary>
        private ObservableCollection<ShareProperty> placementTypeList;
        /// <summary>
        /// 获取或设置放置类型列表
        /// </summary>
        public ObservableCollection<ShareProperty> PlacementTypeList
        {
            get => placementTypeList;
            set => SetProperty(ref placementTypeList, value);
        }

        /// <summary>
        /// 抓取位置
        /// </summary>
        private string pickUpPosition = string.Empty;
        /// <summary>
        /// 获取或设置抓取抬起位置
        /// </summary>
        public string PickUpPosition
        {
            get => pickUpPosition;
            set
            {
                if (SetProperty(ref pickUpPosition, value))
                {

                    UpdatePickUpPosition();
                }
            }
            //set => SetProperty(ref pickUpPosition, value);
        }

        /// <summary>
        /// 抓取点位
        /// </summary>
        private string pickUpPoint;
        /// <summary>
        /// 获取或设置抓取抬起点
        /// </summary>
        public string PickUpPoint { get => pickUpPoint; set => SetProperty(ref pickUpPoint, value); }

        /// <summary>
        /// 放置位置
        /// </summary>
        private string placeMentPosition = string.Empty;
        /// <summary>
        /// 获取或设置放置处理位置
        /// </summary>
        public string PlaceMentPosition
        {
            get => placeMentPosition;
            set
            {
                if (SetProperty(ref placeMentPosition, value))
                {
                    UpdatePlaceMentPositionPoint();
                }
            }
        }

        /// <summary>
        /// 放置点位
        /// </summary>
        private string placeMentPoint;
        /// <summary>
        /// 获取或设置放置处理点
        /// </summary>
        public string PlaceMentPoint { get => placeMentPoint; set => SetProperty(ref placeMentPoint, value); }

        #endregion

        #region 辅助函数

        /// <summary>
        /// 更新抓取抬起位置
        /// </summary>
        private void UpdatePickUpPosition()
        {
            switch (PickUpPosition)
            {

                case "WaitArea1":
                case "WaitArea2":
                case "WaitArea3":
                case "WaitArea4":
                    if (PickUpTypeId.Name == "Carrier")
                    {
                        PickUpPoint = "1";
                    }
                    break;
                case "VCD1":
                case "VCD2":
                case "SpinCoat1":
                case "SpinCoat2":
                    if (PickUpTypeId.Name == "Glass")
                    {
                        PickUpPoint = "1";
                    }
                    break;
            }
        }
        /// <summary>
        /// 更新放置处理位置点
        /// </summary>
        private void UpdatePlaceMentPositionPoint()
        {
            switch (PlaceMentPosition)
            {

                case "WaitArea1":
                case "WaitArea2":
                case "WaitArea3":
                case "WaitArea4":
                    if (PlacementTypeId.Name == "Carrier")
                    {
                        PlaceMentPoint = "1";
                    }
                    break;
                case "VCD1":
                case "VCD2":
                case "SpinCoat1":
                case "SpinCoat2":
                    if (PlacementTypeId.Name == "Glass")
                    {
                        PlaceMentPoint = "1";
                    }
                    break;
            }
        }
        /// <summary>
        /// 更新取图类型
        /// </summary>
        private void UpdateGrabType()
        {
            if (PickUpTypeId.Name != null)
                PlacementTypeId = PlacementTypeList.FirstOrDefault(x => x.ID == PickUpTypeId.ID);
        }

        /// <summary>
        /// 数据初始化
        /// </summary>
        private void DataInit()
        {
            PickUpTypeId = new ShareProperty();
            PickUpTypeList = new ObservableCollection<ShareProperty>();
            PlacementTypeId = new ShareProperty();
            PlacementTypeList = new ObservableCollection<ShareProperty>();
        }

        /// <summary>
        /// 枚举初始化
        /// </summary>
        private void EnumInit()
        {
            // 通道枚举集合
            List<ShareProperty> PickUpTypeEnum = CommonEnumTool.GetListFromEnum<PickUpTypeEnum>();
            foreach (var item in PickUpTypeEnum)
            {
                PickUpTypeList.Add(new ShareProperty { ID = item.ID, Name = item.Name });
            }
            List<ShareProperty> PlacementTypeEnum = CommonEnumTool.GetListFromEnum<PlaceMentTypeEnum>();
            foreach (var item in PlacementTypeEnum)
            {
                PlacementTypeList.Add(new ShareProperty { ID = item.ID, Name = item.Name });
            }
        }

        /// <summary>
        /// 获取代码代码块
        /// </summary>
        public override ICodeBlock GetCodeBlock()
        {
            ICodeBlock codeBlock = new TransferBlock();
            codeBlock.CanHaveChildren = CanHaveChildren;
            return codeBlock;
        }

        /// <summary>
        /// 检查
        /// </summary>
        public override void Check()
        {
            if (PickUpTypeId == null)
            {
                IsVerification = false;
                ErrorMsg = "PickUpType must not be empty";
                return;
            }
            if (PlacementTypeId == null)
            {
                IsVerification = false;
                ErrorMsg = "PlacementType must not be empty";
                return;
            }
            if (string.IsNullOrWhiteSpace(PlaceMentPosition))
            {
                IsVerification = false;
                ErrorMsg = "PlaceMentPosition must not be empty";
                return;
            }
            if (string.IsNullOrWhiteSpace(PlaceMentPoint))
            {
                IsVerification = false;
                ErrorMsg = "PlaceMentPoint must not be empty";
                return;
            }
            if (string.IsNullOrWhiteSpace(PickUpPosition))
            {
                IsVerification = false;
                ErrorMsg = "PickUpPosition must not be empty";
                return;
            }
            if (string.IsNullOrWhiteSpace(PickUpPoint))
            {
                IsVerification = false;
                ErrorMsg = "PickUpPoint must not be empty";
                return;
            }
            ErrorMsg = "";
            IsVerification = true;
        }

        #endregion

    }
}
