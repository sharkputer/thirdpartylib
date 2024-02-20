using CudoIntellivixLib.Web;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using log4net;
using IctSkCommon;
using static IctSkCommon.Client.WebClientRequest;
using CudoIntellivixLib;
using IctSkCommon.Utils;
using System.IO;
using IctSkCommon.LED;
using static IctSkCommon.LED.Dabit;
using static IctSkCommon.LED.NonPCLED;
using System.Threading;
using IctSkUtils.Utils;

namespace CudoIntellivixServer.Model
{
    public class SiteInfo : Notifier
    {
        private readonly ILog log = LogManager.GetLogger(typeof(SiteInfo));
        private static bool IsRun { get; set; } = true;

        public String SiteID { set; get; }
        public String SiteName { set; get; }
        public String SiteType { set; get; }
        public String Title { set; get; }
        public String SiteTypeCode { set; get; }

        private DateTime _LastDetectTime;
        public DateTime LastDetectTime {
            set { _LastDetectTime = value; OnPropertyChanged("LastDetectTime"); }
            get { return _LastDetectTime; }
        }

        public DateTime LastUpdateTime { set; get; }

        private Int32 _ForwardCount;
        public Int32 ForwardCount
        {
            set { _ForwardCount = value; OnPropertyChanged("ForwardCount"); }
            get { return _ForwardCount; }
        }

        private Int32 _BackwardCount;
        public Int32 BackwardCount
        {
            set { _BackwardCount = value; OnPropertyChanged("BackwardCount"); }
            get { return _BackwardCount; }
        }

        public ObservableCollection<DeviceInfo> DeviceList { set; get; }

        private String _OperMsg;
        public String OperMsg
        {
            set { _OperMsg = value; OnPropertyChanged("OperMsg"); }
            get { return _OperMsg; }
        }

        public SiteInfo()
        {
            SiteID = "";

            LastDetectTime = DateTime.Now;
            LastUpdateTime = DateTime.Now;

            ForwardCount = 0;
            BackwardCount = 0;

            Title = "";
            OperMsg = "준비중입니다.";

            DeviceList = new ObservableCollection<DeviceInfo>();
        }

        public SiteInfo(String siteId)
            : this()
        {
            SiteID = siteId;
        }

        public void SendEventLed()
        {
            foreach (DeviceInfo dev in DeviceList)
            {
                String strUri = $"http://{dev.IP}:{dev.Port}";
                JObject obj = new JObject();

                if (dev.DevType == "006")
                {
                    obj["event_code"] = "31";
                }
                else if (dev.DevType == "025") // 전광판 서버 타입
                {
                    strUri = $"http://{GlobalVariable.Instance().LEDServerIP}:{GlobalVariable.Instance().LEDServerPort}";
                    MakeLedMsg(obj, dev);
                }
                else
                    continue;

                try
                {
                    String strSendData = obj.ToString();

                    log.Debug($"전광판 데이터 전달: {strUri} - {strSendData}");

                    SendWebMessage(strUri, strSendData, null);
                }
                catch (Exception ex)
                {
                    log.Error(ex.Message);
                    return;
                }
            }
        }

        #region [ 제주 클린하우스 건만 사용 ]
        //==============================================================================
        // 제주 클린하우스건으로 작업 (추후 통합해야 함)
        //==============================================================================
        private void MakeLedMsg(JObject obj, DeviceInfo dev)
        {
            obj["ip"] = dev.IP;
            obj["port"] = dev.Port;
            obj["led"] = "1000";
            obj["cmd"] = "1000";

            string [] str = LoadWeeklyString();
            obj["text"] = Convert.ToBase64String(Encoding.Default.GetBytes(str[0]));
            obj["bg"] = str[1];
            obj["fg"] = str[2];

            if(AppConfiguration.GetAppConfig("Led_Disp_Time") != "")
                obj["time"] = AppConfiguration.GetAppConfig("Led_Disp_Time");

            if (AppConfiguration.GetAppConfig("Led_entry") != "")
                obj["entry"] = AppConfiguration.GetAppConfig("Led_entry");

            if (AppConfiguration.GetAppConfig("Led_exit") != "")
                obj["exit"] = AppConfiguration.GetAppConfig("Led_exit");

            if (AppConfiguration.GetAppConfig("Led_speed") != "")
                obj["speed"] = AppConfiguration.GetAppConfig("Led_speed");

        }

        private string[] LoadWeeklyString()
        {
            string [] str = new string[3];

            // default text/colors
            str[0] = "";
            str[1] = "b";
            str[2] = "r";

            switch (DateTime.Now.DayOfWeek)
            {
                case DayOfWeek.Monday:
                    str[0] = AppConfiguration.GetAppConfig("Monday_Text");
                    str[1] = AppConfiguration.GetAppConfig("Monday_Bg");
                    str[2] = AppConfiguration.GetAppConfig("Monday_Fg");
                    break;
                case DayOfWeek.Tuesday:
                    str[0] = AppConfiguration.GetAppConfig("Tuesday_Text");
                    str[1] = AppConfiguration.GetAppConfig("Tuesday_Bg");
                    str[2] = AppConfiguration.GetAppConfig("Tuesday_Fg");
                    break;
                case DayOfWeek.Wednesday:
                    str[0] = AppConfiguration.GetAppConfig("Wednesday_Text");
                    str[1] = AppConfiguration.GetAppConfig("Wednesday_Bg");
                    str[2] = AppConfiguration.GetAppConfig("Wednesday_Fg");
                    break;
                case DayOfWeek.Thursday:
                    str[0] = AppConfiguration.GetAppConfig("Thursday_Text");
                    str[1] = AppConfiguration.GetAppConfig("Thursday_Bg");
                    str[2] = AppConfiguration.GetAppConfig("Thursday_Fg");
                    break;
                case DayOfWeek.Friday:
                    str[0] = AppConfiguration.GetAppConfig("Friday_Text");
                    str[1] = AppConfiguration.GetAppConfig("Friday_Bg");
                    str[2] = AppConfiguration.GetAppConfig("Friday_Fg");
                    break;
                case DayOfWeek.Saturday:
                    str[0] = AppConfiguration.GetAppConfig("Saturday_Text");
                    str[1] = AppConfiguration.GetAppConfig("Saturday_Bg");
                    str[2] = AppConfiguration.GetAppConfig("Saturday_Fg");
                    break;
                case DayOfWeek.Sunday:
                    str[0] = AppConfiguration.GetAppConfig("Sunday_Text");
                    str[1] = AppConfiguration.GetAppConfig("Sunday_Bg");
                    str[2] = AppConfiguration.GetAppConfig("Sunday_Fg");
                    break;
            }

            return str;
        }
        #endregion



        public async Task<String> SendWebMessage(String strUri, String strSendData,
            Dictionary<string, string> headers, String method = null)
        {
            String strRet = "";

            try
            {
                using (MyWebClient client = new MyWebClient())
                {
                    client.Headers[HttpRequestHeader.ContentType] = "application/json; charset=utf-8";

                    if (headers != null)
                    {
                        foreach (var h in headers)
                        {
                            client.Headers.Add(h.Key, h.Value);
                        }
                    }

                    client.TimeOut = 3000;

                    if (method == null)
                    {
                        strRet = await client.UploadStringTaskAsync(new Uri(strUri), strSendData);
                    }
                    else if (method == "GET")
                    {
                        strRet = await client.DownloadStringTaskAsync(new Uri(strUri));
                    }
                    else
                    {
                        strRet = await client.UploadStringTaskAsync(new Uri(strUri),
                            method, strSendData);
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error($"[Exception] - {ex.Message}");
                return null;
            }

            log.Debug($"전광판 전송 완료 = {strUri}");

            return strRet;
        }

        public DeviceInfo GetDeviceInfoByIP(String strIP)
        {
            foreach (DeviceInfo d in DeviceList)
            {
                if (d.IP == strIP)
                    return d;
            }

            return null;
        }

        public void AddPeopleCount()
        {
            ForwardCount++;
        }

        public async Task SendRealTimeLed()
        {
            try
            {
                if (!IsRun) return;

                IsRun = false;

                string serverIP = GlobalVariable.Instance().LEDServerIP;
                string serverPort = GlobalVariable.Instance().LEDServerPort;

                string Text = "보행자 통행중";

                List<PropertyColor> TextColor = new List<PropertyColor>();
                List<PropertyColor> BackGroundColor = new List<PropertyColor>();

                for (int i = 0; i < Text.Length; i++)
                {
                    TextColor.Add(PropertyColor.Red);
                    BackGroundColor.Add(PropertyColor.Black);
                }

                int cnt = 0;

                DateTime dt = DateTime.Now;

                while ((DateTime.Now - dt).Minutes < 8)
                {
                    LEDTcpDabit result = null;

                    if (cnt % 2 == 0)
                    {
                        result = Dabit.SendMessageJC(serverIP, Convert.ToInt32(serverPort), 0, Text, TextColor, BackGroundColor, StayTime.Sec_2, Effect.Stop, EffectSpeed.Speed_5);
                        Thread.Sleep(1200);
                    } else
                    {
                        result = Dabit.SendMessageJC(serverIP, Convert.ToInt32(serverPort), 0, " ", new List<PropertyColor> { PropertyColor.Red }, new List<PropertyColor> { PropertyColor.Black }, StayTime.Sec_1, Effect.Stop, EffectSpeed.Speed_5);
                        Thread.Sleep(500);
                    }

                    if (result.IsSuccess)
                    {
                        LogFile.WriteLog($"[{SiteID}] LED 전광판 실시간 전송 완료... {cnt}번째");
                    }
                    else
                    {
                        LogFile.WriteLog($"[{SiteID}] LED 전광판 실시간 전송 실패... {cnt}번째");
                    }

                    cnt++;
                }

                IsRun = true;

                return;
            } catch (Exception e)
            {
                LogFile.WriteLog($"Exception - {e.Message}");
                return;
            }
        }


        public void SendEmergencyBell(string extInfo)
        {
            string serverIP = GlobalVariable.Instance().EmergencyBellServerIP;
            string serverPort = GlobalVariable.Instance().EmergencyBellServerPort;

            string strUrl = $"http://{serverIP}:{serverPort}/c2c.php?phone={extInfo}&exten=00";

            var httpWebRequest = (HttpWebRequest)WebRequest.Create(strUrl);
            httpWebRequest.Method = "GET";

            var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
            httpResponse.Close();
            httpResponse.Dispose();
        }

        public async Task SendEvent(DeviceInfo dev, VAEvt eventdata, byte[] imagedata)
        {
            string eventtype = GlobalVariable.Instance().CUDOEvtType2WebEvtType((CudoEventType)eventdata.EventType);
            if (eventtype == "00")
                return;

            DateTime NowTime = DateTime.Now;
            string imagefolder = $@"EventImage\{SiteID}\";
            string imagepath = $@"{imagefolder}{NowTime.ToString("yyyyMMddHHmmssfff")}.png";

            if (!Directory.Exists(imagefolder))
                Directory.CreateDirectory(imagefolder);

            //await GlobalVariable.Instance().GetCaptureImage(dev, imagepath);

            File.WriteAllBytes(imagepath, imagedata);
            ReqUploadCUDOEventData(eventdata, imagepath);
        }

        public void ReqUploadCUDOEventData(VAEvt eventdata, string imagepath)
        {
            bool Result = false;

            string URL = GlobalVariable.Instance().EPImageServerURL;

            RequestMultipart multipart = new RequestMultipart(URL);


            DateTime eventtime = DateTime.ParseExact(eventdata.DetectTime, "yyyyMMddTHHmmss.fff", null);
            // event_date_time
            multipart.AddParam("event_date_time", new FormText() { Text = eventtime.ToString("yyyyMMddHHmmssf") });

            // shelter_cd
            multipart.AddParam("shelter_cd", new FormText() { Text = SiteID });

            string eventtype = GlobalVariable.Instance().CUDOEvtType2WebEvtType((CudoEventType)eventdata.EventType);
            // event_type
            multipart.AddParam("event_type", new FormText() { Text = eventtype });

            // LPR Image
            multipart.AddParam($"image_1", new FormFile()
            {
                ContentType = ContentTypes.JPEG,
                FilePath = imagepath
            });

            ResponseData ResData = multipart.Send();

            if (ResData.IsSuccess)
            {
                try
                {
                    JObject ResJson = JObject.Parse(ResData.Response);
                    if (ResJson.ContainsKey("result_code"))
                    {
                        if (int.Parse(ResJson["result_code"].ToString()) == 0)
                        {
                            Result = true;
                        }
                        else
                            Result = false;

                    }
                    else
                        Result = false;

                }
                catch
                {
                    Result = false;

                }
            }
            else
            {
                LogFile.WriteLog($"ReqUploadImageData Request Error\n(Exception)\n{ResData.Ex.Message}");
                Result = false;
            }

            if (Result)
            {
                LogFile.WriteLog($"[{SiteID}] {eventtype} 이벤트 데이터 전송 성공");
            }
            else
            {
                LogFile.WriteLog($"[{SiteID}] {eventtype} 이벤트 데이터 전송 실패");
            }
        }
    }
}
