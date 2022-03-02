using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using log4net;
using System.Windows.Threading;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Net;
using System.IO;
using System.Threading;
using IctSkCommon.Utils;

namespace InnodepVMSLib
{
    public class InnodepVMSConnector
    {
        private readonly ILog log = LogManager.GetLogger(typeof(InnodepVMSConnector));

        public delegate void ReceiveEventHandler(object sender, string data);
        public event ReceiveEventHandler OnRecvEvent;

        private VMSConnectInfo _VMSInfo;

        public string AuthToken { set; get; }
        public string VmsID { set; get; }
        public string GroupSerial { set; get; }
        public string UserSerial { set; get; }
        public string UserName { set; get; }

        private int _apiSerial = 0;
        private DispatcherTimer _tokenExpireTimer = new DispatcherTimer();
        public bool IsConnected { set; get; }

        public List<DevInfo> Devices = new List<DevInfo>();

        public InnodepVMSConnector(VMSConnectInfo VMSConnect, bool UseKeepAlive = false)
        {
            _VMSInfo = VMSConnect;
            IsConnected = false;

            if(UseKeepAlive)
            {
                _tokenExpireTimer.Tick += _tokenExpireTimer_Tick;
                _tokenExpireTimer.Interval = TimeSpan.FromMinutes(10);
                _tokenExpireTimer.Start();
            }
            
        }

        private void _tokenExpireTimer_Tick(object sender, EventArgs e)
        {
            if(IsConnected)
                KeepAlive();
        }

        public bool Connect(bool forcelogin = false)
        {
            string targetURL = $"http://{_VMSInfo.IP}:{_VMSInfo.Port}/api/login";

            if (forcelogin)
            {
                targetURL = $"{targetURL}?force-login=true";
            }

            string responseFromServer;

            try
            {

                WebRequest request = WebRequest.Create(targetURL);
                request.Timeout = 1000;
                request.Method = "GET";
                request.ContentType = "application/json";
                request.Headers["x-account-id"] = _VMSInfo.UserID;
                request.Headers["x-account-pass"] = _VMSInfo.UserPwd;
                request.Headers["x-account-group"] = "group1";
                request.Headers["x-license"] = _VMSInfo.License;

                using (WebResponse response = request.GetResponse())
                using (Stream dataStream = response.GetResponseStream())
                using (StreamReader reader = new StreamReader(dataStream))
                {
                    responseFromServer = reader.ReadToEnd();

                    JObject obj = JObject.Parse(responseFromServer);

                    JObject result = (JObject)obj["results"];

                    if (result != null)
                    {
                        AuthToken = result["auth_token"]?.ToString();
                        String strApiSerial = result["api_serial"]?.ToString();
                        VmsID = result["vms_id"]?.ToString();
                        GroupSerial = result["grp_serial"]?.ToString();
                        UserSerial = result["user_serial"]?.ToString();
                        UserName = result["user_name"]?.ToString();

                        _apiSerial = Convert.ToInt32(strApiSerial);
                        
                        IsConnected = true;
                    }

                }
            }
            catch (Exception e)
            {
                log.Error($"{e.Message}");
                return false;
            }

            return true;
        }

        public void Disconnect()
        {
            string targetURL = $"http://{_VMSInfo.IP}:{_VMSInfo.Port}/api/logout";
            string responseFromServer;

            try
            {

                WebRequest request = WebRequest.Create(targetURL);
                request.Timeout = 1000;
                request.Method = "DELETE";
                request.ContentType = "application/json";
                request.Headers["x-auth-token"] = AuthToken;

                using (WebResponse response = request.GetResponse())
                using (Stream dataStream = response.GetResponseStream())
                using (StreamReader reader = new StreamReader(dataStream))
                {
                    responseFromServer = reader.ReadToEnd();
                }

                log.Debug(responseFromServer);

            }
            catch (Exception e)
            {
                log.Error($"{e.Message}");
                return;
            }

            IsConnected = false;
            AuthToken = "";
            _apiSerial = 0;
            VmsID = "";
            GroupSerial = "";
            UserSerial = "";
            UserName = "";

            return;
        }

        public void KeepAlive()
        {
            string targetURL = $"http://{_VMSInfo.IP}:{_VMSInfo.Port}/api/keep-alive";
            string responseFromServer;

            try
            {

                WebRequest request = WebRequest.Create(targetURL);
                request.Timeout = 1000;
                request.Method = "GET";
                request.ContentType = "application/json";
                request.Headers["x-auth-token"] = AuthToken;

                using (WebResponse response = request.GetResponse())
                using (Stream dataStream = response.GetResponseStream())
                using (StreamReader reader = new StreamReader(dataStream))
                {
                    responseFromServer = reader.ReadToEnd();
                }

                log.Debug(responseFromServer);

            }
            catch (Exception e)
            {
                log.Error($"{e.Message}");
                return;
            }
            return;
        }

        public string GetRtspUrl(string camIP, DateTime dt)
        {
            DevInfo dev = Devices.FirstOrDefault(x => x.DevAddr == camIP);

            if (dev == null)
                return "";

            string targetURL = $"http://{_VMSInfo.IP}:{_VMSInfo.Port}/api/video/rtsp-url/{dev.DevSerial}/0/0";
            targetURL += $@"?speed=10&timestamp={dt.ToString("yyyyMMddHHmmss")}";

            string responseFromServer;
            string RtspURL = "";

            try
            {

                WebRequest request = WebRequest.Create(targetURL);
                request.Timeout = 1000;
                request.Method = "GET";
                request.ContentType = "application/json";
                request.Headers["x-auth-token"] = AuthToken;
                request.Headers["x-api-serial"] = GetApiSerial();

                using (WebResponse response = request.GetResponse())
                using (Stream dataStream = response.GetResponseStream())
                using (StreamReader reader = new StreamReader(dataStream))
                {
                    responseFromServer = reader.ReadToEnd();

                    JObject obj = JObject.Parse(responseFromServer);

                    JObject result = (JObject)obj["results"];

                    if (result != null)
                    {
                        RtspURL = result["url"].ToString();
                    }
                }


            }
            catch (Exception e)
            {
                log.Error($"{e.Message}");
                return "";
            }

            return RtspURL;
        }

        private Object lockObj = new Object();
        public String GetApiSerial()
        {
            lock (lockObj)
            {
                _apiSerial++;
            }

            return _apiSerial.ToString();
        }

        public void GetDevInfo()
        {
            Devices.Clear();

            string targetURL = $"http://{_VMSInfo.IP}:{_VMSInfo.Port}/api/device/list/{UserSerial}/0?dev_only=true";
            string responseFromServer;

            try
            {
                WebRequest request = WebRequest.Create(targetURL);
                request.Timeout = 1000;
                request.Method = "GET";
                request.ContentType = "application/json";
                request.Headers["x-auth-token"] = AuthToken;
                request.Headers["x-api-serial"] = GetApiSerial();

                using (WebResponse response = request.GetResponse())
                using (Stream dataStream = response.GetResponseStream())
                using (StreamReader reader = new StreamReader(dataStream))
                {
                    responseFromServer = reader.ReadToEnd();

                    log.Debug(responseFromServer);

                    JObject obj = JObject.Parse(responseFromServer);

                    JObject result = (JObject)obj["results"];

                    if (result != null)
                    {
                        JArray treenode = (JArray)result["tree"];

                        foreach (JObject x in treenode)
                        {
                            DevInfo dev = JsonConvert.DeserializeObject(x.ToString(), typeof(DevInfo)) as DevInfo;
                            Devices.Add(dev);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                log.Error($"{e.Message}");
                return;
            }

        }

        public bool IsRecvEvent = false;
        Task recvTask = null;
        CancellationTokenSource cts = null;

        public void StartRecvEvent()
        {
            if (IsRecvEvent && recvTask != null)
            {
                StopRecvEvent();
            }

            IsRecvEvent = true;
            cts = new CancellationTokenSource();
            CancellationToken token = cts.Token;

            recvTask = Task.Run(() =>
            {
                string targetURL = $"http://{_VMSInfo.IP}:{_VMSInfo.Port}/api/event/receive?system=true";
                string responseFromServer;

                try
                {
                    WebRequest request = WebRequest.Create(targetURL);
                    request.Timeout = 1000;
                    request.Method = "GET";
                    request.ContentType = "application/json";
                    request.Headers["x-auth-token"] = AuthToken;
                    request.Headers["x-api-serial"] = GetApiSerial();

                    using (WebResponse response = request.GetResponse())
                    using (Stream dataStream = response.GetResponseStream())
                    using (StreamReader reader = new StreamReader(dataStream))
                    {
                        while (IsRecvEvent)
                        {
                            responseFromServer = (string)reader.ReadLine();

                            if (responseFromServer != "" && responseFromServer[0] == '{')
                            {
                                // Json 데이터면 처리
                                OnRecvEvent?.Invoke(this, responseFromServer);
                            }
                            
                        }
                    }
                }
                catch (Exception e)
                {
                    log.Error($"{e.Message}");
                    return;
                }
            }, token);

        }

        public void StopRecvEvent()
        {
            IsRecvEvent = false;

            if (recvTask != null)
            {
                cts.Cancel();
                recvTask = null;
            }
        }

        public void SendLPR(string jsonstr)
        {
            string targetURL = $"http://{_VMSInfo.IP}:{_VMSInfo.Port}/api/event/send-lpr";
            string responseFromServer;

            try
            {
                WebRequest request = WebRequest.Create(targetURL);
                request.Timeout = 1000;
                request.Method = "POST";
                request.ContentType = "application/json";
                request.Headers["x-auth-token"] = AuthToken;
                request.Headers["x-api-serial"] = GetApiSerial();

                using (StreamWriter writer = new StreamWriter(request.GetRequestStream()))
                {
                    writer.Write(jsonstr);
                    writer.Flush();
                }

                using (WebResponse response = request.GetResponse())
                using (Stream dataStream = response.GetResponseStream())
                using (StreamReader reader = new StreamReader(dataStream))
                {
                    responseFromServer = reader.ReadToEnd();

                    //log.Debug(responseFromServer);

                    JObject Resp = JObject.Parse(responseFromServer);

                    if (Resp != null)
                    {
                        if (Resp["message"].ToString() == "Success")
                        {
                            LogFile.WriteLog($"번호인식결과 전송 : 성공\nResp\n{Resp.ToString()}", "Innodep");
                        }
                        else
                        {
                            LogFile.WriteLog($"번호인식결과 전송 : 실패\nResp\n{Resp.ToString()}", "Innodep");
                        }
                    }
                }
            }
            catch (Exception e)
            {
                //log.Error($"{e.Message}");
                LogFile.WriteLog($"SendLPR Error => {e.Message}\n(StackTrace)\n{e.StackTrace}", "Innodep");
                return;
            }
        }
    }

    [JsonObject(MemberSerialization.OptIn)]
    public class DevChInfo
    {
        [JsonProperty("dch_ch")]
        public string DevCh { get; set; }

        [JsonProperty("dch_type")]
        public string DevChType { get; set; }

        [JsonProperty("dch_name")]
        public string DevChName { get; set; }

        [JsonProperty("dch_media")]
        public string DevChMedia { get; set; }

        [JsonProperty("dch_defrec")]
        public string DevChDefrec { get; set; }

        [JsonProperty("dch_opmode")]
        public string DevChOpmode { get; set; }

        [JsonProperty("med")]
        public IList<DevChMediaInfo> Media { set; get; }

        public override string ToString()
        {
            String strRet = "";
            strRet += "dch_ch : " + DevCh + "\r\n";
            strRet += "dch_type : " + DevChType + "\r\n";
            strRet += "dch_name : " + DevChName + "\r\n";
            strRet += "dch_media : " + DevChMedia + "\r\n";
            strRet += "dch_defrec : " + DevChDefrec + "\r\n";
            strRet += "dch_opmode : " + DevChOpmode + "\r\n";
            strRet += "-------------------------------\r\n";
            foreach (DevChMediaInfo c in Media)
            {
                strRet += c.ToString();
            }
            strRet += "-------------------------------\r\n";
            return strRet;
        }

    }

    public class DevChMediaInfo
    {
        [JsonProperty("dchm_serial")]
        public string DevChMediaSerial { get; set; }

        [JsonProperty("dchm_desc")]
        public string DevChMediaDesc { get; set; }

        public override string ToString()
        {
            String strRet = "";
            strRet += "dchm_serial : " + DevChMediaSerial + "\r\n";
            strRet += "dchm_desc : " + DevChMediaDesc + "\r\n";
            return strRet;
        }
    }

    [JsonObject(MemberSerialization.OptIn)]
    public class DevInfo
    {
        [JsonProperty("vms_id")]
        public int VMS_ID { get; set; }

        [JsonProperty("grp_serial")]
        public string GroupSerial { get; set; }

        [JsonProperty("user_serial")]
        public string UserSerial { get; set; }

        [JsonProperty("ctx_serial")]
        public string CtxSerial { set; get; }

        [JsonProperty("node_parent")]
        public string NodeParent { set; get; }

        [JsonProperty("dev_serial")]
        public string DevSerial { set; get; }

        [JsonProperty("model_id")]
        public string ModelID { set; get; }

        [JsonProperty("dev_name")]
        public string DevName { set; get; }

        [JsonProperty("dev_comment")]
        public string DevComment { set; get; }

        [JsonProperty("dev_addr")]
        public string DevAddr { set; get; }

        [JsonProperty("stat_name")]
        public string StatName { set; get; }

        /// LPR 장비를 위한 데이터
        [JsonProperty("dev_ch")]
        public string DevCh { set; get; }

        [JsonProperty("dch_name")]
        public string DchName { set; get; }

        [JsonProperty("site_code")]
        public string SiteCode { set; get; }

        public override string ToString()
        {
            String strRet = "";
            strRet += "dev_serial : " + DevSerial + "\r\n";
            strRet += "model_id : " + ModelID + "\r\n";
            strRet += "dev_name : " + DevName + "\r\n";
            strRet += "dev_comment : " + DevComment + "\r\n";
            strRet += "dev_addr : " + DevAddr + "\r\n";
            strRet += "stat_name : " + StatName + "\r\n";

            return strRet;
        }
    }
}
