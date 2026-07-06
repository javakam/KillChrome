using System;
using System.Threading;

namespace KillChrome.App
{
    public sealed class SingleInstanceGuard : IDisposable
    {
        public const string DefaultMutexName = @"Local\KillChrome.SingleInstance";
        public const string DefaultSignalName = @"Local\KillChrome.ShowMainWindow";

        private readonly Mutex _mutex;
        private readonly EventWaitHandle _signal;
        private readonly string _signalName;

        private SingleInstanceGuard(Mutex mutex, EventWaitHandle signal, string signalName, bool isPrimaryInstance)
        {
            _mutex = mutex;
            _signal = signal;
            _signalName = signalName;
            IsPrimaryInstance = isPrimaryInstance;
        }

        public bool IsPrimaryInstance { get; private set; }

        public EventWaitHandle ShowMainWindowSignal
        {
            get { return _signal; }
        }

        public static SingleInstanceGuard Acquire()
        {
            return Acquire(DefaultMutexName, DefaultSignalName);
        }

        public static SingleInstanceGuard Acquire(string mutexName, string signalName)
        {
            bool createdNew;
            var mutex = new Mutex(true, mutexName, out createdNew);
            EventWaitHandle signal = null;

            if (createdNew)
            {
                signal = new EventWaitHandle(false, EventResetMode.AutoReset, signalName);
            }

            return new SingleInstanceGuard(mutex, signal, signalName, createdNew);
        }

        public void SignalExistingInstance()
        {
            if (IsPrimaryInstance)
            {
                return;
            }

            try
            {
                using (EventWaitHandle signal = EventWaitHandle.OpenExisting(_signalName))
                {
                    signal.Set();
                }
            }
            catch
            {
            }
        }

        public void Dispose()
        {
            if (_signal != null)
            {
                _signal.Dispose();
            }

            if (_mutex != null)
            {
                if (IsPrimaryInstance)
                {
                    try
                    {
                        _mutex.ReleaseMutex();
                    }
                    catch
                    {
                    }
                }

                _mutex.Dispose();
            }
        }
    }
}
