namespace AE.MatX.Service.Register
{
    /// <summary>一次动作异常的人工确认凭证；仅注册服务可以完成请求。</summary>
    public sealed class ActionRecoveryRequest
    {
        private readonly TaskCompletionSource<bool> completion = new(TaskCreationOptions.RunContinuationsAsynchronously);
        private readonly Func<ActionRecoveryRequest, bool> confirm;

        internal ActionRecoveryRequest(long generation, string nodeUid, string error, bool canSkip,
            Func<ActionRecoveryRequest, bool> confirm)
        {
            ExecutionGeneration = generation;
            NodeUid = nodeUid;
            Error = error;
            CanSkip = canSkip;
            this.confirm = confirm;
        }

        public Guid RequestId { get; } = Guid.NewGuid();
        public long ExecutionGeneration { get; }
        public string NodeUid { get; }
        public string Error { get; }
        public bool CanSkip { get; }
        public Task<bool> Completion => completion.Task;
        public bool ConfirmSkip() => confirm(this);
        internal void Complete(bool accepted) => completion.TrySetResult(accepted);
    }
}
