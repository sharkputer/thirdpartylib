using IctSkCommon.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace LGElectronicsBeconServer.Model
{
    public class SiteInfo
    {

        #region [ Public Prop ]

        public string Name { get; set; }

        public string Id { get; set; }

        public List<PointInfo> Points { get; set; } = new List<PointInfo>();

        #endregion

        #region [ Public Static Func ]

        public static List<SiteInfo> GetSitesFromXml(string xmlpath)
        {
            List<SiteInfo> Sites = null;

            try
            {
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.Load(xmlpath);

                XmlNode station_node = xmlDoc.SelectSingleNode("station");
                XmlNode logicalobjectfolders = station_node.SelectSingleNode("logicalobjectfolders");

                foreach (XmlNode fd in logicalobjectfolders.ChildNodes)
                {
                    SiteInfo site = new SiteInfo();
                    site.Name = fd.Attributes["nm"].Value;
                    site.Id = fd.Attributes["id"].Value;

                    (Sites ?? (Sites = new List<SiteInfo>())).Add(site);
                }
            }
            catch(Exception ex)
            {
                LogFile.WriteLog($"GetSitesFromXml Error\n(Msg)\n{ex.Message}\n(StackTrace)\n{ex.StackTrace}");
            }

            return Sites;
        }

        #endregion
    }
}
