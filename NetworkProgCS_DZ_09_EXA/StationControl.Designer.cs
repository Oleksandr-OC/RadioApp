using NetworkProgCS_DZ_09_EXA.RadioPlaybackLibrary;

namespace NetworkProgCS_DZ_09_EXA
{
    partial class StationControl
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                PlaybackActions.StateChanged -= Instance_NotifyPlaybackStateChanged;
                stationIcon.CancelAsync();
                countryIcon.CancelAsync();
                if (stationIcon.Image != defaultIcon)
                {
                    stationIcon.Image?.Dispose();
                }
                countryIcon.Image?.Dispose();
                defaultIcon?.Dispose();
            }
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            stationIcon = new PictureBox();
            playPauseButton = new Button();
            stationName = new Label();
            countryIcon = new PictureBox();
            labelCountry = new Label();
            labelStream = new Label();
            favoriteCheckBox = new CheckBox();
            ((System.ComponentModel.ISupportInitialize)stationIcon).BeginInit();
            SuspendLayout();
            // 
            // stationIcon
            // 
            stationIcon.Location = new Point(16, 58);
            stationIcon.Name = "stationIcon";
            stationIcon.Size = new Size(72, 72);
            stationIcon.SizeMode = PictureBoxSizeMode.Zoom;
            stationIcon.TabIndex = 0;
            stationIcon.TabStop = false;
            // 
            // playPauseButton
            // 
            playPauseButton.Location = new Point(100, 143);
            playPauseButton.Name = "playPauseButton";
            playPauseButton.Size = new Size(164, 32);
            playPauseButton.TabIndex = 1;
            playPauseButton.Text = "Play";
            playPauseButton.UseVisualStyleBackColor = false;
            playPauseButton.FlatStyle = FlatStyle.Flat;
            playPauseButton.FlatAppearance.BorderSize = 0;
            playPauseButton.BackColor = Color.FromArgb(45, 135, 155);
            playPauseButton.ForeColor = Color.White;
            playPauseButton.Click += playPauseButton_Click;
            // 
            // stationName
            // 
            stationName.AutoSize = false;
            stationName.AutoEllipsis = true;
            stationName.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            stationName.ForeColor = Color.WhiteSmoke;
            stationName.Location = new Point(16, 12);
            stationName.Name = "stationName";
            stationName.Size = new Size(248, 40);
            stationName.TabIndex = 2;
            stationName.Text = "<name>";
            // 
            // StationControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(38, 52, 68);
            countryIcon.Location = new Point(100, 62);
            countryIcon.Size = new Size(36, 24);
            countryIcon.SizeMode = PictureBoxSizeMode.Zoom;
            countryIcon.InitialImage = null;
            countryIcon.ErrorImage = null;
            countryIcon.TabStop = false;
            labelCountry.Location = new Point(142, 62);
            labelCountry.Size = new Size(122, 24);
            labelCountry.AutoEllipsis = true;
            labelCountry.ForeColor = Color.Gainsboro;
            labelStream.Location = new Point(100, 94);
            labelStream.Size = new Size(164, 44);
            labelStream.ForeColor = Color.FromArgb(160, 195, 210);
            favoriteCheckBox.Text = "★";
            favoriteCheckBox.ForeColor = Color.Gold;
            favoriteCheckBox.Location = new Point(16, 143);
            favoriteCheckBox.Size = new Size(76, 32);
            favoriteCheckBox.TabIndex = 3;
            favoriteCheckBox.AccessibleName = "Favorite station";
            Controls.Add(favoriteCheckBox);
            Controls.Add(countryIcon);
            Controls.Add(labelCountry);
            Controls.Add(labelStream);
            Controls.Add(stationName);
            Controls.Add(playPauseButton);
            Controls.Add(stationIcon);
            Name = "StationControl";
            Size = new Size(276, 192);
            Margin = new Padding(8);
            Load += StationControl_Load;
            ((System.ComponentModel.ISupportInitialize)stationIcon).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox stationIcon;
        private Button playPauseButton;
        private Label stationName;
        private PictureBox countryIcon;
        private Label labelCountry;
        private Label labelStream;
        private CheckBox favoriteCheckBox;
    }
}
