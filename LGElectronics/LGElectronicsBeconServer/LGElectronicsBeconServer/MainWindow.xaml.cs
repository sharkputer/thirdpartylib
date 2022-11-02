using Newtonsoft.Json.Linq;
using Newtonsoft;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using SystemService;
using Telerik.Windows.Controls;
using Newtonsoft.Json;
using LGElectronicsBeconServer.Model;
using IctSkCommon;
using System.Collections.ObjectModel;
using IctSkCommon.Utils;

namespace LGElectronicsBeconServer
{
    /// <summary>
    /// MainWindow.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class MainWindow : RadWindow
    {
        public MainWindowViewModel VM = null;

        public MainWindow()
        {
            InitPalette();

            InitializeComponent();

            VM = new MainWindowViewModel();
            this.DataContext = VM;
            //DoTest();
        }

        void InitPalette()
        {
            StyleManager.ApplicationTheme = new Office2013Theme();

            Office2013Palette.LoadPreset(Office2013Palette.ColorVariation.DarkGray);
        }

        
    }

    public class MainWindowViewModel : Notifier
    {
        #region [ Public Prop ]

        public ObservableCollection<SiteInfo> Sites { get; set; } = new ObservableCollection<SiteInfo>();

        #endregion

        #region [ Data Recv Thread ]

        private DateTime TaskDataRecvLastStart = DateTime.Now;
        private int ClientID { get; set; }

        private string[] _PointsPath = null;
        private string[] PointsPath
        {
            get
            {
                if (_PointsPath == null)
                {
                    List<PointInfo> AllPoints = new List<PointInfo>();

                    foreach (SiteInfo site in Sites)
                    {
                        AllPoints.AddRange(site.Points);
                    }

                    _PointsPath = new string[AllPoints.Count];

                    for (int i = 0; i < AllPoints.Count; i++)
                    {
                        _PointsPath[i] = $"point:{AllPoints[i].Path}";
                    }
                }

                return _PointsPath;
            }
        }

        public void StartDataRecv()
        {
            Task.Run(() => DoDataRecv());
        }

        public void StopDataRecv()
        {
            TaskDataRecvLastStart = DateTime.Now;
        }

        private void ForcedLogin()
        {
            try
            {
                string id = GlobalVariable.Instance().LG_User_ID;
                string pw = GlobalVariable.Instance().LG_User_PWD;

                SystemService.SystemService SS = new SystemService.SystemService();
                string enc_pw = SS.getEncryptString(pw);

                UserService.UserService US = new UserService.UserService();
                var logininfo = US.forcedLogin(id, enc_pw, "tm", "ko");
                ClientID = logininfo.clientId;
            }
            catch(Exception ex)
            {
                LogFile.WriteLog($"ForcedLogin Error\n(Msg)\n{ex.Message}\n(StackTrace)\n{ex.StackTrace}");
            }
        }

        private void GetPointValues()
        {
            try
            {
                PointService.PointService PS = new PointService.PointService();
                var pointresult = PS.getPointValues(ClientID, GlobalVariable.Instance().LG_StationID, PointsPath);

                foreach (var pointvalue in pointresult.pointValues)
                {
                    string pointpath = pointvalue.pointPath;
                    pointpath = pointpath.Replace("point:", "");
                    PointInfo point = GlobalVariable.Instance().GetPointInfoFromPth(pointpath);
                    point.CurruntValue = pointvalue;
                }


            }
            catch(Exception ex)
            {
                LogFile.WriteLog($"GetPointValues Error\n(Msg)\n{ex.Message}\n(StackTrace)\n{ex.StackTrace}");
                throw new Exception("GetPointValues Error");
            }
            
        }

        private void UpdateSitesData()
        {
            foreach (SiteInfo Site in Sites)
            {
                Site.UpdateData();
            }
        }

        private async Task DoDataRecv()
        {
            DateTime CurrentThreadStartTime = DateTime.Now;

            while (DateTime.Compare(TaskDataRecvLastStart, CurrentThreadStartTime) <= 0)
            {
                try
                {
                    GetPointValues();
                    UpdateSitesData();
                }
                catch (Exception ex)
                {
                    LogFile.WriteLog($"DoDataRecv Error\n(Msg)\n{ex.Message}\n(StackTrace)\n{ex.StackTrace}");
                    ForcedLogin();
                }

                await Task.Delay(GlobalVariable.Instance().DataRecvInterval);
            }
        }

        #endregion

        #region [ DB Upload ]

        private DateTime TaskDBUpload = DateTime.Now;

        public void StartDBUpload()
        {
            Task.Run(() => DoDBUpload());
        }

        public void StopDBUpload()
        {
            TaskDBUpload = DateTime.Now;
        }

        private async Task DoDBUpload()
        {
            DateTime CurrentThreadStartTime = DateTime.Now;

            await Task.Delay(TimeSpan.FromSeconds(5));

            while (DateTime.Compare(TaskDBUpload, CurrentThreadStartTime) <= 0)
            {
                try
                {
                    GlobalVariable.Instance().InsertPointValues();
                }
                catch(Exception ex)
                {
                    LogFile.WriteLog($"DoDBUpload Error\n(Msg)\n{ex.Message}\n(StackTrace)\n{ex.StackTrace}");
                }

                await Task.Delay(GlobalVariable.Instance().DBUploadInterval);
            }
        }

        #endregion

        public MainWindowViewModel()
        {
            Sites = GlobalVariable.Instance().Sites;

            ForcedLogin();
            StartDataRecv();
            StartDBUpload();
        }
    }
}
