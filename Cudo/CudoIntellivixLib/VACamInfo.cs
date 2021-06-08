using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CudoIntellivixLib
{
    public class VACamInfo
    {
        [JsonProperty("id")]
        public String ID { set; get; }

        [JsonProperty("pw")]
        public String PW { set; get; }

        [JsonProperty("ip")]
        public String IP { set; get; }

        [JsonProperty("port")]
        public int Port { set; get; }

        public VACamInfo()
        {

        }
    }
}
