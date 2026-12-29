using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;


namespace NST.Noida.ERP.PMS.Web.Areas.ProjectClosure.Controllers
{
    [SessionCheckConfig]
    public class ProjectClosureController : Controller
    {
        // GET: ProjectClosure/ProjectClosure
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult ProjectClosureDetails()
        {
            return View();
        }
        
        // GET: ProjectClosure/ProjectClosure/Details/5
        public ActionResult projectclosure(int id)
        {
            return View();
        }

        // GET: ProjectClosure/ProjectClosure/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: ProjectClosure/ProjectClosure/Create
        [HttpPost]
        public ActionResult Create(FormCollection collection)
        {
            try
            {
                // TODO: Add insert logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: ProjectClosure/ProjectClosure/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: ProjectClosure/ProjectClosure/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add update logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: ProjectClosure/ProjectClosure/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: ProjectClosure/ProjectClosure/Delete/5
        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add delete logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}
