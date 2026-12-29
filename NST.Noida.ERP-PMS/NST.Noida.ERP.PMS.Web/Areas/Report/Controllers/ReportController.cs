using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Kendo.Mvc.UI;
using Kendo.Mvc.Extensions;
using NST.Noida.ERP.PMS.Models;
using NST.Noida.ERP.PMS.BusinessLogics.ReportService;
using NST.Noida.ERP.PMS.Models.BusinessModels;

namespace NST.Noida.ERP.PMS.Web.Areas.Report.Controllers
{
    [SessionCheckConfig]
    public class ReportController : Controller
    {
        IReportWebAppService _reportService;

        public ReportController()
        {
            _reportService = new ReportWebAppService();
        }

        public ActionResult Index()
        {
            return View();
        }

        public ActionResult ManageProject()
        {
            return View();
        }

        public ActionResult ProjectReport()
        {
            ViewBag.ApiUrl = !string.IsNullOrEmpty(ConfigurationManager.AppSettings["ApiUrl"]) ? ConfigurationManager.AppSettings["ApiUrl"] : string.Empty;
            return View();
        }

        public ActionResult ProjectReportByType()
        {
            ViewBag.ApiUrl = !string.IsNullOrEmpty(ConfigurationManager.AppSettings["ApiUrl"]) ? ConfigurationManager.AppSettings["ApiUrl"] : string.Empty;
            return View();
        }

        public JsonResult GetProjectReportAsDataSource([DataSourceRequest]DataSourceRequest request, ProjectReportParameterVM prvm)
        {
            var list = _reportService.GetProjectReportsForWebApplication(request, prvm);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetProjectReportByWorkCircleAndCategoryId([DataSourceRequest]DataSourceRequest request, ProjectReportParameterVM prvm)
        {
            var list = _reportService.GetProjectReportsByCategoryForWebApplication(request, prvm);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetProjectInfoDetailsAsDataSource([DataSourceRequest]DataSourceRequest request, ProjectViewModel model)
        {
            var list = _reportService.GetProjectInfoDetailsAsDataSource(request, model);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetTotalProjectCountByDivisionAsDataSource([DataSourceRequest]DataSourceRequest request, ProjectViewModel model)
        {
            var list = _reportService.GetTotalProjectCountByDivisionAsDataSource(request, model);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAllProjectsReportTotalCount([DataSourceRequest]DataSourceRequest request, WebAppProjectReportVM model)
        {
            var list = _reportService.GetAllProjectsReportTotalCount(request, model);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetProjectReportByWorkCircle([DataSourceRequest]DataSourceRequest request, ProjectViewModel model)
        {
            var list = _reportService.GetProjectReportByWorkCircle(request, model);
            return Json(list, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetCategoryListByDept([DataSourceRequest]DataSourceRequest request,int? DepartmentId)
        {
            var list = _reportService.GetCategoryListByDept(request, DepartmentId);
            return Json(list, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetDepartmentList([DataSourceRequest]DataSourceRequest request)
        {
            var list = _reportService.GetDepartmentList(request);
            return Json(list, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetProjectReportByType([DataSourceRequest]DataSourceRequest request, ProjectReportParameterVM model)
        {
            var list = _reportService.GetProjectReportByType(request, model);
            return Json(list, JsonRequestBehavior.AllowGet);
        }
    }
}