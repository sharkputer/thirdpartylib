using IctSkCommon;
using IctSkCommon.Utils;
using LGElectronicsBeconServer.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LGElectronicsBeconServer
{
    public class GlobalVariable
    {
        #region [ Singleton ]

        private static GlobalVariable _Instance;
        private static readonly object locker = new object();

        public static GlobalVariable Instance()
        {
            lock (locker)
            {
                if (_Instance == null)
                    _Instance = new GlobalVariable();

                return _Instance;
            }
        }
        #endregion

        #region [ Public Prop ]

        public DatabaseInfo DBInfo { get; set; }

        public TimeSpan DataRecvInterval { get; set; }
        public TimeSpan DBUploadInterval { get; set; }

        public ObservableCollection<SiteInfo> Sites { get; set; } = new ObservableCollection<SiteInfo>();

        // 비콘 연계 정보
        public string LG_User_ID { get; set; }
        public string LG_User_PWD { get; set; }
        public string LG_StationID { get; set; }

        #endregion

        #region [ Public Func ]

        public void Init()
        {
            DBInfo = new DatabaseInfo();
            DBInfo.LoadDBInfo();

            LoadSystemInfo();
            LoadSiteInfo();
        }

        public void Deinit()
        {

        }

        public void LoadSystemInfo()
        {
            int timesec_recv = int.Parse((AppConfiguration.GetAppConfig("DataRecvIntervalSec") == null ? "10" : AppConfiguration.GetAppConfig("DataRecvIntervalSec")));
            DataRecvInterval = new TimeSpan(0, 0, timesec_recv);
            int timesec_upload = int.Parse((AppConfiguration.GetAppConfig("DataUploadIntervalSec") == null ? "30" : AppConfiguration.GetAppConfig("DataUploadIntervalSec")));
            DBUploadInterval = new TimeSpan(0, 0, timesec_upload);

            LG_User_ID = (AppConfiguration.GetAppConfig("LG_Becon_ID") == null ? "" : AppConfiguration.GetAppConfig("LG_Becon_ID"));
            LG_User_PWD = (AppConfiguration.GetAppConfig("LG_Becon_PW") == null ? "" : AppConfiguration.GetAppConfig("LG_Becon_PW"));
            LG_StationID = (AppConfiguration.GetAppConfig("LG_Becon_StationID") == null ? "" : AppConfiguration.GetAppConfig("LG_Becon_StationID"));
        }

        public void LoadSiteInfo()
        {
            String strQuery = $"SELECT * FROM sst_shelter_info;";

            try
            {
                DatabaseInfo.SqlData sqldata = DBInfo.ExcuteQuery(strQuery);

                if (sqldata.Data == null)
                {
                    throw new Exception("데이터 없음");
                }

                for (int i = 0; i < sqldata.RowCount; i++)
                {
                    SiteInfo Site = new SiteInfo();
                    Site.SiteCD = sqldata.Data["SHELTER_CD"][i];
                    Site.Name = sqldata.Data["SHELTER_NAME"][i];
                    Site.Id = sqldata.Data["SHELTER_LINK"][i];

                    string point_path = $@"PointData\{Site.Id}.xml";
                    Site.Points = PointInfo.GetPointsFromXml(point_path);

                    Sites.Add(Site);
                }
            }
            catch (Exception ex)
            {
                LogFile.WriteLog($"LoadSiteInfo Error\n(Msg)\n{ex.Message}\n(StackTrace)\n{ex.StackTrace}");
                return;
            }
        }

        #endregion

        #region [ Public Func Util ]

        public PointInfo GetPointInfoFromPth(string pointPath)
        {
            PointInfo Point = null;

            foreach (SiteInfo site in Sites)
            {
                foreach (PointInfo point in site.Points)
                {
                    if (point.Path == pointPath)
                    {
                        site.LastPointsDataRecv = DateTime.Now;
                        return point;
                    }
                }
            }

            return Point;
        }

        public void InsertPointValues()
        {
            string status_query = "";
            string trouble_query = "";
            DateTime DtNow = DateTime.Now;

            try
            {
                foreach (SiteInfo Site in Sites)
                {
                    if (Site.IsConnectError &&
                        (Site.IsConnectError != Site.LastConnectErrorValue))
                    {
                        trouble_query += $"\n('{DtNow.ToString("yyyyMMddHHmmssf")}_{Site.SiteCD}_1', '{Site.SiteCD}', '1', '네트워크 장애', '{DtNow.ToString("yyyy-MM-dd HH:mm:ss")}'), ";
                    }
                    else
                    {
                        if (Site.IsWattError &&
                            (Site.IsWattError != Site.LastWattError))
                        {
                            trouble_query += $"\n('{DtNow.ToString("yyyyMMddHHmmssf")}_{Site.SiteCD}_2', '{Site.SiteCD}', '2', '한전_수전 유효전력 값 : 0', '{DtNow.ToString("yyyy-MM-dd HH:mm:ss")}'), ";
                        }

                        if (Site.IsACError &&
                            (Site.IsACError != Site.LastACError)) 
                        {
                            trouble_query += $"\n('{DtNow.ToString("yyyyMMddHHmmssf")}_{Site.SiteCD}_3', '{Site.SiteCD}', '3', '에러코드 : {Site.AC_ErrorCode}, 에러내용 : {ConvertErrorCodeToMessage(Site.AC_ErrorCode)}', '{DtNow.ToString("yyyy-MM-dd HH:mm:ss")}'), ";
                        }

                        if (Site.IsAirCleanerError &&
                            (Site.IsAirCleanerError != Site.LastAirCleanerError))
                        {
                            trouble_query += $"\n('{DtNow.ToString("yyyyMMddHHmmssf")}_{Site.SiteCD}_4', '{Site.SiteCD}', '4', '공기청정기 장애', '{DtNow.ToString("yyyy-MM-dd HH:mm:ss")}'), ";
                        }
                    }

                    Site.LastConnectErrorValue = Site.IsConnectError;
                    Site.LastWattError = Site.IsWattError;
                    Site.LastACError = Site.IsACError;
                    Site.LastAirCleanerError = Site.IsAirCleanerError;

                    if (!Site.IsConnectError)
                    {
                        status_query += $"\n('{DtNow.ToString("yyyyMMddHHmmssf")}_{Site.SiteCD}', " +
                            $"'{Site.SiteCD}', " +
                            $"'{ConvertYN(Site.AC_RunState)}', " +
                            $"'{Site.AC_ErrorCode}', " +
                            $"'{Site.AC_SetTemp}', " +
                            $"'{Site.Site_CurrentTemp}', " +
                            $"'{ConvertYN(Site.AC_LockState)}', " +
                            $"'{Site.AC_RunCode}', " +
                            $"'{Site.AC_RunPower}', " +
                            $"'{ConvertYN(Site.AutoDoor)}', " +
                            $"'N', " +
                            $"'{ConvertYN(Site.TIC)}', " +
                            $"'{ConvertYN(Site.OutDoorButton)}', " +
                            $"'{Site.Watt}', " +
                            $"'{Site.WattHour}', " +
                            $"'N', " +
                            $"'N', " +
                            $"'{ConvertYN(Site.AirCleaner)}', " +
                            $"'N', " +
                            $"'{DtNow.ToString("yyyy-MM-dd HH:mm:ss")}'), ";
                    }
                }

                if (trouble_query != "")
                {
                    trouble_query = $"INSERT INTO sst_shelter_trouble VALUES \n{trouble_query.Substring(0, trouble_query.Length -2)}";

                    if (!DBInfo.ExcuteNonQuery(trouble_query))
                    {
                        throw new Exception($"trouble_query : {trouble_query}");
                    }
                }

                if (status_query != "")
                {
                    status_query = $"INSERT INTO sst_shelter_status VALUES \n{status_query.Substring(0, status_query.Length - 2)}";

                    if (!DBInfo.ExcuteNonQuery(status_query))
                    {
                        throw new Exception($"status_query : {status_query}");
                    }
                }
            }
            catch(Exception ex)
            {
                LogFile.WriteLog($"InsertPointValues Error\n(Msg)\n{ex.Message}\n(StackTrace)\n{ex.StackTrace}");
                return;
            }
        }

        public static string ConvertYN(string val)
        {
            return ((val == "1") || (val == "On")) ? "Y" : "N";
        }

        public static string ConvertErrorCodeToMessage(string errorcode)
        {
            int ecode = -1;
            try
            {
                ecode = int.Parse(errorcode);
            }
            catch
            {
                ecode = -1;
            }
            string msg = "등록되지 않은 에러코드";

            switch(ecode)
            {
                case 21:
                    {
                        msg = "DC Peak 에러 (IPM Fault)";
                        break;
                    }
                case 22:
                    {
                        msg = "CT 전류 이상 에러 (입력 과전류)";
                        break;
                    }
                case 23:
                    {
                        msg = "DC Link High/Low (DC 고/저전압)";
                        break;
                    }
                case 24:
                    {
                        msg = "저압스위치 에러";
                        break;
                    }
                case 26:
                    {
                        msg = "DC Comp 위치감지 에러";
                        break;
                    }
                case 27:
                    {
                        msg = "PSC/PFC 과전류 에러";
                        break;
                    }
                case 29:
                    {
                        msg = "Comp 상 과전류 에러";
                        break;
                    }
                case 32:
                    {
                        msg = "D-Pipe 과열 에러 (INV Comp)";
                        break;
                    }
                case 35:
                    {
                        msg = "저압 과다 하강 에러";
                        break;
                    }
                case 38:
                    {
                        msg = "냉매 누설 감지 에러";
                        break;
                    }
                case 41:
                    {
                        msg = "D-Pipe 센서 에러 (INV Comp)";
                        break;
                    }
                case 43:
                    {
                        msg = "압력센서 에러";
                        break;
                    }
                case 44:
                    {
                        msg = "실외 온도 센서 에러";
                        break;
                    }
                case 45:
                    {
                        msg = "실외 중간배관 온도 센서 에러";
                        break;
                    }
                case 46:
                    {
                        msg = "Comp 흡입 온도 센서 에러";
                        break;
                    }
                case 48:
                    {
                        msg = "실외 출구 배관 온도 센서 에러";
                        break;
                    }
                case 51:
                    {
                        msg = "과접속 에러";
                        break;
                    }
                case 52:
                    {
                        msg = "인버터 <=> 메인 통신에러";
                        break;
                    }
                case 53:
                    {
                        msg = "실외기 <=> 실내기 통신 에러";
                        break;
                    }
                case 54:
                    {
                        msg = "입력전원 오결선 감지 에러";
                        break;
                    }
                case 60:
                    {
                        msg = "EEPROM Check sum 에러";
                        break;
                    }
                case 61:
                    {
                        msg = "고압(응축기) 상승 이상 에러";
                        break;
                    }
                case 62:
                    {
                        msg = "방열판(Heatsink) 과열 에러";
                        break;
                    }
                case 65:
                    {
                        msg = "방열판(Heatsink) 센서 에러";
                        break;
                    }
                case 67:
                    {
                        msg = "실외 BLDC Fan Lock 에러";
                        break;
                    }
                case 92:
                    {
                        msg = "시운전 미실시 에러";
                        break;
                    }
            }

            return msg;
        }

        #endregion

        public GlobalVariable()
        {

        }

    }
}
