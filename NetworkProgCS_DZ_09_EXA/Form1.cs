using NetworkProgCS_DZ_09_EXA.RadioBrowserLibrary;
using NetworkProgCS_DZ_09_EXA.RadioPlaybackLibrary;

namespace NetworkProgCS_DZ_09_EXA
{
    public partial class Form1 : Form
    {
        private IRadioPlayback radioPlayback;
        private RadioBrowser radioBrowser;
        private readonly RecentStations recent = new RecentStations();
        private readonly FavoriteStations favorites = new FavoriteStations();
        private readonly StationCatalog catalog = new StationCatalog();
        private string currentPage = "Countries";
        private string currentGenre = string.Empty;
        private bool initializing = true;
        private bool loading;
        private bool closing;
        private bool canClose;
        private ExternalRadioController? externalController;
        private StationInfo? lastPlayedStation;
        private ControllerDiagnostics? controllerDiagnostics;
        private const int pageSize = 12;
        private int stationPage;
        private int nextOffset;
        private bool hasNextPage;
        private readonly List<int> pageOffsets = new List<int> { 0 };
        private readonly Dictionary<string, (int Page, List<int> Offsets, string Genre, string Country)> savedPages = new();
        private readonly Button previousPageButton = new Button();
        private readonly Button nextPageButton = new Button();
        private readonly Label pageLabel = new Label();
        private List<StationInfo> visibleStations = new List<StationInfo>();
        private string playbackPage = string.Empty;
        private string playbackGenre = string.Empty;
        private string playbackCountry = string.Empty;
        private int playbackStationPage;
        private List<int> playbackPageOffsets = new List<int>();
        private bool pageLoadSucceeded;
        private bool switchingStation;

        public Form1()
        {
            InitializeComponent();

            // Data
            radioBrowser = new RadioBrowser();
            // Playback
            radioPlayback = PlaybackCenter.Instance.GetRadioPlayback();
            radioPlayback.SetVolumeLevel(0.2);
            navigation.PageSelected += Navigation_PageSelected;
            navigation.SearchRequested += Navigation_SearchRequested;
            PlaybackActions.StationStarted += PlaybackActions_StationStarted;
            labelStationName.Width = 280;
            Button controllerButton = new Button { Text = "USB", Location = new Point(790, 88), Size = new Size(100, 33) };
            controllerButton.Click += ControllerButton_Click;
            Controls.Add(controllerButton);
            ClientSize = new Size(ClientSize.Width, ClientSize.Height + 50);
            scheduleControl.Top += 50;
            foreach (Button button in new[] { previousPageButton, nextPageButton })
            {
                button.FlatStyle = FlatStyle.Flat;
                button.FlatAppearance.BorderSize = 0;
                button.FlatAppearance.MouseOverBackColor = Color.FromArgb(55, 155, 175);
                button.FlatAppearance.MouseDownBackColor = Color.FromArgb(35, 110, 130);
                button.BackColor = Color.FromArgb(45, 135, 155);
                button.ForeColor = Color.White;
                button.UseVisualStyleBackColor = false;
            }
            previousPageButton.Text = "< Previous";
            previousPageButton.SetBounds(350, 745, 140, 38);
            previousPageButton.Click += PreviousPageButton_Click;
            nextPageButton.Text = "Next >";
            nextPageButton.SetBounds(660, 745, 140, 38);
            nextPageButton.Click += NextPageButton_Click;
            pageLabel.SetBounds(500, 750, 150, 30);
            pageLabel.ForeColor = Color.WhiteSmoke;
            pageLabel.TextAlign = ContentAlignment.MiddleCenter;
            Controls.Add(previousPageButton);
            Controls.Add(nextPageButton);
            Controls.Add(pageLabel);
            UpdatePageControls();
        }

        private async void button2_Click(object sender, EventArgs e)
        {
            await PlaybackActions.StopAsync();
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                externalController = new ExternalRadioController(Handle);
                externalController.CombinationDetected += Controller_CombinationDetected;
            }
            catch (System.ComponentModel.Win32Exception ex)
            {
                MessageBox.Show("USB controller registration failed: " + ex.Message);
            }
            await LoadData();
        }

        private async Task LoadData()
        {
            SetLoading(true);
            try
            {
                await radioBrowser.UpdateServerUrl();
                List<CountryInfo> countries = await radioBrowser.GetCountries();
                if (closing || IsDisposed)
                    return;
                FillCountries(countries);
                await catalog.LoadAsync(radioBrowser, recent.GetIds().Concat(favorites.GetIds()).Distinct().ToList());
            }
            catch (Exception ex)
            {
                if (!closing)
                    MessageBox.Show("Could not restore saved stations: " + ex.Message);
            }
            finally
            {
                initializing = false;
                SetLoading(false);
            }
            if (!closing && !IsDisposed && comboBox1.SelectedItem is CountryInfo country)
                await LoadStationsData(country.CountryCode);
        }

        private void FillCountries(List<CountryInfo> countries)
        {
            comboBox1.Items.Clear();
            if (countries == null || countries.Count == 0)
            {
                labelStationName.Text = "Countries could not be loaded";
                return;
            }

            foreach (var item in countries)
            {
                comboBox1.Items.Add(item);
            }

            int startIndex = countries.FindIndex(c => string.Equals(c.CountryCode, "de", StringComparison.OrdinalIgnoreCase));
            startIndex = startIndex >= 0 ? startIndex : 0;
            comboBox1.SelectedIndex = startIndex;
        }

        private async void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (initializing || loading || closing)
                return;
            if (comboBox1.SelectedItem is CountryInfo countryInfo)
            {
                string countryCode = countryInfo.CountryCode.ToLower();
                ResetStationPages();
                await LoadStationsData(countryCode);
            }
        }

        private async Task LoadStationsData(string countryCode)
        {
            pageLoadSucceeded = false;
            SetLoading(true);
            labelStationName.Text = "Loading stations...";
            try
            {
                var result = await radioBrowser.GetStationsPage(countryCode, pageOffsets[stationPage], pageSize, currentGenre);
                List<StationInfo> stations = result.Stations;
                nextOffset = result.NextOffset;
                hasNextPage = result.HasMore;
                if (IsDisposed || closing)
                    return;
                FillItemsPanel(stations);
                pageLoadSucceeded = true;
            }
            catch (Exception ex)
            {
                if (!closing)
                    MessageBox.Show("Could not load stations: " + ex.Message);
            }
            finally
            {
                SetLoading(false);
            }
        }

        private async void Navigation_PageSelected(string page)
        {
            if (loading || closing)
                return;
            SaveStationPage();
            currentPage = page;
            currentGenre = navigation.Genre;
            RestoreStationPage();
            navigation.SelectPage(page);
            await LoadCurrentPage();
        }

        private async void Navigation_SearchRequested()
        {
            if (loading || closing)
                return;
            currentGenre = navigation.Genre;
            ResetStationPages();
            await LoadCurrentPage();
        }

        private async Task LoadCurrentPage()
        {
            pageLoadSucceeded = false;
            if (currentPage == "Countries")
            {
                if (comboBox1.SelectedItem is CountryInfo country)
                    await LoadStationsData(country.CountryCode);
                else
                {
                    SetLoading(false);
                    FillItemsPanel(new List<StationInfo>());
                }
                return;
            }

            SetLoading(true);
            labelStationName.Text = "Loading stations...";
            try
            {
                List<string> ids = currentPage == "Favorites" ? favorites.GetIds() : recent.GetIds();
                await catalog.LoadAsync(radioBrowser, ids);
                if (!IsDisposed && !closing)
                {
                    ShowSavedStations();
                    pageLoadSucceeded = true;
                }
            }
            catch (Exception ex)
            {
                if (!closing && !IsDisposed)
                {
                    ShowSavedStations();
                    MessageBox.Show("Could not load saved stations: " + ex.Message);
                }
            }
            finally
            {
                SetLoading(false);
            }
        }

        private void ShowSavedStations()
        {
            List<string> ids = currentPage == "Favorites" ? favorites.GetIds() : recent.GetIds();
            List<StationInfo> stations = StationFilter.ByGenre(catalog.GetStations(ids), currentGenre);
            int lastPage = Math.Max(0, (stations.Count - 1) / pageSize);
            stationPage = Math.Min(stationPage, lastPage);
            hasNextPage = stationPage < lastPage;
            FillItemsPanel(stations.Skip(stationPage * pageSize).Take(pageSize).ToList());
        }

        private void PlaybackActions_StationStarted(StationInfo station)
        {
            lastPlayedStation = station;
            if (visibleStations.Any(item => string.Equals(item.Stationuuid, station.Stationuuid, StringComparison.OrdinalIgnoreCase)))
            {
                playbackPage = currentPage;
                playbackGenre = currentGenre;
                playbackCountry = (comboBox1.SelectedItem as CountryInfo)?.CountryCode ?? string.Empty;
                playbackStationPage = stationPage;
                playbackPageOffsets = new List<int>(pageOffsets);
            }
            catalog.Remember(new[] { station });
            recent.Add(station.Stationuuid);
            if (!closing && !loading && currentPage == "Last 10")
                RefreshSavedPage();
        }

        private void Station_FavoriteChanged()
        {
            if (currentPage == "Favorites")
                RefreshSavedPage();
        }

        private void RefreshSavedPage()
        {
            if (closing || IsDisposed || !IsHandleCreated)
                return;
            BeginInvoke(new Action(() =>
            {
                if (!closing && !IsDisposed && !loading && currentPage != "Countries")
                    ShowSavedStations();
            }));
        }

        private void SetLoading(bool value)
        {
            loading = value;
            if (IsDisposed || closing)
                return;
            navigation.Enabled = !value;
            comboBox1.Enabled = !value && currentPage == "Countries";
            itemsPanel.Enabled = !value;
            UpdatePageControls();
        }

        private void FillItemsPanel(List<StationInfo> stations)
        {
            visibleStations = stations;
            itemsPanel.SuspendLayout();
            while (itemsPanel.Controls.Count > 0)
            {
                Control control = itemsPanel.Controls[0];
                itemsPanel.Controls.Remove(control);
                control.Dispose();
            }
            foreach (var item in stations)
            {
                StationControl tile = new StationControl(item, favorites);
                tile.FavoriteChanged += () => { catalog.Remember(new[] { item }); Station_FavoriteChanged(); };
                itemsPanel.Controls.Add(tile);
            }
            itemsPanel.ResumeLayout();
            scheduleControl.SetStations(stations);
            labelStationName.Text = stations.Count > 0 ? currentPage + " (" + stations.Count + ")" : "No stations found";
            itemsPanel.AutoScrollPosition = Point.Empty;
            UpdatePageControls();
        }

        private void SaveStationPage()
        {
            string country = (comboBox1.SelectedItem as CountryInfo)?.CountryCode ?? string.Empty;
            savedPages[currentPage] = (stationPage, new List<int>(pageOffsets), currentGenre, country);
        }

        private void RestoreStationPage()
        {
            string country = (comboBox1.SelectedItem as CountryInfo)?.CountryCode ?? string.Empty;
            if (!savedPages.TryGetValue(currentPage, out var saved) ||
                !string.Equals(saved.Genre, currentGenre, StringComparison.OrdinalIgnoreCase) ||
                (currentPage == "Countries" && !string.Equals(saved.Country, country, StringComparison.OrdinalIgnoreCase)))
            {
                ResetStationPages();
                return;
            }

            stationPage = saved.Page;
            pageOffsets.Clear();
            pageOffsets.AddRange(saved.Offsets);
            nextOffset = 0;
            hasNextPage = false;
            UpdatePageControls();
        }

        private void ResetStationPages()
        {
            stationPage = 0;
            nextOffset = 0;
            hasNextPage = false;
            pageOffsets.Clear();
            pageOffsets.Add(0);
            UpdatePageControls();
        }

        private void UpdatePageControls()
        {
            pageLabel.Text = $"Page {stationPage + 1}";
            previousPageButton.Enabled = !loading && stationPage > 0;
            nextPageButton.Enabled = !loading && hasNextPage;
            previousPageButton.BackColor = previousPageButton.Enabled ? Color.FromArgb(45, 135, 155) : Color.FromArgb(38, 52, 68);
            nextPageButton.BackColor = nextPageButton.Enabled ? Color.FromArgb(45, 135, 155) : Color.FromArgb(38, 52, 68);
        }

        private async void PreviousPageButton_Click(object? sender, EventArgs e)
        {
            await ChangeStationPage(-1);
        }

        private async void NextPageButton_Click(object? sender, EventArgs e)
        {
            await ChangeStationPage(1);
        }

        private async Task<bool> ChangeStationPage(int direction)
        {
            if (loading || closing || (direction < 0 && stationPage == 0) || (direction > 0 && !hasNextPage))
                return false;
            int previousPage = stationPage;
            if (direction > 0 && currentPage == "Countries")
            {
                if (pageOffsets.Count > stationPage + 1)
                    pageOffsets.RemoveRange(stationPage + 1, pageOffsets.Count - stationPage - 1);
                pageOffsets.Add(nextOffset);
            }
            stationPage += direction;
            await LoadCurrentPage();
            if (!pageLoadSucceeded)
            {
                stationPage = previousPage;
                if (!closing && !IsDisposed)
                {
                    labelStationName.Text = visibleStations.Count > 0 ? currentPage + " (" + visibleStations.Count + ")" : "No stations found";
                    UpdatePageControls();
                }
                return false;
            }
            return true;
        }

        private async Task SwitchStation(int direction)
        {
            if (lastPlayedStation == null || playbackPage.Length == 0 || switchingStation || loading || closing)
                return;
            switchingStation = true;
            try
            {
                string country = (comboBox1.SelectedItem as CountryInfo)?.CountryCode ?? string.Empty;
                bool sameView = currentPage == playbackPage && currentGenre == playbackGenre &&
                    (currentPage != "Countries" || string.Equals(country, playbackCountry, StringComparison.OrdinalIgnoreCase));
                int index = sameView ? visibleStations.FindIndex(item =>
                    string.Equals(item.Stationuuid, lastPlayedStation.Stationuuid, StringComparison.OrdinalIgnoreCase)) : -1;
                if (index < 0)
                {
                    SaveStationPage();
                    currentPage = playbackPage;
                    currentGenre = playbackGenre;
                    navigation.SelectPage(currentPage);
                    navigation.SetGenre(currentGenre);
                    if (currentPage == "Countries")
                    {
                        int countryIndex = -1;
                        for (int i = 0; i < comboBox1.Items.Count; i++)
                            if (comboBox1.Items[i] is CountryInfo item && string.Equals(item.CountryCode, playbackCountry, StringComparison.OrdinalIgnoreCase))
                            {
                                countryIndex = i;
                                break;
                            }
                        if (countryIndex < 0) return;
                        initializing = true;
                        comboBox1.SelectedIndex = countryIndex;
                        initializing = false;
                    }
                    stationPage = playbackStationPage;
                    pageOffsets.Clear();
                    pageOffsets.AddRange(playbackPageOffsets);
                    await LoadCurrentPage();
                    if (!pageLoadSucceeded || closing || IsDisposed) return;
                    index = visibleStations.FindIndex(item =>
                        string.Equals(item.Stationuuid, lastPlayedStation.Stationuuid, StringComparison.OrdinalIgnoreCase));
                    if (index < 0) return;
                }
                int target = index + direction;
                if (target < 0 || target >= visibleStations.Count)
                {
                    if (!await ChangeStationPage(direction) || closing || IsDisposed) return;
                    target = direction > 0 ? 0 : visibleStations.Count - 1;
                }
                if (target >= 0 && target < visibleStations.Count)
                    await PlaybackActions.PlayAsync(visibleStations[target]);
            }
            finally
            {
                switchingStation = false;
            }
        }

        protected override async void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (canClose || e.Cancel)
                return;
            e.Cancel = true;
            if (closing)
                return;
            closing = true;
            Enabled = false;
            scheduleControl.Cancel();
            controllerDiagnostics?.Close();
            externalController?.Dispose();
            externalController = null;
            await PlaybackActions.ShutdownAsync();
            PlaybackActions.StationStarted -= PlaybackActions_StationStarted;
            canClose = true;
            Close();
        }



        protected override void WndProc(ref Message m)
        {
            externalController?.ProcessMessage(ref m);
            base.WndProc(ref m);
        }

        private void ControllerButton_Click(object? sender, EventArgs e)
        {
            if (externalController == null) return;
            if (controllerDiagnostics == null || controllerDiagnostics.IsDisposed)
            {
                controllerDiagnostics = new ControllerDiagnostics(externalController);
                controllerDiagnostics.Show(this);
            }
            else controllerDiagnostics.Activate();
        }

        private void ToggleCurrentFavorite()
        {
            if (lastPlayedStation == null || string.IsNullOrEmpty(PlaybackActions.CurrentStationId) ||
                !string.Equals(lastPlayedStation.Stationuuid, PlaybackActions.CurrentStationId, StringComparison.OrdinalIgnoreCase))
                return;

            string id = lastPlayedStation.Stationuuid;
            if (!favorites.SetFavorite(id, !favorites.Contains(id)))
                return;

            catalog.Remember(new[] { lastPlayedStation });
            foreach (StationControl tile in itemsPanel.Controls.OfType<StationControl>())
                tile.RefreshFavorite();
            Station_FavoriteChanged();
        }

        private async void Controller_CombinationDetected(int combination)
        {
            if (closing || switchingStation || (controllerDiagnostics != null && !controllerDiagnostics.IsDisposed)) return;
            if (combination == 2 || combination == 4)
                await SwitchStation(combination == 2 ? 1 : -1);
            else if (combination == 6)
                ToggleCurrentFavorite();
            else if (combination == 5 || combination == 3)
            {
                int change = combination == 5 ? -5 : 5;
                volumeTrackBar.Value = Math.Clamp(volumeTrackBar.Value + change, volumeTrackBar.Minimum, volumeTrackBar.Maximum);
                trackBar1_Scroll(volumeTrackBar, EventArgs.Empty);
            }
            else if (combination == 9)
            {
                if (!string.IsNullOrEmpty(PlaybackActions.CurrentStationId))
                    await PlaybackActions.StopAsync();
                else if (lastPlayedStation != null)
                    await PlaybackActions.PlayAsync(lastPlayedStation);
            }
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            radioPlayback.SetVolumeLevel(volumeTrackBar.Value / 100.0);
            volumeLabel.Text = $"Vol: {volumeTrackBar.Value}%";
        }
    }
}
