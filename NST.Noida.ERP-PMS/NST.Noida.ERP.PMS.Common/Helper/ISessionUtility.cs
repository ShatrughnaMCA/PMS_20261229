using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.PMS.Common
{
    public interface ISessionUtility
    {
        SessionUserInfoModel CurrentSessionUserInfo { get; set; }

        void RemoveSession();
    }
}
