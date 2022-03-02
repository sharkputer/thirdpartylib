using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IctSkCommon;

namespace InnodepVMSLib
{

    public class VMSConnectInfo : NConnectInfo
    {
        public enum VMS_Type
        {
            INNODEP,
        };

        public VMSConnectInfo()
            : base()
        {
            VMSType = VMS_Type.INNODEP;
        }
        
        public VMSConnectInfo(VMS_Type _vms_type)
            : base()
        {
            VMSType = _vms_type;
        } 

        #region [ Field ]

        public VMS_Type VMSType { set; get; }

        #endregion [ Field ]


        public void LoadInfo()
        {
            IP = (AppConfiguration.GetAppConfig("VMS_IP") == null ? IP : AppConfiguration.GetAppConfig("VMS_IP"));
            UserID = AppConfiguration.GetAppConfig("VMS_User") == null ? UserID : AppConfiguration.GetAppConfig("VMS_User");
            UserPwd = AppConfiguration.GetAppConfig("VMS_Pwd") == null ? UserPwd : AppConfiguration.GetAppConfig("VMS_Pwd");
            Port = AppConfiguration.GetAppConfig("VMS_Port") == null ? Port : AppConfiguration.GetAppConfig("VMS_Port");

            String vmsType = AppConfiguration.GetAppConfig("VMS_Type");

            if (vmsType != null)
                Enum.TryParse(vmsType, out VMS_Type VMSType);
        }

        public void SaveInfo()
        {
            AppConfiguration.SetAppConfig("VMS_IP", IP);
            AppConfiguration.SetAppConfig("VMS_User", UserID);
            AppConfiguration.SetAppConfig("VMS_Pwd", UserPwd);
            AppConfiguration.SetAppConfig("VMS_Port", Port);
            AppConfiguration.SetAppConfig("VMS_Type", VMSType.ToString());
        }
    }
}
