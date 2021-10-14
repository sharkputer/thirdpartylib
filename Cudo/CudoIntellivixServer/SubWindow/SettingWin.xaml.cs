using CudoIntellivixServer.Model;
using IctSkCommon;
using log4net;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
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
using System.Windows.Shapes;
using Telerik.Windows.Controls;
using Telerik.Windows.Data;

namespace CudoIntellivixServer.SubWindow
{
    public class SettingWinVM : Notifier
    {
        private readonly ILog log = LogManager.GetLogger(typeof(SettingWinVM));
        private SettingWin view = null;

        public SettingWinVM(SettingWin settingWin)
        {
            view = settingWin;

            view.DBPwdBox.Password = GlobalVariable.Instance().DBInfo.DBPwd;
        }

        #region [ Field ]

        #region [ DB ]
        public DatabaseInfo DBInfo
        {
            get { return GlobalVariable.Instance().DBInfo; }
            set { GlobalVariable.Instance().DBInfo = value; OnPropertyChanged("DBInfo"); }
        }

        private ICommand _DBConnectTestCommand;
        public ICommand DBConnectTestCommand
        {
            get { return (_DBConnectTestCommand ?? (_DBConnectTestCommand = new RelayCommand(OnDBConnectTest))); }
        }

        private ICommand _DBChangeCommand;
        public ICommand DBChangeCommand
        {
            get { return (_DBChangeCommand ?? (_DBChangeCommand = new RelayCommand(OnDBChange))); }
        }
        #endregion

        public int WebServerPort
        {
            set { GlobalVariable.Instance().WebServerPort = value; OnPropertyChanged("WebServerPort"); }
            get { return GlobalVariable.Instance().WebServerPort; }
        }

        public string ServerTypeCode
        {
            set { GlobalVariable.Instance().ServerTypeCode = value; OnPropertyChanged("ServerTypeCode"); }
            get { return GlobalVariable.Instance().ServerTypeCode; }
        }

        public string SiteTypeCode
        {
            set { GlobalVariable.Instance().SiteTypeCode = value; OnPropertyChanged("SiteTypeCode"); }
            get { return GlobalVariable.Instance().SiteTypeCode; }
        }

        public string LedServerIP
        {
            set { GlobalVariable.Instance().LEDServerIP = value; OnPropertyChanged("LedServerIP"); }
            get { return GlobalVariable.Instance().LEDServerIP; }
        }

        public string LedServerPort
        {
            set { GlobalVariable.Instance().LEDServerPort = value; OnPropertyChanged("LedServerPort"); }
            get { return GlobalVariable.Instance().LEDServerPort; }
        }

        public string EmergencyBellIP
        {
            set { GlobalVariable.Instance().EmergencyBellServerIP = value; OnPropertyChanged("EmergencyBellIP"); }
            get { return GlobalVariable.Instance().EmergencyBellServerIP; }
        }

        public string EmergencyBellPort
        {
            set { GlobalVariable.Instance().EmergencyBellServerPort = value; OnPropertyChanged("EmergencyBellPort"); }
            get { return GlobalVariable.Instance().EmergencyBellServerPort; }
        }

        public string EmergencyBellCode
        {
            set { GlobalVariable.Instance().EmergencyBellServerCode = value; OnPropertyChanged("EmergencyBellCode"); }
            get { return GlobalVariable.Instance().EmergencyBellServerCode; }
        }


        public ObservableCollection<SiteInfo> AllSiteLists
        {
            get { return GlobalVariable.Instance().Sites; }
        }

        private SiteInfo _SelectedSite;
        public SiteInfo SelectedSite
        {
            set { _SelectedSite = value; OnPropertyChanged("SelectedSite"); OnSelectedSite(); }
            get { return _SelectedSite; }
        }

        private string _SearchSiteName;
        public string SearchSiteName
        {
            get { return _SearchSiteName; }
            set { _SearchSiteName = value; OnPropertyChanged("SearchSiteName"); OnSearchSiteName(value); }
        }

        private ObservableCollection<DeviceInfo> _AllCameraLists;
        public ObservableCollection<DeviceInfo> AllCameraLists
        {
            get { return _AllCameraLists; }
            set { _AllCameraLists = value; OnPropertyChanged("AllCameraLists"); }
        }

        private DeviceInfo _SelectedCamera;
        public DeviceInfo SelectedCamera
        {
            set { _SelectedCamera = value; OnPropertyChanged("SelectedCamera"); }
            get { return _SelectedCamera; }
        }

        private ICommand _OperSettingCommand;
        public ICommand OperSettingCommand
        {
            get { return _OperSettingCommand ?? (_OperSettingCommand = new RelayCommand(OnOperSetting)); }
        }

        private ICommand _AddSiteInfoCommand;
        public ICommand AddSiteInfoCommand
        {
            get { return _AddSiteInfoCommand ?? (_AddSiteInfoCommand = new RelayCommand(OnAddSite)); }
        }

        private ICommand _DeleteSiteInfoCommand;
        public ICommand DeleteSiteInfoCommand
        {
            get { return _DeleteSiteInfoCommand ?? (_DeleteSiteInfoCommand = new RelayCommand(OnDelSite)); }
        }

        private ICommand _AddCamInfoCommand;
        public ICommand AddCamInfoCommand
        {
            get { return _AddCamInfoCommand ?? (_AddCamInfoCommand = new RelayCommand(OnAddCam)); }
        }

        private ICommand _DeleteCamInfoCommand;
        public ICommand DeleteCamInfoCommand
        {
            get { return _DeleteCamInfoCommand ?? (_DeleteCamInfoCommand = new RelayCommand(OnDelCam)); }
        }
        
        private ICommand _RuleInfoCommand;
        public ICommand RuleInfoCommand
        {
            get { return _RuleInfoCommand ?? (_RuleInfoCommand = new RelayCommand(OnRuleSetting)); }
        }

        private ICommand _PingCommand;
        public ICommand PingCommand
        {
            get { return _PingCommand ?? (_PingCommand = new RelayCommand(OnPing)); }
        }

        #endregion

        #region [ Event Handler ]

        private void OnSearchSiteName(String filter)
        {
            if (view == null)
                return;

            view.siteGridView.FilterDescriptors.Clear();
            FilterDescriptor filter1 = new FilterDescriptor();
            filter1.Member = "SiteName";
            filter1.Operator = FilterOperator.Contains;
            filter1.Value = filter;
            view.siteGridView.FilterDescriptors.Add(filter1);
        }

        public void OnDBConnectTest()
        {
            // DB connect test
            string strCon = GlobalVariable.Instance().DBInfo.GetConnectString();
            bool ret = false;

            try
            {
                using (MySqlConnection conn = new MySqlConnection(strCon))
                {
                    conn.Open();

                    if (conn.State == System.Data.ConnectionState.Open)
                    {
                        ret = true;

                        conn.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error(ex.Message);

                RadWindow.Alert(new DialogParameters()
                {
                    Content = "DB연결에 실패했습니다. 연결정보를 확인해주세요"
                });

                return;
            }

            if (ret)
            {
                RadWindow.Alert(new DialogParameters()
                {
                    Content = "DB연결에 성공했습니다."
                });
            }
            else
            {
                RadWindow.Alert(new DialogParameters()
                {
                    Content = "DB연결에 실패했습니다. 연결정보를 확인해주세요"
                });
            }

        }

        public void OnDBChange()
        {
            GlobalVariable.Instance().DBInfo.DBPwd = view.DBPwdBox.Password;
            GlobalVariable.Instance().DBInfo.SaveDBInfo();
        }

        public void OnOperSetting()
        {
            GlobalVariable.Instance().SaveSettingValue();
        }

        public void OnSelectedSite()
        {
            if (SelectedSite == null || SelectedSite.DeviceList == null)
                return;
            AllCameraLists = SelectedSite.DeviceList;
        }

        public void OnAddSite()
        {
            SiteInfoWin Sitewin = new SiteInfoWin();
            Sitewin.Owner = view;

            if (Sitewin.ShowDialog() == true)
            {
                GlobalVariable.Instance().AddSiteInfo(Sitewin.Model.Site);
            }
        }

        public void OnDelSite()
        {
            if (SelectedSite == null) return;

            string strTmp = $"{SelectedSite.SiteName}를 삭제 하시겠습니까?";

            RadWindow.Confirm(new DialogParameters()
            {
                Content = strTmp,
                Closed = this.OnClosed
            });
        }

        private void OnClosed(object sender, WindowClosedEventArgs e)
        {
            var result = e.DialogResult;
            if (result == true)
            {
                // Delete
                GlobalVariable.Instance().DeleteSiteInfo(SelectedSite);
            }
        }


        public void OnAddCam()
        {
            DevInfoWin devWin = new DevInfoWin();
            devWin.Owner = view;

            if (devWin.ShowDialog() == true)
            {
                DeviceInfo dev = devWin.Model.DevInfo;
                dev.Site = SelectedSite;
                dev.SiteID = SelectedSite.SiteID;

                // Apply
                GlobalVariable.Instance().AddDevInfo(SelectedSite, dev);
            }
        }

        public void OnDelCam()
        {
            if (SelectedCamera == null) return;

            string strTmp = $"[{SelectedCamera.DevName}]를 삭제 하시겠습니까?";

            RadWindow.Confirm(new DialogParameters()
            {
                Content = strTmp,
                Closed = this.OnDelDevClosed
            });
        }

        private void OnDelDevClosed(object sender, WindowClosedEventArgs e)
        {
            var result = e.DialogResult;
            if (result == true)
            {
                // Delete
                GlobalVariable.Instance().DelDevInfo(SelectedSite, SelectedCamera);
            }
        }

        public void OnRuleSetting()
        {
            if (SelectedCamera == null)
                return;

            RuleInfoWin ruleWin = new RuleInfoWin();
            ruleWin.Owner = view;
            ruleWin.Model.CamInfo = SelectedCamera;
            ruleWin.Model.Rules = SelectedCamera.Rules;

            if(ruleWin.ShowDialog() == true)
            {

            }
        }

        public void OnPing()
        {
            if (SelectedCamera == null) return;

            ProcessStartInfo cmdProcess = new ProcessStartInfo();
            cmdProcess.CreateNoWindow = true;
            cmdProcess.FileName = "cmd";
            cmdProcess.Arguments = String.Format("/c ping.exe {0} -t", SelectedCamera.IP);

            Process pro = new Process();
            pro.StartInfo = cmdProcess;
            pro.Start();
        }
        #endregion
    }
    /// <summary>
    /// SettingWin.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class SettingWin : RadWindow
    {
        public SettingWinVM VM;

        public SettingWin()
        {
            InitializeComponent();
            VM = new SettingWinVM(this);

            this.DataContext = VM;
        }
    }
}
