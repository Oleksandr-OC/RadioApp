namespace NetworkProgCS_DZ_09_EXA.RadioBrowserLibrary;

public partial class RadioBrowser
{
    public async Task<(List<StationInfo> Stations, int NextOffset, bool HasMore)> GetStationsPage(
        string countryCode, int offset, int pageSize, string genre = "")
    {
        List<StationInfo> page = new List<StationInfo>();
        HashSet<string> ids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        int nextOffset = offset;
        const int batchSize = 25;

        while (true)
        {
            string url = ServerUrl + RadioUrl.Format + "/stations/search?countrycode=" +
                Uri.EscapeDataString(countryCode.ToLowerInvariant()) + $"&offset={offset}&limit={batchSize}&order=name";
            if (!string.IsNullOrWhiteSpace(genre))
                url += "&tag=" + Uri.EscapeDataString(genre.Trim());
            string data = await httpClient.GetStringAsync(url);
            List<StationInfo> batch = NetworkProgCS_DZ_09_EXA.Utility.JsonHelper.Deserialize<List<StationInfo>>(data) ?? new();
            foreach (StationInfo station in batch)
            {
                offset++;
                if (!Guid.TryParse(station.Stationuuid, out Guid uuid) ||
                    !ids.Add(uuid.ToString()) || FilterBlockedStationsByName(new List<StationInfo> { station }).Count == 0)
                    continue;
                if (page.Count == pageSize)
                    return (page, nextOffset, true);
                page.Add(station);
                nextOffset = offset;
            }
            if (batch.Count < batchSize)
                return (page, offset, false);
        }
    }

    public async Task<List<StationInfo>> GetStationsByIds(List<string> stationIds)
    {

        List<string> ids = stationIds
            .Where(id => Guid.TryParse(id, out _))
            .Select(id => Guid.Parse(id)
            .ToString()).Distinct().ToList();
        Dictionary<string, StationInfo> found = new Dictionary<string, StationInfo>(StringComparer.OrdinalIgnoreCase);



        foreach (string[] batch in ids.Chunk(100))
        {
            using FormUrlEncodedContent content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                { "uuids", string.Join(",", batch) }
            });

            using HttpResponseMessage response = await httpClient.PostAsync(ServerUrl + RadioUrl.Format + "/stations/byuuid", content);
            response.EnsureSuccessStatusCode();
            string data = await response.Content.ReadAsStringAsync();

            List<StationInfo> stations = NetworkProgCS_DZ_09_EXA.Utility.JsonHelper.Deserialize<List<StationInfo>>(data) ?? new();
            stations = FilterBlockedStationsByName(stations);
            foreach (StationInfo station in stations)
            {
                if (Guid.TryParse(station.Stationuuid, out Guid uuid))
                    found[uuid.ToString()] = station;
            }
        }



        List<StationInfo> result = new List<StationInfo>();
        foreach (string id in ids)
        {
            if (found.TryGetValue(id, out StationInfo? station))
                result.Add(station);
        }
        return result;
    }
}
