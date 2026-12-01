namespace NetworkProgCS_DZ_09_EXA
{
    internal class RecentStations
    {
        private List<string> ids = StationStorage.Load("last10.json").Take(10).ToList();

        public List<string> GetIds() => new List<string>(ids);

        public void Add(string stationId)
        {
            if (!Guid.TryParse(stationId, out Guid uuid))
                return;

            string id = uuid.ToString();
            ids.Remove(id);
            ids.Insert(0, id);
            if (ids.Count > 10)
                ids.RemoveAt(10);


            try
            {
                StationStorage.Save("last10.json", ids);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not save recent stations: " + ex.Message);
            }
        }
    }
}
