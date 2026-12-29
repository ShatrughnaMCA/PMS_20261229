using Kendo.Mvc.UI;
using log4net;
using NST.Noida.ERP.PMS.BusinessLogics;
using NST.Noida.ERP.PMS.BusinessLogics.ProjectServices;
using NST.Noida.ERP.PMS.Models;
using NST.Noida.ERP.PMS.Models.BusinessModels;
using NST.Noida.ERP.PMS.Models.Common;
using NST.Noida.ERP.PMS.Web.Controllers;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NST.Noida.ERP.PMS.Web.Areas.Authority.Controllers
{
    public class ProjectController : BaseController //Controller
    {
        private static readonly ILog _log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        IPMSReportService _reportService;
        IProjectService _projectService;
        IPMSService _pmsService;
        public ProjectController()
        {
            _projectService = new ProjectService();
            _pmsService = new PMSService();
            _reportService = new PMSReportService();
        }

        private bool IsSessionExpired()
        {
            var flag = true;
            if(Session != null)
            {
                if(Session["CurrentUserDetail"] != null)
                {
                    var _UserInfo = Session["CurrentUserDetail"] as Common.SessionUserInfoModel;
                    flag = _UserInfo.UserID > 0 ? false : true;
                }
            }
            return flag;
        }

        // GET: Authority/Project
        public ActionResult Index(int? id)
        {
            ViewBag.ProjectId = id;
            ViewBag.PageTitle = id > 0 ? "Edit Project" : "New Project";
            ViewBag.IsEditProject = id > 0 ? true : false;
            return View();
        }

        public ActionResult Manage(int id = 0)
        {
            ViewBag.ApiUrl = !string.IsNullOrEmpty(ConfigurationManager.AppSettings["ApiUrl"]) ? ConfigurationManager.AppSettings["ApiUrl"] : string.Empty;
            ViewBag.ProjectId = id;
            ViewBag.PageTitle = "Project";
            return View();
        }

      
        // GET: Project/Project/Details/5
        public ActionResult Details(int? id)
        {
            ViewBag.ProjectId = id;
            ViewBag.PageTitle = "Project Detail";
            return View();
        }

        public ActionResult Report()
        {
            ViewBag.ApiUrl = !string.IsNullOrEmpty(ConfigurationManager.AppSettings["ApiUrl"]) ? ConfigurationManager.AppSettings["ApiUrl"] : string.Empty;
            return View();
        }

        // GET: Project/Project/Create
        public ActionResult Register(int id = 0)
        {
            ViewBag.ProjectId = id;
            ViewBag.PageTitle = id > 0 ? "Edit Project" : "New Project";
            ViewBag.IsEditProject = id > 0 ? true : false;
            return View();
        }

        // GET: Project/Project/Edit/5
        public ActionResult Edit(int? id, string draftName)
        {
            ViewBag.DraftName = draftName;
            ViewBag.ProjectId = id;
            ViewBag.PageTitle = "Edit Project";
            ViewBag.IsEditProject = true;
            //return View("Register");
            return View();
        }
               
        public ActionResult OverView(int? id)
        {
            if(id != null && id > 0)
            {
                ViewBag.ProjectId = id;
                Session["ProjectId"] = id;
                ViewBag.ApiUrl = !string.IsNullOrEmpty(ConfigurationManager.AppSettings["ApiUrl"]) ? ConfigurationManager.AppSettings["ApiUrl"] : string.Empty;
                return View();
            }
            else
            {
                return Redirect("/Home/Index");
            }
        }

        public ActionResult EditProjectOverView(int id)
        {
            ViewBag.ApiUrl = !string.IsNullOrEmpty(ConfigurationManager.AppSettings["ApiUrl"]) ? ConfigurationManager.AppSettings["ApiUrl"] : string.Empty;
            ViewBag.Status_Id = id;
            return View("ProjectOverView");
        }

        public ActionResult ManageContractor()
        {
            return View();
        }

        public ActionResult Contractor(int? id)
        {
            ViewBag.PartyId = id;
            return View();
        }

        public ActionResult ManageInvoices()
        {
            return View();
        }
        public ActionResult InvoiceAssessment()
        {
            return View();
        }

        public ActionResult Invoice(int? id)
        {
            ViewBag.InvoiceId = id;
            return View();
        }
    
        public ActionResult InvoiceDetail(int? id)
        {
            ViewBag.Id = id;
            return View();
        }

        public ActionResult ManageWorkSupplyOrder()
        {
            return View();
        }

        public ActionResult WorkSupplyOrder(int? id)
        {
            ViewBag.OrderId = id;
            return View();
        }
        public ActionResult WorkSupplyOrderDetail(int? id)
        {
            ViewBag.Id = id;
            return View();
        }
        
        public ActionResult ManageRefund()
        {
            return View();
        }
        public ActionResult Refund(int? id)
        {
            return View();
        }
        public ActionResult RefundDetail(int? id)
        {
            return View();
        }

        public ActionResult ManageVouchers()
        {
            return View();
        }

        public ActionResult Voucher()
        {
            return View();
        }

        public ActionResult VoucherDetail(int id)
        {
            return View();
        }

        public ActionResult Milestone(int? id)
        {
            ViewBag.MilestoneId = id;
            return View();
        }

        public ActionResult ManageMilestone()
        {
            return View();
        }

        public ActionResult Task(int? id)
        {
            ViewBag.TaskId = id;
            return View();
        }
        public ActionResult ManageTask()
        {
            return View();
        }

        public ActionResult OverviewStatus(int? id)
        {
            ViewBag.OverviewStatusId = id;
            return View();
        }
        public ActionResult ManageOverview()
        {
            return View();
        }

        public ActionResult ContractBond(int? id)
        {
            ViewBag.ProjectId = id;
            ViewBag.PageTitle = id > 0 ? "Edit Project" : "New Project";
            ViewBag.IsEditProject = id > 0 ? true : false;
            return View();
        }

        public ActionResult OrderInvoice(int? id)
        {
            ViewBag.OrderId = id;
            return View();
        }

        public ActionResult UpdateInfo()
        {
            return View();
        }

        public JsonResult GetAllProjectDataByDept([DataSourceRequest]DataSourceRequest request, int parentProjId = 0, int loginUserId = 0, int? proType = 0)
        {
            var projects = _projectService.GetAllProjectDataByDept(parentProjId, loginUserId, request, proType);
            return Json(projects, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetProjectListAsDataSource([DataSourceRequest]DataSourceRequest request, ProjectViewModel model)
        {
            DataSourceResult result = _pmsService.GetProjectListAsDataSource(request, model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetContractorListAsDataSource([DataSourceRequest]DataSourceRequest request, VendorViewModel model)
        {
            DataSourceResult result = _pmsService.GetContractorListAsDataSource(request, model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetPartyInfoListAsDataSource([DataSourceRequest]DataSourceRequest request, PartyInfoViewModel model)
        {
            DataSourceResult result = _pmsService.GetPartyInfoListAsDataSource(request, model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetPartyDetailById([DataSourceRequest]DataSourceRequest request, VendorViewModel model)
        {
            if(model.PartyId != null)
            {
                DataSourceResult result = _pmsService.GetContractorListAsDataSource(request, model);
                //var plist = (List<PartyMasterVM>)result.Data;
                var plist = (List<PartyInfoViewModel>)result.Data;
                var party = plist.FirstOrDefault(x => x.PartyId == model.PartyId);

                return Json(party, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(null, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetApproverListAsDataSource([DataSourceRequest]DataSourceRequest request, DropDownViewModel model)
        {
            DataSourceResult result = _pmsService.GetApproverListAsDataSource(request, model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetSectorListAsDataSource([DataSourceRequest]DataSourceRequest request, DropDownViewModel model)
        {
            DataSourceResult result = _pmsService.GetSectorListAsDataSource(request, model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetMasterDataConfigValueByTypeAsDataSource([DataSourceRequest]DataSourceRequest request, DropDownViewModel model)
        {
            DataSourceResult result = _pmsService.GetMasterDataConfigValueByTypeAsDataSource(request, model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetDepartmentListAsDataSource([DataSourceRequest]DataSourceRequest request, DropDownViewModel model)
        {
            DataSourceResult result = _pmsService.GetDepartmentListAsDataSource(request, model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetDivisionListAsDataSource([DataSourceRequest]DataSourceRequest request, DropDownViewModel model)
        {
            DataSourceResult result = _pmsService.GetDivisionListAsDataSource(request, model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetProjectCategoriesAsDataSource([DataSourceRequest]DataSourceRequest request, DropDownViewModel model)
        {
            DataSourceResult result = _pmsService.GetProjectCategoriesAsDataSource(request, model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetProjectTypesAsDataSource([DataSourceRequest]DataSourceRequest request, DropDownViewModel model)
        {
            DataSourceResult result = _pmsService.GetProjectTypesAsDataSource(request, model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetWorkCodeIdAsDataSource([DataSourceRequest]DataSourceRequest request, DropDownViewModel model)
        {
            DataSourceResult result = _pmsService.GetWorkCodeIdAsDataSource(request, model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetProjectStatusIdAsDataSource([DataSourceRequest]DataSourceRequest request, DropDownViewModel model)
        {
            DataSourceResult result = _pmsService.GetProjectStatusIdAsDataSource(request, model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetVillageListAsDataSource([DataSourceRequest]DataSourceRequest request, DropDownViewModel model)
        {
            DataSourceResult result = _pmsService.GetVillageListAsDataSource(request, model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetProjectOverViewDetail(ProjectOverViewsVM model)
        {
            var baseurl_lms = ConfigurationManager.AppSettings["baseUrl"] + ConfigurationManager.AppSettings["UploadedProjectFilesPathMobile"] + "Overview" + "/";
            model = _pmsService.GetProjectOverViewDetail(model);
            if (!string.IsNullOrEmpty(model.imageName))
            {
                string downloadPath = baseurl_lms + "/" + Convert.ToString(model.pro_ProjectId) + "/" + model.imageName;
                model.imageName = downloadPath;
            }
            return Json(model, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetProjectMilestoneListAsDataSource([DataSourceRequest]DataSourceRequest request, ProjectMileStoneVM model)
        {
            DataSourceResult result = _pmsService.GetProjectMilestoneListAsDataSource(request, model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetProjectTasksForOverviewByMileStoneId([DataSourceRequest]DataSourceRequest request, ProjectTaskVM model)
        {
            DataSourceResult result = _pmsService.GetProjectTasksForOverviewByMileStoneId(request, model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetProjectOverviewStatusAsDataSource([DataSourceRequest]DataSourceRequest request, OverviewStatusDetailVM model)
        {
            DataSourceResult result = _pmsService.GetProjectOverviewStatusAsDataSource(request, model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        
        public JsonResult SaveProjectOverviewStatus(OverviewStatusDetailVM model, HttpPostedFileBase statusFile)
        {
            if (model != null)
            {
                model = _pmsService.SaveProjectOverviewStatus(model);
            }
            return Json(model, JsonRequestBehavior.AllowGet);
        }
        public JsonResult EditProjectOverviewStatus(List<OverviewStatusDetailVM> statuslist)
        {
            if (statuslist != null)
            {
                statuslist = _pmsService.EditProjectOverviewStatus(statuslist);
            }
            return Json(statuslist, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveProjectInfoDetail(ProjectInfoVM model)
        {
            model = _pmsService.SaveProjectInfoDetail(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }
        public JsonResult SaveProjectNITData(pro_Tran_NITVM model)
        {
            model = _pmsService.SaveProjectNITData(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }
        public JsonResult SaveProjectMilteStone(ProjectMileStoneVM model)
        {
            model = _pmsService.SaveProjectMilteStone(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }
        //SaveProjectContractorDetails(pro_Tran_ProjectVM pro_Tran_Project
        public JsonResult SaveProjectContractBond(pro_Tran_ProjectVM model)
        {
            model = _pmsService.SaveProjectContractBond(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetContractBondDetailByProjectId(pro_Tran_ProjectVM model)
        {
            model = _pmsService.GetContractBondDetailByProjectId(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetFinancialYearAsDataSource([DataSourceRequest]DataSourceRequest request, DropDownViewModel model)
        {
            DataSourceResult result = _pmsService.GetFinancialYearAsDataSource(request, model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetConfigurationDataByTypeAsDataSource([DataSourceRequest]DataSourceRequest request, DropDownViewModel model)
        {
            DataSourceResult result = _pmsService.GetConfigurationDataByTypeAsDataSource(request, model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetPMSConfigurationDataByTypeAsDataSource([DataSourceRequest]DataSourceRequest request, DropDownViewModel model)
        {
            DataSourceResult result = _pmsService.GetPMSConfigurationDataByTypeAsDataSource(request, model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetFMSConfigurationDataByTypeAsDataSource([DataSourceRequest]DataSourceRequest request, DropDownViewModel model)
        {
            DataSourceResult result = _pmsService.GetFMSConfigurationDataByTypeAsDataSource(request, model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetContractorDetailById(int id)
        {
            var data = new VendorViewModel();
            if (id > 0)
            {
                data = _pmsService.GetContractorDetailById(id);
            }
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveContractorDetail(VendorViewModel model)
        {
            model = _pmsService.SaveContractorDetail(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveProjectInfoStatusDetail(ProjectInfoVM model)
        {
            model = _pmsService.SaveProjectInfoStatusDetail(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetProjectInfoDetailById(ProjectInfoVM model)
        {
            model = _pmsService.GetProjectInfoDetailById(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetUserInfoForProjectAction(ProjectInfoVM model)
        {
            model = _pmsService.GetUserInfoForProjectAction(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetProjectCommentsByTypeIdAsDataSource([DataSourceRequest]DataSourceRequest request, ApprovedRejectCommentVM model)
        {
            DataSourceResult result = _pmsService.GetProjectCommentsByTypeIdAsDataSource(request, model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public JsonResult SaveProjectContractBondNegotiationRate(NegotiationRateVM model)
        {
            model = _pmsService.SaveProjectContractBondNegotiationRate(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetProjectClosureDetailById(ProjectInfoVM model)
        {
            model = _pmsService.GetProjectClosureDetailById(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveProjectClosureDetail(ProjectInfoVM model)
        {
            model = _pmsService.SaveProjectClosureDetail(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetProjectTentativeVariationById(ProjectInfoVM model)
        {
            model = _pmsService.GetProjectTentativeVariationById(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveProjectTentativeVariation(ProjectInfoVM model)
        {
            model = _pmsService.SaveProjectTentativeVariation(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveProjectMilestonesTasks(ProjectTaskVM model, HttpPostedFileBase statusFile)
        {
            model = _pmsService.SaveProjectMilestonesTasks(model, statusFile);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetContractBondDropDownAsDataSource([DataSourceRequest]DataSourceRequest request, DropDownViewModel model)
        {
            DataSourceResult result = _pmsService.GetContractBondDropDownAsDataSource(request, model);
            return Json(result, JsonRequestBehavior.AllowGet);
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

        public JsonResult GetProjectMilestoneDetailById(ProjectMileStoneVM model)
        {
            model = _reportService.GetProjectMilestoneDetailById(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetProjectTaskDetailById(ProjectTaskVM model)
        {
            model = _reportService.GetProjectTaskDetailById(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetOverviewStatusDetailById(OverviewStatusDetailVM model)
        {
            model = _reportService.GetOverviewStatusDetailById(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetFinancialYearDropDownAsDataSource([DataSourceRequest]DataSourceRequest request, DropDownViewModel model)
        {
            DataSourceResult result = _pmsService.GetFinancialYearDropDownAsDataSource(request, model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }


        // New Changes
        public JsonResult GetProjectInformationAsDataSource([DataSourceRequest]DataSourceRequest request, ProjectInformationViewModel model)
        {
            DataSourceResult result = _pmsService.GetProjectInformationAsDataSource(request, model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetProjectInvoiceAsDataSource([DataSourceRequest]DataSourceRequest request, ProjectInvoiceViewModel model)
        {
            DataSourceResult result = _pmsService.GetProjectInvoiceAsDataSource(request, model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetWorkSupplyOrderAsDataSource([DataSourceRequest]DataSourceRequest request, WorkSupplyOrderViewModel model)
        {
            DataSourceResult result = _pmsService.GetWorkSupplyOrderAsDataSource(request, model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetProjectInformationDetailById(ProjectInformationViewModel model)
        {
            model = _pmsService.GetProjectInformationDetailById(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetProjectInvoiceDetailById(ProjectInvoiceViewModel model)
        {
            model = _pmsService.GetProjectInvoiceDetailById(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetWorkSupplyOrderDetailById(WorkSupplyOrderViewModel model)
        {
            model = _pmsService.GetWorkSupplyOrderDetailById(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveProjectInformation(ProjectInformationViewModel model)
        {
            model = _pmsService.SaveProjectInformation(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveProjectDocuments(int? ProjectId, HttpPostedFileBase ProjectDocument, HttpPostedFileBase BOQDocument, HttpPostedFileBase TenderDocument, HttpPostedFileBase ExtensionDocument, HttpPostedFileBase BondDocument, HttpPostedFileBase NITDocument)
        {
            ProjectInformationViewModel model = new ProjectInformationViewModel { ProjectId=ProjectId};
            model = _pmsService.SaveProjectDocuments(model, ProjectDocument, BOQDocument, TenderDocument, ExtensionDocument, BondDocument, NITDocument);
            return null;
        }

        public JsonResult SaveProjectInvoice(ProjectInvoiceViewModel model, HttpPostedFileBase InvoiceDocument)
        {
            model = _pmsService.SaveProjectInvoice(model, InvoiceDocument);
            return Json(model, JsonRequestBehavior.AllowGet);
        }
        public JsonResult SaveWorkSupplyOrder(WorkSupplyOrderViewModel model, HttpPostedFileBase TenderDocument, HttpPostedFileBase BOQDocument, HttpPostedFileBase OrderDocument)
        {
            model = _pmsService.SaveWorkSupplyOrder(model, TenderDocument, BOQDocument, OrderDocument);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetProjectVariationAsDataSource([DataSourceRequest]DataSourceRequest request, ProjectVariationViewModel model)
        {
            DataSourceResult result = _pmsService.GetProjectVariationAsDataSource(request, model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveProjectVariation(ProjectVariationViewModel model, HttpPostedFileBase VariationDocument)
        {
            model = _pmsService.SaveProjectVariation(model, VariationDocument);
            return Json(model, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetProjectDocumentListAsDataSource([DataSourceRequestAttribute] DataSourceRequest request, ProjectDocumentViewModel model)
        {
            DataSourceResult result = _pmsService.GetProjectDocumentListAsDataSource(request, model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult ValidateProjectInvoice(ProjectInvoiceViewModel model)
        {
            model = _pmsService.ValidateProjectInvoice(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetPaidInvoiceVoucherListByProjectId(USP_ProjectPaidInvoiceSummaryReportVM model)
        {
            List< USP_ProjectPaidInvoiceSummaryReportVM> list = _pmsService.GetPaidInvoiceVoucherListByProjectId(model);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        public ActionResult VoucherPartA()
        {
            return View();
        }
        public ActionResult ManageDSR()
        {
            return View();
        }
        public ActionResult WorkDSR()
        {
            return View();
        }
        public JsonResult GetProjectDSRListAsDataSource([DataSourceRequestAttribute] DataSourceRequest request, ProjectWorkDSRViewModel model)
        {
            DataSourceResult result = _pmsService.GetProjectDSRListAsDataSource(request, model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public JsonResult SaveProjectDSR(ProjectWorkDSRViewModel model)
        {
           model = _pmsService.SaveProjectDSR(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }
        public ActionResult ManageWorkInfo()
        {
            return View();
        }
        public ActionResult WorkInfo()
        {
            return View();
        }
        public JsonResult GetProjectWorkInfoListAsDataSource([DataSourceRequestAttribute] DataSourceRequest request, ProjectWorkInfoViewModel model)
        {
            DataSourceResult result = _pmsService.GetProjectWorkInfoListAsDataSource(request, model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public JsonResult SaveProjectWorkInfo(ProjectWorkInfoViewModel model)
        {
            model = _pmsService.SaveProjectWorkInfo(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }
        public ActionResult ManageSpecification()
        {
            return View();
        }
        public ActionResult Specification()
        {
            return View();
        }

        public ActionResult ManageMeasurementBook()
        {
            return View();
        }
        public ActionResult MeasurementBook()
        {
            return View();
        }

        public JsonResult GetProjectWorkSpecificationAsDataSource([DataSourceRequestAttribute] DataSourceRequest request, ProjectWorkSpecificationVM model)
        {
            DataSourceResult result = _pmsService.GetProjectWorkSpecificationAsDataSource(request, model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public JsonResult SaveProjectWorkSpecification(List<ProjectWorkSpecificationVM> list)
        {
            ActionResponseViewModel model = _pmsService.SaveProjectWorkSpecification(list);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetProjectPaidVoucherList(USP_ProjectPaidInvoiceSummaryReportVM model)
        {
            List<USP_ProjectPaidInvoiceSummaryReportVM> result = _reportService.GetProjectPaidBillInvoiceReport(model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetProjectInformationForBillInvoice(ProjectInvoiceViewModel model)
        {
            model = _pmsService.GetProjectInformationForBillInvoice(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetBudgetTypeListAsDataSource([DataSourceRequest] DataSourceRequest request, SearchParameterVM model)
        {
            DataSourceResult _result = _reportService.GetBudgetTypeListAsDataSource(request, model);
            return Json(_result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Landing()
        {
            return View();
        }

        public JsonResult GetProjectListForInvoiceAsDataSource([DataSourceRequest]DataSourceRequest request, ProjectInformationViewModel model)
        {
            DataSourceResult result = _pmsService.GetProjectListForInvoiceAsDataSource(request, model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveProjectTimeExtension(int? TEProjectId, DateTime? TEDate, decimal? TEPenalty, string TEDescription, HttpPostedFileBase TimeExtensionDocument)
        {
            ProjectInformationViewModel model = new ProjectInformationViewModel { ProjectId = TEProjectId, CompletionExtDate=TEDate,Closure_TimeExtPenalty=TEPenalty,ProjectRemarks=TEDescription, ActionType="TIMEEXTENSION" };
            model = _pmsService.SaveProjectInformation(model);
            if(TimeExtensionDocument != null)
            {
                model = _pmsService.SaveProjectDocuments(model, null, null, null, TimeExtensionDocument, null, null);
            }
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public JsonResult ValidateWorkSupplyOrder(WorkSupplyOrderViewModel model)
        {
            model = _pmsService.ValidateWorkSupplyOrder(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveProjectGISDetail(ProjectGISLocationVM model)
        {
            model = _pmsService.SaveProjectGISDetail(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetProjectGISDetailByProjectId(ProjectGISLocationVM model)
        {
            model = _pmsService.GetProjectGISDetailById(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetFMSFinancialYearListAsDataSource([DataSourceRequest]DataSourceRequest request, DropDownViewModel model)
        {
            DataSourceResult result = _pmsService.GetFMSFinancialYearListAsDataSource(request, model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAdminApprovalRightByDesignation(AdminApprovalRightVM model)
        {
            model = _pmsService.GetAdminApprovalRightByDesignation(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetConfigurationMasterListAsDataSource([DataSourceRequest] DataSourceRequest request, DropDownViewModel model)
        {
            DataSourceResult _result = _pmsService.GetConfigurationMasterListAsDataSource(request, model);
            return Json(_result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult ValidateWorkAndSupplyOrdeApprovalByDesignation(AdminApprovalRightVM model)
        {
            model = _pmsService.ValidateWorkAndSupplyOrdeApprovalByDesignation(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ManageEstimation()
        {
            return View();
        }
        public ActionResult Estimation()
        {
            return View();
        }
        public ActionResult EstimationE(int? id)
        {
            if(id != null && id > 0)
            {
                ViewBag.PR_AcceptanceId = id;
            }
            return View();
        }
        public ActionResult EstimationV(int? id)
        {
            if (id != null && id > 0)
            {
                ViewBag.PR_AcceptanceId = id;
            }
            return View();
        }

        public JsonResult GetProjectEstimationDetailAsDataSource([DataSourceRequest]DataSourceRequest request, ProjectEstimationVM model)
        {
            DataSourceResult result = _pmsService.GetProjectEstimationDetailAsDataSource(request, model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetProjectEstimationDetailById(ProjectEstimationVM model)
        {
            ProjectEstimationVM result = _pmsService.GetProjectEstimationDetailById(model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveProjectEstimationInfo(ProjectEstimationVM model, HttpPostedFileBase PrDocument, HttpPostedFileBase EstDocument, HttpPostedFileBase NITDocument)
        {
            ProjectEstimationVM result = _pmsService.SaveProjectEstimationInfo(model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult ValidateProjectEstimationDetail(ProjectEstimationVM model)
        {
            ProjectEstimationVM result = _pmsService.ValidateProjectEstimationDetail(model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetJobNoDropDownListAsDataSource([DataSourceRequest]DataSourceRequest request, DropDownViewModel model)
        {
            DataSourceResult result = _pmsService.GetJobNoDropDownListAsDataSource(request, model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetProjectEstimationForContractBondByJobNo(ProjectInformationViewModel model)
        {
            ProjectInformationViewModel result = _pmsService.GetProjectEstimationForContractBondByJobNo(model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetProjectEstimationForWorkOrderByJobNo(WorkSupplyOrderViewModel model)
        {
            WorkSupplyOrderViewModel result = _pmsService.GetProjectEstimationForWorkOrderByJobNo(model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetPartyInfoDetailById(int id)
        {
            var data = new PartyInfoViewModel();
            if (id > 0)
            {
                data = _pmsService.GetPartyInfoDetailById(id);
            }
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SavePartyInfoDetail(PartyInfoViewModel model)
        {
            model = _pmsService.SavePartyInfoDetail(model);
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Inspection(int? id)
        {
            ViewBag.InspectionId = id;
            return View();
        }
        public ActionResult InspectionE(int? id)
        {
            ViewBag.InspectionId = id;
            return View();
        }
        public ActionResult ManageInspection()
        {
            return View();
        }

        public JsonResult GetProjectsInspectionInfoAsDataSource([DataSourceRequest]DataSourceRequest request, ProjectsInspectionInfoVM model)
        {
            DataSourceResult result = _pmsService.GetProjectsInspectionInfoAsDataSource(request, model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetProjectInspectionDetailById(ProjectsInspectionInfoVM model)
        {
            ProjectsInspectionInfoVM result = _pmsService.GetProjectInspectionDetailById(model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public JsonResult SaveProjectInspectionInfo(ProjectsInspectionInfoVM model, HttpPostedFileBase imgfile)
        {
            ProjectsInspectionInfoVM result = _pmsService.SaveProjectInspectionInfo(model,imgfile);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetProjectsMilestoneAsDataSource([DataSourceRequest]DataSourceRequest request, ProjectsMilestoneVM model)
        {
            DataSourceResult result = _pmsService.GetProjectsMilestoneAsDataSource(request, model);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
    }
}