using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfApp1.Directory;
using WpfApp1.Directory.Data;

namespace WpfApp1
{
    public class DirItem
    {
        public DirItemType type { get; set; }
        public string Name { get { return type == DirItemType.Drive ? FullPath : DirStructure.GetFolderFileName(FullPath); } }
        public string FullPath { get; set; }
    }
}
