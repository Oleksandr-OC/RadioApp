using NetworkProgCS_DZ_09_EXA.RadioBrowserLibrary;

namespace NetworkProgCS_DZ_09_EXA
{
    internal class StationCatalog
    {
        private readonly Dictionary<string, StationInfo> stations = new Dictionary<string, StationInfo>(StringComparer.OrdinalIgnoreCase);

        public void Remember(IEnumerable<StationInfo> items)
        {
            foreach (StationInfo station in items)
            {
                if (Guid.TryParse(station.Stationuuid, out Guid uuid))
                    stations[uuid.ToString()] = station;
            }
        }

        public async Task LoadAsync(RadioBrowser browser, List<string> ids)
        {
            List<string> missing = ids.Where(id => !stations.ContainsKey(id)).Distinct().ToList();
            if (missing.Count > 0)
                Remember(await browser.GetStationsByIds(missing));
        }

        public List<StationInfo> GetStations(List<string> ids)
        {
            List<StationInfo> result = new List<StationInfo>();
            foreach (string id in ids)
            {
                if (stations.TryGetValue(id, out StationInfo? station))
                    result.Add(station);
            }
            return result;
        }
    }
}
