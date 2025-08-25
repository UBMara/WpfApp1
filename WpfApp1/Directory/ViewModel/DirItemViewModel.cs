using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using WpfApp1.Directory.Data;

namespace WpfApp1
{
    public class DirItemViewModel : BaseViewModel
    {
        public DirItemType type { get; set; }
        public string FullPath { get; set; }
        public string Name { get { return type == DirItemType.Drive ? FullPath : DirStructure.GetFolderFileName(FullPath); } }

        public ObservableCollection<DirItemViewModel> Children { get; set; }

        public ICommand ExpandCommand { get; set; } 

        public bool CanExpend { get { return this.type != DirItemType.File; } }

        public DirItemViewModel(string fullPath, DirItemType type)
        {
            this.ExpandCommand = new RelayCommand(Expand);

            this.FullPath = fullPath;
            this.type = type;

            this.Collapse();
        }

        public bool IsExpanded
        {
            get { return this.Children?.Count(f => f != null) > 0; }
            set
            {
                if (value == true)
                    Expand();
                else
                    this.Collapse();
            }
        }

        private void Collapse()
        {
            this.Children = new ObservableCollection<DirItemViewModel>();

            if(this.type != DirItemType.File)
                this.Children.Add(null);
        }

        private void Expand()
        {
            if (this.type == DirItemType.File)
                return;

            var children = DirStructure.GetDirectoryContent(this.FullPath);
            this.Children = new ObservableCollection<DirItemViewModel>(children.Select(content => new DirItemViewModel(content.FullPath, content.type)));
        }
    }
}
