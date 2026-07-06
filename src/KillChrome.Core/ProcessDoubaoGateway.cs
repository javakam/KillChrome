using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using Microsoft.Win32;

namespace KillChrome.Core
{
    public sealed class ProcessDoubaoGateway : IDoubaoProcessGateway
    {
        private const string ProcessName = "Doubao";
        private const string ExeName = "Doubao.exe";

        public int GetDoubaoProcessCount()
        {
            using (ProcessCollection processes = new ProcessCollection(Process.GetProcessesByName(ProcessName)))
            {
                return processes.Count;
            }
        }

        public string LocateExecutablePath()
        {
            string runningPath = LocateFromRunningProcess();
            if (IsExistingDoubaoExe(runningPath))
            {
                return runningPath;
            }

            foreach (string path in GetCandidateExecutablePaths())
            {
                if (IsExistingDoubaoExe(path))
                {
                    return path;
                }
            }

            return null;
        }

        public void StartExecutable(string executablePath)
        {
            var startInfo = new ProcessStartInfo
            {
                FileName = executablePath,
                WorkingDirectory = Path.GetDirectoryName(executablePath),
                UseShellExecute = true
            };

            Process.Start(startInfo);
        }

        public int KillAllDoubaoProcesses()
        {
            int killedCount = 0;
            using (ProcessCollection processes = new ProcessCollection(Process.GetProcessesByName(ProcessName)))
            {
                foreach (Process process in processes.Items)
                {
                    try
                    {
                        if (!process.HasExited)
                        {
                            process.Kill();
                            killedCount++;
                            process.WaitForExit(3000);
                        }
                    }
                    catch
                    {
                        // Some child processes may exit while we are iterating; ignore and continue.
                    }
                }
            }

            return killedCount;
        }

        private static string LocateFromRunningProcess()
        {
            using (ProcessCollection processes = new ProcessCollection(Process.GetProcessesByName(ProcessName)))
            {
                foreach (Process process in processes.Items)
                {
                    try
                    {
                        if (process.MainModule != null)
                        {
                            return process.MainModule.FileName;
                        }
                    }
                    catch
                    {
                    }
                }
            }

            return null;
        }

        private static IEnumerable<string> GetCandidateExecutablePaths()
        {
            string programFilesX86 = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);
            string programFiles = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
            string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);

            if (!string.IsNullOrWhiteSpace(programFilesX86))
            {
                yield return Path.Combine(programFilesX86, @"Doubao\app\" + ExeName);
            }

            if (!string.IsNullOrWhiteSpace(programFiles))
            {
                yield return Path.Combine(programFiles, @"Doubao\app\" + ExeName);
            }

            if (!string.IsNullOrWhiteSpace(localAppData))
            {
                yield return Path.Combine(localAppData, @"Doubao\Application\" + ExeName);
                yield return Path.Combine(localAppData, @"Doubao\app\" + ExeName);
            }

            yield return @"D:\Program Files (x86)\Doubao\app\Doubao.exe";

            foreach (string registryPath in GetRegistryExecutablePaths())
            {
                yield return registryPath;
            }
        }

        private static IEnumerable<string> GetRegistryExecutablePaths()
        {
            string[] roots =
            {
                @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall",
                @"SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall"
            };

            RegistryKey[] hives = { Registry.CurrentUser, Registry.LocalMachine };
            foreach (RegistryKey hive in hives)
            {
                foreach (string rootPath in roots)
                {
                    using (RegistryKey root = hive.OpenSubKey(rootPath))
                    {
                        if (root == null)
                        {
                            continue;
                        }

                        foreach (string subKeyName in root.GetSubKeyNames())
                        {
                            using (RegistryKey appKey = root.OpenSubKey(subKeyName))
                            {
                                if (appKey == null || !LooksLikeDoubao(appKey))
                                {
                                    continue;
                                }

                                foreach (string path in ExtractPathsFromRegistryKey(appKey))
                                {
                                    yield return path;
                                }
                            }
                        }
                    }
                }
            }
        }

        private static bool LooksLikeDoubao(RegistryKey appKey)
        {
            string displayName = Convert.ToString(appKey.GetValue("DisplayName"));
            string installLocation = Convert.ToString(appKey.GetValue("InstallLocation"));
            string displayIcon = Convert.ToString(appKey.GetValue("DisplayIcon"));
            return ContainsDoubao(displayName) || ContainsDoubao(installLocation) || ContainsDoubao(displayIcon);
        }

        private static bool ContainsDoubao(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return false;
            }

            return value.IndexOf("Doubao", StringComparison.OrdinalIgnoreCase) >= 0
                || value.IndexOf("豆包", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static IEnumerable<string> ExtractPathsFromRegistryKey(RegistryKey appKey)
        {
            string displayIcon = Convert.ToString(appKey.GetValue("DisplayIcon"));
            string installLocation = Convert.ToString(appKey.GetValue("InstallLocation"));

            string iconPath = CleanExecutablePath(displayIcon);
            if (!string.IsNullOrWhiteSpace(iconPath))
            {
                yield return iconPath;
            }

            if (!string.IsNullOrWhiteSpace(installLocation))
            {
                yield return Path.Combine(installLocation.Trim('"'), ExeName);
                yield return Path.Combine(installLocation.Trim('"'), @"app\" + ExeName);
            }
        }

        private static string CleanExecutablePath(string rawPath)
        {
            if (string.IsNullOrWhiteSpace(rawPath))
            {
                return null;
            }

            string path = rawPath.Trim().Trim('"');
            if (path.EndsWith(",0", StringComparison.Ordinal))
            {
                path = path.Substring(0, path.Length - 2);
            }

            if (path.StartsWith("\"", StringComparison.Ordinal))
            {
                int endQuoteIndex = path.IndexOf('"', 1);
                if (endQuoteIndex > 1)
                {
                    path = path.Substring(1, endQuoteIndex - 1);
                }
            }

            return path;
        }

        private static bool IsExistingDoubaoExe(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                return false;
            }

            return File.Exists(path) && string.Equals(Path.GetFileName(path), ExeName, StringComparison.OrdinalIgnoreCase);
        }

        private sealed class ProcessCollection : IDisposable
        {
            public ProcessCollection(Process[] items)
            {
                Items = items ?? new Process[0];
            }

            public Process[] Items { get; private set; }

            public int Count
            {
                get { return Items.Length; }
            }

            public void Dispose()
            {
                foreach (Process process in Items)
                {
                    if (process != null)
                    {
                        process.Dispose();
                    }
                }
            }
        }
    }
}
