namespace NetworkProgCS_DZ_09_EXA.RadioBrowserLibrary;

public partial class RadioBrowser
{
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
