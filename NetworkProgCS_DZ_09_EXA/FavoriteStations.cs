    namespace NetworkProgCS_DZ_09_EXA
{
    public class FavoriteStations
    {
        private List<string> ids = StationStorage.Load("favorites.json");

        public List<string> GetIds() => new List<string>(ids);


        public bool Contains(string stationId)
        {
            return Guid.TryParse(stationId, out Guid uuid) && ids.Contains(uuid.ToString());
        }



        public bool SetFavorite(string stationId, bool favorite)
        {
            if (!Guid.TryParse(stationId, out Guid uuid))
                return false;

            string id = uuid.ToString();
            List<string> updated = new List<string>(ids);
            updated.Remove(id);
            if (favorite)
                updated.Add(id);

            try
            {
                StationStorage.Save("favorites.json", updated);
                ids = updated;
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not save favorites: " + ex.Message);
                return false;
            }
        }
    }
}
