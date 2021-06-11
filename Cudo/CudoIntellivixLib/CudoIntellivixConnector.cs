using CudoIntellivixLib.Web;
using log4net;
using log4net.Config;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Threading;
using WebSocket4Net;

namespace CudoIntellivixLib
{
    public class CudoIntellivixConnector
    {
        private readonly ILog log = LogManager.GetLogger(typeof(CudoIntellivixConnector));

        public event EventHandler<Exception> Error;
        public event EventHandler<String> MessageReceived;
        public event EventHandler Closed;
        public event EventHandler Opened;

        public const int DEFAULT_WEB_PORT = 7681;

        public String APIKey { set; get; }
        public VAChannelInfo VAChInfo { set; get; }

        protected String IP = "";
        protected int WebPort = DEFAULT_WEB_PORT;

        protected DispatcherTimer KeepAliveTimer = null;
        protected WebSocket WebSock = null;

        protected string UserID { set; get; }
        protected string UserPwd { set; get; }

        public CudoIntellivixConnector(String strIP, int nPort = DEFAULT_WEB_PORT)
        {
            XmlConfigurator.Configure(new FileInfo("CudoIntellivixLibLogConfig.xml"));

            IP = strIP;
            WebPort = nPort;
            KeepAliveTimer = null;
            APIKey = "";
        }

        public async Task<bool> Login(String strID, String strPwd)
        {
            String strUri = $"http://{IP}:{WebPort}/users/login";
            bool bRet = false;

            JObject obj = new JObject();
            obj["id"] = strID;
            obj["pw"] = strPwd;

            String strSendData = obj.ToString();

            String strRet = await SendWebMessage(strUri, strSendData, null);

            if(strRet != null)
            {
                JObject objRet = JObject.Parse(strRet);

                APIKey = objRet["api-key"].ToString();
                bRet = true;

                if (KeepAliveTimer == null)
                {
                    KeepAliveTimer = new DispatcherTimer();
                    KeepAliveTimer.Tick += KeepAliveTimer_Tick;
                }

                KeepAliveTimer.Interval = TimeSpan.FromSeconds(60 * 5); // 5분에 한번씩 keepalive 전송
                KeepAliveTimer.Start();                
            }

            return bRet;
        }

        public async Task<String> SendWebMessage(String strUri, String strSendData, 
            Dictionary<string, string> headers, String method = null)
        {
            String strRet = "";

            log.Debug($"Uri = {strUri}");
            log.Debug($"Send Data = {strSendData}");

            try
            {
                using (MyWebClient client = new MyWebClient())
                {
                    client.TimeOut = 2000;
                    client.Headers[HttpRequestHeader.ContentType] = "application/json; charset=utf-8";

                    if(headers != null)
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

        private void KeepAliveTimer_Tick(object sender, EventArgs e)
        {
            SendKeepAliveMessage();            
        }

        public async void SendKeepAliveMessage()
        {
            String strUri = $"http://{IP}:{WebPort}/keepalive";
            String strRet = "";
            Dictionary<string, string> header = new Dictionary<string, string>();
            header.Add("api-key", APIKey);

            strRet = await SendWebMessage(strUri, "", header, "PUT");

            if(strRet == null)
            {
                log.Error("KeepAliveMessage => Error !!!");

                // Stop
                Stop();

                Thread.Sleep(3500);

                await Start(UserID, UserPwd);

                return;
            }
            else
            {
                log.Debug($"KeepAliveMessage => Success !!!");
            }
        }

        public async void Logout()
        {
            String strUri = $"http://{IP}:{WebPort}/users/login";
            String strRet = "";
            Dictionary<string, string> header = new Dictionary<string, string>();
            header.Add("api-key", APIKey);

            strRet = await SendWebMessage(strUri, "", header, "DELETE");

            if (strRet == null)
            {
                log.Error("Logout => Error !!!");
                return;
            }
            
            APIKey = "";
            KeepAliveTimer.Stop();
        }

        public async Task<VAChannelInfo> GetChannelInfo()
        {
            String strUri = $"http://{IP}:{WebPort}/devices/vaChannels?get=id,pw,ip,port";
            String strRet = "";
            Dictionary<string, string> header = new Dictionary<string, string>();
            header.Add("api-key", APIKey);

            strRet = await SendWebMessage(strUri, "", header, "GET");

            if (strRet == null)
            {
                log.Error("GetChannelInfo => Error !!!");
                return null;
            }

            log.Debug($"Get Channel Info => {strRet}");

            VAChInfo = JsonConvert.DeserializeObject<VAChannelInfo>(strRet);

            return VAChInfo;
        }

        public bool ConnectWebSocket()
        {
            if (WebSock != null)
                DisconnectWebSocket();

            String strAddr = $"ws://{IP}:{WebPort}/vaMetadata?evtMeta=begun&api-key={APIKey}";

            WebSock = new WebSocket(strAddr, "va-metadata");
            WebSock.Opened += WebSock_Opened;
            WebSock.Error += WebSock_Error;
            WebSock.Closed += WebSock_Closed;
            WebSock.MessageReceived += WebSock_MessageReceived;

            try
            {
                WebSock.Open();
            }
            catch (Exception ex)
            {
                log.Error($"Connect web socket => {ex.Message}");
                return false;
            }

            return true;
        }

        public void DisconnectWebSocket()
        {
            if (WebSock == null)
                return;

            WebSock.Opened -= WebSock_Opened;
            WebSock.Error -= WebSock_Error;
            WebSock.Closed -= WebSock_Closed;
            WebSock.MessageReceived -= WebSock_MessageReceived;

            WebSock.Close();

            WebSock = null;
        }

        private void WebSock_MessageReceived(object sender, MessageReceivedEventArgs e)
        {
            String msg = e.Message;
            log.Debug($"Message = {msg}");

            if (MessageReceived != null)
                MessageReceived(this, msg);
        }

        private void WebSock_Closed(object sender, EventArgs e)
        {
            log.Debug($"IP={IP}, Port={WebPort} WebSocket Close!!");

            if (Closed != null)
                Closed(this, e);
        }

        private void WebSock_Error(object sender, SuperSocket.ClientEngine.ErrorEventArgs e)
        {
            log.Error($"IP={IP}, Port={WebPort} WebSocket Error!!");
            log.Error(e.Exception.Message);

            if (Error != null)
                Error(this, e.Exception);
        }

        private void WebSock_Opened(object sender, EventArgs e)
        {
            log.Debug($"IP={IP}, Port={WebPort} WebSocket Connect!!");
            if (Opened != null)
                Opened(this, e);
        }

        public async Task<bool> Start(String id, String pwd)
        {
            UserID = id;
            UserPwd = pwd;

            bool ret = await Login(id, pwd);

            if (ret == false)
                return false;

            await GetChannelInfo();

            if (VAChInfo == null)
                return false;

            ret = ConnectWebSocket();

            return ret;
        }

        public void Stop()
        {
            DisconnectWebSocket();

            Logout();
        }

        public String GetCamearIPByUID(int uid)
        {
            foreach(VAChannel va in VAChInfo.VAChannels)
            {
                if(va.UID == uid)
                {
                    if (va.CamInfo != null)
                        return va.CamInfo.IP;
                }
            }

            return "";
        }
    }
}
