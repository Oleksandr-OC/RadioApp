namespace NetworkProgCS_DZ_09_EXA
{
    internal partial class ScheduleControl
    {
        private System.ComponentModel.IContainer? components;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                scheduler.Dispose();
                if (components != null)
                    components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            setButton = new Button();
            cancelButton = new Button();
            titleLabel = new Label();
            stationBox = new ComboBox();
            timePicker = new DateTimePicker();
            statusLabel = new Label();
            SuspendLayout();
            setButton.BackColor = Color.FromArgb(45, 135, 155);
            setButton.FlatAppearance.BorderSize = 0;
            setButton.FlatStyle = FlatStyle.Flat;
            setButton.ForeColor = Color.White;
            setButton.Location = new Point(594, 30);
            setButton.Name = "setButton";
            setButton.Size = new Size(144, 34);
            setButton.Text = "Set time";
            setButton.Click += SetButton_Click;
            cancelButton.BackColor = Color.FromArgb(45, 135, 155);
            cancelButton.FlatAppearance.BorderSize = 0;
            cancelButton.FlatStyle = FlatStyle.Flat;
            cancelButton.ForeColor = Color.White;
            cancelButton.Location = new Point(744, 30);
            cancelButton.Name = "cancelButton";
            cancelButton.Size = new Size(144, 34);
            cancelButton.Text = "Cancel";
            cancelButton.Click += cancelButton_Click;
            titleLabel.Location = new Point(0, 0);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(888, 24);
            titleLabel.Text = "Scheduled playback: choose a station and local time";
            stationBox.DropDownStyle = ComboBoxStyle.DropDownList;
            stationBox.Location = new Point(0, 32);
            stationBox.Name = "stationBox";
            stationBox.Size = new Size(340, 28);
            timePicker.CustomFormat = "dd.MM.yyyy HH:mm:ss";
            timePicker.Format = DateTimePickerFormat.Custom;
            timePicker.Location = new Point(352, 32);
            timePicker.Name = "timePicker";
            timePicker.ShowUpDown = true;
            timePicker.Size = new Size(230, 28);
            statusLabel.AutoEllipsis = true;
            statusLabel.Location = new Point(0, 76);
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new Size(888, 44);
            statusLabel.Text = "No scheduled station. Keep the app open.";
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ForeColor = Color.WhiteSmoke;
            Controls.Add(setButton);
            Controls.Add(cancelButton);
            Controls.Add(titleLabel);
            Controls.Add(stationBox);
            Controls.Add(timePicker);
            Controls.Add(statusLabel);
            Name = "ScheduleControl";
            Size = new Size(888, 126);
            ResumeLayout(false);
            PerformLayout();
        }

        private Button setButton;
        private Button cancelButton;
        private Label titleLabel;
        private ComboBox stationBox;
        private DateTimePicker timePicker;
        private Label statusLabel;
    }
}
