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
        public string License { get; set; }

        public NConnectInfo()
        {
            IP = "192.168.219.46";
            Port = "9999";
            UserID = "api_test1";
            UserPwd = "********";
            License = "licNormalClient";
        }
    };

}
