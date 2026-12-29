using NST.Noida.ERP.PMS.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NST.Noida.ERP.PMS.Web.Controllers
{
    //[Authorize]
    [SessionExpire]
    //[LogAction]
    [WebMvcException]
    public class BaseController : Controller
    {
        protected ISessionUtility _sessionUtility;
        public BaseController()
        {
            this._sessionUtility = new SessionUtility();
        }
    }
}