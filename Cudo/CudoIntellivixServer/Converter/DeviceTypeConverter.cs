using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace CudoIntellivixServer.Converter
{
    public class DeviceTypeConverter : IValueConverter
    {
        public object Convert(object value, System.Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            string str = (string)value;

            string ret = GlobalVariable.Instance().DevTypeCodes.FirstOrDefault(x => x.Key == str).Value;

            if (ret == null)
                return "";

            return ret;
        }

        public object ConvertBack(object value, System.Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            return null;
        }
    }
}
