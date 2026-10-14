using WindowBusiness.Model;
using System.Collections.Concurrent;

namespace WindowBusiness.Utillity
{
    /*****************************************************************************
    ///类名称:    TimerManager
    ///功能描述:  封装计时器管理器的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装计时器管理器的数据及相关操作
    /// </summary>
    public class TimerManager
    {

        #region 属性

        /// <summary>
        /// 定时器编号管理字典
        /// </summary>
        private static readonly ConcurrentDictionary<int, DateTime> _timers = new ConcurrentDictionary<int, DateTime>();
        /// <summary>
        /// 保存锁定
        /// </summary>
        private static readonly object _lock = new object();
        #endregion

        #region 主要函数

        /// <summary>
        /// 启动时间
        /// </summary>
        /// <param name="timerId">计时器标识</param>
        /// <param name="durationSeconds">持续时间秒</param>
        public static void StartTime(int timerId, int durationSeconds)
        {
            DateTime endTime = DateTime.UtcNow.AddSeconds(durationSeconds);
            _timers.AddOrUpdate(timerId, endTime, (id, oldValue) => endTime);
        }

        /// <summary>
        /// 等待
        /// </summary>
        /// <param name="durationSeconds">持续时间秒</param>
        /// <param name="cancellationToken">用于请求取消执行的令牌</param>
        public static async Task Wait(int durationSeconds, CancellationToken cancellationToken = default)
        {
            DateTime endTime = DateTime.UtcNow.AddSeconds(durationSeconds);
            while (true)
            {
                TimeSpan remaining = endTime - DateTime.UtcNow;
                EventAggregatorContainer.Instance1.GetEvent<WaitTimerEvent>().Publish(Math.Round(remaining.TotalSeconds, 1));
                if (remaining <= TimeSpan.Zero)
                {
                    return;
                }
                int waitMs = Math.Min((int)remaining.TotalMilliseconds, 100);
                try
                {
                    await Task.Delay(waitMs, cancellationToken);
                }
                catch (TaskCanceledException)
                {
                    return;
                }
            }
        }


        /// <summary>
        /// 等待用于时间检查
        /// </summary>
        /// <param name="timerId">计时器标识</param>
        public static bool WaitForTimeChech(int timerId)
        {
            if (!_timers.TryGetValue(timerId, out DateTime endTime1))
            {
                return false;
            }
            TimeSpan remaining1 = endTime1 - DateTime.UtcNow;

            if (remaining1 <= TimeSpan.Zero)
            {
                return false;
            }
            else return true;
        }


        /// <summary>
        /// 等待用于时间
        /// </summary>
        /// <param name="timerId">计时器标识</param>
        /// <param name="isSkip">是否跳过</param>
        /// <param name="cancellationToken">用于请求取消执行的令牌</param>
        public static async Task<bool> WaitForTime(int timerId, bool isSkip = false, CancellationToken cancellationToken = default)
        {
            if (isSkip)
            {
                return true;
            }

            while (!cancellationToken.IsCancellationRequested)
            {
                DateTime endTime;
                lock (_lock)
                {
                    if (!_timers.TryGetValue(timerId, out endTime))
                    {
                        return false;
                    }
                }
                TimeSpan remaining = endTime - DateTime.UtcNow;
                if (remaining <= TimeSpan.Zero)
                {
                    return true;
                }
                EventAggregatorContainer.Instance1.GetEvent<WaitForTimerEvent>().Publish(Math.Round(remaining.TotalSeconds, 1));
                int waitMs = Math.Min((int)remaining.TotalMilliseconds, 100);
                try
                {
                    await Task.Delay(waitMs, cancellationToken);
                }
                catch (TaskCanceledException)
                {
                    return false;
                }
            }
            return false;
        }

        #endregion

    }
}
