using NetworkProgCS_DZ_09_EXA.RadioBrowserLibrary;
using NetworkProgCS_DZ_09_EXA.RadioPlaybackLibrary;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace NetworkProgCS_DZ_09_EXA
{
    public partial class StationControl : UserControl
    {
        private StationInfo station;
        private bool isPlaying = false;
        private Image defaultIcon;
        private FavoriteStations favorites;

        public event Action? FavoriteChanged;

        public StationControl(StationInfo station, FavoriteStations favorites)
        {
            InitializeComponent();

            this.station = station;
            this.favorites = favorites;
            favoriteCheckBox.Checked = favorites.Contains(station.Stationuuid);
            favoriteCheckBox.CheckedChanged += FavoriteCheckBox_CheckedChanged;
            defaultIcon = Image.FromFile(Path.Combine(AppContext.BaseDirectory, "Icons", "radio.png"));
            stationIcon.Image = defaultIcon;
            stationIcon.InitialImage = defaultIcon;
            stationIcon.ErrorImage = defaultIcon;

            PlaybackActions.StateChanged += Instance_NotifyPlaybackStateChanged;
        }

        private void Instance_NotifyPlaybackStateChanged(PlayState state, string stationId)
        {
            if (IsDisposed || Disposing || !IsHandleCreated)
                return;

            if (InvokeRequired)
            {
                try
                {
                    BeginInvoke(new Action(() => UpdateState(state, stationId)));
                }
                catch (InvalidOperationException)
                {
                    if (!IsDisposed && !Disposing && IsHandleCreated)
                        throw;
                }
            }
            else
            {
                UpdateState(state, stationId);
            }
        }

        private void UpdateState(PlayState state, string stationId)
        {
            if (IsDisposed || Disposing)
                return;

            if (state == PlayState.Play)
            {
                if (string.Equals(station.Stationuuid, stationId, StringComparison.OrdinalIgnoreCase))
                {
                    playPauseButton.Text = "Stop";
                    stationName.ForeColor = Color.FromArgb(80, 210, 175);
                    isPlaying = true;
                }
                else
                {
                    playPauseButton.Text = "Play";
                    stationName.ForeColor = Color.WhiteSmoke;
                    isPlaying = false;
                }
                //else
                //{
                //    playPauseButton.Text = "Play";
                //}
            }
            else
            {
                playPauseButton.Text = "Play";
                stationName.ForeColor = Color.WhiteSmoke;
                isPlaying = false;
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            if (station != null)
                RefreshPlaybackState();
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            if (station != null && Visible && IsHandleCreated)
                RefreshPlaybackState();
        }

        private void RefreshPlaybackState()
        {
            UpdateState(string.IsNullOrEmpty(PlaybackActions.CurrentStationId) ? PlayState.Pause : PlayState.Play,
                PlaybackActions.CurrentStationId);
        }

        private void StationControl_Load(object sender, EventArgs e)
        {
            Init();
            RefreshPlaybackState();
        }

        private void Init()
        {
            if (station != null)
            {
                stationName.Text = station.Name;
                string codec = string.IsNullOrWhiteSpace(station.Codec) ? "Unknown format" : station.Codec;
                string bitrate = station.Bitrate > 0 ? station.Bitrate + " kbps" : "Unknown bitrate";
                labelStream.Text = codec + " / " + bitrate;
                string countryCode = (station.Countrycode ?? string.Empty).Trim().ToLowerInvariant();
                labelCountry.Text = string.IsNullOrWhiteSpace(station.Country) ? countryCode.ToUpperInvariant() : station.Country;

                if (countryCode.Length == 2 && countryCode.All(c => c >= 'a' && c <= 'z'))
                {
                    countryIcon.LoadAsync("https://flagcdn.com/w80/" + countryCode + ".png");
                }
                try
                {
                    if (!string.IsNullOrWhiteSpace(station.Favicon))
                    {
                        stationIcon.LoadAsync(station.Favicon.Trim());
                    }

                    // If no icon in station then load default local
                    //stationIcon.Image = Image.FromFile("");
                }
                catch { stationIcon.Image = defaultIcon; }
            }
        }

        public void RefreshFavorite()
        {
            favoriteCheckBox.CheckedChanged -= FavoriteCheckBox_CheckedChanged;
            favoriteCheckBox.Checked = favorites.Contains(station.Stationuuid);
            favoriteCheckBox.CheckedChanged += FavoriteCheckBox_CheckedChanged;
        }

        private void FavoriteCheckBox_CheckedChanged(object? sender, EventArgs e)
        {
            if (!favorites.SetFavorite(station.Stationuuid, favoriteCheckBox.Checked))
            {
                favoriteCheckBox.CheckedChanged -= FavoriteCheckBox_CheckedChanged;
                favoriteCheckBox.Checked = favorites.Contains(station.Stationuuid);
                favoriteCheckBox.CheckedChanged += FavoriteCheckBox_CheckedChanged;
                return;
            }
            FavoriteChanged?.Invoke();
        }

        private async void playPauseButton_Click(object sender, EventArgs e)
        {
            playPauseButton.Enabled = false;
            try
            {
                if (isPlaying)
                {
                    await PlaybackActions.StopAsync();
                }
                else
                {
                    await PlaybackActions.PlayAsync(station);
                }
            }
            finally
            {
                if (!IsDisposed && !Disposing)
                    playPauseButton.Enabled = true;
            }
        }
    }
}
