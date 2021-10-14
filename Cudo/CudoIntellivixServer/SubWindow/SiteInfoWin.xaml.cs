using IctSkCommon;
using System;
using log4net;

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
using CudoIntellivixServer.Model;
using Telerik.Windows.Controls;
using System.Collections.ObjectModel;

namespace CudoIntellivixServer.SubWindow
{
    /// <summary>
    /// SiteWin.xaml에 대한 상호 작용 논리
    /// </summary>
    public class SiteInfoWinModel : Notifier
    {
        private readonly ILog log = LogManager.GetLogger(typeof(SiteInfoWinModel));

        public SiteInfoWinModel()
        {
            
        }

        #region [ Field ]
        private SiteInfo _Site;
        public SiteInfo Site
        {
            set { _Site = value; OnPropertyChanged("Site"); }
            get { return _Site ?? (_Site = new SiteInfo()); }
        }

        private string _SelectedSiteTypeCode;
        public string SelectedSiteTypeCode
        {
            set { _SelectedSiteTypeCode = value; OnPropertyChanged("SelectedSiteTypeCode"); }
            get { return _SelectedSiteTypeCode; }
        }

        public IEnumerable<string> SiteTypeCode
        {
            get { return GlobalVariable.Instance().SiteTypeCodes.Keys; }
        }
        
        #endregion

        #region [ Event ]
        private RelayCommand<SiteInfoWin> _OKCommand;
        public RelayCommand<SiteInfoWin> OKCommand
        {
            get { return _OKCommand ?? (_OKCommand = new RelayCommand<SiteInfoWin>(OnOK, CanOK)); }
        }

        private void OnOK(SiteInfoWin win)
        {
            Site.Title = "[" + Site.SiteID + "]" + Site.SiteName;
            Site.SiteType = GlobalVariable.Instance().SiteTypeCodes[SelectedSiteTypeCode];
            Site.SiteTypeCode = SelectedSiteTypeCode;

            win.DialogResult = true;
            win.Close();
        }

        private bool CanOK(SiteInfoWin win)
        {
            if (Site.SiteID == "")
                return false;

            if (Site.SiteName == "")
                return false;

            if (SelectedSiteTypeCode == null || 
                SelectedSiteTypeCode == "")
                return false;

            return true;

        }
        #endregion
    }

    /// <summary>
    /// SiteInfoWin.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class SiteInfoWin : RadWindow
    {
        public SiteInfoWinModel Model = new SiteInfoWinModel();
        public SiteInfoWin()
        {
            InitializeComponent();

            this.DataContext = Model;
        }
    }
}
