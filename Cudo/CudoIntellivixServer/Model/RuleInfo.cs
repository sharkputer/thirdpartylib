using IctSkCommon.Utils;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CudoIntellivixServer.Model
{
    public enum EventAction
    {
        InsertDB = 0,           // 유동인구(DB Insert)
        SendLed_Local = 1,      // 전광판 전송(로컬타입)
        SendLed_Server = 2,     // 전광판 전송(서버타입)
        SendEmergencyBell = 3,  // 비상벨 서버로 전송
        SendEmergencyBellSchedule = 4, // 비상벨 서버로 전송 (스케쥴형)
        SendLed_RealTime = 5, // 전광판 전송(실시간)
    };

    public class RuleInfo
    {
        public RuleInfo()
        {

        }

        public CudoEventType CudoEvent { set; get; }
        public EventAction RuleAction { set; get; }
        public string ExtInfo { set; get; }

        public TimeSpan Schedule { get; set; } = new TimeSpan(0, 10, 0);
        private bool IsRunOnTime = false;

        public TimeSpan RuleRunLoopTick = new TimeSpan(0, 0, 1);

        [JsonIgnore]
        public SiteInfo Site = null;

        [JsonIgnore]
        public DateTime TaskRuleRunLoopLastStart = DateTime.Now;

        public void StartRuleRunLoop(SiteInfo sinfo)
        {
            Site = sinfo;
            DoRuleRunLoop();
        }

        public void StopRuleRunLoop()
        {
            TaskRuleRunLoopLastStart = DateTime.Now;
        }

        public void RestartRuleRunLoop(SiteInfo sinfo)
        {
            StopRuleRunLoop();
            StartRuleRunLoop(sinfo);
        }

        private async Task DoRuleRunLoop()
        {
            DateTime CurrentThreadStartTime = DateTime.Now;
            await Task.Delay(TimeSpan.FromSeconds(1));

            while (DateTime.Compare(TaskRuleRunLoopLastStart, CurrentThreadStartTime) <= 0)
            {
                await Task.Delay(RuleRunLoopTick);

                try
                {
                    if (RuleAction == EventAction.SendEmergencyBellSchedule)
                    {
                        DateTime NowT = DateTime.Now;

                        if ((Schedule.Hours == NowT.Hour) &&
                            (Schedule.Minutes == NowT.Minute) &&
                            (!IsRunOnTime))
                        {
                            IsRunOnTime = true;
                            Site.SendEmergencyBell(ExtInfo);                       
                        }
                        else
                        {
                            IsRunOnTime = false;
                        }

                        
                    }
                }
                catch(Exception ex)
                {
                    LogFile.WriteLog($"DoRuleRunLoop Error\n(Msg)\n{ex.Message}\n(StackTrace)\n{ex.StackTrace}");
                }
                
            }
        }
    }
}
