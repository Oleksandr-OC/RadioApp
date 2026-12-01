namespace NetworkProgCS_DZ_09_EXA
{
    internal partial class ControllerDiagnostics : Form
    {
        private readonly ExternalRadioController controller = null!;

        public ControllerDiagnostics()
        {
            InitializeComponent();
        }

        public ControllerDiagnostics(ExternalRadioController externalController) : this()
        {
            controller = externalController;
            refresh.Click += (sender, e) => RefreshDevices();
            select.Click += (sender, e) => { if (devices.SelectedItem is string name) controller.SelectDevice(name); };
            controller.Changed += UpdateStatus;
            FormClosed += (sender, e) => controller.Changed -= UpdateStatus;
            RefreshDevices();
            UpdateStatus();
        }

        private void RefreshDevices()
        {
            string previous = devices.SelectedItem as string ?? controller.SelectedDevice;
            devices.Items.Clear();
            devices.Items.AddRange(controller.GetDevices().ToArray());
            int index = devices.FindStringExact(previous);
            if (index >= 0) devices.SelectedIndex = index;
            else if (devices.Items.Count > 0) devices.SelectedIndex = 0;
        }

        private static string Describe(int mask)
        {
            if (mask == 0) return "none";
            return string.Join(" + ", new[] { (1, "T1 Ctrl"), (2, "T2 M"), (4, "T3 N"), (8, "T4 P") }
                .Where(item => (mask & item.Item1) != 0).Select(item => item.Item2));
        }

        private void UpdateStatus()
        {
            status.Text = "Device: " + (controller.SelectedDevice.Length == 0 ? "not selected" : controller.SelectedDevice)
                + "\nPressed: " + Describe(controller.Buttons);
            last.Text = "Current combination: " + Describe(controller.ActiveCombination)
                + "\nLast completed: " + Describe(controller.LastCombination)
                + "\nRelease all buttons to complete a combination. Radio actions are disabled while this window is open.";
        }
    }
}
