using IctSkCommon;
using IctSkCommon.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace LGElectronicsBeconServer.Model
{
    public class SiteInfo : Notifier
    {

        #region [ Public Prop ]

        private string _Name = "";
        public string Name
        {
            get { return _Name; }
            set { _Name = value; OnPropertyChanged("Name"); }
        }

        public string SiteCD { get; set; }
        public string Id { get; set; }

        public List<PointInfo> Points { get; set; } = new List<PointInfo>();

        public DateTime LastPointsDataRecv = DateTime.Now;

        public bool LastConnectErrorValue { get; set; } = false;
        public bool LastWattError { get; set; } = false;
        public bool LastACError { get; set; } = false;
        public bool LastAirCleanerError { get; set; } = false;

        private string _AC_RunState;
        /// <summary>
        /// 에어컨 기동상태
        /// </summary>
        public string AC_RunState
        {
            get { return _AC_RunState; }
            set { _AC_RunState = value; OnPropertyChanged("AC_RunState"); }
        }

        private string _AC_ErrorCode;
        /// <summary>
        /// 에어컨 에러코드
        /// </summary>
        public string AC_ErrorCode
        {
            get { return _AC_ErrorCode; }
            set { _AC_ErrorCode = value; OnPropertyChanged("AC_ErrorCode"); }
        }

        private string _AC_SetTemp;
        /// <summary>
        /// 에어컨 설정온도
        /// </summary>
        public string AC_SetTemp
        {
            get { return _AC_SetTemp; }
            set { _AC_SetTemp = value; OnPropertyChanged("AC_SetTemp"); }
        }

        private string _Site_CurrentTemp;
        /// <summary>
        /// 쉼터 현재 온도
        /// </summary>
        public string Site_CurrentTemp
        {
            get { return _Site_CurrentTemp; }
            set { _Site_CurrentTemp = value; OnPropertyChanged("Site_CurrentTemp"); }
        }

        private string _AC_LockState;
        /// <summary>
        /// 에어컨 잠금 여부
        /// </summary>
        public string AC_LockState
        {
            get { return _AC_LockState; }
            set { _AC_LockState = value; OnPropertyChanged("AC_LockState"); }
        }

        private string _AC_RunCode;
        /// <summary>
        /// 에어컨 운전모드 코드
        /// </summary>
        public string AC_RunCode
        {
            get { return _AC_RunCode; }
            set { _AC_RunCode = value; OnPropertyChanged("AC_RunCode"); }
        }

        private string _AC_RunPower;
        /// <summary>
        /// 에어컨 바람세기
        /// </summary>
        public string AC_RunPower
        {
            get { return _AC_RunPower; }
            set { _AC_RunPower = value; OnPropertyChanged("AC_RunPower"); }
        }

        private string _AutoDoor;
        /// <summary>
        /// 자동문
        /// </summary>
        public string AutoDoor
        {
            get { return _AutoDoor; }
            set { _AutoDoor = value; OnPropertyChanged("AutoDoor"); }
        }

        private string _TIC;
        /// <summary>
        /// 열화상 제어
        /// </summary>
        public string TIC
        {
            get { return _TIC; }
            set { _TIC = value; OnPropertyChanged("TIC"); }
        }

        private string _OutDoorButton;
        /// <summary>
        /// 출입문 외부버튼
        /// </summary>
        public string OutDoorButton
        {
            get { return _OutDoorButton; }
            set { _OutDoorButton = value; OnPropertyChanged("OutDoorButton"); }
        }

        private string _Watt;
        /// <summary>
        /// 전력
        /// </summary>
        public string Watt
        {
            get { return _Watt; }
            set { _Watt = value; OnPropertyChanged("Watt"); }
        }

        private string _WattHour;
        /// <summary>
        /// 전력량
        /// </summary>
        public string WattHour
        {
            get { return _WattHour; }
            set { _WattHour = value; OnPropertyChanged("WattHour"); }
        }

        private string _AirCleaner;
        /// <summary>
        /// 공기정화기
        /// </summary>
        public string AirCleaner
        {
            get { return _AirCleaner; }
            set { _AirCleaner = value; OnPropertyChanged("AirCleaner"); }
        }

        public bool IsACError
        {
            get { return AC_ErrorCode == "0" ? false : true; }
        }

        public bool IsWattError
        {
            get { return Watt == "0" ? true : false; }
        }

        public bool IsAirCleanerError
        {
            get { return GlobalVariable.ConvertYN(AirCleaner) == "N" ? true : false; }
        }

        public bool IsAllNullError
        {
            get
            {
                if ((AC_RunState == null) &&
                    (AC_ErrorCode == null) &&
                    (AC_SetTemp == null) &&
                    (Site_CurrentTemp == null) &&
                    (AC_LockState == null) &&
                    (AC_RunCode == null) &&
                    (AC_RunPower == null) &&
                    (AutoDoor == null) &&
                    (TIC == null) &&
                    (OutDoorButton == null) &&
                    (Watt == null) &&
                    (WattHour == null) &&
                    (AirCleaner == null)) 
                {
                    return true;
                }
                else { return false; }
            }
        }

        public bool IsRecvTimeOverError
        {
            get
            {
                DateTime CheckT = DateTime.Now.AddSeconds(-1 * GlobalVariable.Instance().DataRecvInterval.TotalSeconds);

                if (DateTime.Compare(CheckT, LastPointsDataRecv) > 0)
                    return true;
                else
                    return false;
            }
        }

        public bool IsConnectError
        {
            get
            {
                return IsAllNullError || IsRecvTimeOverError;
            }
        }

        #endregion

        #region [ Public Func ]

        public void UpdateData()
        {
            AC_RunState = Points.LastOrDefault(x => x.Name == "IDU_기동정지")?.CurruntValue?.presentValue;
            AC_ErrorCode = Points.LastOrDefault(x => x.Name == "IDU_에러코드")?.CurruntValue?.presentValue;
            AC_SetTemp = Points.LastOrDefault(x => x.Name == "IDU_설정온도")?.CurruntValue?.presentValue;
            Site_CurrentTemp = Points.LastOrDefault(x => x.Name == "IDU_실내온도")?.CurruntValue?.presentValue;
            AC_LockState = Points.LastOrDefault(x => x.Name == "IDU_잠금")?.CurruntValue?.presentValue;
            AC_RunCode = Points.LastOrDefault(x => x.Name == "IDU_운전모드_에어컨")?.CurruntValue?.presentValue;
            AC_RunPower = Points.LastOrDefault(x => x.Name == "IDU_바람세기")?.CurruntValue?.presentValue;
            AutoDoor = Points.LastOrDefault(x => x.Name == "자동문" || x.Name == "자동문강제")?.CurruntValue?.presentValue;
            TIC = Points.LastOrDefault(x => x.Name == "열화상카메라")?.CurruntValue?.presentValue;
            OutDoorButton = Points.LastOrDefault(x => x.Name == "출입문외부버튼")?.CurruntValue?.presentValue;
            Watt = Points.LastOrDefault(x => x.Name == "한전_수전 유효전력")?.CurruntValue?.presentValue;
            WattHour = Points.LastOrDefault(x => x.Name == "한전_수전 적산 유효전력량")?.CurruntValue?.presentValue;
            AirCleaner = Points.LastOrDefault(x => x.Name == "공기정화기")?.CurruntValue?.presentValue;
        }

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
