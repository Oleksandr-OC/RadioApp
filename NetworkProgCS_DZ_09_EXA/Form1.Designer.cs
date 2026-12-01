namespace NetworkProgCS_DZ_09_EXA
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            button2 = new Button();
            comboBox1 = new ComboBox();
            labelStationName = new Label();
            itemsPanel = new FlowLayoutPanel();
            navigation = new RadioNavigation();
            scheduleControl = new ScheduleControl();
            volumeTrackBar = new TrackBar();
            volumeLabel = new Label();
            controllerButton = new Button();
            previousPageDesigner = new Button();
            nextPageDesigner = new Button();
            pageLabelDesigner = new Label();
            ((System.ComponentModel.ISupportInitialize)volumeTrackBar).BeginInit();
            SuspendLayout();
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(45, 135, 155);
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.Flat;
            button2.ForeColor = Color.White;
            button2.Location = new Point(1020, 18);
            button2.Margin = new Padding(4);
            button2.Name = "button2";
            button2.Size = new Size(125, 40);
            button2.TabIndex = 1;
            button2.Text = "Stop";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // comboBox1
            // 
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(25, 88);
            comboBox1.Margin = new Padding(4);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(436, 33);
            comboBox1.TabIndex = 3;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // labelStationName
            // 
            labelStationName.AutoEllipsis = true;
            labelStationName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelStationName.ForeColor = Color.WhiteSmoke;
            labelStationName.Location = new Point(490, 92);
            labelStationName.Margin = new Padding(4, 0, 4, 0);
            labelStationName.Name = "labelStationName";
            labelStationName.Size = new Size(280, 30);
            labelStationName.TabIndex = 5;
            labelStationName.Text = "Loading countries...";
            // 
            // itemsPanel
            // 
            itemsPanel.AutoScroll = true;
            itemsPanel.Location = new Point(15, 145);
            itemsPanel.Margin = new Padding(4);
            itemsPanel.Name = "itemsPanel";
            itemsPanel.Size = new Size(1130, 592);
            itemsPanel.TabIndex = 6;
            // 
            // navigation
            // 
            navigation.Enabled = false;
            navigation.Location = new Point(25, 18);
            navigation.Margin = new Padding(5);
            navigation.Name = "navigation";
            navigation.Size = new Size(896, 48);
            navigation.TabIndex = 0;
            // 
            // scheduleControl
            // 
            scheduleControl.ForeColor = Color.WhiteSmoke;
            scheduleControl.Location = new Point(20, 808);
            scheduleControl.Margin = new Padding(5);
            scheduleControl.Name = "scheduleControl";
            scheduleControl.Size = new Size(1110, 158);
            scheduleControl.TabIndex = 1;
            // 
            // volumeTrackBar
            // 
            volumeTrackBar.BackColor = Color.FromArgb(22, 32, 43);
            volumeTrackBar.LargeChange = 10;
            volumeTrackBar.Location = new Point(915, 69);
            volumeTrackBar.Maximum = 100;
            volumeTrackBar.Name = "volumeTrackBar";
            volumeTrackBar.Size = new Size(230, 69);
            volumeTrackBar.TabIndex = 7;
            volumeTrackBar.TickStyle = TickStyle.Both;
            volumeTrackBar.Value = 20;
            volumeTrackBar.Scroll += trackBar1_Scroll;
            // 
            // volumeLabel
            // 
            volumeLabel.AutoSize = true;
            volumeLabel.BackColor = Color.Gainsboro;
            volumeLabel.Font = new Font("Segoe UI", 10F);
            volumeLabel.ForeColor = Color.Fuchsia;
            volumeLabel.Location = new Point(926, 23);
            volumeLabel.Name = "volumeLabel";
            volumeLabel.Size = new Size(87, 28);
            volumeLabel.TabIndex = 8;
            volumeLabel.Text = "Vol: 20%";
            volumeLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // controllerButton
            // 
            controllerButton.BackColor = Color.FromArgb(22, 32, 44);
            controllerButton.FlatAppearance.BorderColor = Color.Black;
            controllerButton.FlatAppearance.BorderSize = 0;
            controllerButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(22, 32, 43);
            controllerButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(22, 32, 43);
            controllerButton.FlatStyle = FlatStyle.Popup;
            controllerButton.ForeColor = Color.FromArgb(44, 64, 86);
            controllerButton.Location = new Point(790, 88);
            controllerButton.Name = "controllerButton";
            controllerButton.Size = new Size(100, 33);
            controllerButton.TabIndex = 9;
            controllerButton.Text = "USB";
            controllerButton.UseVisualStyleBackColor = false;
            // 
            // previousPageDesigner
            // 
            previousPageDesigner.BackColor = Color.FromArgb(45, 135, 155);
            previousPageDesigner.FlatAppearance.BorderSize = 0;
            previousPageDesigner.FlatAppearance.MouseDownBackColor = Color.FromArgb(35, 110, 130);
            previousPageDesigner.FlatAppearance.MouseOverBackColor = Color.FromArgb(55, 155, 175);
            previousPageDesigner.FlatStyle = FlatStyle.Flat;
            previousPageDesigner.ForeColor = Color.White;
            previousPageDesigner.Location = new Point(350, 745);
            previousPageDesigner.Name = "previousPageDesigner";
            previousPageDesigner.Size = new Size(140, 38);
            previousPageDesigner.TabIndex = 10;
            previousPageDesigner.Text = "< Previous";
            previousPageDesigner.UseVisualStyleBackColor = false;
            // 
            // nextPageDesigner
            // 
            nextPageDesigner.BackColor = Color.FromArgb(45, 135, 155);
            nextPageDesigner.FlatAppearance.BorderSize = 0;
            nextPageDesigner.FlatAppearance.MouseDownBackColor = Color.FromArgb(35, 110, 130);
            nextPageDesigner.FlatAppearance.MouseOverBackColor = Color.FromArgb(55, 155, 175);
            nextPageDesigner.FlatStyle = FlatStyle.Flat;
            nextPageDesigner.ForeColor = Color.White;
            nextPageDesigner.Location = new Point(660, 745);
            nextPageDesigner.Name = "nextPageDesigner";
            nextPageDesigner.Size = new Size(140, 38);
            nextPageDesigner.TabIndex = 11;
            nextPageDesigner.Text = "Next >";
            nextPageDesigner.UseVisualStyleBackColor = false;
            // 
            // pageLabelDesigner
            // 
            pageLabelDesigner.ForeColor = Color.WhiteSmoke;
            pageLabelDesigner.Location = new Point(500, 750);
            pageLabelDesigner.Name = "pageLabelDesigner";
            pageLabelDesigner.Size = new Size(150, 30);
            pageLabelDesigner.TabIndex = 12;
            pageLabelDesigner.Text = "Page 1";
            pageLabelDesigner.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(22, 32, 43);
            ClientSize = new Size(1160, 982);
            Controls.Add(pageLabelDesigner);
            Controls.Add(nextPageDesigner);
            Controls.Add(previousPageDesigner);
            Controls.Add(controllerButton);
            Controls.Add(volumeLabel);
            Controls.Add(volumeTrackBar);
            Controls.Add(navigation);
            Controls.Add(scheduleControl);
            Controls.Add(itemsPanel);
            Controls.Add(labelStationName);
            Controls.Add(comboBox1);
            Controls.Add(button2);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4);
            MaximizeBox = false;
            Name = "Form1";
            Text = "Radio";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)volumeTrackBar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button2;
        private ComboBox comboBox1;
        private Label labelStationName;
        private FlowLayoutPanel itemsPanel;
        private RadioNavigation navigation;
        private ScheduleControl scheduleControl;
        private TrackBar volumeTrackBar;
        private Label volumeLabel;
        private Button controllerButton;
        private Button previousPageDesigner;
        private Button nextPageDesigner;
        private Label pageLabelDesigner;
    }
}
