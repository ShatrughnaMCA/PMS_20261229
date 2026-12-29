using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using System.Web.Security;

namespace NST.Noida.ERP.PMS.Web
{
    public class SessionCheckConfig : ActionFilterAttribute, IActionFilter
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            HttpContext ctx = HttpContext.Current;
            if (ctx.Session["CurrentUserDetail"] == null)
            {
                string redirectUrl = !string.IsNullOrEmpty(ConfigurationManager.AppSettings["PMISurlLogout"]) ? ConfigurationManager.AppSettings["PMISurlLogout"] : string.Empty;
                filterContext.Result = new RedirectResult(redirectUrl);
                return;
            }
            filterContext.RequestContext.HttpContext.Response.AddHeader("Access-Control-Allow-Origin", "http://localhost:60314");
            filterContext.RequestContext.HttpContext.Response.AddHeader("Access-Control-Allow-Headers", "*");
            filterContext.RequestContext.HttpContext.Response.AddHeader("Access-Control-Allow-Credentials", "true");
            base.OnActionExecuting(filterContext);
        }
       
    }

}
