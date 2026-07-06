using System;

namespace KillChrome.Core
{
    public sealed class DoubaoBrowserManager
    {
        private readonly IDoubaoProcessGateway _gateway;

        public DoubaoBrowserManager(IDoubaoProcessGateway gateway)
        {
            if (gateway == null)
            {
                throw new ArgumentNullException("gateway");
            }

            _gateway = gateway;
        }

        public DoubaoBrowserStatus GetStatus()
        {
            return new DoubaoBrowserStatus(_gateway.GetDoubaoProcessCount());
        }

        public OperationResult StartBrowser()
        {
            string executablePath = _gateway.LocateExecutablePath();
            if (string.IsNullOrWhiteSpace(executablePath))
            {
                return OperationResult.Fail("没有找到豆包浏览器，请确认豆包浏览器已经安装。");
            }

            try
            {
                _gateway.StartExecutable(executablePath);
                return OperationResult.Ok("已启动豆包浏览器。");
            }
            catch (Exception ex)
            {
                return OperationResult.Fail("启动豆包浏览器失败：" + ex.Message);
            }
        }

        public OperationResult CrashBrowser()
        {
            int processCount = _gateway.GetDoubaoProcessCount();
            if (processCount <= 0)
            {
                return OperationResult.Ok("豆包浏览器当前未运行。");
            }

            try
            {
                int killedCount = _gateway.KillAllDoubaoProcesses();
                return OperationResult.Ok("已崩溃豆包浏览器，结束进程数：" + killedCount + "。");
            }
            catch (Exception ex)
            {
                return OperationResult.Fail("崩溃豆包浏览器失败：" + ex.Message);
            }
        }
    }
}
