using Kendo.Mvc.UI;
using log4net;
using NST.Noida.ERP.PMS.BusinessLogics;
using NST.Noida.ERP.PMS.Models;
using NST.Noida.ERP.PMS.Models.BusinessModels;
using NST.Noida.ERP.PMS.Models.Common;
using NST.Noida.ERP.PMS.Web.Controllers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NST.Noida.ERP.PMS.Web.Areas.Authority.Controllers
{
    public class SetupController : BaseController //Controller
    {
        private static readonly ILog _log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        IPMSReportService _reportService;
        IPMSService _pmsService;
        ISetupService _setupService;
        public SetupController()
        {
            _reportService = new PMSReportService();
            _pmsService = new PMSService();
            _setupService = new SetupService();

        }
        // GET: Authority/Setup
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Configuration()
        {
            return View();
        }
        
        public ActionResult ManageConfiguration()
        {
            return View();
        }

        public ActionResult Workcode()
        {
            return View();
        }
        public ActionResult ManageWorkcode()
        {
            return View();
        }

        public ActionResult Department()
        {
            return View();
        }
        public ActionResult SectorVillage()
        {
            return View();
        }

        public ActionResult ManageParty()
        {
            return View();
        }
        public ActionResult Party(int? id)
        {
            ViewBag.PartyId = id;
            return View();
        }

        public ActionResult ChangePassword()
        {
            return View();
        }
        
        public JsonResult GetConfigMasterDataAsDataSource([DataSourceRequest]DataSourceRequest request, SearchParameterVM model)
        {
            //DataSourceResult result = _reportService.GetConfigMasterDataAsDataSource(request, model);
            DataSourceResult result = _setupService.GetConfigMasterDataAsDataSource(request, model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetPartyMasterDataAsDataSource([DataSourceRequest]DataSourceRequest request, SearchParameterVM model)
        {
            //DataSourceResult result = _reportService.GetPartyMasterDataAsDataSource(request, model);
            DataSourceResult result = _setupService.GetPartyMasterDataAsDataSource(request, model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetWorkcodeDataAsDataSource([DataSourceRequest]DataSourceRequest request, SearchParameterVM model)
        {
            //DataSourceResult result = _reportService.GetWorkcodeDataAsDataSource(request, model);
            DataSourceResult result = _setupService.GetWorkcodeDataAsDataSource(request, model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetWorkcodeTypeAsDataSource([DataSourceRequest]DataSourceRequest request, SearchParameterVM model)
        {
            //DataSourceResult result = _reportService.GetWorkcodeTypeAsDataSource(request, model);
            DataSourceResult result = _setupService.GetWorkcodeTypeAsDataSource(request, model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ManageMilestone()
        {
            return View();
        }

        public ActionResult ManageTask()
        {
            return View();
        }
        public ActionResult ManageOverview()
        {
            return View();
        }

        public JsonResult GetMilestonesAsDataSource([DataSourceRequest]DataSourceRequest request, ProjectMileStoneVM model)
        {
            DataSourceResult result = _reportService.GetMilestonesAsDataSource(request, model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetProjectTasksAsDataSource([DataSourceRequest]DataSourceRequest request, ProjectTaskVM model)
        {
            DataSourceResult result = _reportService.GetProjectTasksAsDataSource(request, model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetProjectOerviewsAsDataSource([DataSourceRequest]DataSourceRequest request, OverviewStatusDetailVM model)
        {
            DataSourceResult result = _reportService.GetProjectOerviewsAsDataSource(request, model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveUserInfoDetail(USP_UserInformationVM model)
        {
            model = _setupService.SaveUserInfoDetail(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ManageApprovalLimit()
        {
            return View();
        }
        public ActionResult ApprovalLimit()
        {
            return View();
        }

        public JsonResult GetAdminApprovalRightAsDataSource([DataSourceRequest]DataSourceRequest request, AdminApprovalRightVM model)
        {
            DataSourceResult result = _setupService.GetAdminApprovalRightAsDataSource(request, model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetAdminApprovalRightById(AdminApprovalRightVM model)
        {
            model = _setupService.GetAdminApprovalRightById(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveAdminApprovalRight(List<AdminApprovalRightVM> list)
        {
            ActionResponseViewModel model = _setupService.SaveAdminApprovalRight(list);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetPartyInfoListAsDataSource([DataSourceRequest]DataSourceRequest request, PartyInfoViewModel model)
        {
            DataSourceResult result = _setupService.GetPartyInfoListAsDataSource(request, model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SavePartyInfoDetail(PartyInfoViewModel model)
        {
            model = _setupService.SavePartyInfoDetail(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetPartyInfoDetailByPartyId(PartyInfoViewModel model)
        {
            model = _setupService.GetPartyInfoDetailByPartyId(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }
    }
}