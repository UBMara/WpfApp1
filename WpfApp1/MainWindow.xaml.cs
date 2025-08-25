using System.IO;
using System.Windows;
using System.Windows.Controls;
using WpfApp1.Directory;

namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            DataContext = new DirStructViewModel();
        }
    }
}