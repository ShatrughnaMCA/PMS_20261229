using NST.Noida.ERP.PMS.Common;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NST.Noida.ERP.PMS.Web
{
    public class SessionExpireAttribute : ActionFilterAttribute
    {
        private const string sessionKey = "CurrentUserDetail";
        private readonly string _pMISAPIurl = ConfigurationManager.AppSettings["LOGIN_API_URL"].ToString();
        private readonly string _pMISurl = ConfigurationManager.AppSettings["PIMS_LOGIN_URL"].ToString();
        private readonly string _pMISurlLogout = ConfigurationManager.AppSettings["PIMS_LOGOUT_URL"].ToString();
        private readonly string _localhostLogin = ConfigurationManager.AppSettings["LOCALHOST_LOGIN"].ToString();
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            HttpContext ctx = HttpContext.Current;
            var controllerName = (string)filterContext.RouteData.Values["controller"];
            var actionName = (string)filterContext.RouteData.Values["action"];
            // check if session is supported
            SessionUserInfoModel _user = new SessionUserInfoModel();
            _user = HttpSessionUtility.Get<SessionUserInfoModel>(sessionKey);

            if (controllerName == "Home")
            {
                if (actionName == "Index" || actionName == "Login")
                {

                }
                else
                {
                    if (_user == null)
                    {
                        // check if a new session id was generated
                        //filterContext.Result = new RedirectResult(_localhostLogin);
                        filterContext.Result = new RedirectResult(_pMISurl);
                        return;
                    }
                }
            }
            else
            {
                if (_user == null)
                {
                    // check if a new session id was generated
                    //filterContext.Result = new RedirectResult(_localhostLogin);
                    filterContext.Result = new RedirectResult(_pMISurl);
                    return;
                }
            }

            base.OnActionExecuting(filterContext);
        }
    }
}