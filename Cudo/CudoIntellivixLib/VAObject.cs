using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CudoIntellivixLib
{
    public class VAObject
    {
        [JsonProperty("id")]
        public int ID { set; get; }
        
        [JsonProperty("type")]
        public int Type { set; get; }
        
        [JsonProperty("box")]
        public double[] Box { set; get; }

        [JsonProperty("pattr")]
        public String Pattern { set; get; }

        [JsonProperty("speed")]
        public double Speed { set; get; }

        public VAObject()
        {
            Box = new double[4];
        }
    }
}
