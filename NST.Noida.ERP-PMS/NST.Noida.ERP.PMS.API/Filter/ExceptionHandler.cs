using log4net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http.Filters;

namespace NST.Noida.ERP.PMS.API.Filter
{
    public class CustomExceptionFilter : ExceptionFilterAttribute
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
                //log.Error("Exception Handler: " + exceptionMessage);
                //LogError(controllerName, actionName, actionExecutedContext.Exception.Message, actionExecutedContext.Exception, actionExecutedContext.ActionContext.Request);
            }
            else
            {
                exceptionMessage = actionExecutedContext.Exception.Message;
                //log.Error(controllerName + "/" + actionName + "/Exception Handler: " + exceptionMessage);
                LogError(controllerName, actionName, actionExecutedContext.Exception.Message, actionExecutedContext.Exception, actionExecutedContext.ActionContext.Request);
            }
            //We can log this exception message to the file or database.  
            var response = new HttpResponseMessage(HttpStatusCode.InternalServerError)
            {
                Content = new StringContent("An unhandled exception was thrown by service."),
                ReasonPhrase = "Internal Server Error.Please Contact your Administrator."
            };
            actionExecutedContext.Response = response;
        }
        private void LogError(string sControllerName, string sActionName, string sExceptionMessage, Exception exception, HttpRequestMessage Request)
        {
            string sMessage = "PMS - Testing Team Error Notification for the Controller " + sControllerName + " for Action " + sActionName + " - ";
            //string sResult = GetRequestData(Request);
            log.Error(sMessage, exception);
            //EmailNotification(sMessage, sResult, exception);
        }
        //private void LogError(string sControllerName, string sActionName, string sUserName, string sExceptionMessage, Exception exception, HttpRequestBase Request)
        //{
        //    string sMessage = "Redux - Testing team Error Notification for the Controller " + sControllerName + " for Action " + sActionName + " for User " + sUserName + " - ";
        //    string sResult = GetRequestData(Request);
        //    log.Error(sMessage + sResult, exception);
        //    EmailNotification(sMessage, sResult, exception);
        //}
        //private string GetRequestData(HttpRequestBase Request)
        //{
        //    string sResult = string.Empty;
        //    string sFormKeysValues = string.Empty;
        //    string sFormValues = string.Empty;

        //    int nFormVariable = Request.Form.Count;
        //    int nQueryVariable = Request.QueryString.Count;

        //    for (int ncount = 0; ncount < nFormVariable; ncount++)
        //    {
        //        sFormKeysValues += Request.Form.AllKeys[ncount] + " :- " + Request.Form[ncount] + Environment.NewLine;
        //    }

        //    for (int ncount = 0; ncount < nQueryVariable; ncount++)
        //    {
        //        sFormKeysValues += Request.QueryString.AllKeys[ncount] + " :- " + Request.QueryString[ncount] + Environment.NewLine;
        //    }

        //    sResult = sFormKeysValues;


        //    return sResult;
        //}
    }
}