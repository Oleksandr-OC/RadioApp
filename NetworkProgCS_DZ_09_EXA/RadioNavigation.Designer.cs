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
            // 
            // countriesButton
            // 
            countriesButton.BackColor = Color.FromArgb(45, 135, 155);
            countriesButton.FlatAppearance.BorderSize = 0;
            countriesButton.FlatStyle = FlatStyle.Flat;
            countriesButton.ForeColor = Color.White;
            countriesButton.Location = new Point(0, 0);
            countriesButton.Margin = new Padding(4, 4, 4, 4);
            countriesButton.Name = "countriesButton";
            countriesButton.Size = new Size(162, 42);
            countriesButton.TabIndex = 0;
            countriesButton.Text = "Countries";
            countriesButton.UseVisualStyleBackColor = false;
            countriesButton.Click += countriesButton_Click;
            // 
            // favoritesButton
            // 
            favoritesButton.BackColor = Color.FromArgb(45, 135, 155);
            favoritesButton.FlatAppearance.BorderSize = 0;
            favoritesButton.FlatStyle = FlatStyle.Flat;
            favoritesButton.ForeColor = Color.White;
            favoritesButton.Location = new Point(175, 0);
            favoritesButton.Margin = new Padding(4, 4, 4, 4);
            favoritesButton.Name = "favoritesButton";
            favoritesButton.Size = new Size(162, 42);
            favoritesButton.TabIndex = 1;
            favoritesButton.Text = "Favorites";
            favoritesButton.UseVisualStyleBackColor = false;
            favoritesButton.Click += favoritesButton_Click;
            // 
            // recentButton
            // 
            recentButton.BackColor = Color.FromArgb(45, 135, 155);
            recentButton.FlatAppearance.BorderSize = 0;
            recentButton.FlatStyle = FlatStyle.Flat;
            recentButton.ForeColor = Color.White;
            recentButton.Location = new Point(350, 0);
            recentButton.Margin = new Padding(4, 4, 4, 4);
            recentButton.Name = "recentButton";
            recentButton.Size = new Size(162, 42);
            recentButton.TabIndex = 2;
            recentButton.Text = "Last 10";
            recentButton.UseVisualStyleBackColor = false;
            recentButton.Click += recentButton_Click;
            // 
            // genreLabel
            // 
            genreLabel.ForeColor = Color.WhiteSmoke;
            genreLabel.Location = new Point(540, 10);
            genreLabel.Margin = new Padding(4, 0, 4, 0);
            genreLabel.Name = "genreLabel";
            genreLabel.Size = new Size(72, 30);
            genreLabel.TabIndex = 3;
            genreLabel.Text = "Genre";
            // 
            // genreBox
            // 
            genreBox.Items.AddRange(new object[] { "All genres", "blues", "rock", "pop", "hip-hop", "classical", "jazz", "electronic", "country" });
            genreBox.Location = new Point(615, 4);
            genreBox.Margin = new Padding(4, 4, 4, 4);
            genreBox.Name = "genreBox";
            genreBox.Size = new Size(240, 33);
            genreBox.TabIndex = 4;
            genreBox.KeyDown += GenreBox_KeyDown;
            // 
            // searchButton
            // 
            searchButton.BackColor = Color.FromArgb(45, 135, 155);
            searchButton.FlatAppearance.BorderSize = 0;
            searchButton.FlatStyle = FlatStyle.Flat;
            searchButton.ForeColor = Color.White;
            searchButton.Location = new Point(932, 0);
            searchButton.Margin = new Padding(4, 4, 4, 4);
            searchButton.Name = "searchButton";
            searchButton.Size = new Size(178, 42);
            searchButton.TabIndex = 5;
            searchButton.Text = "Search";
            searchButton.UseVisualStyleBackColor = false;
            searchButton.Click += searchButton_Click;
            // 
            // RadioNavigation
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(countriesButton);
            Controls.Add(favoritesButton);
            Controls.Add(recentButton);
            Controls.Add(genreLabel);
            Controls.Add(genreBox);
            Controls.Add(searchButton);
            Margin = new Padding(4, 4, 4, 4);
            Name = "RadioNavigation";
            Size = new Size(1110, 48);
            ResumeLayout(false);
        }

        private Button countriesButton;
        private Button favoritesButton;
        private Button recentButton;
        private Label genreLabel;
        private ComboBox genreBox;
        private Button searchButton;
    }
}
