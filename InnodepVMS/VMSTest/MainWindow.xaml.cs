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
using Telerik.Windows.Controls;
using IctSkCommon;
using InnodepVMSLib;
using Newtonsoft.Json.Linq;
using System.Collections.ObjectModel;

namespace VMSTest
{

    public class MainWindowVM : Notifier
    {
        public MainWindowVM()
        {
            
        }

        #region [ Field ]
        public VMSConnectInfo VMSInfo
        {
            set { GlobalVariable.Instance.VMSInfo = value; OnPropertyChanged("VMSInfo"); }
            get { return GlobalVariable.Instance.VMSInfo; }
        }

        private ObservableCollection<DevInfo> _AllVMSCameraLists;
        public ObservableCollection<DevInfo> AllVMSCameraLists
        {
            set { _AllVMSCameraLists = value; OnPropertyChanged("AllVMSCameraLists"); }
            get { return _AllVMSCameraLists;  }
        }

        private ICommand _LoginCommand;
        public ICommand LoginCommand
        {
            get { return (_LoginCommand ?? (_LoginCommand = new RelayCommand(OnLogin))); }
        }

        private ICommand _LogoutCommand;
        public ICommand LogoutCommand
        {
            get { return (_LogoutCommand ?? (_LogoutCommand = new RelayCommand(OnLogout))); }
        }

        private ICommand _VMSInvoSaveCommand;
        public ICommand VMSInvoSaveCommand
        {
            get { return (_VMSInvoSaveCommand ?? (_VMSInvoSaveCommand = new RelayCommand(OnVMSInfoSave))); }
        }

        private ICommand _GetCameraInfoCommand;
        public ICommand GetCameraInfoCommand
        {
            get { return (_GetCameraInfoCommand ?? (_GetCameraInfoCommand = new RelayCommand(OnGetCameraInfo))); }
        }

        private ICommand _GetEventCommand;
        public ICommand GetEventCommand
        {
            get { return (_GetEventCommand ?? (_GetEventCommand = new RelayCommand(OnGetEvent))); }
        }

        #endregion
        InnodepVMSConnector InnodepCon;

        InnodepVMSConnector GetConnector()
        {
            return InnodepCon ?? (InnodepCon = new InnodepVMSConnector(VMSInfo));
        }

        public void OnLogin()
        {
            InnodepVMSConnector con = GetConnector();

            con.Connect();
        }

        public void OnLogout()
        {
            InnodepVMSConnector con = GetConnector();

            con.StopRecvEvent();
            con.Disconnect();
        }

        public void OnVMSInfoSave()
        {
            VMSInfo.SaveInfo();
        }
        
        public void OnGetCameraInfo()
        {
            InnodepVMSConnector con = GetConnector();

            if (!con.IsConnected)
                con.Connect();

            con.GetDevInfo();

            AllVMSCameraLists = new ObservableCollection<DevInfo>(con.Devices);
        }

        public void OnGetEvent()
        {
            InnodepVMSConnector con = GetConnector();

            if (!con.IsConnected)
                con.Connect();

            con.OnRecvEvent += Con_OnRecvEvent;
            con.StartRecvEvent();

        }

        private void Con_OnRecvEvent(object sender, string data)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")} Data => {data}");

                JObject obj = JObject.Parse(data);

                if(obj["cmd"] != null)
                {
                    string cmd = obj["cmd"].ToString();

                    if (cmd == "PTZ_LOCK_STATUS")
                    {
                        // PTZ 제어 요청
                        /*
                        {
                             “cmd”: “PTZ_LOCK_STATUS”,
                             “dch_ch”: 0,
                             “dev_serial”: 100006,
                             “grp_serial”: 1,
                             “msg”: “PTZ lock was accepted.”,
                             “time”: “2017 - 11 - 17 10:39:16”,
                             “type”: 2,
                             “user_id”: “admin”,
                             “user_serial”: 1,
                             “vms_id”: 100309,
                             “status”: “LOCK”
                        }
                        */

                        string devSerial = obj["dev_serial"].ToString();
                        string status = obj["status"].ToString();

                        if(String.Compare(status, "LOCK", true) == 0)
                        {
                            //==============================================================================
                            // [2021-03-26, By Pointor] - 이노뎁 뷰릭스 제어 Lock 
                            //==============================================================================
                        }
                        else if(String.Compare(status, "UNLOCK", true) == 0)
                        {
                            //==============================================================================
                            // [2021-03-26, By Pointor] - 이노뎁 뷰릭스 제어 Unlock
                            //==============================================================================
                        }
                    }
                }
            }
            catch(Exception ex)
            {
                
            }
            
        }
    }

    /// <summary>
    /// MainWindow.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class MainWindow : RadWindow
    {
        public MainWindow()
        {
            StyleManager.ApplicationTheme = new FluentTheme();

            InitializeComponent();

            MainWindowVM VM = new MainWindowVM();

            this.DataContext = VM;
        }
    }
}
