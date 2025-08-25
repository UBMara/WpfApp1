using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfApp1.Directory.Data;

namespace WpfApp1
{
    public class DirStructViewModel : BaseViewModel
    {
        public ObservableCollection<DirItemViewModel> Items { get; set; }

        public DirStructViewModel()
        {
            var drives = DirStructure.GetLogicalDrives();
            this.Items = new ObservableCollection<DirItemViewModel>(drives.Select(drive => new DirItemViewModel(drive.FullPath, DirItemType.Drive)));
        }
    }
}
