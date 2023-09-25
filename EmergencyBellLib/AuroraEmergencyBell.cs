using IctSkCommon.Client;
using IctSkCommon.Utils;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmergencyBellLib
{
    public class AuroraEmergencyBellLib
    {
        // 장비 테이블의 (AUDIO_ID를 비상벨 번호로)
        // 장비 타입은 040

        #region [ Prop ]

        public string ServerIP { get; set; } = null;
        public int ServerPort { get; set; } = 0;

        #endregion

        #region [ Func ]

        public WebClientRequest.ResponseData PlaySoundNum(string phonenum, string soundnum)
        {
            string url = $"http://{ServerIP}:{ServerPort}/aurora/v1/call/soundNumToExtension?extensionNum={phonenum}&soundNum={soundnum}";

            var result = WebClientRequest.RequestPost(url, new JObject()); 

            LogFile.WriteLog($"Aurora Send PlaySoundNum url : {url}, result : {result.IsSuccess}");

            return result;
        }

        #endregion
    }
}
