namespace NetworkProgCS_DZ_09_EXA
{
    partial class ControllerDiagnostics
    {
        private ComboBox devices;
        private Label status;
        private Label last;
        private Button refresh;
        private Button select;

        private void InitializeComponent()
        {
            devices = new ComboBox();
            status = new Label();
            last = new Label();
            refresh = new Button();
            select = new Button();
            SuspendLayout();
            devices.DropDownStyle = ComboBoxStyle.DropDownList;
            devices.Location = new Point(15, 20);
            devices.Size = new Size(790, 30);
            devices.Name = "devices";
            refresh.Text = "Refresh devices";
            refresh.Location = new Point(15, 65);
            refresh.AutoSize = true;
            refresh.Name = "refresh";
            select.Text = "Use selected device";
            select.Location = new Point(160, 65);
            select.AutoSize = true;
            select.Name = "select";
            status.Location = new Point(15, 115);
            status.Size = new Size(790, 45);
            status.Name = "status";
            last.Location = new Point(15, 165);
            last.Size = new Size(790, 70);
            last.Name = "last";
            ClientSize = new Size(834, 261);
            Controls.AddRange(new Control[] { devices, refresh, select, status, last });
            Name = "ControllerDiagnostics";
            Text = "USB controller diagnostics";
            StartPosition = FormStartPosition.CenterParent;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
