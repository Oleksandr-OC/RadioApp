using System.Text.Json;

namespace NetworkProgCS_DZ_09_EXA
{
    internal static class StationStorage
    {
        private static readonly string folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "App_511_Radio");

        public static List<string> Load(string fileName)
        {
            string path = Path.Combine(folder, fileName);
            try
            {
                if (!File.Exists(path))
                    return new List<string>();

                List<string> ids = JsonSerializer.Deserialize<List<string>>(File.ReadAllText(path)) ?? new();
                return ids.Where(id => Guid.TryParse(id, out _))
                    .Select(id => Guid.Parse(id).ToString()).Distinct().ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load " + fileName + ": " + ex.Message);
                return new List<string>();
            }
        }

        public static void Save(string fileName, List<string> ids)
        {
            Directory.CreateDirectory(folder);
            string path = Path.Combine(folder, fileName);
            string json = JsonSerializer.Serialize(ids, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(path + ".tmp", json);
            File.Move(path + ".tmp", path, true);
        }
    }
}
