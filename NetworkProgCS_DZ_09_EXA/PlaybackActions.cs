using NetworkProgCS_DZ_09_EXA.RadioBrowserLibrary;
using NetworkProgCS_DZ_09_EXA.RadioPlaybackLibrary;

namespace NetworkProgCS_DZ_09_EXA
{
    internal static class PlaybackActions
    {
        private static readonly SemaphoreSlim semaphore = new SemaphoreSlim(1, 1);
        private static bool closing;

        public static string CurrentStationId { get; private set; } = string.Empty;
        public static event Action<PlayState, string>? StateChanged;
        public static event Action<StationInfo>? StationStarted;

        public static Task<bool> PlayAsync(StationInfo station)
        {
            if (!Guid.TryParse(station.Stationuuid, out _))
            {
                MessageBox.Show("This station has no valid UUID.");
                return Task.FromResult(false);
            }
            return RunAsync(() => PlaybackCenter.Instance.GetRadioPlayback().Play(station.StrimUrl), station);
        }

        public static async Task StopAsync()
        {
            await RunAsync(() => PlaybackCenter.Instance.GetRadioPlayback().Stop(), null);
        }

        private static async Task<bool> RunAsync(Action action, StationInfo? station)
        {
            await semaphore.WaitAsync();
            try
            {
                if (closing)
                    return false;
                CurrentStationId = string.Empty;
                StateChanged?.Invoke(PlayState.Pause, CurrentStationId);
                await Task.Run(action);
                if (station != null)
                {
                    CurrentStationId = Guid.Parse(station.Stationuuid).ToString();
                    StateChanged?.Invoke(PlayState.Play, CurrentStationId);
                    StationStarted?.Invoke(station);
                }
                return true;
            }
            catch (Exception ex)
            {
                CurrentStationId = string.Empty;
                StateChanged?.Invoke(PlayState.Pause, CurrentStationId);
                MessageBox.Show("Playback error: " + ex.Message);
                return false;
            }
            finally
            {
                semaphore.Release();
            }
        }

        public static async Task ShutdownAsync()
        {
            closing = true;
            await semaphore.WaitAsync();
            try
            {
                await Task.Run(() => PlaybackCenter.Instance.GetRadioPlayback().Stop());
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
            }
            finally
            {
                CurrentStationId = string.Empty;
                semaphore.Release();
            }
        }
    }
}
