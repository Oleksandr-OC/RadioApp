using NetworkProgCS_DZ_09_EXA.RadioBrowserLibrary;

namespace NetworkProgCS_DZ_09_EXA
{
    internal static class StationFilter
    {
        public static List<StationInfo> ByGenre(List<StationInfo> stations, string genre)
        {
            if (string.IsNullOrWhiteSpace(genre))
                return stations;


            return stations.Where(station => (station.Tags ?? string.Empty)
                .Contains(genre.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();
        }
    }
}
