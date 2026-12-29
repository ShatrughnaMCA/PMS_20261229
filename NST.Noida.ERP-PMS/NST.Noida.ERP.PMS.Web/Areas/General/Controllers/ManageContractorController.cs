using Kendo.Mvc.UI;
using NST.Noida.ERP.PMS.Models.BusinessModels;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NST.Noida.ERP.PMS.Web.Areas.General.Controllers
{
    [SessionCheckConfig]
    public class ManageContractorController : Controller
    {
        private string apiUrl = !string.IsNullOrEmpty(ConfigurationManager.AppSettings["ApiUrl"]) ? ConfigurationManager.AppSettings["ApiUrl"] : string.Empty;
        #region Party Matser

        public ActionResult ManagePartyMaster()
        {
            ViewBag.ApiUrl = apiUrl;
            return View();
        }

        public ActionResult AddEditParty(int? id)
        {
            if (id > 0) { ViewBag.PartyId = id; }
            return View();
        }

        

        #endregion
    }
}