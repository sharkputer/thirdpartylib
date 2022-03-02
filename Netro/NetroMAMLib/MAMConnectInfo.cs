using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NetroMAMLib
{
    public class MAMConnectInfo
    {
        public string MAMServerIP { get; set; } = "";
        public string MAMServerPort { get; set; } = "";

        public string RecvServerIP { get; set; } = "";
        public string RecvServerPort { get; set; } = "";

        public MAMConnectInfo()
        {

        }
    }
}
