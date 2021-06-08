using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CudoIntellivixLib
{
    public class VAEvt
    {
        [JsonProperty("uid")]
        public int UID { set; get; }

        [JsonProperty("id")]
        public int Id { set; get; }

        [JsonProperty("stat")]
        public String Status { set; get; }

        [JsonProperty("tm")]
        public String DetectTime { set; get; }

        [JsonProperty("type")]
        public int EventType { set; get; }

        [JsonProperty("ezn")]
        public String ZoneName { set; get; }

        [JsonProperty("obj")]
        public VAObject ObjectInfo { set; get; }

        public VAEvt()
        {
            
        }
    }
}
