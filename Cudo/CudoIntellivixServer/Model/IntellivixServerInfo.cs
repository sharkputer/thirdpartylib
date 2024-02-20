using CudoIntellivixLib;
using CudoIntellivixServer.Converter;
using CudoIntellivixServer.Web;
using IctSkCommon.Utils;
using log4net;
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

namespace CudoIntellivixServer.Model
{
    public enum CudoEventType
    {
        Loitering = 0,      // 배회
        PassThrough = 1,    // 경로 통과
        MoveDirection =2,   // 방향성 이동
        Entrance = 3,       // 진입
        Exit = 4,           // 진출
        Stop = 5,           // 멈춤
        ThrowAway = 6,      // 버려짐
        CrossingLine = 7,   // 경계션 통과

        Smoke = 8,          //연기
        Fire = 9,           //불꽃
        FallDown = 10,      //쓰러짐
        Grouping = 11,      //군집
        Violence = 12,      //폭력
        Multi_Through = 13, //멀티 경계선 통과
        VehicleAccidet = 14,//차량 사고
        VehicleStop = 15,   //차량 멈춤
        TrafficJam = 16,    //교통 정체
        ChangeColor = 17,   //색상 변화
        VehicleParking = 18,//차량 주차
        Remove = 19,        //제거됨
        DangerLevel = 20,   //위험수위
        RegionColor = 21,   //영역색상
        Visit = 22,         //체류
        OutOfPeople = 23,   //체류-초과인원
        OutOfTime = 24,     //체류-시간초과
        Visit_OnePeople=25, //체류-단독인원체류
        NonMask = 37,       //마스크 미착용
    };

    public class IntellivixServerInfo : ServerInfo
    {
        private readonly ILog log = LogManager.GetLogger(typeof(IntellivixServerInfo));

        private CudoIntellivixConnector CudoConnector;
        public bool Connected { set; get; }

        private List<string> RecvDataList = new List<String>();
        private List<byte[]> RecvBytesList = new List<byte[]>();
        private object Lockobj = new object();
        private object Lockobj2 = new object();
        private Thread ProcThread = null;
        private bool ProcContinue = false;

        public async void ConnectServer()
        {
            if (CudoConnector != null)
                DisconnectServer();

            ProcContinue = true;
            ProcThread = new Thread(() => DoProc());
            ProcThread.Start();

            log.Debug($"Intellivix IP = {IP}, Port ={Port}");

            CudoConnector = new CudoIntellivixConnector(IP, Port);
            CudoConnector.Error += CudoConnector_Error;
            CudoConnector.Opened += CudoConnector_Opened;
            CudoConnector.Closed += CudoConnector_Closed;
            CudoConnector.MessageReceived += CudoConnector_MessageReceived;
            CudoConnector.DataReceived += CudoConnector_DataReceived;

            Connected = await CudoConnector.Start(UserID, UserPwd);
        }

        

        public void DisconnectServer()
        {
            if (CudoConnector == null)
                return;

            CudoConnector.Stop();

            if(ProcThread != null)
            {
                ProcContinue = false;
                ProcThread.Join();
            }
        }

        public void SaveEvtInfo(string strData)
        {
            try
            {
                string path = AppDomain.CurrentDomain.BaseDirectory + "evt";
                Directory.CreateDirectory(path);

                string filename = path + $"//{DateTime.Now.ToString("yyyy-MM-dd-HH-mm-ss-fff")}.evt";

                File.WriteAllText(filename, strData);
            }
            catch(Exception ex)
            {
                log.Error(ex.Message);
                return;
            }
        }

        private void DoProc()
        {
            while (ProcContinue)
            {
                if (!ProcContinue) return;

                int nCount = RecvDataList.Count;

                if (nCount > 0)
                {
                    while (RecvDataList.Count > 0 &&
                        RecvBytesList.Count > 0)
                    {
                        String recvData = "";
                        byte[] recvbytes = null;

                        lock(Lockobj)
                        {
                            recvData = RecvDataList[0];
                            //RecvDataList.RemoveAt(0);
                        }

                        if (recvData == "")
                            continue;

                        lock(Lockobj2)
                        {
                            recvbytes = RecvBytesList[0]; 
                        }

                        if (recvbytes == null)
                            continue;

                        lock (Lockobj) 
                        {
                            RecvDataList.RemoveAt(0);
                        }

                        lock (Lockobj2)
                        {
                            RecvBytesList.RemoveAt(0);
                        }

                        // 2022-09-27, By Pointor - Debug
                        // 이벤트 정보 저장
                        SaveEvtInfo(recvData);

                        JObject obj = JObject.Parse(recvData);

                        if (obj["evt"] != null)
                        {
                            VAEvt eventInfo = JsonConvert.DeserializeObject<VAEvt>(obj["evt"].ToString());

                            // 경계선 통과가 아닐경우 무시 함 --> 상황에 맞게 변경 해야 함
                            //if (eventInfo.EventType != (int)CUDO_EVENT_TYPE.CrossingLine)
                            //    continue;

                            String strIP = CudoConnector.GetCamearIPByUID(eventInfo.UID);

                            log.Debug("EVT IP = " + strIP);

                            if (strIP != "")
                            {
                                //==============================================================================
                                // TODO - 전 / 후방 Count 변경 필요함
                                //==============================================================================
                                foreach(SiteInfo sInfo in GlobalVariable.Instance().Sites)
                                {
                                    if (sInfo != null)
                                    {
                                        DeviceInfo devInfo = sInfo.GetDeviceInfoByIP(strIP);

                                        if (devInfo != null)
                                        {
                                            sInfo.LastDetectTime = DateTime.Now;
                                            CudoEventTypeConverter conv = new CudoEventTypeConverter();
                                            string strCodeType = (string)conv.Convert(eventInfo.EventType, null, null, null);

                                            sInfo.OperMsg = $"이벤트 메시지 수신 중...[{strCodeType}]";

                                            CudoEventType cudoEvent = (CudoEventType)eventInfo.EventType;
                                            devInfo.DoRuleRun(cudoEvent);


                                            sInfo.SendEvent(devInfo, eventInfo, recvbytes);


                                            /*
                                            if (eventInfo.EventType == (int)CudoEventType.CrossingLine)
                                            {
                                                if (devInfo.DevType == "023") // 유동인구(횡단보도 감지카메라)
                                                {
                                                    sInfo.ForwardCount++;
                                                }
                                                else if (devInfo.DevType == "026") //무단 횡단(무단횡단 검지 카메라)
                                                {
                                                    sInfo.SendEventLed();
                                                }
                                                else
                                                {
                                                    sInfo.ForwardCount++;
                                                    sInfo.SendEventLed();
                                                }
                                            }
                                            else if(eventInfo.EventType == (int)CudoEventType.MoveDirection)
                                            {
                                                sInfo.SendEventLed();
                                            }
                                            else if(eventInfo.EventType == (int)CudoEventType.ThrowAway) // 배회
                                            {
                                                sInfo.SendEventLed();
                                            }
                                            */

                                        }
                                    }
                                }                                
                            }
                            else
                            {
                                log.Error($"EVT IP를 찾을수 없습니다. UID={eventInfo.UID}");
                            }
                        }
                    }
                }
                else
                {
                    Thread.Sleep(500);
                }
            }
        }

        private void CudoConnector_MessageReceived(object sender, string e)
        {
            OperMsg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}] - Recv Msg !!";

            lock (Lockobj)
            {
                RecvDataList.Add(e);
            }
        }

        private void CudoConnector_DataReceived(object sender, byte[] e)
        {
            OperMsg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}] - Recv Binary Msg !!";

            lock (Lockobj2)
            {
                RecvBytesList.Add(e);
            }
        }

        private void CudoConnector_Closed(object sender, EventArgs e)
        {
            OperMsg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}] - Connect Closed !!";
        }

        private void CudoConnector_Opened(object sender, EventArgs e)
        {
            OperMsg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}] - Connect Success !!";
        }

        private void CudoConnector_Error(object sender, Exception e)
        {
            OperMsg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}] - Connect Error !!";
        }
    }
}
