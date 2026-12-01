namespace NetworkProgCS_DZ_09_EXA
{
    internal class ControllerDiagnostics : Form
    {
        private readonly ExternalRadioController controller;
        private readonly ComboBox devices = new ComboBox();
        private readonly Label status = new Label();
        private readonly Label last = new Label();

        public ControllerDiagnostics(ExternalRadioController externalController)
        {
            controller = externalController;
            Text = "USB controller diagnostics";
            Size = new Size(850, 300);
            StartPosition = FormStartPosition.CenterParent;
            devices.SetBounds(15, 20, 790, 30);
            devices.DropDownStyle = ComboBoxStyle.DropDownList;
            Button refresh = new Button { Text = "Refresh devices", Location = new Point(15, 65), AutoSize = true };
            Button select = new Button { Text = "Use selected device", Location = new Point(160, 65), AutoSize = true };
            status.SetBounds(15, 115, 790, 45);
            last.SetBounds(15, 165, 790, 70);
            Controls.AddRange(new Control[] { devices, refresh, select, status, last });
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
