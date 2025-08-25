using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using WpfApp1.Directory.Data;

namespace WpfApp1
{
    public class DirStructure
    {
        public static List<DirItem> GetLogicalDrives()
        {
            return System.IO.Directory.GetLogicalDrives().Select(drive => new DirItem()
            {
                FullPath = drive,
                type = DirItemType.Drive
            }).ToList();
        }

        public static List<DirItem> GetDirectoryContent(string fullPath)
        {

            var items = new List<DirItem>();

            try
            {
                var dirs = System.IO.Directory.GetDirectories(fullPath);

                if (dirs.Length > 0)
                    items.AddRange(dirs.Select(dir => new DirItem {FullPath = dir, type = DirItemType.Folder}));
            }
            catch { }

            try
            {
                var files = System.IO.Directory.GetFiles(fullPath);

                if (files.Length > 0)
                    items.AddRange(files.Select(file => new DirItem {FullPath = file, type = DirItemType.Folder}));
            }
            catch { }

            return items;
        }

        public static string GetFolderFileName(string path)
        {
            if (string.IsNullOrEmpty(path))
                return string.Empty;

            var norPAth = path.Replace('/', '\\');
            var lastIndex = norPAth.LastIndexOf('\\');

            if (lastIndex <= 0)
                return path;

            return path.Substring(lastIndex + 1);
        }
    }
}
