using CudoIntellivixServer.Model;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IctSkUtils.Utils;
using log4net;
using IctSkUtils;
using IctSkCommon;
using System.IO;
using CudoIntellivixLib.Web;
using System.Net;
using IctSkCommon.Utils;

namespace CudoIntellivixServer
{
    public class GlobalVariable
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(GlobalVariable));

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

        #region [ Field ]
        public DatabaseInfo DBInfo { set; get; }

        private ObservableCollection<IntellivixServerInfo> _IntellivixServers;
        public ObservableCollection<IntellivixServerInfo> IntellivixServers
        {
            get { return (this._IntellivixServers) ?? (this._IntellivixServers = new ObservableCollection<IntellivixServerInfo>()); }
        }

        private ObservableCollection<SiteInfo> _Sites;
        public ObservableCollection<SiteInfo> Sites
        {
            get { return (this._Sites) ?? (this._Sites = new ObservableCollection<SiteInfo>()); }
        }

        private ObservableCollection<ClientInfo> _Clients;
        public ObservableCollection<ClientInfo> Clients
        {
            get { return (this._Clients) ?? (this._Clients = new ObservableCollection<ClientInfo>()); }
        }

        public string SiteTypeCode { set; get; }
        public string ServerTypeCode { set; get; }

        public int WebServerPort { set; get; }

        public int CheckInterval { set; get; }

        public string LEDServerIP { set; get; }

        public string LEDServerPort { set; get; }

        // 쿠도-비상벨 연계
        public string EmergencyBellServerIP { set; get; }
        public string EmergencyBellServerPort { set; get; }
        public string EmergencyBellServerCode { set; get; }

        // 사이트 타입 코드
        public Dictionary<string, string> SiteTypeCodes = new Dictionary<string, string>();

        // 장비 제조사 타입 코드
        public Dictionary<string, string> DevMakers = new Dictionary<string, string>();

        // 장치 타입 코드
        public Dictionary<string, string> DevTypeCodes = new Dictionary<string, string>();

        // Rule 정보 저장 폴더
        public string RuleSettingDir { set; get; }

        // Program Type Code 
        public string ProgramTypeCode { set; get; }

        // 은평 쿠도 연계 이미지 서버
        public string EPImageServerURL { get; set; }

        #endregion

        public GlobalVariable()
        {

        }

        public void Init()
        {
            log.Debug("지능형연계모듈(CudoIntellivix Server) 프로그램을 시작합니다.");

            DBInfo = new DatabaseInfo();
            DBInfo.LoadDBInfo();

            LoadSettingValue();

            LoadIntellivixServerInfo();
                                   
            if (ProgramTypeCode == "EPSS")
            {
                LoadShelterSystemInfo();
                LoadShelterInfo();
            }
            else
            {
                LoadSiteInfo();
                LoadSiteTypeCode();
                LoadDevMakers();
                LoadDevTypeCode();
            }

            LoadInitWebServerInfo();

            ConnectAllIntellivixServer();
        }

        public void DeInit()
        {
            DisconnectAllIntellivixServer();
        }

        public void LoadShelterSystemInfo()
        {
            EPImageServerURL = (AppConfiguration.GetAppConfig("EPImageServerURL") == null ? "" : AppConfiguration.GetAppConfig("EPImageServerURL"));

            String tmp = (AppConfiguration.GetAppConfig("CheckInterval") == null ? "5" : AppConfiguration.GetAppConfig("CheckInterval"));
            CheckInterval = Convert.ToInt32(tmp);
        }

        public void LoadSettingValue()
        {
            ProgramTypeCode = (AppConfiguration.GetAppConfig("ProgramTypeCode") == null ? "Normal" : AppConfiguration.GetAppConfig("ProgramTypeCode"));

            RuleSettingDir = AppDomain.CurrentDomain.BaseDirectory + @"rules\";

            if (Directory.Exists(RuleSettingDir) == false)
                Directory.CreateDirectory(RuleSettingDir);

            String tmp = (AppConfiguration.GetAppConfig("CheckInterval") == null ? "5" : AppConfiguration.GetAppConfig("CheckInterval"));
            CheckInterval = Convert.ToInt32(tmp);

            SiteTypeCode = (AppConfiguration.GetAppConfig("SiteTypeCode") == null ? "01,03,07" : AppConfiguration.GetAppConfig("SiteTypeCode"));
            ServerTypeCode = (AppConfiguration.GetAppConfig("ServerTypeCode") == null ? "" : AppConfiguration.GetAppConfig("ServerTypeCode"));

            LEDServerIP = (AppConfiguration.GetAppConfig("LED_Server_IP") == null ? "127.0.0.1" : AppConfiguration.GetAppConfig("LED_Server_IP"));
            LEDServerPort = (AppConfiguration.GetAppConfig("LED_Server_Port") == null ? "4574" : AppConfiguration.GetAppConfig("LED_Server_Port"));

            EmergencyBellServerIP = (AppConfiguration.GetAppConfig("EmergencyBell_Server_IP") == null ? "127.0.0.1" : AppConfiguration.GetAppConfig("EmergencyBell_Server_IP"));
            EmergencyBellServerPort = (AppConfiguration.GetAppConfig("EmergencyBell_Server_Port") == null ? "4574" : AppConfiguration.GetAppConfig("EmergencyBell_Server_Port"));

        }

        public void SaveSettingValue()
        {
            AppConfiguration.SetAppConfig("CheckInterval", CheckInterval.ToString());

            AppConfiguration.SetAppConfig("SiteTypeCode", SiteTypeCode);
            AppConfiguration.SetAppConfig("ServerTypeCode", ServerTypeCode);

            AppConfiguration.SetAppConfig("LED_Server_IP", LEDServerIP);
            AppConfiguration.SetAppConfig("LED_Server_Port", LEDServerPort);

            AppConfiguration.SetAppConfig("EmergencyBell_Server_IP", EmergencyBellServerIP);
            AppConfiguration.SetAppConfig("EmergencyBell_Server_Port", EmergencyBellServerPort);

        }

        public void LoadInitWebServerInfo()
        {
            WebServerPort = (AppConfiguration.GetAppConfig("WebPort") == null ? 8080 : AppConfiguration.GetAppConfig("WebPort").ToInt());
        }

        public void ConnectAllIntellivixServer()
        {
            foreach (IntellivixServerInfo i in IntellivixServers)
            {
                i.ConnectServer();
            }
        }

        public void DisconnectAllIntellivixServer()
        {
            foreach (IntellivixServerInfo i in IntellivixServers)
            {
                i.DisconnectServer();
            }
        }

        #region [ Load Data ]

        public void LoadIntellivixServerInfo()
        {
            //=======================================================================
            // [2022-09-27, By Pointor] - 은평구청 (스마트 쉼터 연계로 인한 수정)
            // ServerTypeCode == "" 이면 설정파일에서 읽어 옴
            //=======================================================================
            if (string.IsNullOrEmpty(ServerTypeCode))
            {
                LoadIntellivixServerInfoFromSettingFile();
            }
            else
            {
                LoadIntellivixServerInfoFromDB();
            }
        }

        public void LoadIntellivixServerInfoFromSettingFile()
        {
            IntellivixServerInfo server = new IntellivixServerInfo();
            server.IP = (AppConfiguration.GetAppConfig("Intellivix_IP") == null ? "127.0.0.1" : AppConfiguration.GetAppConfig("Intellivix_IP"));
            server.Port = (AppConfiguration.GetAppConfig("Intellivix_Port") == null ? 7681 : AppConfiguration.GetAppConfig("Intellivix_Port").ToInt());
            server.UserID = (AppConfiguration.GetAppConfig("Intellivix_Id") == null ? "intellivix" : AppConfiguration.GetAppConfig("Intellivix_Id"));
            server.UserPwd = (AppConfiguration.GetAppConfig("Intellivix_pwd") == null ? "********" : AppConfiguration.GetAppConfig("Intellivix_pwd"));
            server.Name = "지능형 영상 분석 서버";
            server.CompanyCD = "INTELLIVIX";

            IntellivixServers.Add(server);
        }

        public void LoadIntellivixServerInfoFromDB()
        {

            String strQuery = $"SELECT * FROM tb_server_info WHERE server_type_cd='{ServerTypeCode}' ";

            String strCon = GlobalVariable.Instance().DBInfo.GetConnectString();

            try
            {
                using (MySqlConnection conn = new MySqlConnection(strCon))
                {
                    conn.Open();

                    if (conn.State == System.Data.ConnectionState.Open)
                    {
                        MySqlCommand cmd = new MySqlCommand(strQuery, conn);
                        MySqlDataReader reader = cmd.ExecuteReader();

                        while (reader.Read())
                        {
                            IntellivixServerInfo server = new IntellivixServerInfo();
                            server.IP = reader["server_ip"].ToString();
                            server.Port = reader["server_port"].ToInt();
                            server.UserID = reader["server_con_id"].ToString();
                            server.UserPwd = reader["server_con_pwd"].ToString();
                            server.Name = reader["server_name"].ToString();
                            server.CompanyCD = reader["company_cd"].ToString();

                            IntellivixServers.Add(server);
                        }

                        reader.Close();

                        conn.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error($"DB exception ==> {ex.Message}");
                return;
            }
        }

        //=======================================================================
        // [2022-09-27, By Pointor] - 은평 스마트 쉘터 관련 loading
        //=======================================================================
        public void LoadShelterInfo()
        {
            String strQuery = $"SELECT * FROM sst_shelter_info"; 
            String strCon = GlobalVariable.Instance().DBInfo.GetConnectString();

            try
            {
                using (MySqlConnection conn = new MySqlConnection(strCon))
                {
                    conn.Open();

                    if (conn.State == System.Data.ConnectionState.Open)
                    {
                        MySqlCommand cmd = new MySqlCommand(strQuery, conn);
                        MySqlDataReader reader = cmd.ExecuteReader();

                        while (reader.Read())
                        {
                            String siteID = reader["SHELTER_CD"].ToString();

                            SiteInfo site = new SiteInfo(siteID);

                            site.SiteName = reader["shelter_name"].ToString();
                            site.Title = "[" + site.SiteID + "] " + site.SiteName;

                            string camIP = reader["cam1_ip"] == null ? "" : reader["cam1_ip"].ToString();
                            string camID = reader["cam1_id"] == null ? "" : reader["cam1_id"].ToString();
                            string camPwd = reader["cam1_pw"] == null ? "" : reader["cam1_pw"].ToString();

                            DeviceInfo devInfo = new DeviceInfo();
                            devInfo.IP = camIP;
                            devInfo.UserID = camID;
                            devInfo.UserPwd = camPwd;

                            devInfo.Site = site;
                            devInfo.LoadRuleInfo();

                            site.DeviceList.Add(devInfo);

                            Sites.Add(site);
                        }

                        reader.Close();

                        conn.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error($"DB exception ==> {ex.Message}");
                return;
            }
        }

        public void LoadSiteInfo()
        {
            String strQuery = $"SELECT * FROM tb_site_info AS s, tb_site_type_cd AS c WHERE s.SITE_TYPE_CD = c.SITE_TYPE_CD ";

            if (SiteTypeCode == "")
                strQuery += $"AND (c.site_type_cd='01' OR c.site_type_cd='07' OR c.site_type_cd='03')"; // default
            else
            {
                string[] codes = SiteTypeCode.Split(new char[] { ',' });

                string strWhere = "";
                int i = 0;

                foreach(string c in codes)
                {
                    if (i > 0)
                        strWhere += " OR ";
                    strWhere += $"c.site_type_cd='{c.Trim()}'";
                    i++;
                }

                if (strWhere != "")
                    strQuery += $"AND ({strWhere})"; // 특정 사이트 코드 로딩시
            }

            String strCon = GlobalVariable.Instance().DBInfo.GetConnectString();

            try
            {
                using (MySqlConnection conn = new MySqlConnection(strCon))
                {
                    conn.Open();

                    if (conn.State == System.Data.ConnectionState.Open)
                    {
                        MySqlCommand cmd = new MySqlCommand(strQuery, conn);
                        MySqlDataReader reader = cmd.ExecuteReader();

                        while (reader.Read())
                        {
                            String siteID = reader["site_id"].ToString();

                            SiteInfo site = new SiteInfo(siteID);

                            site.SiteName = reader["site_name"].ToString();
                            site.SiteType = reader["site_type_name"].ToString();
                            site.SiteTypeCode = reader["site_type_cd"].ToString();

                            site.Title = "[" + site.SiteID + "] " + site.SiteName;

                            LoadDeviceInfo(site);

                            Sites.Add(site);
                        }

                        reader.Close();

                        conn.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error($"DB exception ==> {ex.Message}");
                return;
            }
        }

        public void LoadSiteTypeCode()
        {
            String strQuery = $"SELECT * FROM tb_site_type_cd WHERE ";

            if (SiteTypeCode == "")
                strQuery += $"(site_type_cd='01' OR site_type_cd='07' OR site_type_cd='03')"; // default
            else
            {
                string[] codes = SiteTypeCode.Split(new char[] { ',' });

                string strWhere = "";
                int i = 0;

                foreach (string c in codes)
                {
                    if (i > 0)
                        strWhere += " OR ";
                    strWhere += $"site_type_cd='{c.Trim()}'";
                    i++;
                }

                if (strWhere != "")
                    strQuery += $"({strWhere})"; // 특정 사이트 코드 로딩시
            }

            String strCon = GlobalVariable.Instance().DBInfo.GetConnectString();

            try
            {
                using (MySqlConnection conn = new MySqlConnection(strCon))
                {
                    conn.Open();

                    if (conn.State == System.Data.ConnectionState.Open)
                    {
                        MySqlCommand cmd = new MySqlCommand(strQuery, conn);
                        MySqlDataReader reader = cmd.ExecuteReader();

                        while (reader.Read())
                        {
                            string siteTypeCD = reader["site_type_cd"].ToString();
                            string siteTypeName = reader["site_type_name"].ToString();

                            SiteTypeCodes.Add(siteTypeCD, siteTypeName);
                        }

                        reader.Close();

                        conn.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error($"DB exception ==> {ex.Message}");
                return;
            }
        }

        public void LoadDevMakers()
        {
            String strQuery = $"SELECT * FROM tb_company_cd";

            String strCon = GlobalVariable.Instance().DBInfo.GetConnectString();

            try
            {
                using (MySqlConnection conn = new MySqlConnection(strCon))
                {
                    conn.Open();

                    if (conn.State == System.Data.ConnectionState.Open)
                    {
                        MySqlCommand cmd = new MySqlCommand(strQuery, conn);
                        MySqlDataReader reader = cmd.ExecuteReader();

                        while (reader.Read())
                        {
                            string TypeCD = reader["company_cd"].ToString();
                            string TypeName = reader["company_name"].ToString();

                            DevMakers.Add(TypeCD, TypeName);
                        }

                        reader.Close();

                        conn.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error($"DB exception ==> {ex.Message}");
                return;
            }
        }

        public void LoadDevTypeCode()
        {
            String strQuery = $"SELECT * FROM tb_device_type_cd";

            String strCon = GlobalVariable.Instance().DBInfo.GetConnectString();

            try
            {
                using (MySqlConnection conn = new MySqlConnection(strCon))
                {
                    conn.Open();

                    if (conn.State == System.Data.ConnectionState.Open)
                    {
                        MySqlCommand cmd = new MySqlCommand(strQuery, conn);
                        MySqlDataReader reader = cmd.ExecuteReader();

                        while (reader.Read())
                        {
                            string TypeCD = reader["device_type_cd"].ToString();
                            string TypeName = reader["device_type_desc"].ToString();

                            DevTypeCodes.Add(TypeCD, TypeName);
                        }

                        reader.Close();

                        conn.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error($"DB exception ==> {ex.Message}");
                return;
            }
        }

        public void LoadDeviceInfo(SiteInfo site)
        {
            String strQuery = $"SELECT * FROM tb_device_info WHERE site_id = '{site.SiteID}'";

            String strCon = GlobalVariable.Instance().DBInfo.GetConnectString();

            try
            {
                using (MySqlConnection conn = new MySqlConnection(strCon))
                {
                    conn.Open();

                    if (conn.State == System.Data.ConnectionState.Open)
                    {
                        MySqlCommand cmd = new MySqlCommand(strQuery, conn);
                        MySqlDataReader reader = cmd.ExecuteReader();

                        while (reader.Read())
                        {
                            String strDevType = reader["device_type_cd"].ToString();

                            DeviceInfo dev = new DeviceInfo();

                            dev.DBIdx = reader["device_id"].ToString().ToInt();
                            dev.ServerID = reader["server_id"].ToString().ToInt();
                            dev.SiteID = site.SiteID;
                            dev.IP = reader["device_ip"].ToString();
                            dev.Port = reader["device_port"].ToString().ToInt();
                            dev.UserID = reader["device_con_id"].ToString();
                            dev.UserPwd = reader["device_con_pwd"].ToString();
                            dev.Maker = reader["company_cd"].ToString();
                            dev.Model = reader["model_name"].ToString();
                            dev.DevName = reader["device_name"].ToString();

                            dev.DevType = strDevType;
                            dev.Site = site;

                            dev.LoadRuleInfo();

                            site.DeviceList.Add(dev);
                        }

                        reader.Close();

                        conn.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error($"DB exception ==> {ex.Message}");
                return;
            }
        }

        #endregion

        #region [ Site ]

        public void AddSiteInfo(SiteInfo s)
        {
            // DB에 사이트 정보 Insert 
            InsertSiteToDB(s);

            Sites.Add(s);
        }

        public void DeleteSiteInfo(SiteInfo s)
        {
            DeleteSiteToDB(s);

            Sites.Remove(s);
        }

        public bool InsertSiteToDB(SiteInfo s)
        {
            string strQuery = $"INSERT INTO tb_site_info (site_id, site_name, reg_user_id, reg_date_time, site_type_cd) " +
                $"VALUES ('{s.SiteID}', '{s.SiteName}', 'SYSTEM', '{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}', '{s.SiteTypeCode}');";

            return (ExecuteQuery(strQuery) > 0);
        }

        public bool DeleteSiteToDB(SiteInfo s)
        {
            foreach (DeviceInfo dev in s.DeviceList)
            {
                DeleteDevToDB(dev);
            }

            string strQuery = $"DELETE FROM tb_site_info WHERE site_id='{s.SiteID}'";

            return (ExecuteQuery(strQuery) > 0);
        }

        public SiteInfo GetSiteInfoByDeviceIP(String strIP)
        {
            foreach (SiteInfo s in Sites)
            {
                foreach (DeviceInfo d in s.DeviceList)
                {
                    if (d.IP == strIP)
                        return s;
                }
            }

            return null;
        }
        
        public SiteInfo GetSiteInfobyID(String strID)
        {
            return Sites.FirstOrDefault(x => x.SiteID == strID);
        }
        #endregion

        #region [ Device ]
        public void AddDevInfo(SiteInfo s, DeviceInfo dev)
        {
            InsertDevsToDB(dev);
            s.DeviceList.Add(dev);
        }

        public void DelDevInfo(SiteInfo s, DeviceInfo dev)
        {
            DeleteDevToDB(dev);
            s.DeviceList.Remove(dev);
        }

        public bool InsertDevsToDB(DeviceInfo dev)
        {
            string strQuery = $"INSERT INTO tb_device_info (site_id, device_type_cd, device_ip, device_port, device_name, " +
                $"device_con_id, device_con_pwd, company_cd, model_name, reg_user_id, reg_date_time, enf_type_cd) " +
                $"VALUES ('{dev.SiteID}', '{dev.DevType}', '{dev.IP}', {dev.Port}, '{dev.DevName}'," +
                $"'{dev.UserID}','{dev.UserPwd}', '{dev.Maker}', '{dev.Model}', 'SYSTEM', '{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}', '003');";

            strQuery += "SELECT max(device_id) FROM tb_device_info";
            bool bRet = false;

            try
            {
                string connStr = DBInfo.GetConnectString();

                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    MySqlCommand cmd = new MySqlCommand(@strQuery, conn);
                    int idx = (int)cmd.ExecuteScalar();
                    dev.DBIdx = idx;
                    bRet = true;
                }
            }
            catch (Exception ex)
            {
                log.Error($"query ===> {strQuery} : {ex.Message}");
                return false;
            }
            return bRet;
        }

        public bool DeleteDevToDB(DeviceInfo dev)
        {
            string strQuery = $"DELETE FROM tb_device_info WHERE device_id={dev.DBIdx}";

            return (ExecuteQuery(strQuery) > 0);
        }

        public DeviceInfo GetDeviceInfoByIP(String strIP)
        {
            foreach (SiteInfo s in Sites)
            {
                foreach (DeviceInfo d in s.DeviceList)
                {
                    if (d.IP == strIP)
                        return d;
                }
            }

            return null;
        }
        #endregion


        #region [ Utils ]

        public int ExecuteQuery(String strQuery)
        {
            int ret = 0;
            try
            {
                string connStr = DBInfo.GetConnectString();

                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    MySqlCommand cmd = new MySqlCommand(@strQuery, conn);
                    ret = cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                log.Error($"query ===> {strQuery} : {ex.Message}");
                return 0;
            }

            return ret;
        }

        #region [ Get Capture Image ]
        public async Task<bool> GetCaptureImage(DeviceInfo dev, string savepath)
        {
            bool bRet = false;


            // Default
            String strUri = $"http://{dev.IP}/capture/ch1.jpg";


            //if (camInfo.Maker == "008" || camInfo.Maker == "009")
            //    strUri = $"http://{camInfo.IP}/snapshot/1/snapshot.jpg";



            //_RecvImageTime = DateTime.Now;
            //CamOrgName = TempDir + _RecvImageTime.ToString("yyyy_MM_dd_HH_mm_ss") + ".jpg";

            try
            {
                using (MyWebClient client = new MyWebClient())
                {
                    client.Credentials = new NetworkCredential(dev.UserID, dev.UserPwd);
                    client.Headers[HttpRequestHeader.ContentType] = "image/jpeg";
                    client.TimeOut = 3000;



                    //Byte[] data = await client.DownloadDataTaskAsync(strUri);
                    //File.WriteAllBytes(CamOrgName, data);

                    //if (IsSaveTemp)
                    //{
                    //    await client.DownloadFileTaskAsync(strUri, CamOrgName);
                    //}

                    LogFile.WriteLog($"{dev.SiteID} LOG URI {strUri}, NAME {savepath}");


                    await client.DownloadFileTaskAsync(strUri, savepath);

                    LogFile.WriteLog($"{dev.SiteID} LOG CAP END");


                    bRet = true;
                }
            }
            catch (Exception ex)
            {
                LogFile.WriteLog($" Exception => uri={strUri} => {ex.Message}");
                return false;
            }


            return bRet;
        }
        #endregion

        public string CUDOEvtType2WebEvtType(CudoEventType evt)
        {
            string result = "00";

            switch(evt)
            {
                case CudoEventType.FallDown:
                    {
                        result = "01";
                        break;
                    }

                case CudoEventType.NonMask:
                    {
                        result = "02";
                        break;
                    }

                case CudoEventType.Violence:
                    {
                        result = "03";
                        break;
                    }

                case CudoEventType.OutOfTime:
                    {
                        result = "04";
                        break;
                    }
            }

            return result;
        }
        #endregion
    }
}
