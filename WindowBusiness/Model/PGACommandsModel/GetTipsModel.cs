using AE.MatX.Model.Models;
using System.Windows.Input;
using WindowBusiness.Enums;
using AE.MatX.Common.Helper;
using AE.MatX.Common.DataCenter;
using WindowBusiness.Interfaces;
using System.Collections.ObjectModel;
using WindowBusiness.CodeGenerator.CodeBlock.PGACodeBlock;

namespace WindowBusiness.Model.PGACommandsModel
{
    /*****************************************************************************
    ///类名称:    GetTipsModel
    ///功能描述:  提供获取吸头模型的模型的数据与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供获取吸头模型的模型的数据与状态
    /// </summary>
    public class GetTipsModel : TreeNodeBase
    {

        /// <summary>
        /// 初始化获取吸头模型的新实例
        /// </summary>
        public GetTipsModel()
        {
            CanHaveChildren = false;
            CommandType = CommandsTypeEnum.GetTips;
            SelectTipCommand = new DelegateCommand(UpdateTipClass);
            DataInit();
            EnumInit();
            SelectTips = new HashSet<int>();

        }
        /// <summary>
        /// 获取或设置选择吸头命令
        /// </summary>
        public ICommand SelectTipCommand { get; set; }

        #region 属性

        /// <summary>
        /// 通道枚举实体
        /// </summary>
        private ShareProperty tipTypeId;
        /// <summary>
        /// 获取或设置吸头类型标识
        /// </summary>
        public ShareProperty TipTypeId
        {
            get
            {
                return tipTypeId;
            }
            set
            {
                if (SetProperty(ref tipTypeId, value))
                {
                    UpdateTipClass();
                }
            }
            // set { SetProperty(ref tipTypeId, value); }
        }

        /// <summary>
        /// Tip类型列表
        /// </summary>
        private ObservableCollection<ShareProperty> tipTypeList;
        /// <summary>
        /// 获取或设置吸头类型列表
        /// </summary>
        public ObservableCollection<ShareProperty> TipTypeList
        {
            get => tipTypeList;
            set => SetProperty(ref tipTypeList, value);
        }

        /// <summary>
        /// 通道获取Tip
        /// </summary>
        private HashSet<int> selectTips = new HashSet<int>();
        /// <summary>
        /// 获取或设置选择吸头
        /// </summary>
        public HashSet<int> SelectTips
        {
            get => selectTips;
            set => SetProperty(ref selectTips, value);
        }
        /// <summary>
        /// 获取或设置原有选择吸头
        /// </summary>
        public HashSet<int> OldSelectTips { get; set; } = new HashSet<int>();
        #endregion

        #region 辅助函数

        /// <summary>
        /// 数据初始化
        /// </summary>
        private void DataInit()
        {
            TipTypeList = new ObservableCollection<ShareProperty>();
            TipTypeId = new ShareProperty();
        }

        /// <summary>
        /// 更新吸头类别
        /// </summary>
        public void UpdateTipClass()
        {
            var oldTips = new HashSet<int>(OldSelectTips);
            var added = SelectTips.Except(oldTips).ToList();
            foreach (var tip in added)
            {
                AppSession.Instance[0].TipsClassInfo[tip] = new TipClassInfo { TipTypeEnum = (TipTypeEnum)TipTypeId.ID, Uid = this.Uid };
            }
            var removed = oldTips.Except(SelectTips).ToList();
            foreach (var tip in removed)
            {
                if (AppSession.Instance[0].TipsClassInfo.ContainsKey(tip) && this.Uid == AppSession.Instance[0].TipsClassInfo[tip].Uid)
                {
                    AppSession.Instance[0].TipsClassInfo.Remove(tip);
                }
            }
            OldSelectTips = new HashSet<int>(SelectTips);
            var orderedList = SelectTips.OrderBy(x => x).ToList();
            SelectTips = new HashSet<int>(orderedList);
        }

        /// <summary>
        /// 枚举初始化
        /// </summary>
        private void EnumInit()
        {
            // 通道枚举集合
            List<ShareProperty> tipTypeIdEnum = CommonEnumTool.GetListFromEnum<TipTypeEnum>();
            foreach (var item in tipTypeIdEnum)
            {
                TipTypeList.Add(new ShareProperty { ID = item.ID, Name = item.Name });
            }
        }

        /// <summary>
        /// 获取代码代码块
        /// </summary>
        public override ICodeBlock GetCodeBlock()
        {
            ICodeBlock codeBlock = new GetTipsBlock();
            codeBlock.CanHaveChildren = CanHaveChildren;
            return codeBlock;
        }

        /// <summary>
        /// 检查
        /// </summary>
        public override void Check()
        {
            if (SelectTips.Count == 0)
            {
                IsVerification = false;
                ErrorMsg = "Must select Tip";
                return;
            }
            if (AppSession.Instance[0].TipsClassInfo.Count == 0) return;
            foreach (var tip in SelectTips)
            {
                if (AppSession.Instance[0].TipsClassInfo.Count == 0) return;
                if (this.Uid != AppSession.Instance[0].TipsClassInfo[tip].Uid && AppSession.Instance[0].TipsClassInfo.ContainsKey(tip))
                {
                    IsVerification = false;
                    ErrorMsg = "Current Tip has been selected";
                    return;
                }
            }
            IsVerification = true;
            ErrorMsg = "";
        }

        #endregion

    }
}
