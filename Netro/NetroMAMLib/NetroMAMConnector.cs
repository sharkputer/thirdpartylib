using IctSkCommon.Utils;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using WatsonWebsocket;
using WebSocket4Net;

namespace NetroMAMLib
{
    public class NetroMAMConnector
    {
        MAMConnectInfo _MAMInfo;
        WatsonWsClient _Client = null;

        bool IsReg = false;
        bool IsSubscription = false;

        string TPSerial { get; set; }
        string TPServiceCode { get; set; } = "902";

        public event EventHandler<string> Logging;
        public event EventHandler<string> MessageReceived;
        public event EventHandler Closed;
        public event EventHandler Opened;

        public NetroMAMConnector(MAMConnectInfo mamconnect)
        {
            _MAMInfo = mamconnect;
        }

        void Init()
        {
            _Client.ServerConnected += _Client_ServerConnected;
            _Client.ServerDisconnected += _Client_ServerDisconnected;
            _Client.MessageReceived += _Client_MessageReceived;
            _Client.Logger = Logger;
        }

        void Deinit()
        {
            _Client.ServerConnected -= _Client_ServerConnected;
            _Client.ServerDisconnected -= _Client_ServerDisconnected;
            _Client.MessageReceived -= _Client_MessageReceived;
        }

        public bool Connect(int timeout = 5)
        {
            if (_Client != null)
            {
                _Client.Dispose();
            }

            string StrAddr = $"ws://{_MAMInfo.MAMServerIP}:{_MAMInfo.MAMServerPort}/";

            _Client = new WatsonWsClient(new Uri(StrAddr));
            Init();

            return _Client.StartWithTimeout(timeout); ;
        }

        public void Disconnect()
        {
            if (_Client != null && _Client.Connected)
            {
                //Unsubscription();
                _Client.Stop();
                _Client.Dispose();
                Deinit();
            }
        }

        void RegServerInfo()
        {
            try
            {
                JObject json = new JObject();
                json["cmd"] = 100004;

                JObject body = new JObject();
                body["tpIp"] = _MAMInfo.RecvServerIP;
                body["tpPort"] = int.Parse(_MAMInfo.RecvServerPort);

                json["body"] = body;

                if (_Client.SendAsync(json.ToString()).Result)
                {
                    Logger("Success to try send reg");
                }
                else
                {
                    Logger("Failed to try send reg");
                }
            }
            catch (Exception e)
            {
                LogFile.WriteLog($"RegServerInfo() Error : {e.Message}", "NetroMAMConnector");
            }
        }

        void Subscription()
        {
            try
            {
                JObject json = new JObject();
                json["cmd"] = 100000;

                JObject body = new JObject();
                body["tpSerial"] = int.Parse(TPSerial);
                body["tpServiceCode"] = int.Parse(TPServiceCode);

                json["body"] = body;

                if (_Client.SendAsync(json.ToString()).Result)
                {
                    Logger("Success to try send subscription");
                }
                else
                {
                    Logger("Failed to try send subscription");
                }
            }
            catch (Exception e)
            {
                LogFile.WriteLog($"Subscription() Error : {e.Message}", "NetroMAMConnector");
            }

        }

        void Unsubscription()
        {
            try
            {
                JObject json = new JObject();
                json["cmd"] = 100002;

                JObject body = new JObject();
                body["tpSerial"] = int.Parse(TPSerial);
                body["tpServiceCode"] = int.Parse(TPServiceCode);

                json["body"] = body;

                if (_Client.SendAsync(json.ToString()).Result)
                {
                    Logger("Success to try send unsubscription");
                }
                else
                {
                    Logger("Failed to try send unsubscription");
                }
            }
            catch (Exception e)
            {
                LogFile.WriteLog($"Subscription() Error : {e.Message}", "NetroMAMConnector");
            }

        }

        private void _Client_ServerConnected(object sender, EventArgs e)
        {
            Logger("Connected");

            if (Opened != null)
            {
                Opened(this, e);
            }

            RegServerInfo();
        }

        private void _Client_ServerDisconnected(object sender, EventArgs e)
        {
            Logger("Disconnected");

            if (Closed != null)
            {
                Closed(this, e);
            }
        }

        private void _Client_MessageReceived(object sender, WatsonWebsocket.MessageReceivedEventArgs args)
        {           
            try
            {
                string msg = "";

                if (args.Data != null &&
                    args.Data.Length > 0)
                {
                    msg = Encoding.UTF8.GetString(args.Data);
                    JObject data = JObject.Parse(msg);

                    // 서드파티 객체 데이터 받음
                    if (data.ContainsKey("noti"))
                    {
                        if (MessageReceived != null)
                        {
                            MessageReceived(this, msg);
                        }

                        //Logger($"Detect Recv\n{data.ToString()}");

                        // 데이터 로그는 용량 매우 큼
                        Logger($"Detect Recv");

                    }
                    // 서드파티 등록(Reg) OK 
                    else if (data["cmd"].ToString() == "100005")
                    {
                        if (data["errorCode"].ToString() == "0" &&
                            data["msg"].ToString() == "ok")
                        {
                            IsReg = true;
                            TPSerial = data["res"]["tpSerial"].ToString();

                            if (TPSerial == "")
                            {
                                Logger("TPSerial is Null");
                                return;
                            }

                            Logger($"Reg Success Recv\n{data.ToString()}");

                            Subscription();
                        }
                    }
                    // 서드파티 객체 데이터 스트리밍 (구독) 시작 OK
                    else if (data["cmd"].ToString() == "100001")
                    {
                        if (data["errorCode"].ToString() == "0" &&
                            data["msg"].ToString() == "ok")
                        {
                            IsSubscription = true;
                            Logger($"Subscription Start Success Recv\n{data.ToString()}");
                        }
                    }
                    // 서드파티 객체 데이터 스트리밍 (구독) 중지 OK
                    else if (data["cmd"].ToString() == "100003")
                    {
                        if (data["errorCode"].ToString() == "0" &&
                            data["msg"].ToString() == "ok")
                        {
                            IsSubscription = false;
                            Logger($"Subscription Stop Success Recv\n{data.ToString()}");
                        }
                    }
                    // 그 외에 Recv
                    else
                    {
                        Logger($"Other Recv\n{data.ToString()}");
                    }
                }
            }
            catch(Exception e)
            {
                Logger($"MessageReceived Exception : {e.Message}");
                return;
            }
        }

        void Logger(string msg)
        {
            msg = $"Server IP : {_MAMInfo.MAMServerIP}, Port : {_MAMInfo.MAMServerPort}  -> {msg}";
            LogFile.WriteLog(msg, "NetroMAMConnector");

            if (Logging != null)
            {
                Logging(this, msg);
            }
        }

    }
}
