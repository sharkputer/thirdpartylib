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
        private DatabaseInfo _DBInfo;
        public DatabaseInfo DBInfo
        {
            get { return (this._DBInfo) ?? (this._DBInfo = new DatabaseInfo()); }
        }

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

        public int WebServerPort { set; get; }

        public int CheckInterval { set; get; }

        public string LEDServerIP { set; get; }

        public string LEDServerPort { set; get; }

        #endregion

        public GlobalVariable()
        {
            
        }

        public void Init()
        {
            log.Debug("CudoIntellivix Server 프로그램을 시작합니다.");

            DBInfo.LoadDBInfo();

            LoadSettingValue();
            
            LoadIntellivixServerInfo();

            LoadSiteInfo();

            LoadInitWebServerInfo();

            ConnectAllIntellivixServer();
        }

        public void DeInit()
        {
            DisconnectAllIntellivixServer();
        }

        public void LoadSettingValue()
        {
            String tmp = (AppConfiguration.GetAppConfig("CheckInterval") == null ? "5" : AppConfiguration.GetAppConfig("CheckInterval"));
            CheckInterval = Convert.ToInt32(tmp);

            SiteTypeCode = (AppConfiguration.GetAppConfig("SiteTypeCode") == null ? "" : AppConfiguration.GetAppConfig("SiteTypeCode"));

            LEDServerIP = (AppConfiguration.GetAppConfig("LED_Server_IP") == null ? "127.0.0.1" : AppConfiguration.GetAppConfig("LED_Server_IP"));
            LEDServerPort = (AppConfiguration.GetAppConfig("LED_Server_Port") == null ? "4574" : AppConfiguration.GetAppConfig("LED_Server_Port"));
        }

        public void LoadInitWebServerInfo()
        {
            WebServerPort = (AppConfiguration.GetAppConfig("WebPort") == null ? 8080 : AppConfiguration.GetAppConfig("WebPort").ToInt());
        }

        public void ConnectAllIntellivixServer()
        {
            foreach(IntellivixServerInfo i in IntellivixServers)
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
            String strQuery = $"SELECT * FROM tb_server_info WHERE server_type_cd='012' ";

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

        public void LoadSiteInfo()
        {
            String strQuery = $"SELECT * FROM tb_site_info AS s, tb_site_type_cd AS c ";

            if(SiteTypeCode == "")
                strQuery += $"WHERE s.SITE_TYPE_CD = c.SITE_TYPE_CD AND (c.site_type_cd='01' OR c.site_type_cd='07' OR c.site_type_cd='03')"; // default
            else
                strQuery += $"WHERE s.SITE_TYPE_CD = c.SITE_TYPE_CD AND (c.site_type_cd='{SiteTypeCode}')"; // 특정 사이트 코드 로딩시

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

        public SiteInfo GetSiteInfoByDeviceIP(String strIP)
        {
            foreach(SiteInfo s in Sites)
            {
                foreach(DeviceInfo d in s.DeviceList)
                {
                    if (d.IP == strIP)
                        return s;
                }
            }

            return null;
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

        public SiteInfo GetSiteInfobyID(String strID)
        {
            return Sites.FirstOrDefault(x => x.SiteID == strID);
        }
    }
}
