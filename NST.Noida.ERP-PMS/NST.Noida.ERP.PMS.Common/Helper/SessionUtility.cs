using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.PMS.Common
{
    public class SessionUtility : ISessionUtility
    {
        private const string sessionKey = "CurrentUserDetail";

        public SessionUserInfoModel CurrentSessionUserInfo
        {
            get { return HttpSessionUtility.Get<SessionUserInfoModel>(sessionKey); }
            set { HttpSessionUtility.Save(sessionKey, value); }
        }

        public void RemoveSession()
        {
            HttpSessionUtility.Remove(sessionKey);
        }
    }

}
