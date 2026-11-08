using AE.MatX.Model;
using System.Windows;
using WindowBusiness.Model;
using AE.MatX.Common.Helper;
using AE.MatX.Common.Helper;
using WindowBusiness.Utillity;
using AE.MatX.Service.Register;

namespace AE.MatX.Startup.ViewModel
{
    /*****************************************************************************
    ///类名称:    ModeSelectionViewModel
    ///功能描述:  提供模式选择视图模型的视图的数据绑定与交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供模式选择视图模型的视图的数据绑定与交互逻辑
    /// </summary>
    public class ModeSelectionViewModel : BindableBase
    {

        /// <summary>
        /// 保存注册服务
        /// </summary>
        private readonly IRegisterService registerService;
        /// <summary>
        /// 保存对话框服务
        /// </summary>
        private readonly IDialogService dialogService;
        private bool initializationStarted;

        public async Task InitializeAsync()
        {
            if (initializationStarted) return;
            initializationStarted = true;
            try
            {
                // Startup connection is best-effort and must never block mode selection.
                var result = await registerService.MainInitializeAsync();
                if (!result.IsSuccessful)
                    MyLogHelper.Error($"后台设备连接失败: {result.Msg}");
            }
            catch (Exception ex)
            {
                MyLogHelper.Error($"后台设备连接失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 初始化模式选择视图模型的新实例
        /// </summary>
        /// <param name="_registerService">注册服务</param>
        /// <param name="_dialogService">对话框服务</param>
        public ModeSelectionViewModel(IRegisterService _registerService, IDialogService _dialogService)
        {

            DelegateCenter.AddLog = (lotType, s, tipType) =>
            {
                Application.Current.Dispatcher.BeginInvoke(new Action(() => UiCache.ErrorMsg.Add(s)));
            };
            registerService = _registerService;
            dialogService = _dialogService;


            DelegateCenter.UserInput = (put) =>
            {
                DialogParameters keyValuePairs = new DialogParameters();
                keyValuePairs.Add("inPutName", put);
                dialogService.ShowDialog("UserInputDialogView", keyValuePairs, callback =>
                {
                    if (callback.Result == ButtonResult.OK)
                    {
                        string inPutName = callback.Parameters.GetValue<string>("inPutName");
                        string inPutValue = callback.Parameters.GetValue<string>("inPutValue");
                        EventAggregatorContainer.Instance
                            .GetEvent<UserInputEvent>()
                            .Publish(inPutValue);
                    }
                    else
                    {
                        App.Current.Shutdown();
                        return;
                    }
                });
            };

            DelegateCenter.WaitForTimer = (put) =>
            {
                MyLogHelper.Script($"��ʱ��ģ�鿪ʼִ��{put}");
                bool isOk = TimerManager.WaitForTimeChech(put);
                if (!isOk) 
                    return;
                DialogParameters keyValuePairs = new DialogParameters();
                keyValuePairs.Add("timerId", put);
               
                if (!Application.Current.Dispatcher.CheckAccess())
                {
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        dialogService.ShowDialog("WaitForTimerDialogView", keyValuePairs , callback =>
                        {

                            if (callback.Result == ButtonResult.OK)
                            {
                                MyLogHelper.Script($"��ʱ��ģ��ִ�����{put}");
                            }
                            else
                            {
                                App.Current.Shutdown();
                                return;
                            }
                        });
                    });
                }
                else
                {
                    dialogService.ShowDialog("WaitForTimerDialogView", keyValuePairs, callback =>
                    {
                        if (callback.Result == ButtonResult.OK)
                        {
                           
                        }
                        else
                        {
                            App.Current.Shutdown();
                            return;
                        }
                    });
                }
            };

            DelegateCenter.Wait = (put) =>
            {
                MyLogHelper.Script($"��ʱģ�鿪ʼִ��{put}");
                DialogParameters keyValuePairs = new DialogParameters();
                keyValuePairs.Add("waitTime", put);
                if (!Application.Current.Dispatcher.CheckAccess())
                {
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        dialogService.ShowDialog("WaitDialogView", keyValuePairs, callback =>
                        {
                            if (callback.Result == ButtonResult.OK)
                            {
                               
                            }
                            else
                            {
                                App.Current.Shutdown();
                                return;
                            }
                        });
                    });
                }
                else
                {
                    dialogService.ShowDialog("WaitDialogView", keyValuePairs, callback =>
                    {
                        if (callback.Result == ButtonResult.OK)
                        {
                           
                        }
                        else
                        {
                            App.Current.Shutdown();
                            return;
                        }
                    });
                }
            };

        }
    }
}
