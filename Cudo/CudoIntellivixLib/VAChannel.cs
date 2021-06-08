using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CudoIntellivixLib
{
    public class VAChannel
    {
        [JsonProperty("gid")]
        public String GID { set; get; }

        [JsonProperty("uid")]
        public int UID { set; get; }

        [JsonProperty("name")]
        public String Name { set; get; }

        [JsonProperty("size")]
        public Int32 [] VideoSize { set; get; }

        [JsonProperty("isPtz")]
        public Int32 IsPTZ { set; get; }

        [JsonProperty("camInfo")]
        public VACamInfo CamInfo { set; get; }

        public VAChannel()
        {
            VideoSize = new int[2];
        }
    }
}
