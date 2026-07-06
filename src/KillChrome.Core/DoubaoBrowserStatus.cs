namespace KillChrome.Core
{
    public sealed class DoubaoBrowserStatus
    {
        public DoubaoBrowserStatus(int processCount)
        {
            ProcessCount = processCount < 0 ? 0 : processCount;
        }

        public int ProcessCount { get; private set; }

        public bool IsRunning
        {
            get { return ProcessCount > 0; }
        }

        public string DisplayText
        {
            get { return IsRunning ? "运行中" : "未运行"; }
        }
    }
}
