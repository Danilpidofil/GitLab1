using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace GitLab1
{
    public class EnemyTemplateList
    {
        private readonly List<EnemyTemplate> enemies = new List<EnemyTemplate>();

        public IReadOnlyList<EnemyTemplate> Enemies => enemies;

        public void Add(EnemyTemplate enemy)
        {
            if (enemy == null) throw new ArgumentNullException(nameof(enemy));
            enemies.Add(enemy);
        }

        public bool Remove(EnemyTemplate enemy) => enemies.Remove(enemy);

        public EnemyTemplate GetEnemyByIndex(int index)
        {
            if (index < 0 || index >= enemies.Count) return null;
            return enemies[index];
        }

        public EnemyTemplate GetEnemyByName(string name) =>
            enemies.FirstOrDefault(e => string.Equals(e.Name, name, StringComparison.OrdinalIgnoreCase));

        public int Count => enemies.Count;

        public void Clear() => enemies.Clear();

        public void SaveToJson(string path)
        {
            var json = JsonConvert.SerializeObject(enemies, Formatting.Indented);
            File.WriteAllText(path, json);
        }

        public void LoadFromJson(string path)
        {
            if (!File.Exists(path))
                throw new FileNotFoundException("Файл не найден", path);

            var json = File.ReadAllText(path);
            var loaded = JsonConvert.DeserializeObject<List<EnemyTemplate>>(json);
            if (loaded == null) return;

            enemies.Clear();
            enemies.AddRange(loaded);
        }
    }
}
