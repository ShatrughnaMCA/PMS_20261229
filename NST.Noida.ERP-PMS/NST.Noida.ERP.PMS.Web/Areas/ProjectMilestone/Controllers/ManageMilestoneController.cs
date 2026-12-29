using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NST.Noida.ERP.PMS.Web.Areas.ProjectMilestone.Controllers
{
    [SessionCheckConfig]
    public class ManageMilestoneController : Controller
    {
        //
        // GET: /ProjectMilestone/ManageMilestone/
        public ActionResult Milestone()
        {
            return View();
        }
	}
}