using CudoIntellivixServer.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace CudoIntellivixServer.Converter
{
    public class CudoEventTypeConverter : IValueConverter
    {
        public object Convert(object value, System.Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            switch((CudoEventType)value)
            {
                case CudoEventType.Loitering:
                    return "배회";
                case CudoEventType.PassThrough:
                    return "경로 통과";
                case CudoEventType.MoveDirection:
                    return "방향성 이동";
                case CudoEventType.Entrance:
                    return "진입";
                case CudoEventType.Exit:
                    return "진출";
                case CudoEventType.Stop:
                    return "멈춤";
                case CudoEventType.ThrowAway:
                    return "버려짐";
                case CudoEventType.CrossingLine:
                    return "경계션 통과";
                case CudoEventType.Smoke:
                    return "연기";
                case CudoEventType.Fire:
                    return "불꽃";
                case CudoEventType.FallDown:
                    return "쓰러짐";
                case CudoEventType.Grouping:
                    return "군집";
                case CudoEventType.Violence:
                    return "폭력";
                case CudoEventType.Multi_Through:
                    return "멀티 경계선 통과";
                case CudoEventType.VehicleAccidet:
                    return "차량 사고";
                case CudoEventType.VehicleStop:
                    return "차량 멈춤";
                case CudoEventType.TrafficJam:
                    return "교통 정체";
                case CudoEventType.ChangeColor:
                    return "색상 변화";
                case CudoEventType.VehicleParking:
                    return "차량 주차";
                case CudoEventType.Remove:
                    return "제거됨";
                case CudoEventType.DangerLevel:
                    return "위험수위";
                case CudoEventType.RegionColor:
                    return "영역색상";
                case CudoEventType.Visit:
                    return "체류";
                case CudoEventType.OutOfPeople:
                    return "체류-초과인원";
                case CudoEventType.OutOfTime:
                    return "체류-시간초과";
                case CudoEventType.Visit_OnePeople:
                    return "체류-단독인원체류";
                case CudoEventType.NonMask:
                    return "마스크 미착용";
                default:
                    return "정의되지않은이벤트";
            }
        }

        public object ConvertBack(object value, System.Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            return null;
        }
    }
}
