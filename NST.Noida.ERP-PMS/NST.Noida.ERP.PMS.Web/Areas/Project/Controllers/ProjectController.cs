
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NST.Noida.ERP.PMS.Web.Areas.Project.Controllers
{
    [SessionCheckConfig]
    public class ProjectController : Controller
    {
        public ActionResult Project()
        {
            return View();
        }
        
        public ActionResult ManageProjects(int proId = 0)
        {
            ViewBag.ApiUrl = !string.IsNullOrEmpty(ConfigurationManager.AppSettings["ApiUrl"]) ? ConfigurationManager.AppSettings["ApiUrl"] : string.Empty;
            ViewBag.proId = proId;
            if (proId > 0)
            {
                ViewBag.ProjectTy = "Sub Project";
                TempData["ProjectType"] = "Sub Project";//TempData.Keep("ProjectType");
                ViewBag.ProjectType = TempData["ProjectType"];
                TempData.Keep("ProjectType");

                TempData["ParentProjectId"] = proId;
                ViewBag.ParentProjectId = TempData["ParentProjectId"];
                TempData.Keep("ParentProjectId");
            }
            else
            {
                ViewBag.ProjectTy = "Project";
                TempData["ProjectType"] = "Project";
                //TempData.Keep("ProjectType");
                ViewBag.ProjectType = TempData["ProjectType"];
                TempData.Keep("ProjectType");
            }
            return View();
        }

        // GET: Project/Project/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        public ActionResult ProjectReport()
        {
            ViewBag.ApiUrl = !string.IsNullOrEmpty(ConfigurationManager.AppSettings["ApiUrl"]) ? ConfigurationManager.AppSettings["ApiUrl"] : string.Empty;
            return View();
        }

        // GET: Project/Project/Create
        public ActionResult AddProject(int id = 0)
        {
            ViewBag.ApiUrl = !string.IsNullOrEmpty(ConfigurationManager.AppSettings["ApiUrl"]) ? ConfigurationManager.AppSettings["ApiUrl"] : string.Empty;
            ViewBag.proId = id;
            ViewBag.ProjectType = TempData["ProjectType"];
            TempData.Keep("ProjectType");
            if (id > 0)
            {
                ViewBag.ProjectTy = "Add New Sub Project";
                ViewBag.ProjectType = "Sub Project";
            }
            else
            {
                ViewBag.ProjectTy = "Add New Project";
                ViewBag.ProjectType = "Project";
            }

            return View();
        }

        // GET: Project/Project/Edit/5
        public ActionResult Edit(int id, string draftName)
        {
            ViewBag.DraftName = draftName;
            ViewBag.ApiUrl = !string.IsNullOrEmpty(ConfigurationManager.AppSettings["ApiUrl"]) ? ConfigurationManager.AppSettings["ApiUrl"] : string.Empty;
            ViewBag.ProjectType = TempData["ProjectType"];
            TempData.Keep("ProjectType");
            if (ViewBag.ProjectType == "Project")
            {
                TempData["ParentProjectId"] = id;
                ViewBag.ParentProjectId = TempData["ParentProjectId"];
                TempData.Keep("ParentProjectId");
            }
            ViewBag.ParentProjectId = TempData["ParentProjectId"];
            if (ViewBag.ParentProjectId == id || ViewBag.ParentProjectId == null)
            {
                ViewBag.ProjectType = "Project";
            }
            else
            {
                ViewBag.ProjectType = "Sub Project";
            }
            ViewBag.ProjectId = id;
            ViewBag.ProjectTy = "Edit Project";
            return View("AddProject");
        }

        [AllowAnonymous]
        public ActionResult ViewProject(int id)
        {
            ViewBag.ProjectType = TempData["ProjectType"]; TempData.Keep("ProjectType");
            if (ViewBag.ProjectType == "Project")
            {
                TempData["ParentProjectId"] = id;
                ViewBag.ParentProjectId = TempData["ParentProjectId"];
                TempData.Keep("ParentProjectId");
            }
            ViewBag.ParentProjectId = TempData["ParentProjectId"];
            if (ViewBag.ParentProjectId == id || ViewBag.ParentProjectId == null)
            {
                ViewBag.ProjectType = "Project";
            }
            ViewBag.ProjectId = id;
            ViewBag.ProjectTy = "View Project";
            return View("ViewProject");
        }


        public ActionResult ProjectOverView()
        {
            ViewBag.ApiUrl = !string.IsNullOrEmpty(ConfigurationManager.AppSettings["ApiUrl"]) ? ConfigurationManager.AppSettings["ApiUrl"] : string.Empty;            
            return View();
        }

        public ActionResult SetSessionVariable(int? projectId)
        {
            string statusResult = string.Empty;
            Session["ProjectId"] = 0;
            if (projectId != 0)
            {
                statusResult = "success";
                Session["ProjectId"] = projectId;
            }
            else
            {
                statusResult = "failed";
            }
            return Json(new { data = statusResult }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult EditProjectOverView(int id)
        {
            ViewBag.ApiUrl = !string.IsNullOrEmpty(ConfigurationManager.AppSettings["ApiUrl"]) ? ConfigurationManager.AppSettings["ApiUrl"] : string.Empty;
            ViewBag.Status_Id = id;
            return View("ProjectOverView");
        }
    }
}
