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

            int startIndex = countries.FindIndex(c => string.Equals(c.CountryCode, "ua", StringComparison.OrdinalIgnoreCase));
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
                await LoadStationsData(countryCode);
            }
        }

        private async Task LoadStationsData(string countryCode)
        {
            SetLoading(true);
            labelStationName.Text = "Loading stations...";
            try
            {
                List<StationInfo> stations = await radioBrowser.GetStations(countryCode, 0, 100, currentGenre);
                stations = stations ?? new List<StationInfo>();
                if (IsDisposed || closing)
                    return;
                catalog.Remember(stations);
                FillItemsPanel(stations);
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
            currentPage = page;
            navigation.SelectPage(page);
            await LoadCurrentPage();
        }

        private async void Navigation_SearchRequested()
        {
            if (loading || closing)
                return;
            await LoadCurrentPage();
        }

        private async Task LoadCurrentPage()
        {
            currentGenre = navigation.Genre;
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
                    ShowSavedStations();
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
            FillItemsPanel(StationFilter.ByGenre(catalog.GetStations(ids), currentGenre));
        }

        private void PlaybackActions_StationStarted(StationInfo station)
        {
            lastPlayedStation = station;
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
        }

        private void FillItemsPanel(List<StationInfo> stations)
        {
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
                tile.FavoriteChanged += Station_FavoriteChanged;
                itemsPanel.Controls.Add(tile);
            }
            itemsPanel.ResumeLayout();
            scheduleControl.SetStations(stations);
            labelStationName.Text = stations.Count > 0 ? currentPage + " (" + stations.Count + ")" : "No stations found";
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

        private async void Controller_CombinationDetected(int combination)
        {
            if (closing || (controllerDiagnostics != null && !controllerDiagnostics.IsDisposed)) return;
            if (combination == 5 || combination == 3)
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
