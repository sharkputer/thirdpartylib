using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InnodepVMSLib
{
    public class NConnectInfo
    {
        public string IP { set; get; }
        public string Port { set; get; }
        public string UserID { set; get; }
        public string UserPwd { set; get; }

        public NConnectInfo()
        {
            IP = "127.0.0.1";
            Port = "16113";
            UserID = "root";
            UserPwd = "********";
        }
    };

}
