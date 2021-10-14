using IctSkCommon;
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
using System.Windows.Shapes;
using Telerik.Windows.Controls;
using log4net;
using CudoIntellivixServer.Model;

namespace CudoIntellivixServer.SubWindow
{

    public class DevInfoWinModel : Notifier
    {
        private readonly ILog log = LogManager.GetLogger(typeof(DevInfoWinModel));
        private DevInfoWin _devInfoWin = null;

        
        public DevInfoWinModel()
        {
            DevInfo = new DeviceInfo();            
        }

        public DevInfoWinModel(DevInfoWin win)
           : this()
        {
            _devInfoWin = win;
        }

        public DevInfoWinModel(DevInfoWin win, DeviceInfo devInfo)
           : this(win)
        {
            DevInfo = devInfo;
        }

        #region [ Field ]
        private IEnumerable<string> _DevTypes;
        public IEnumerable<string> DevTypes
        {
            get { return GlobalVariable.Instance().DevTypeCodes.Keys; }
        }
        private IEnumerable<string> _DevMakers;
        public IEnumerable<string> DevMakers
        {
            get { return GlobalVariable.Instance().DevMakers.Keys; }
        }
        public DeviceInfo DevInfo { set; get; }

        #endregion

        #region [ Event Handler ]
        private RelayCommand<DevInfoWin> _OKCommand;
        public RelayCommand<DevInfoWin> OKCommand
        {
            get { return _OKCommand ?? (_OKCommand = new RelayCommand<DevInfoWin>(OnOK, CanOK)); }
        }
        private void OnOK(DevInfoWin win)
        {
            win.DialogResult = true;
            win.Close();
        }

        private bool CanOK(DevInfoWin win)
        {
            if (DevInfo.DevType == "")
                return false;

            if (DevInfo.Maker == "")
                return false;

            if (DevInfo.IP == "")
                return false;

            if (DevInfo.Port == 0)
                return false;

            if (DevInfo.DevName == "")
                return false;

            if (DevInfo.UserID == "")
                return false;

            if (DevInfo.UserPwd == "")
                return false;

            return true;

        }
        #endregion
    }
    /// <summary>
    /// DevInfoWin.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class DevInfoWin : RadWindow
    {
        public DevInfoWinModel Model { set; get; }
        public DevInfoWin()
        {
            InitializeComponent();

            Model = new DevInfoWinModel(this);

            this.DataContext = Model;
        }
    }
}
