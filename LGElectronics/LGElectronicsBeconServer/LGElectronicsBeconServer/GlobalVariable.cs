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
            int timesec = int.Parse((AppConfiguration.GetAppConfig("DataRecvIntervalSec") == null ? "" : AppConfiguration.GetAppConfig("DataRecvIntervalSec")));
            DataRecvInterval = new TimeSpan(0, 0, timesec);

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
                    if (Site.IsConnectError)
                    {
                        trouble_query += $"\n('{DtNow.ToString("yyyyMMddHHmmssf")}_{Site.SiteCD}_3', '{Site.SiteCD}', '3', '전체 NULL 값', '{DtNow.ToString("yyyy-MM-dd HH:mm:ss")}'), ";
                    }
                    else
                    {
                        if (Site.IsACError)
                        {
                            trouble_query += $"\n('{DtNow.ToString("yyyyMMddHHmmssf")}_{Site.SiteCD}_1', '{Site.SiteCD}', '1', '에러코드 : {Site.AC_ErrorCode}', '{DtNow.ToString("yyyy-MM-dd HH:mm:ss")}'), ";
                        }

                        if (Site.IsWattError)
                        {
                            trouble_query += $"\n('{DtNow.ToString("yyyyMMddHHmmssf")}_{Site.SiteCD}_2', '{Site.SiteCD}', '2', '한전_수전 유효전력 값 : 0', '{DtNow.ToString("yyyy-MM-dd HH:mm:ss")}'), ";
                        }
                    }

                    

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

        #endregion

        public GlobalVariable()
        {

        }

    }
}
