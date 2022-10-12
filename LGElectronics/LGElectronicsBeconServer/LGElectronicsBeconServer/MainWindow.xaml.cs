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

namespace LGElectronicsBeconServer
{
    /// <summary>
    /// MainWindow.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class MainWindow : RadWindow
    {
        public MainWindow()
        {
            InitPalette();

            InitializeComponent();

            DoTest();
        }

        void InitPalette()
        {
            StyleManager.ApplicationTheme = new FluentTheme();

            FluentPalette.LoadPreset(FluentPalette.ColorVariation.Dark);
        }

        void DoTest()
        {
            try
            {
                string path = @"C:\Main\Git\CSharp\thirdpartylib\1.Doc\LGElectronicsBecon\ST1\ST1\ST1.xml";
                Sites = SiteInfo.GetSitesFromXml(path);

                foreach (SiteInfo Site in Sites)
                {
                    string site_id = Site.Id;
                    string point_path = $@"C:\Main\Git\CSharp\thirdpartylib\1.Doc\LGElectronicsBecon\ST1\ST1\{site_id}\{site_id}.xml";
                    Site.Points = PointInfo.GetPointsFromXml(point_path);
                }

                string id = "user";
                string pw = "********";

                SystemService.SystemService SS = new SystemService.SystemService();
                string enc_pw = SS.getEncryptString(pw);

                UserService.UserService US = new UserService.UserService();
                var logininfo = US.forcedLogin(id, enc_pw, "tm", "ko");

                List<PointInfo> AllPoints = new List<PointInfo>();

                foreach (SiteInfo site in Sites)
                {
                    AllPoints.AddRange(site.Points);
                }

                string[] PointsPath = new string[AllPoints.Count];

                for (int i = 0; i < AllPoints.Count; i++)
                {
                    PointsPath[i] = $"point:{AllPoints[i].Path}";
                }

                PointService.PointService PS = new PointService.PointService();
                var pointresult = PS.getPointValues(logininfo.clientId, "ST1", PointsPath);

                foreach (var pointvalue in pointresult.pointValues)
                {
                    string pointpath = pointvalue.pointPath;
                    pointpath = pointpath.Replace("point:", "");
                    PointInfo point = GetPointInfoFromPth(pointpath);
                    point.CurruntValue = pointvalue;
                }

                
            }
            catch(Exception ex)
            {

            }


            string ser = JArray.Parse(JsonConvert.SerializeObject(Sites)).ToString();

        }

        List<SiteInfo> Sites = new List<SiteInfo>();
        PointInfo GetPointInfoFromPth(string pointPath)
        {
            PointInfo Point = null;

            foreach (SiteInfo site in Sites)
            {
                foreach (PointInfo point in site.Points)
                {
                    if (point.Path == pointPath)
                    {
                        return point;
                    }
                }
            }

            return Point;
        }
    }
}
