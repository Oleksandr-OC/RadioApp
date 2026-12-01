using NetworkProgCS_DZ_09_EXA.RadioBrowserLibrary;

namespace NetworkProgCS_DZ_09_EXA
{
    internal class RadioScheduler : IDisposable
    {
        private readonly System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
        private StationInfo? station;
        private DateTime startTime;

        public event Action<StationInfo>? StationDue;

        public RadioScheduler()
        {
            timer.Interval = 1000;
            timer.Tick += Timer_Tick;
        }

        public void Set(StationInfo selectedStation, DateTime time)
        {
            if (time <= DateTime.Now)
                throw new ArgumentException("Choose a future date and time.");

            station = selectedStation;
            startTime = time;
            timer.Start();
        }

        public void Cancel()
        {
            timer.Stop();
            station = null;
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            if (station == null || DateTime.Now < startTime)
                return;

            StationInfo selectedStation = station;
            Cancel();
            StationDue?.Invoke(selectedStation);
        }

        public void Dispose()
        {
            timer.Stop();
            timer.Dispose();
        }
    }
}
