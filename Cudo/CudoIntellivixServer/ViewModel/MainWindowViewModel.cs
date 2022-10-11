using CudoIntellivixServer.Model;
using CudoIntellivixServer.SubWindow;
using IctSkCommon;
using log4net;
using MySql.Data.MySqlClient;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows.Threading;
using WatsonWebserver;

namespace CudoIntellivixServer.ViewModel
{
    public class MainWindowViewModel : Notifier, IDisposable
    {
        private readonly ILog log = LogManager.GetLogger(typeof(MainWindowViewModel));

        #region [ Field ]
        MainWindow MainWin = null;
        Server httpServer = null;

        private ObservableCollection<SiteInfo> _Sites;
        public ObservableCollection<SiteInfo> Sites
        {
            get { return _Sites; }
            set { _Sites = value; OnPropertyChanged("Sites"); }
        }

        private SiteInfo _SelectedSite;
        public SiteInfo SelectedSite
        {
            set { _SelectedSite = value; OnPropertyChanged("SelectedSite"); }
            get { return _SelectedSite; }
        }

        private ObservableCollection<IntellivixServerInfo> _CudoServers;
        public ObservableCollection<IntellivixServerInfo> CudoServers
        {
            get { return _CudoServers; }
            set { _CudoServers = value; OnPropertyChanged("CudoServers"); }
        }

        private IntellivixServerInfo _SelectedServer;
        public IntellivixServerInfo SelectedServer
        {
            set { _SelectedServer = value; OnPropertyChanged("SelectedServer"); }
            get { return _SelectedServer; }
        }

        private ObservableCollection<ClientInfo> _Clients;
        public ObservableCollection<ClientInfo> Clients
        {
            get { return _Clients; }
            set { _Clients = value; OnPropertyChanged("Clients"); }
        }

        private ClientInfo _SelectedClient;
        public ClientInfo SelectedClient
        {
            set { _SelectedClient = value; OnPropertyChanged("SelectedClient"); }
            get { return _SelectedClient; }
        }

        DispatcherTimer CheckTimer = new DispatcherTimer();

        private string _WinTitle;
        public string WinTitle
        {
            set { _WinTitle = value; OnPropertyChanged("WinTitle"); }
            get { return _WinTitle; }
        }

        #endregion

        #region [ Event Handler ] 
        private ICommand _SettingCommand;
        public ICommand SettingCommand
        {
            get { return _SettingCommand ?? (_SettingCommand = new RelayCommand(OnSetting)); }
        }

        public void OnSetting()
        {
            SettingWin win = new SettingWin();
            win.Owner = MainWin;
            win.ShowDialog();
        }
        #endregion

        public MainWindowViewModel(MainWindow _main)
        {
            ClearTempFolder();

            InitWebServer();

            MainWin = _main;

            WinTitle = "지능형 연계 모듈 (Ver 1.0." + IctSkCommon.Utils.IctSkUtils.Get_BuildDateTime(System.Reflection.Assembly.GetExecutingAssembly().GetName().Version).ToString("yyMMdd") + ")";
            Sites = GlobalVariable.Instance().Sites;
            Clients = GlobalVariable.Instance().Clients;
            CudoServers = GlobalVariable.Instance().IntellivixServers;

            CheckTimer.Interval = TimeSpan.FromMinutes(GlobalVariable.Instance().CheckInterval);
            CheckTimer.Tick += CheckTimer_Tick;
            CheckTimer.Start();
        }

        private void ClearTempFolder()
        {
            if (Directory.Exists($@"EventImage")) 
                Directory.Delete($@"EventImage", true);

            if (Directory.Exists($@"evt"))
                Directory.Delete($@"evt", true);
        }

        private void CheckTimer_Tick(object sender, EventArgs e)
        {
            foreach(SiteInfo sInfo in Sites)
            {
                TimeSpan ts = DateTime.Now - sInfo.LastUpdateTime;

                if(ts.Minutes > GlobalVariable.Instance().CheckInterval)                 
                {
                    if (sInfo.ForwardCount > 0)
                    {
                        InsertPeopleCountDB(sInfo);
                        sInfo.ForwardCount = 0;
                        sInfo.BackwardCount = 0;
                    }
                    sInfo.OperMsg = $"Check Time out -> Init Count !!";
                    sInfo.LastUpdateTime = DateTime.Now;
                }
            }
        }

        public void Dispose()
        {
            if(httpServer != null)
            {
                httpServer.Stop();
            }

            GlobalVariable.Instance().DeInit();
        }

        public void InitWebServer()
        {
            /*
            var route_config = new List<Route>() {
                new Route {
                    Name = "Hello Handler",
                    UrlRegex = @"^/$",
                    Method = "GET",
                    Callable = HomeIndex
                },
                new Route {
                    Name = "SignalChange",
                    UrlRegex = @"^/signallight/setColor(.*)$",
                    Method = "POST",
                    Callable = SignalChangeHandler
                },
            };
            */

            httpServer = new Server(
                IctSkCommon.Utils.IctSkUtils.GetMyIP(),
                GlobalVariable.Instance().WebServerPort,
                false, DefaultRoute);

            httpServer.Routes.Content.Add("/Images/", true);

            log.Debug($"Start Web Server Port = {GlobalVariable.Instance().WebServerPort}");

            //Thread thread = new Thread(new ThreadStart(httpServer.Listen));
            //thread.Start();
            httpServer.Start();
        }

        public static async Task DefaultRoute(HttpContext ctx)
        {
            await ctx.Response.Send("Hello, this is a http server !");
        }

        //private HttpResponse SignalChangeHandler(HttpRequest request)
        //{
        //    // Signal Change (보행신호 변경)
        //    String str = request.Content;

        //    log.Debug($"Get Signal Change => {str}");

        //    Task.Run(() => {
        //        SetSignalChange(str);
        //    });
            

        //    JObject obj = new JObject();
        //    obj["result_code"] = "0";
        //    obj["result_desc"] = "success";

        //    return new HttpResponse()
        //    {   
        //        ContentAsUTF8 = obj.ToString(),
        //        ReasonPhrase = "OK",
        //        StatusCode = "200"
        //    };
        //}

        //private void SetSignalChange(String str)
        //{
        //    JObject obj = JObject.Parse(str);

        //    String strSiteID = obj["site_id"].ToString();
        //    String strColor = obj["color"].ToString();

        //    if(strColor == "0")
        //    {
        //        // 보행신호가 멈추면 처리 - 빨간색
        //        SiteInfo sInfo = GlobalVariable.Instance().GetSiteInfobyID(strSiteID);

        //        if (sInfo != null)
        //        {
        //            if(sInfo.ForwardCount > 0)
        //            {
        //                InsertPeopleCountDB(sInfo);
        //            }

        //            sInfo.ForwardCount = 0;
        //            sInfo.BackwardCount = 0;
        //            sInfo.OperMsg = $"Get Signal -> Init Count !!";
        //            sInfo.LastUpdateTime = DateTime.Now;
        //        }
        //    }            
        //}

        private void InsertPeopleCountDB(SiteInfo sInfo)
        {
            //String strQuery = $"INSERT INTO tb_people_cnt_info" +
            //    $"(site_id, date_time, company_cd, signal_color, forward_count, backward_count) " +
            //    $"VALUES " +
            //    $"('{sInfo.SiteID}', " +
            //    $"'{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}', " +
            //    $"'005', 0, " +
            //    $"{sInfo.ForwardCount}, " +
            //    $"{sInfo.BackwardCount}); ";

            DateTime NowT = DateTime.Now;
            string strQuery = $"INSERT INTO sst_people_cnt " +
                $"(PEOPLE_CD, SHELTER_CD, FORWARD_CNT, BACKWARD_CNT, REG_DATE) " +
                $"VALUES " +
                $"('{NowT.ToString("yyyyMMddHHmmssf")}_{sInfo.SiteID}', '{sInfo.SiteID}', '{sInfo.ForwardCount}', '{sInfo.BackwardCount}', '{NowT.ToString("yyyy-MM-dd HH:mm:ss")}');";

            String strCon = GlobalVariable.Instance().DBInfo.GetConnectString();

            int ret = 0;
            try
            {
                using (MySqlConnection conn = new MySqlConnection(strCon))
                {
                    conn.Open();
                    MySqlCommand cmd = new MySqlCommand(@strQuery, conn);
                    ret = cmd.ExecuteNonQuery();
                }
            
                log.Debug($"Insert DB => {sInfo.SiteID}, Count={sInfo.ForwardCount}");
            }
            catch (Exception ex)
            {
                log.Error($"query ===> {strQuery} : {ex.Message}");
                return;
            }

            return;
        }
    }
}
