using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GitLab1
{
    public class EnemyIcon
    {
        public string FileName { get; set; }
        public string FullPath { get; set; }

        public EnemyIcon() { }

        public EnemyIcon(string fullPath)
        {
            FullPath = fullPath;
            FileName = Path.GetFileName(fullPath);
        }
    }
}
