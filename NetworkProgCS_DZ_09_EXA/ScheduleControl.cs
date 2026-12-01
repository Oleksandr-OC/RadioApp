using NetworkProgCS_DZ_09_EXA.RadioBrowserLibrary;

namespace NetworkProgCS_DZ_09_EXA
{
    internal partial class ScheduleControl : UserControl
    {
        private readonly RadioScheduler scheduler = new RadioScheduler();

        public ScheduleControl()
        {
            InitializeComponent();
            timePicker.Value = DateTime.Now.AddMinutes(5);
            scheduler.StationDue += Scheduler_StationDue;
        }

        public void SetStations(List<StationInfo> stations)
        {
            string? selectedId = (stationBox.SelectedItem as StationInfo)?.Stationuuid;
            stationBox.DataSource = new List<StationInfo>(stations);
            stationBox.DisplayMember = nameof(StationInfo.Name);
            int index = stations.FindIndex(station => station.Stationuuid == selectedId);
            if (index >= 0)
                stationBox.SelectedIndex = index;
            setButton.Enabled = stations.Count > 0;
        }

        private void SetButton_Click(object? sender, EventArgs e)
        {
            if (stationBox.SelectedItem is not StationInfo station)
                return;

            try
            {
                scheduler.Set(station, timePicker.Value);
                statusLabel.Text = $"Scheduled: {station.Name} at {timePicker.Value:dd.MM.yyyy HH:mm:ss}. Keep the app open.";
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void Cancel()
        {
            scheduler.Cancel();
            statusLabel.Text = "No scheduled station. Keep the app open.";
        }

        private void cancelButton_Click(object? sender, EventArgs e)
        {
            Cancel();
        }

        private async void Scheduler_StationDue(StationInfo station)
        {
            Enabled = false;
            statusLabel.Text = "Starting: " + station.Name;
            bool started = await PlaybackActions.PlayAsync(station);
            if (IsDisposed || Disposing)
                return;
            statusLabel.Text = started ? "Started: " + station.Name : "Could not start: " + station.Name;
            Enabled = true;
        }

    }
}
