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
        SendEmergencyBell = 3,  // 비상셀 서버로 전송
    };

    public class RuleInfo
    {
        public RuleInfo()
        {

        }

        public CudoEventType CudoEvent { set; get; }
        public EventAction RuleAction { set; get; }
        public string ExtInfo { set; get; }
    }
}
