using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NST.Noida.ERP.PMS.Web.Areas.WorkCircle.Controllers
{
    [SessionCheckConfig]
    public class WorkCircleMasterController : Controller
    {
        private string apiUrl = !string.IsNullOrEmpty(ConfigurationManager.AppSettings["ApiUrl"]) ? ConfigurationManager.AppSettings["ApiUrl"] : string.Empty;
        private string apiUrlLMS = !string.IsNullOrEmpty(ConfigurationManager.AppSettings["ApiUrlLMS"]) ? ConfigurationManager.AppSettings["ApiUrlLMS"] : string.Empty;
        // GET: GeneralAdmin/WorkCircle
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult AddWorkCircle()
        {
            ViewBag.ApiUrl = apiUrl; ViewBag.apiUrlLMS = apiUrlLMS;
            return View();
        }

        public ActionResult Edit(int id)
        {
            ViewBag.propertyId = id;
            return View("AddRentalProperty");
        }
        public ActionResult ManageWorkCircle()
        {
            return View();
        }
    }
}