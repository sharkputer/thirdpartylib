using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using log4net;
using InnodepVMSLib;

namespace VMSTest
{
    public class GlobalVariable
    {

        private static readonly ILog log = LogManager.GetLogger(typeof(GlobalVariable));

        #region [ Singleton ]

        public static GlobalVariable Instance => Nested.Instance;

        private class Nested
        {
            static Nested()
            {

            }

            public static readonly GlobalVariable Instance = new GlobalVariable();
        }

        #endregion [ Singleton ]

        public void Init()
        {
            VMSInfo = new VMSConnectInfo(VMSConnectInfo.VMS_Type.INNODEP);
            VMSInfo.LoadInfo();
        }

        public VMSConnectInfo VMSInfo { set; get; }

    }
}
