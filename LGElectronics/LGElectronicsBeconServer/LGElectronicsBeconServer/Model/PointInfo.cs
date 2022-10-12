using IctSkCommon.Utils;
using PointService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace LGElectronicsBeconServer.Model
{
    public class PointInfo
    {
        #region [ Public Prop ]

        public string Id { get; set; }

        public string Name { get; set; }

        public string Path { get; set; }

        public pointValue CurruntValue { get; set; } = new pointValue();

        #endregion

        #region [ Public Static Func ]

        public static List<PointInfo> GetPointsFromXml(string xmlpath)
        {
            List<PointInfo> Points = null;

            try
            {
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.Load(xmlpath);

                XmlNode logicalfolder = xmlDoc.SelectSingleNode("logicalfolder");
                XmlNode logicalpoints = logicalfolder.SelectSingleNode("logicalpoints");

                foreach (XmlNode lpt in logicalpoints.ChildNodes)
                {
                    PointInfo Point = new PointInfo();

                    Point.Id = lpt.Attributes["id"].Value;
                    Point.Name = lpt.Attributes["nm"].Value;
                    Point.Path = lpt.Attributes["pth"].Value;

                    (Points ?? (Points = new List<PointInfo>())).Add(Point);
                }
            }
            catch(Exception ex)
            {
                LogFile.WriteLog($"GetPointsFromXml Error\n(Msg)\n{ex.Message}\n(StackTrace)\n{ex.StackTrace}");
            }

            return Points;
        }

        #endregion
    }
}
