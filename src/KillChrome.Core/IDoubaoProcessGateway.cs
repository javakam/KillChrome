namespace KillChrome.Core
{
    public interface IDoubaoProcessGateway
    {
        int GetDoubaoProcessCount();

        string LocateExecutablePath();

        void StartExecutable(string executablePath);

        int KillAllDoubaoProcesses();
    }
}
