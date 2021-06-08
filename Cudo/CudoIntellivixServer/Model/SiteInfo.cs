using CudoIntellivixLib.Web;
using IctSkUtils;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using log4net;

namespace CudoIntellivixServer.Model
{
    public class SiteInfo : Notifier
    {
        private readonly ILog log = LogManager.GetLogger(typeof(SiteInfo));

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

        public SiteInfo(String siteId)
        {
            SiteID = siteId;

            LastDetectTime = DateTime.Now;
            LastUpdateTime = DateTime.Now;

            ForwardCount = 0;
            BackwardCount = 0;

            Title = "";
            OperMsg = "준비중입니다.";

            DeviceList = new ObservableCollection<DeviceInfo>();
        }

        public void SendEventLed()
        {
            foreach (DeviceInfo dev in DeviceList)
            {
                if(dev.DevType == "006")
                {
                    String strUri = $"http://{dev.IP}:{dev.Port}";                    

                    JObject obj = new JObject();
                    obj["event_code"] = "31";

                    try
                    {
                        String strSendData = obj.ToString();

                        log.Debug($"전광판 데이터 전달: {strUri} - {strSendData}");

                        SendWebMessage(strUri, strSendData, null);
                    }
                    catch(Exception ex)
                    {
                        log.Error(ex.Message);
                        return;
                    }
                }
            }
        }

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
    }
}
