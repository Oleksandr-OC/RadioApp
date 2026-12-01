namespace NetworkProgCS_DZ_09_EXA
{
    internal partial class RadioNavigation : UserControl
    {
        public event Action<string>? PageSelected;
        public event Action? SearchRequested;

        public string Genre => genreBox.Text.Trim().Equals("All genres", StringComparison.OrdinalIgnoreCase)
            ? string.Empty : genreBox.Text.Trim();

        public RadioNavigation()
        {
            InitializeComponent();
            SelectPage("Countries");
        }

        private void countriesButton_Click(object? sender, EventArgs e)
        {
            PageSelected?.Invoke("Countries");
        }

        private void favoritesButton_Click(object? sender, EventArgs e)
        {
            PageSelected?.Invoke("Favorites");
        }

        private void recentButton_Click(object? sender, EventArgs e)
        {
            PageSelected?.Invoke("Last 10");
        }

        private void searchButton_Click(object? sender, EventArgs e)
        {
            SearchRequested?.Invoke();
        }

        public void SetGenre(string genre)
        {
            genreBox.Text = string.IsNullOrEmpty(genre) ? "All genres" : genre;
        }

        public void SelectPage(string page)
        {
            foreach (Button button in new[] { countriesButton, favoritesButton, recentButton })
                button.BackColor = button.Text == page ? Color.FromArgb(45, 135, 155) : Color.FromArgb(38, 52, 68);
        }

        private void GenreBox_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                SearchRequested?.Invoke();
            }
        }
    }
}
