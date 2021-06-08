
using IctSkCommon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CudoIntellivixServer.Model
{
    public class ServerInfo : Notifier
    {
        public String IP { set; get; }

        public int Port { set; get; }

        public String UserID { set; get; }

        public String UserPwd { set; get; }

        public String Name { set; get; }

        public String CompanyCD { set; get; }

        public String CompanyName { set; get; }

        private String _OperMsg;
        public String OperMsg
        {
            set { _OperMsg = value; OnPropertyChanged("OperMsg"); }
            get { return _OperMsg; }
        }

    }
}
