using System.Windows;
using System.Windows.Controls;

namespace AE.MatX.Startup.Helper
{
    public static class InitializationWaitDialog
    {
        public static bool IsRunning { get; private set; }

        public static async Task<T> RunAsync<T>(string message, Func<T> action)
        {
            ArgumentNullException.ThrowIfNull(action);
            var dispatcher = Application.Current?.Dispatcher
                ?? throw new InvalidOperationException("等待窗口需要正在运行的 WPF 应用程序。");

            if (!dispatcher.CheckAccess())
            {
                return await dispatcher.InvokeAsync(() => RunAsync(message, action)).Task.Unwrap();
            }

            if (IsRunning)
            {
                throw new InvalidOperationException("仪器初始化正在进行中，请稍候。");
            }

            IsRunning = true;
            try
            {
                var content = new StackPanel { Margin = new Thickness(28) };
                content.Children.Add(new TextBlock
                {
                    Text = message,
                    TextWrapping = TextWrapping.Wrap,
                    Margin = new Thickness(0, 0, 0, 18)
                });
                content.Children.Add(new ProgressBar { IsIndeterminate = true, Height = 6 });

                var owner = Application.Current.Windows.OfType<Window>().FirstOrDefault(window => window.IsActive)
                    ?? Application.Current.MainWindow;
                var dialog = new Window
                {
                    Title = "初始化中",
                    Content = content,
                    Width = 380,
                    SizeToContent = SizeToContent.Height,
                    ResizeMode = ResizeMode.NoResize,
                    WindowStyle = WindowStyle.None,
                    ShowInTaskbar = false,
                    WindowStartupLocation = owner != null ? WindowStartupLocation.CenterOwner : WindowStartupLocation.CenterScreen
                };
                if (owner != null && owner.IsVisible)
                {
                    dialog.Owner = owner;
                }

                var completion = new TaskCompletionSource<T>(TaskCreationOptions.RunContinuationsAsynchronously);
                bool finished = false;
                bool started = false;
                dialog.Closing += (_, e) => e.Cancel = !finished;
                dialog.Loaded += async (_, _) =>
                {
                    if (started)
                    {
                        return;
                    }
                    started = true;
                    try
                    {
                        completion.TrySetResult(await Task.Run(action));
                    }
                    catch (Exception ex)
                    {
                        completion.TrySetException(ex);
                    }
                    finally
                    {
                        finished = true;
                        dialog.Close();
                    }
                };

                dialog.ShowDialog();
                return await completion.Task;
            }
            finally
            {
                IsRunning = false;
            }
        }
    }
}
