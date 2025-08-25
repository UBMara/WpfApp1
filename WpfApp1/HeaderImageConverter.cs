using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Media.Imaging;
using WpfApp1.Directory;
using WpfApp1.Directory.Data;

namespace WpfApp1
{
    [ValueConversion(typeof(DirItemType), typeof(BitmapImage))]
    public class HeaderImageConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var image = "Images/file.png";

            switch ((DirItemType)value)
            {
                case  DirItemType.Drive: 
                    image = "Images/drive.png";
                    break;
                case DirItemType.Folder:
                    image = "Images/folder-closed.png";
                    break;
            }

            return new BitmapImage(new Uri($"pack://application:,,,/{image}"));
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
