namespace NetworkProgCS_DZ_09_EXA
{
    internal partial class RadioNavigation
    {
        private System.ComponentModel.IContainer? components;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            countriesButton = new Button();
            favoritesButton = new Button();
            recentButton = new Button();
            genreLabel = new Label();
            genreBox = new ComboBox();
            searchButton = new Button();
            SuspendLayout();
            countriesButton.BackColor = Color.FromArgb(45, 135, 155);
            countriesButton.FlatAppearance.BorderSize = 0;
            countriesButton.FlatStyle = FlatStyle.Flat;
            countriesButton.ForeColor = Color.White;
            countriesButton.Location = new Point(0, 0);
            countriesButton.Name = "countriesButton";
            countriesButton.Size = new Size(130, 34);
            countriesButton.Text = "Countries";
            countriesButton.Click += countriesButton_Click;
            favoritesButton.BackColor = Color.FromArgb(45, 135, 155);
            favoritesButton.FlatAppearance.BorderSize = 0;
            favoritesButton.FlatStyle = FlatStyle.Flat;
            favoritesButton.ForeColor = Color.White;
            favoritesButton.Location = new Point(140, 0);
            favoritesButton.Name = "favoritesButton";
            favoritesButton.Size = new Size(130, 34);
            favoritesButton.Text = "Favorites";
            favoritesButton.Click += favoritesButton_Click;
            recentButton.BackColor = Color.FromArgb(45, 135, 155);
            recentButton.FlatAppearance.BorderSize = 0;
            recentButton.FlatStyle = FlatStyle.Flat;
            recentButton.ForeColor = Color.White;
            recentButton.Location = new Point(280, 0);
            recentButton.Name = "recentButton";
            recentButton.Size = new Size(130, 34);
            recentButton.Text = "Last 10";
            recentButton.Click += recentButton_Click;
            genreLabel.ForeColor = Color.WhiteSmoke;
            genreLabel.Location = new Point(432, 8);
            genreLabel.Name = "genreLabel";
            genreLabel.Size = new Size(58, 24);
            genreLabel.Text = "Genre";
            genreBox.Items.AddRange(new object[] { "All genres", "blues", "rock", "pop", "hip-hop", "classical", "jazz", "electronic", "country" });
            genreBox.Location = new Point(492, 3);
            genreBox.Name = "genreBox";
            genreBox.Size = new Size(240, 28);
            genreBox.SelectedIndex = 0;
            genreBox.KeyDown += GenreBox_KeyDown;
            searchButton.BackColor = Color.FromArgb(45, 135, 155);
            searchButton.FlatAppearance.BorderSize = 0;
            searchButton.FlatStyle = FlatStyle.Flat;
            searchButton.ForeColor = Color.White;
            searchButton.Location = new Point(746, 0);
            searchButton.Name = "searchButton";
            searchButton.Size = new Size(142, 34);
            searchButton.Text = "Search";
            searchButton.Click += searchButton_Click;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(countriesButton);
            Controls.Add(favoritesButton);
            Controls.Add(recentButton);
            Controls.Add(genreLabel);
            Controls.Add(genreBox);
            Controls.Add(searchButton);
            Name = "RadioNavigation";
            Size = new Size(888, 38);
            ResumeLayout(false);
            PerformLayout();
        }

        private Button countriesButton;
        private Button favoritesButton;
        private Button recentButton;
        private Label genreLabel;
        private ComboBox genreBox;
        private Button searchButton;
    }
}
