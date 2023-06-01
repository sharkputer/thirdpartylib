using CudoIntellivixServer.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace CudoIntellivixServer.Converter
{
    public class EventTypeConverter : IValueConverter
    {
        public object Convert(object value, System.Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            switch ((EventAction)value)
            {
                case EventAction.InsertDB:
                    return "유동인구(DB Insert)";

                case EventAction.SendLed_Local:
                    return "전광판 전송(로컬타입)";
                case EventAction.SendLed_Server:
                    return "전광판 전송(서버타입)";
                case EventAction.SendEmergencyBell:
                    return "비상벨 서버로 전송 (이벤트형)";
                case EventAction.SendEmergencyBellSchedule:
                    return "비상벨 서버로 전송 (스케쥴형)";
                case EventAction.SendLed_RealTime:
                    return "전광판 전송(실시간)";
                default:
                    return "정의되지않은동작";
            }
        }

        public object ConvertBack(object value, System.Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            return null;
        }
    }
}
