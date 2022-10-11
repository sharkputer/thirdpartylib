using CudoIntellivixServer.Model;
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

namespace CudoIntellivixServer.SubWindow
{
    /// <summary>
    /// ScheduleWin.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class ScheduleWin : RadWindow
    {
        public ScheduleWinViewModel VM = null;

        public ScheduleWin(RuleInfo rinfo)
        {
            InitializeComponent();

            VM = new ScheduleWinViewModel(this, rinfo);
            this.DataContext = VM;
        }
    }

    public class ScheduleWinViewModel : Notifier
    {
        #region [ Prop ]

        private RadWindow OwnerWin = null;

        private TimeSpan _ScheduleIntervalTime = new TimeSpan(0, 10, 0);
        public TimeSpan ScheduleIntervalTime
        {
            get { return _ScheduleIntervalTime; }
            set { _ScheduleIntervalTime = value; OnPropertyChanged("ScheduleIntervalTime"); }
        }

        #endregion

        #region [ Evt ]

        private RelayCommand _SaveCmd = null;
        public RelayCommand SaveCmd
        {
            get { return _SaveCmd ?? (_SaveCmd = new RelayCommand(OnSave)); }
        }

        #endregion

        #region [ Evt Func ]

        private void OnSave()
        {
            OwnerWin.DialogResult = true;
            OwnerWin.Close();
        }

        #endregion

        public ScheduleWinViewModel(RadWindow owner, RuleInfo rinfo)
        {
            OwnerWin = owner;

            ScheduleIntervalTime = rinfo.Schedule;
        }
    }
}
