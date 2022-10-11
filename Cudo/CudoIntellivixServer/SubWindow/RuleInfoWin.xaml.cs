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
using System.Collections.ObjectModel;
using CudoIntellivixServer.Converter;

namespace CudoIntellivixServer.SubWindow
{
    public class RuleInfoWinVM : Notifier
    {
        private readonly ILog log = LogManager.GetLogger(typeof(RuleInfoWinVM));
        private RuleInfoWin ThisView = null;

        public RuleInfoWinVM(RuleInfoWin win)
        {
            ThisView = win;

            foreach (CudoEventType e in Enum.GetValues(typeof(CudoEventType)))
            {
                Events.Add(e);
            }

            foreach (EventAction a in Enum.GetValues(typeof(EventAction)))
            {
                Actions.Add(a);
            }
        }

        #region [ Field ]
        public DeviceInfo CamInfo { set; get; }

        private ObservableCollection<RuleInfo> _Rules;
        public ObservableCollection<RuleInfo> Rules
        {
            set { _Rules = value; OnPropertyChanged("Rules"); }
            get { return _Rules; }
        }

        private RuleInfo _SelectedRule;
        public RuleInfo SelectedRule
        {
            set { _SelectedRule = value; OnPropertyChanged("SelectedRule"); OnSelectedRule(value); }
            get { return _SelectedRule; }
        }

        private string _ExtInfo;
        public string ExtInfo
        {
            set { _ExtInfo = value; OnPropertyChanged("ExtInfo"); }
            get { return _ExtInfo; }
        }

        private CudoEventType? _SelectedEvent;
        public CudoEventType? SelectedEvent
        {
            set { _SelectedEvent = value; OnPropertyChanged("SelectedEvent"); }
            get { return _SelectedEvent; }
        }

        private List<CudoEventType> _Events;
        public List<CudoEventType> Events
        {
            get { return _Events ?? (_Events = new List<CudoEventType>()); }
        }

        private EventAction? _SelectedAction;
        public EventAction? SelectedAction
        {
            set { _SelectedAction = value; OnPropertyChanged("SelectedAction"); }
            get { return _SelectedAction; }
        }

        private List<EventAction> _Actions;
        public List<EventAction> Actions
        {
            get { return _Actions ?? (_Actions = new List<EventAction>()); }
        }

        private ICommand _AddRuleInfoCommand;
        public ICommand AddRuleInfoCommand
        {
            get { return _AddRuleInfoCommand ?? (_AddRuleInfoCommand = new RelayCommand(OnAddRule)); }
        }

        private ICommand _DeleteRuleInfoCommand;
        public ICommand DeleteRuleInfoCommand
        {
            get { return _DeleteRuleInfoCommand ?? (_DeleteRuleInfoCommand = new RelayCommand(OnDeleteRule)); }
        }

        private ICommand _UpdateRuleInfoCommand;
        public ICommand UpdateRuleInfoCommand
        {
            get { return _UpdateRuleInfoCommand ?? (_UpdateRuleInfoCommand = new RelayCommand(OnUpdateRule)); }
        }
        #endregion

        #region [ Event Handler ]
        public void OnSelectedRule(RuleInfo r)
        {
            if (r == null) return;

            SelectedEvent = r.CudoEvent;
            SelectedAction = r.RuleAction;
            ExtInfo = r.ExtInfo;
        }

        public void OnAddRule()
        {
            if(SelectedAction == null || SelectedEvent == null)
            {
                RadWindow.Alert("이벤트정보와 동작정보를 설정해 주세요");
                return;
            }

            RuleInfo Rinfo = new RuleInfo()
            {
                CudoEvent = SelectedEvent.Value,
                RuleAction = SelectedAction.Value,
                ExtInfo = this.ExtInfo
            };

            if (SelectedAction == EventAction.SendEmergencyBellSchedule)
            {
                ScheduleWin win = new ScheduleWin(Rinfo);
                win.WindowStartupLocation = WindowStartupLocation.CenterOwner;
                win.ShowDialog();

                if (win.DialogResult == true)
                {
                    Rinfo.Schedule = win.VM.ScheduleIntervalTime;
                }
                else
                    return;
            }

            Rules.Add(Rinfo);

            CamInfo.SaveRuleInfo();
        }

        public void OnDeleteRule()
        {
            if (SelectedRule == null) return;
            CudoEventTypeConverter cConv = new CudoEventTypeConverter();
            EventTypeConverter eConv = new EventTypeConverter();
            string strEvent = (string)cConv.Convert(SelectedRule.CudoEvent, null, null, null);
            string strAction = (string)eConv.Convert(SelectedRule.RuleAction, null, null, null);

            string strTmp = $"{strEvent}-{strAction}를 삭제 하시겠습니까?";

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
                Rules.Remove(SelectedRule);
                CamInfo.SaveRuleInfo();
            }
        }

        public void OnUpdateRule()
        {
            if (SelectedRule == null) return;

            if (SelectedRule.RuleAction == EventAction.SendEmergencyBellSchedule)
            {
                ScheduleWin win = new ScheduleWin(SelectedRule);
                win.WindowStartupLocation = WindowStartupLocation.CenterOwner;
                win.ShowDialog();

                if (win.DialogResult == true)
                {
                    SelectedRule.Schedule = win.VM.ScheduleIntervalTime;
                }
                else
                    return;
            }

            SelectedRule.CudoEvent = SelectedEvent.Value;
            SelectedRule.RuleAction = SelectedAction.Value;
            SelectedRule.ExtInfo = this.ExtInfo;

            CamInfo.SaveRuleInfo();
        }
        #endregion
    }

    /// <summary>
    /// RuleInfoWin.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class RuleInfoWin : RadWindow
    {
        public RuleInfoWinVM Model = null;

        public RuleInfoWin()
        {
            InitializeComponent();

            Model = new RuleInfoWinVM(this);

            this.DataContext = Model;

        }
    }
}
