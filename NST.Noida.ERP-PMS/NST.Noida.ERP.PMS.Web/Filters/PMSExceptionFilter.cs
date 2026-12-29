using log4net;
using NST.Noida.ERP.PMS.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http.Filters;
using System.Web.Mvc;

namespace NST.Noida.ERP.PMS.Web
{
    public class HttpWebExceptionAttribute : ExceptionFilterAttribute
    {
        private static readonly ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public override void OnException(HttpActionExecutedContext actionExecutedContext)
        {
            var controllerName = actionExecutedContext.ActionContext.ControllerContext.ControllerDescriptor.ControllerName;
            var actionName = actionExecutedContext.ActionContext.ActionDescriptor.ActionName;
            string exceptionMessage = string.Empty;
            if (actionExecutedContext.Exception == null)
            {
                exceptionMessage = actionExecutedContext.Exception.Message;
                log.Error("Exception Handler: " + exceptionMessage);
                //LogError(controllerName, actionName, actionExecutedContext.Exception.Message, actionExecutedContext.Exception, actionExecutedContext.ActionContext.Request);
            }
            else
            {
                exceptionMessage = actionExecutedContext.Exception.Message;
                log.Error(controllerName + "/" + actionName + "/Exception Handler: " + exceptionMessage);
                LogError(controllerName, actionName, actionExecutedContext.Exception.Message, actionExecutedContext.Exception, actionExecutedContext.ActionContext.Request);
            }
            //We can log this exception message to the file or database. 
            //LogError(controllerName, actionName, actionExecutedContext.Exception.Message, actionExecutedContext.Exception, actionExecutedContext.ActionContext.Request);
            var response = new HttpResponseMessage(HttpStatusCode.InternalServerError)
            {
                Content = new StringContent("An unhandled exception was thrown by service."),
                ReasonPhrase = "Internal Server Error. Please Contact your Administrator."
            };
            actionExecutedContext.Response = response;

        }
        private void LogError(string sControllerName, string sActionName, string sExceptionMessage, Exception exception, HttpRequestMessage Request)
        {
            string sMessage = "Error Notification:-  Controller: " + sControllerName + ", Action: " + sActionName + " - ";
            //string sResult = GetRequestData(Request);
            log.Error(sMessage, exception);
            //EmailNotification(sMessage, sResult, exception);
        }
    }

    public class WebMvcExceptionAttribute : System.Web.Mvc.FilterAttribute, System.Web.Mvc.IExceptionFilter
    {
        private ILogService logService = null;

        public WebMvcExceptionAttribute()
        {
            logService = new LogService();
        }

        public void OnException(ExceptionContext filterContext)
        {
            if (!filterContext.ExceptionHandled)
            {
                var controllerName = (string)filterContext.RouteData.Values["controller"];
                var actionName = (string)filterContext.RouteData.Values["action"];
                var UserName = filterContext.HttpContext.User.Identity.Name;
                if (filterContext.HttpContext.Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    filterContext.HttpContext.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                    filterContext.Result = new JsonResult
                    {
                        JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                        Data = new
                        {
                            error = true,
                            message = filterContext.Exception.Message
                        }
                    };
                }
                else
                {
                    var model = new HandleErrorInfo(filterContext.Exception, controllerName, actionName);
                    filterContext.Result = new ViewResult
                    {
                        ViewName = "~/Views/Shared/Error.cshtml",
                        MasterName = "~/Views/Shared/_Layout.cshtml",
                        ViewData = new ViewDataDictionary(model),
                        TempData = filterContext.Controller.TempData
                    };
                }

                // log the error 
                LogError(controllerName, actionName, UserName, filterContext.Exception.Message, filterContext.Exception, filterContext.HttpContext.Request);

                filterContext.ExceptionHandled = true;
            }
        }

        private void LogError(string sControllerName, string sActionName, string sUserName, string sExceptionMessage, Exception exception, HttpRequestBase Request)
        {
            string sMessage = "Error Notification:- Controller: " + sControllerName + ", Action: " + sActionName + ", User " + sUserName + " - ";
            string sResult = GetRequestData(Request);
            logService.LogError(sMessage + sResult, exception);
        }

        private string GetRequestData(HttpRequestBase Request)
        {
            string sResult = string.Empty;
            string sFormKeysValues = string.Empty;
            string sFormValues = string.Empty;

            int nFormVariable = Request.Form.Count;
            int nQueryVariable = Request.QueryString.Count;
            for (int ncount = 0; ncount < nFormVariable; ncount++)
            {
                sFormKeysValues += Request.Form.AllKeys[ncount] + " :- " + Request.Form[ncount] + Environment.NewLine;
            }

            for (int ncount = 0; ncount < nQueryVariable; ncount++)
            {
                sFormKeysValues += Request.QueryString.AllKeys[ncount] + " :- " + Request.QueryString[ncount] + Environment.NewLine;
            }
            sResult = sFormKeysValues;


            return sResult;
        }
    }
}