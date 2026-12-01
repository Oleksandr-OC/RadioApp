using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using NetworkProgCS_DZ_09_EXA.Utility;

namespace NetworkProgCS_DZ_09_EXA.RadioBrowserLibrary;

//order:
//1) check if server is OK
//de1.api.radio-browser.info/json/stats

//2) get list of possible mirross
//de1.api.radio-browser.info/json/servers

//3) get list of countries:
//de1.api.radio-browser.info/json/countries

//4) get list of the stations by country code(iso)
//de1.api.radio-browser.info/json/stations/search? countrycode = de

//5) get top 10 popular stations:
//de1.api.radio-browser.info/json/stations/topvote? offset = 0 & limit = 10

public static class RadioUrl
{
    //public const string ServerInfoUrl = "https://de1.api.radio-browser.info";
    public const string ServerInfoUrl = "http://all.api.radio-browser.info";
    public const string Format = "/json";
    public const string StatsCatalog = "/stats";
    public const string ServersCatalog = "/servers";
    public const string CountriesCatalog = "/countries";
}

public partial class RadioBrowser
{
    private static readonly string[] blockedCountries = new string[] { "IR", "BY", "RU" };
    private static readonly string[] blockedStations = new string[] { "5295cf5a-a921-4556-9187-873b651a2306" };
    private static readonly string[] blockedStationNames = new string[] { "ulsamad" };
    

    private HttpClient httpClient = new HttpClient();

    public string ServerUrl { get; private set; } = string.Empty;


    public RadioBrowser()
    {
        httpClient.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/140.0.0.0 Safari/537.36");
    }

    public async Task<bool> IsServerRunning()
    {
        if (await GetServerInfo() is ServerInfo serverInfo)
        {
            return serverInfo.IsRunning();
        }

        return false;
    }

    public async Task<ServerInfo> GetServerInfo()
    {
        ServerInfo serverInfo = null;

        try
        {
            string url = string.Concat(RadioUrl.ServerInfoUrl, RadioUrl.Format, RadioUrl.StatsCatalog);
            string data = await httpClient.GetStringAsync(url);
            serverInfo = JsonHelper.Deserialize<ServerInfo>(data);
        }
        catch (HttpRequestException re)
        {
            Debug.WriteLine("HttpRequestException: " + re.Message);
        }
        catch (Exception ex)
        {
            Debug.WriteLine("Exception: " + ex.Message);
        }

        return serverInfo;
    }

    public async Task UpdateServerUrl()
    {
        try
        {
            string url = string.Concat(RadioUrl.ServerInfoUrl, RadioUrl.Format, RadioUrl.ServersCatalog);
            string data = await httpClient.GetStringAsync(url);
            List<MirrorInfo> mirrors = NetworkProgCS_DZ_09_EXA.Utility.JsonHelper.Deserialize<List<MirrorInfo>>(data);
            // !!!
            // IEqualityComparer (not only dy name but also by ip address type
            // mirrors.Distinct()
            // OR
            // use Regex c# to detect real IPv4

            ServerUrl = mirrors.Any() ? string.Concat("https://", mirrors[0].Name) : string.Empty;
        }
        catch (HttpRequestException re)
        {
            Debug.WriteLine("HttpRequestException: " + re.Message);
        }
        catch (Exception ex)
        {
            Debug.WriteLine("Exception: " + ex.Message);
        }
    }

    public async Task<List<CountryInfo>> GetCountries()
    {
        List<CountryInfo> countries = new();

        try
        {
            string url = string.Concat(ServerUrl, RadioUrl.Format, RadioUrl.CountriesCatalog);
            string data = await httpClient.GetStringAsync(url);
            countries = NetworkProgCS_DZ_09_EXA.Utility.JsonHelper.Deserialize<List<CountryInfo>>(data);
            countries = FilterBlockedCountries(countries);
        }
        catch (HttpRequestException re)
        {
            Debug.WriteLine("HttpRequestException: " + re.Message);
        }
        catch (Exception ex)
        {
            Debug.WriteLine("Exception: " + ex.Message);
        }

        return countries;
    }

    private List<CountryInfo> FilterBlockedCountries(List<CountryInfo> countries)
    {
        return countries.Where(c => !blockedCountries.Any(bc => string.Equals(c.CountryCode, bc, StringComparison.OrdinalIgnoreCase))).ToList();
    }

    // https://de1.api.radio-browser.info/json/stations/search?countrycode=de&offset=0&limit=10
    public async Task<List<StationInfo>> GetStations(string countryCode, int offset = 0, int limit = 10, string genre = "")
    {
        List<StationInfo> stations = new();

        try
        {
            string urlBase = string.Concat(ServerUrl, RadioUrl.Format, "/stations/search?");
            string url = urlBase + $"countrycode={Uri.EscapeDataString(countryCode.ToLower())}&offset={offset}&limit={limit}";
            if (!string.IsNullOrWhiteSpace(genre))
                url += "&tag=" + Uri.EscapeDataString(genre.Trim());
            
            string data = await httpClient.GetStringAsync(url);
            stations = NetworkProgCS_DZ_09_EXA.Utility.JsonHelper.Deserialize<List<StationInfo>>(data);
            stations = FilterBlockedStationsByName(stations);
            stations = stations.Where(s => Guid.TryParse(s.Stationuuid, out _))
                .DistinctBy(s => s.Stationuuid, StringComparer.OrdinalIgnoreCase).ToList();
        }
        catch (HttpRequestException re)
        {
            Debug.WriteLine("HttpRequestException: " + re.Message);
        }
        catch (Exception ex)
        {
            Debug.WriteLine("Exception: " + ex.Message);
        }

        return stations;
    }

    private List<StationInfo> FilterBlockedStationsById(List<StationInfo> stations)
    {
        return stations.Where(s => !blockedStations.Any(bs => string.Equals(s.Stationuuid, bs, StringComparison.OrdinalIgnoreCase))).ToList();
    }

    private List<StationInfo> FilterBlockedStationsByName(List<StationInfo> stations)
    {
        return stations.Where(s => !blockedStationNames.Any(bs => !string.IsNullOrEmpty(s.Name) && s.Name.Contains(bs))).ToList();
    }

}
