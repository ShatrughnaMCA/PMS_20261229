//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Web;
//using System.Web.Mvc;

using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web;
using System.Web.Mvc;
using System.Configuration;
using NST.Noida.ERP.PMS.Models.AdminModel;
using NST.Noida.ERP.PMS.Common.Constant;
using System.Threading.Tasks;
using NST.Noida.ERP.PMS.Common;
using System.Web.Security;
using System.Security.Claims;
using log4net;

namespace NST.Noida.ERP.PMS.Web.Controllers
{
    
    public class HomeController : BaseController //Controller
    {
        private readonly string _loginApiUrl = ConfigurationManager.AppSettings["LOGIN_API_URL"].ToString();
        private readonly string _pimsLoginUrl = ConfigurationManager.AppSettings["PIMS_LOGIN_URL"].ToString();
        private readonly string _pimsLogoutUrl = ConfigurationManager.AppSettings["PIMS_LOGOUT_URL"].ToString();
        private readonly string _IsFinancialYearClosing = ConfigurationManager.AppSettings["Is_FinancialYear_Closing"].ToString();

        private static readonly ILog _log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        
        [AllowAnonymous]
        [HttpPost]
        public async Task<ActionResult> Index(PMSLoginViewModel model)
        {
            if (!string.IsNullOrEmpty(model.LoginFrom) && model.LoginFrom.ToLower() == "localhost" && model.Uname.ToUpper()=="ERPADMIN")
            {
                var encryptedUname = PMSUtility.Encrypt(model.Uname);
                var encryptedUpass = PMSUtility.ConvertToMD5Hash(model.Upassword);
                model.Uname = encryptedUname;
                model.Department = encryptedUpass;
            }
            
            string Baseurl = !string.IsNullOrEmpty(ConfigurationManager.AppSettings["LOGIN_API_URL"]) ? ConfigurationManager.AppSettings["LOGIN_API_URL"] : string.Empty;
            SessionUserInfoModel DetailsUser = new SessionUserInfoModel();

            Session["UserName"] = PMSUtility.Decrypt(model.Uname);

            if (_sessionUtility.CurrentSessionUserInfo == null)
            {
                if (model != null && !string.IsNullOrEmpty(model.Uname) && !string.IsNullOrEmpty(model.ApplicationId) && !string.IsNullOrEmpty(model.Department))
                {
                    var requestUri = @"ManageApplications/GetUserDetailsByApplication?userName=" + PMSUtility.Decrypt(model.Uname) + "&applicationId=" + model.ApplicationId + "&applicationName=" + model.Department;
                    var _client = new HttpClientUtility();
                    var user = await _client.GetRequest<SessionUserInfoModel>(_loginApiUrl, requestUri);
                    _sessionUtility.CurrentSessionUserInfo = user;
                    Session["Employee"] = "Employee";
                    Session["FullName"] = user.FullName;
                    var authTicket = new FormsAuthenticationTicket(1, user.UserName, System.DateTime.Now, System.DateTime.Now.Add(FormsAuthentication.Timeout), true, user.UserName, FormsAuthentication.FormsCookiePath);
                    string encTicket = FormsAuthentication.Encrypt(authTicket);
                    HttpCookie faCookie = new HttpCookie(FormsAuthentication.FormsCookieName, encTicket);

                    Response.Cookies.Add(faCookie);
                    //return RedirectToAction("Dashboard");

                    if (_IsFinancialYearClosing == "TRUE")
                    {
                        return RedirectToAction("Closing");
                    }
                    else
                    {
                        return View();
                        //return RedirectToAction("Dashboard");
                    }
                }
                else
                {
                    return Redirect(_pimsLoginUrl);
                    //return RedirectToAction("Logout");
                }
            }
            else
            {
                if (_IsFinancialYearClosing == "TRUE")
                {
                    return RedirectToAction("Closing");
                }
                else
                {
                    //return Redirect(_pimsLoginUrl);//old used
                    return View();
                    //return RedirectToAction("Dashboard");
                    //return RedirectToAction("Logout");
                }
            }
        }

        public ActionResult Logout()
        {
            _sessionUtility.RemoveSession();
            Session["CurrentUserDetail"] = null;
            Session.Clear();
            FormsAuthentication.SignOut();
            Session.Abandon();
            HttpCookie cookie1 = new HttpCookie(FormsAuthentication.FormsCookieName, "");
            cookie1.Expires = DateTime.Now.AddYears(-1);
            Response.Cookies.Add(cookie1);
            //return Redirect(_pimsLogoutUrl);
            return RedirectToAction("Login");
        }

        //public ActionResult Logout()
        //{
        //    Session["UserName"] = null;
        //    Session["ApprovedUser"] = null;
        //    Session.Clear();
        //    Response.Cache.SetCacheability(HttpCacheability.NoCache);
        //    Response.Cache.SetExpires(DateTime.Now.AddSeconds(-1));
        //    Response.Cache.SetNoStore();

        //    //Clear cookies
        //    string[] cookies = Request.Cookies.AllKeys;
        //    foreach (string cookie in cookies)
        //    {
        //        Response.Cookies[cookie].Expires = DateTime.Now.AddDays(-1);
        //    }
        //    _sessionUtility.RemoveSession();
        //    Session.Abandon();
        //    var returnUrl = !string.IsNullOrEmpty(ConfigurationManager.AppSettings["PIMS_LOGIN_URL"]) ? ConfigurationManager.AppSettings["PIMS_LOGIN_URL"] : string.Empty;
        //    //return Redirect(returnUrl);
        //    return RedirectToAction("Login");
        //}

        [AllowAnonymous]
        public ActionResult Login()
        {
            return View();
        }

        [SessionCheckConfig]
        public ActionResult Dashboard()
        {
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }

        public ActionResult Closing()
        {
            ViewBag.Message = "Financial Year Closing.";
            return View();
        }

    }
}