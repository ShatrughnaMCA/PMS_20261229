using Kendo.Mvc.UI;
using log4net;
using Microsoft.Reporting.WebForms;
using NST.Noida.ERP.PMS.BusinessLogics;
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
    public class ReportController : BaseController //Controller
    {
        private static readonly ILog _log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public string rdlcFolderPath = !string.IsNullOrEmpty(ConfigurationManager.AppSettings["RDLCFolderPath"]) ? ConfigurationManager.AppSettings["RDLCFolderPath"] : string.Empty;

        IPMSReportService _reportService;
        IPMSService _pmsService;
        public ReportController()
        {
            _reportService = new PMSReportService();
            _pmsService = new PMSService();
        }

        private ActionResult ReportViewer(string reportPath, List<ReportDataSource> reportDataSource, ReportParameter[] reportParameters = null)
        {
            //Report(reportPath, reportDataSource, reportParameters);
            ReportViewer reportViewer = new ReportViewer
            {
                ProcessingMode = ProcessingMode.Local,
                SizeToReportContent = true,
                AsyncRendering = false,
                ZoomMode = ZoomMode.FullPage
            };

            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + reportPath;
            reportViewer.LocalReport.DataSources.Clear();

            if (reportParameters != null)
                reportViewer.LocalReport.SetParameters(reportParameters);

            foreach (var rds in reportDataSource)
            {
                reportViewer.LocalReport.DataSources.Add(rds);
            }

            ViewBag.ReportViewer = reportViewer;
            return View("ReportViewer");
        }

        public void DownloadPdfReport(string fileName, string rdlcFile, List<ReportDataSource> dataSourceList, ReportParameter[] reportParameters)
        {
            try
            {
                Warning[] warnings;
                string[] streamIds;
                string mimeType = string.Empty;
                string encoding = string.Empty;
                string extension = string.Empty;
                ReportViewer viewer = new ReportViewer();
                viewer.LocalReport.Refresh();
                var _rdlcFilePath = Server.MapPath(@"\Reports\") + rdlcFile;
                viewer.LocalReport.ReportPath = _rdlcFilePath;

                if (reportParameters != null)
                {
                    viewer.LocalReport.SetParameters(reportParameters);
                }
                
                //viewer.LocalReport.DataSources.Add(datasource);
                //viewer.LocalReport.DataSources.Add(datasource2);
                foreach (var dsource in dataSourceList)
                {
                    viewer.LocalReport.DataSources.Add(dsource);
                }

                viewer.LocalReport.EnableHyperlinks = true;

                    byte[] bytes = viewer.LocalReport.Render("PDF", null, out mimeType, out encoding, out extension, out streamIds, out warnings);

                ////Download File
                HttpContext.Response.Buffer = true;
                HttpContext.Response.Clear();
                HttpContext.Response.ContentType = mimeType;
                HttpContext.Response.AddHeader("content-disposition", "attachment; filename= " + fileName + ".pdf");
                HttpContext.Response.OutputStream.Write(bytes, 0, bytes.Length); // create the file  
                HttpContext.Response.Flush(); // send it to the client to download 
                HttpContext.Response.End();
            }
            catch (Exception ex)
            {
                throw (ex);
            }

        }

        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Dashboard()
        {
            return View();
        }

        public ActionResult Project()
        {
            return View();
        }
        public ActionResult Payment()
        {
            return View();
        }

        public ActionResult ProjectDetail(int? id)
        {
            if(id != null && id > 0)
            {
                ViewBag.ProjectId = id;
                return View();
            }
            else
            {
                return RedirectToAction("Dashboard");
            }
        }

        public ActionResult BillInvoice()
        {
            return View();
        }
        public ActionResult WorkSupplyOrder()
        {
            return View();
        }
        public ActionResult ProjectOverview()
        {
            return View();
        }
        public ActionResult OverviewSummary()
        {
            return View();
        }
        public ActionResult PaymentSummary()
        {
            return View();
        }
        public JsonResult GetDashboardChartsResult(string fy)
        {
            List<DashBoardChartsVM> _result = _reportService.GetDashboardChartsResult(fy);
            return Json(_result, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetChecklistReportAsDataSource([DataSourceRequest] DataSourceRequest request, PaymentReportVM model)
        {
            DataSourceResult deductionlist = _reportService.GetPaymentReportAsDataSource(request, model);
            return Json(deductionlist, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetDivisionalProjectReports(SearchParameterVM model)
        {
            if (!string.IsNullOrEmpty(rdlcFolderPath)) // in case path not defined in web config
            {
                string _reportPath = string.Empty;
                string _reportDataSet = string.Empty;
                string _Division = string.Empty;
                string _FY = model.FinancialYearCode;
                List<ReportDataSource> _ReportDataList = new List<ReportDataSource>();
                if (model.ReportTypeId == 1)
                {
                    _reportPath = rdlcFolderPath + "DivisionalProjectReport.rdlc";
                    _reportDataSet = "DivisionalProjectReportDataSet";
                    List<USP_DivisionalProjectReportVM> _reports1 = _reportService.GetUSPDivisionalProjectReport(model);
                    ReportDataSource _reportDataSource = new ReportDataSource("DivisionalProjectReportDataSet", _reports1);
                    _ReportDataList.Add(_reportDataSource);
                }
                else
                {
                    _reportPath = rdlcFolderPath + "ProjectSummaryReport.rdlc";
                    _reportDataSet = "ProjectSummaryReportDataSet";
                    List<USPProjectSummaryReportVM> _reports2 = _reportService.GetUSPProjectSummaryReport(model);
                    ReportDataSource _reportDataSource = new ReportDataSource("ProjectSummaryReportDataSet", _reports2);
                    _ReportDataList.Add(_reportDataSource);
                    _Division = _reports2.Count > 0 ? _reports2.FirstOrDefault().Division : null;
                }

                ReportParameter _reportParameter_Division = new ReportParameter("ReportParameter_Division", _Division);
                ReportParameter reportParameter_FY = new ReportParameter("ReportParameter_FinancialYear", _FY);

                ReportParameter[] reportParameters = new ReportParameter[] { _reportParameter_Division, reportParameter_FY};
                return ReportViewer(_reportPath, _ReportDataList, reportParameters);
            }
            return null;
        }
        public ActionResult WorkSupplyOrderReportDetail(SearchParameterVM model)
        {
            if (!string.IsNullOrEmpty(rdlcFolderPath)) // in case path not defined in web config
            {
                string _reportDataSourceName = string.Empty;
                string _division = model.DivisionId != null ? model.Division : "";
                string _startDate = model.StartDate != null ? model.StartDate.Value.ToString("dd-MMM-yyyy") : "";
                string _endDate = model.EndDate != null ? model.EndDate.Value.ToString("dd-MMM-yyyy") : "";
                string reportPath = rdlcFolderPath + ( model.ReportTypeId==1 ? "WorkSupplyDetailReport.rdlc" : "WorkSupplySummaryReport.rdlc");

                List<USPWorkSupplyOrderReportVM> _DetailReports = new List<USPWorkSupplyOrderReportVM>();
                List<USPWorkSupplyOrderSummaryReportVM> _SummaryReports = new List<USPWorkSupplyOrderSummaryReportVM>();
                List<ReportDataSource> _ReportDataList = new List<ReportDataSource>();
                if (model.ReportTypeId == 1)
                {
                    _DetailReports = _reportService.GetUSPWorkSupplyOrderReportDetail(model);
                    ReportDataSource _reportDataSource = new ReportDataSource("WorkSupplyDetailReportDataSet", _DetailReports);
                    _ReportDataList.Add(_reportDataSource);
                }
                if(model.ReportTypeId == 2)
                {
                    _SummaryReports = _reportService.GetUSPWorkSupplyOrderSummaryReportDetail(model);
                    ReportDataSource _reportDataSource = new ReportDataSource("WorkSupplySummaryReportDataSet", _SummaryReports);
                    _ReportDataList.Add(_reportDataSource);
                }

                ReportParameter _ReportParameter_StartDate = new ReportParameter("ReportParameter_StartDate", _startDate);
                ReportParameter _ReportParameter_EndDate = new ReportParameter("ReportParameter_EndDate", _endDate);
                ReportParameter _ReportParameter_Division = new ReportParameter("ReportParameter_Division", _division);
                
                ReportParameter[] _ReportParameters = new ReportParameter[] { _ReportParameter_StartDate, _ReportParameter_EndDate, _ReportParameter_Division };
                return ReportViewer(reportPath, _ReportDataList, _ReportParameters);
            }
            return null;
        }
        public JsonResult GetUSPProjectOverviewReportAsDataSource([DataSourceRequest] DataSourceRequest request, SearchParameterVM model)
        {
            DataSourceResult _result = _reportService.GetUSPProjectOverviewReportAsDataSource(request,model);
            return Json(_result,JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetUSPProjectPaymentSummaryReportAsDataSource([DataSourceRequest] DataSourceRequest request, SearchParameterVM model)
        {
            DataSourceResult _result = _reportService.GetUSPProjectPaymentSummaryReportAsDataSource(request, model);
            return Json(_result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult DownloadContractBondAbstract(int? id)
        {
            if (id != null && id > 0)
            {
                var model = new ProjectInformationViewModel { ProjectId = id };
                model = _pmsService.GetProjectInformationDetailById(model);

                ReportParameter _ReportParameter_Header = new ReportParameter("ReportParameter_HeaderName", model.ContractBondNo);
                ReportParameter _ReportParameter_Division = new ReportParameter("ReportParameter_Division", model.Division);
                ReportParameter[] reportParameters = new ReportParameter[] { _ReportParameter_Header, _ReportParameter_Division };
                List<ProjectInformationViewModel> dataList = new List<ProjectInformationViewModel>();
                dataList.Add(model);
                List<ReportDataSource> _ReportDataSourceList = new List<ReportDataSource>();
                ReportDataSource _reportDataSource1 = new ReportDataSource("ContractBondSummaryDataSet", dataList);
                _ReportDataSourceList.Add(_reportDataSource1);

                string _filename = model.Division + "-" + model.ProjectId + "-Summary";

                DownloadPdfReport(_filename, "ContractBondSummary.rdlc", _ReportDataSourceList, reportParameters);
            }

            return null;
        }
        public ActionResult DownloadProjectInfoReport(int? id)
        {
            if(id != null && id > 0)
            {
                var model = new ProjectInformationViewModel { ProjectId = id };
                model = _pmsService.GetProjectInformationDetailById(model);

                var _ProjectTask = new ProjectMilestoneTaskReportModel { ProjectId = id};
                List<ProjectMilestoneTaskReportModel> _ProjectTaskList = _reportService.GetProjectMilestoneTaskReportById(_ProjectTask);

                ReportParameter _ReportParameter_Division = new ReportParameter("ReportParameter_Division", model.Division);
                ReportParameter _ReportParameter_ReferenceCode = new ReportParameter("ReportParameter_ReferenceCode", model.CBReferenceCode);
                ReportParameter[] reportParameters = new ReportParameter[] { _ReportParameter_Division, _ReportParameter_ReferenceCode };
                List<ProjectInformationViewModel> dataList = new List<ProjectInformationViewModel>();
                dataList.Add(model);
                List<ReportDataSource> _ReportDataSourceList = new List<ReportDataSource>();
                ReportDataSource _reportDataSource1 = new ReportDataSource("ProjectInformationDataSet", dataList);
                _ReportDataSourceList.Add(_reportDataSource1);

                ReportDataSource _reportDataSource2 = new ReportDataSource("ProjectMilestoneTaskDataSet", _ProjectTaskList);
                _ReportDataSourceList.Add(_reportDataSource2);

                string _filename = model.Division + "-" + model.ProjectId + "-Project";

                DownloadPdfReport(_filename, "ProjectInformationReport.rdlc", _ReportDataSourceList, reportParameters);
            }
            
            return null;
        }
        public ActionResult DownloadProjectInvoiceReport(int? id)
        {
            if (id != null && id > 0)
            {
                var model = new ProjectInvoiceViewModel { Id = id.Value };
                var _ProjectInfoList = new List<ProjectInformationViewModel>();
                var _ProjectTaskList = new List<ProjectMilestoneTaskReportModel>();
                var _PaidList = new List<USP_ProjectPaidInvoiceSummaryReportVM>();
                var _ProjectInfo = new ProjectInformationViewModel();
                var _ProjectTask = new ProjectMilestoneTaskReportModel();
                model = _pmsService.GetProjectInvoiceDetailById(model);
                if(model.ProjectId != null && model.ProjectId > 0)
                {
                    _ProjectInfo= _pmsService.GetProjectInformationDetailById(new ProjectInformationViewModel { ProjectId = model.ProjectId });
                    _ProjectInfo.WCBudgetAmount = model.BudgetAmount;
                    _ProjectInfo.WCBudgetBalance = model.BudgetBalance;
                    
                    _ProjectInfoList.Add(_ProjectInfo);
                    _ProjectTaskList = _reportService.GetProjectMilestoneTaskReportById(new ProjectMilestoneTaskReportModel { ProjectId = model.ProjectId });

                    _PaidList = _reportService.GetProjectPaidBillInvoiceReport(new USP_ProjectPaidInvoiceSummaryReportVM { ProjectId = model.ProjectId });
                }

                ReportParameter _ReportParameter_Division = new ReportParameter("ReportParameter_Division", model.Division);
                ReportParameter _ReportParameter_InvoiceCode = new ReportParameter("ReportParameter_InvoiceCode", model.InvoiceCode);
                ReportParameter[] reportParameters = new ReportParameter[] { _ReportParameter_Division, _ReportParameter_InvoiceCode };
                List<ProjectInvoiceViewModel> dataList = new List<ProjectInvoiceViewModel>();
                dataList.Add(model);
                List<ReportDataSource> _ReportDataSourceList = new List<ReportDataSource>();
                ReportDataSource _reportDataSource1 = new ReportDataSource("ProjectBillInvoiceDataSet", dataList);
                _ReportDataSourceList.Add(_reportDataSource1);

                ReportDataSource _reportDataSource2 = new ReportDataSource("ProjectInformationDataSet", _ProjectInfoList);
                _ReportDataSourceList.Add(_reportDataSource2);

                ReportDataSource _reportDataSource3 = new ReportDataSource("ProjectMilestoneTaskDataSet", _ProjectTaskList);
                _ReportDataSourceList.Add(_reportDataSource3);

                ReportDataSource _reportDataSource4 = new ReportDataSource("ProjectPaidBillInvoiceDataSet", _PaidList);
                _ReportDataSourceList.Add(_reportDataSource4);

                string _filename = model.Division + "-" + model.ProjectId + "-Invoice";

                DownloadPdfReport(_filename, "ProjectBillInvoiceReport.rdlc", _ReportDataSourceList, reportParameters);
            }

            //if (id != null && id > 0)
            //{
            //    var model = new ProjectInformationViewModel { ProjectId = id };
            //    model = _pmsService.GetProjectInformationDetailById(model);

            //    var _ProjectTask = new ProjectMilestoneTaskReportModel { ProjectId = id };
            //    List<ProjectMilestoneTaskReportModel> _ProjectTaskList = _reportService.GetProjectMilestoneTaskReportById(_ProjectTask);

            //    ReportParameter _ReportParameter_Division = new ReportParameter("ReportParameter_Division", model.Division);
            //    ReportParameter[] reportParameters = new ReportParameter[] { _ReportParameter_Division };
            //    List<ProjectInformationViewModel> dataList = new List<ProjectInformationViewModel>();
            //    dataList.Add(model);
            //    List<ReportDataSource> _ReportDataSourceList = new List<ReportDataSource>();
            //    ReportDataSource _reportDataSource1 = new ReportDataSource("ProjectInformationDataSet", dataList);
            //    _ReportDataSourceList.Add(_reportDataSource1);

            //    ReportDataSource _reportDataSource2 = new ReportDataSource("ProjectMilestoneTaskDataSet", _ProjectTaskList);
            //    _ReportDataSourceList.Add(_reportDataSource2);

            //    string _filename = model.Division + "-" + model.ProjectId + "-Project";

            //    DownloadPdfReport(_filename, "ProjectInformationReport.rdlc", _ReportDataSourceList, reportParameters);
            //}
            return null;
        }
        public ActionResult DownloadWorkSupplyOrderReport(int? id)
        {
            if (id != null && id > 0)
            {
                var model = new WorkSupplyOrderViewModel { OrderId = id.Value };
                model = _pmsService.GetWorkSupplyOrderDetailById(model);

                ReportParameter _ReportParameter_Division = new ReportParameter("ReportParameter_Division", model.Division);
                ReportParameter _ReportParameter_OrderType = new ReportParameter("ReportParameter_OrderType", model.OrderType);
                ReportParameter _ReportParameter_InvoiceCode = new ReportParameter("ReportParameter_InvoiceCode", model.InvoiceCode);
                ReportParameter[] reportParameters = new ReportParameter[] { _ReportParameter_Division, _ReportParameter_OrderType, _ReportParameter_InvoiceCode };
                List<WorkSupplyOrderViewModel> dataList = new List<WorkSupplyOrderViewModel>();
                dataList.Add(model);
                List<ReportDataSource> _ReportDataSourceList = new List<ReportDataSource>();
                ReportDataSource _reportDataSource = new ReportDataSource("WorkSupplyOrderDataSet", dataList);
                _ReportDataSourceList.Add(_reportDataSource);

                string _filename = model.Division + "-" + model.OrderId + "-" + model.OrderType;

                DownloadPdfReport(_filename, "WorkSupplyOrderReport.rdlc", _ReportDataSourceList, reportParameters);
            }
            return null;
        }

        public JsonResult GetVUProjectPaymentSummaryReportAsDataSource([DataSourceRequest] DataSourceRequest request, SearchParameterVM model)
        {
            DataSourceResult _result = _reportService.GetVUProjectPaymentSummaryReportAsDataSource(request, model);
            return Json(_result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetProjectPaymentTransactionList(SearchParameterVM model)
        {
            List<USP_ContractBondTransactionVM> _paymentList = _reportService.GetProjectPaymentTransactionList(model);
            return Json(_paymentList, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetBudgetTypeListAsDataSource([DataSourceRequest] DataSourceRequest request, SearchParameterVM model)
        {
            DataSourceResult _result = _reportService.GetBudgetTypeListAsDataSource(request, model);
            return Json(_result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetUSPProjectsStatusReportAsDataSource([DataSourceRequest]DataSourceRequest request, SearchParameterVM model)
        {
            DataSourceResult list = _reportService.GetUSPProjectsStatusReportAsDataSource(request, model);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetUSPDivisionalProjectSummaryReportAsDataSource([DataSourceRequest]DataSourceRequest request, SearchParameterVM model)
        {
            DataSourceResult list = _reportService.GetUSPDivisionalProjectSummaryReportAsDataSource(request, model);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        public ActionResult DownloadProjectStatusReport(string fy, int? departmentId, int? typeId, int? statusId, DateTime? startDate,DateTime? endDate,int? refId)
        {
            fy = fy == "" ? null : fy;
            var model = new SearchParameterVM { FinancialYearCode=fy, DepartmentId=departmentId,ProjectTypeId=typeId,ProjectStatusId=statusId,StartDate=startDate,EndDate=endDate,ReportTypeId=refId};
            DataSourceRequest request = new DataSourceRequest();
            List<ReportDataSource> _ReportDataSourceList = new List<ReportDataSource>();
            List<USP_ProjectStatusReportVM> _statusReport = new List<USP_ProjectStatusReportVM>();
            
            DataSourceResult list = _reportService.GetUSPProjectsStatusReportAsDataSource(request, model);
            _statusReport = (List<USP_ProjectStatusReportVM>)list.Data;

            string _ProjectStatus = startDate == null ? "ALL PROJECTS" : "";
            string _startDate = startDate == null ? "" : startDate.Value.ToString("dd-MMM-yyyy");
            string _endDate = endDate == null ? DateTime.Now.ToString("dd-MMM-yyyy") : endDate.Value.ToString("dd-MMM-yyyy");
            ReportParameter _ReportParameter_ProjectStatus = new ReportParameter("ReportParameter_ProjectStatus", _ProjectStatus);
            ReportParameter _ReportParameter_StartDate = new ReportParameter("ReportParameter_StartDate", _startDate);
            ReportParameter _ReportParameter_EndDate = new ReportParameter("ReportParameter_EndDate", _endDate);
            ReportParameter[] reportParameters = new ReportParameter[] { _ReportParameter_ProjectStatus, _ReportParameter_StartDate, _ReportParameter_EndDate };

            ReportDataSource _reportDataSource = new ReportDataSource("USP_ProjectStatusReportDataSet", _statusReport);
            _ReportDataSourceList.Add(_reportDataSource);

            DownloadPdfReport("DashboardSummary", "DashboardSummaryReport.rdlc", _ReportDataSourceList, reportParameters);

            return null;
        }

        public ActionResult DownloadProjectEstimationSummary(int? id)
        {
            var model = new ProjectEstimationVM { Id = id.Value };
            ProjectEstimationVM result = _pmsService.GetProjectEstimationDetailById(model);

            //fy = fy == "" ? null : fy;
            //var model = new SearchParameterVM { FinancialYearCode = fy, DepartmentId = departmentId, ProjectTypeId = typeId, ProjectStatusId = statusId, StartDate = startDate, EndDate = endDate, ReportTypeId = refId };
            DataSourceRequest request = new DataSourceRequest();
            List<ReportDataSource> _ReportDataSourceList = new List<ReportDataSource>();
            List<ProjectEstimationVM> _statusReport = new List<ProjectEstimationVM>();

            //DataSourceResult list = _reportService.GetUSPProjectsStatusReportAsDataSource(request, model);
            _statusReport.Add(result);

            //string _ProjectStatus = startDate == null ? "ALL PROJECTS" : "";
            //string _startDate = startDate == null ? "" : startDate.Value.ToString("dd-MMM-yyyy");
            ReportParameter _ReportParameter_Division = new ReportParameter("ReportParameter_Division", result.Division);
            ReportParameter _ReportParameter_JOBNo = new ReportParameter("ReportParameter_JOBNo", result.JobNo);
            ReportParameter[] reportParameters = new ReportParameter[] { _ReportParameter_Division, _ReportParameter_JOBNo };

            ReportDataSource _reportDataSource = new ReportDataSource("ProjectEstimationDataSet", _statusReport);
            _ReportDataSourceList.Add(_reportDataSource);

            DownloadPdfReport("ProjectEstimation", "ProjectEstimation.rdlc", _ReportDataSourceList, reportParameters);

            return null;
        }
    }
}