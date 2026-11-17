using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GitLab1
{
    public class EnemyTemplate
    {
        public string Name { get; set; } = "Новый противник";
        public int BaseHealth { get; set; } = 100;
        public double HealthModifier { get; set; } = 1.0;
        public int BaseGold { get; set; } = 10;
        public double GoldModifier { get; set; } = 1.0;
        public double SpawnChance { get; set; } = 0.5; // 0..1
        public string IconFileName { get; set; } = "";
        public string IconFullPath { get; set; } = "";

        // Удобно для ListBox
        public override string ToString() => Name;

        // Восстановление иконки
        public EnemyIcon GetIcon() => new EnemyIcon { FileName = IconFileName, FullPath = IconFullPath };

        public void SetIcon(EnemyIcon icon)
        {
            IconFileName = icon?.FileName ?? "";
            IconFullPath = icon?.FullPath ?? "";
        }
    }
}
