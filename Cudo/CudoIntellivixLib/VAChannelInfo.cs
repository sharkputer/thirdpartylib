using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CudoIntellivixLib
{
    public class VAChannelInfo
    {
        [JsonProperty("vaChannelN")]
        public int VAChannel { set; get; }

        [JsonProperty("vaChannels")]
        public List<VAChannel> VAChannels { set; get; }

        public VAChannelInfo()
        {
            VAChannels = new List<VAChannel>();
        }
    }
}
