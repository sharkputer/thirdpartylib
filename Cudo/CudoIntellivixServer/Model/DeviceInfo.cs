using IctSkCommon;
using IctSkCommon.Utils;
using log4net;
using MySql.Data.MySqlClient;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CudoIntellivixServer.Model
{
    public class DeviceInfo
    {
        public enum DevStatus
        {
            DEV_STATUS_NONE = 0,
            DEV_STATUS_ERROR = 1,
            DEV_STATUS_CONNECTING = 2,
            DEV_STATUS_CONNECTED = 3,
        };

        private readonly ILog log = LogManager.GetLogger(typeof(DeviceInfo));

        public int DBIdx { set; get; }
        public int ServerID { set; get; }
        public String SiteID { set; get; }
        public String IP { set; get; }
        public int Port { set; get; }
        public String DevName { set; get; }
        public String DevType { set; get; }
        public String UserID { set; get; }
        public String UserPwd { set; get; }
        public String Maker { set; get; }
        public String Model { set; get; }

        // Ext 
        public int EventGroupID { set; get; }
        public String IconSource { set; get; }
        public SiteInfo Site { set; get; }

        public String DevTitle
        {
            get { return DevName + $"({IP} - {DevType})"; }
        }

        public DateTime LastRecvTime { set; get; }
        public DevStatus Status { set; get; }

        public DeviceInfo()
        {
            DBIdx = 0;
            ServerID = 0;
            SiteID = "";
            IP = "";
            Port = 80;
            DevName = "";
            DevType = "";
            UserID = "";
            UserPwd = "";
            Maker = "";
            Model = "";

            LastRecvTime = DateTime.Now;
            Status = DevStatus.DEV_STATUS_NONE;
        }

        #region [ Rule Info ]
        public ObservableCollection<RuleInfo> Rules = new ObservableCollection<RuleInfo>();

        public void LoadRuleInfo()
        {
            string ruleFile = GlobalVariable.Instance().RuleSettingDir + $"{IP}_rule.json";

            if (File.Exists(ruleFile) == false) return;

            string jsonData = File.ReadAllText(ruleFile);

            Rules = JsonConvert.DeserializeObject<ObservableCollection<RuleInfo>>(jsonData);
            DoRuleRunSchedule();
        }

        public void SaveRuleInfo()
        {
            string ruleFile = GlobalVariable.Instance().RuleSettingDir + $"{IP}_rule.json";

            string jsonData = JsonConvert.SerializeObject(Rules, Formatting.Indented);

            File.WriteAllText(ruleFile, jsonData);
            DoRuleRunSchedule();
        }

        public void DoRuleRun(CudoEventType cudoEvent)
        {
            var ret = Rules.Where(x => x.CudoEvent == cudoEvent);

            if (ret == null) return;


            foreach (RuleInfo r in ret)
            {
                if (r.RuleAction == EventAction.InsertDB)
                {
                    Site.AddPeopleCount();
                }
                else if (r.RuleAction == EventAction.SendLed_Local)
                {
                    Site.SendEventLed();
                }
                else if (r.RuleAction == EventAction.SendLed_Server)
                {
                    Site.SendEventLed();
                }
                else if (r.RuleAction == EventAction.SendEmergencyBell)
                {
                    Site.SendEmergencyBell(r.ExtInfo);
                }
                else if (r.RuleAction == EventAction.SendLed_RealTime)
                {
                    Task.Run(() => Site.SendRealTimeLed());
                }
            }
        }

        public void DoRuleRunSchedule()
        {
            foreach (RuleInfo r in Rules)
            {
                if (r.RuleAction == EventAction.SendEmergencyBellSchedule)
                {
                    r.RestartRuleRunLoop(Site);
                }
            }
        }
        
        #endregion


        public void CheckStatus()
        {
            if (IP == "")
                Status = DevStatus.DEV_STATUS_ERROR;

            if (IctSkCommon.Utils.IctSkUtils.SendPing(IP))
            {
                LastRecvTime = DateTime.Now;
                Status = DevStatus.DEV_STATUS_CONNECTED;
            }
            else
            {
                Status = DevStatus.DEV_STATUS_ERROR;
            }
        }

        public String GetStatus()
        {
            return ((int)Status).ToString("D3");
        }

        public virtual String MakeUpdateStatusQuery()
        {
            String strQuery = $"UPDATE tb_device_info " +
                $"SET device_con_status_cd='{GetStatus()}', " +
                $"mod_date_time='{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}', " +
                $"device_disp_status='---' " +
                $"WHERE device_id={DBIdx}";

            return strQuery;
        }

    }
}
