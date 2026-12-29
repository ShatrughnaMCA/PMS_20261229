using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Kendo.Mvc.UI;
using NST.Noida.ERP.PMS.Models;
using NST.Noida.ERP.PMS.Models.BusinessModels;
using NST.Noida.ERP.PMS.Models.Common;

namespace NST.Noida.ERP.PMS.BusinessLogics
{
    public interface IPMSReportService
    {
        DataSourceResult GetConfigMasterDataAsDataSource(DataSourceRequest request, SearchParameterVM model);
        DataSourceResult GetPartyMasterDataAsDataSource(DataSourceRequest request, SearchParameterVM model);
        DataSourceResult GetWorkcodeDataAsDataSource(DataSourceRequest request, SearchParameterVM model);
        DataSourceResult GetWorkcodeTypeAsDataSource(DataSourceRequest request, SearchParameterVM model);
        DataSourceResult GetPaymentReportAsDataSource(DataSourceRequest request, PaymentReportVM model);
        DataSourceResult GetMilestonesAsDataSource(DataSourceRequest request, ProjectMileStoneVM model);
        List<DashBoardChartsVM> GetDashboardChartsResult(string fy);
        DataSourceResult GetProjectTasksAsDataSource(DataSourceRequest request, ProjectTaskVM model);
        DataSourceResult GetProjectOerviewsAsDataSource(DataSourceRequest request, OverviewStatusDetailVM model);
        ProjectMileStoneVM GetProjectMilestoneDetailById(ProjectMileStoneVM model);
        ProjectTaskVM GetProjectTaskDetailById(ProjectTaskVM model);
        OverviewStatusDetailVM GetOverviewStatusDetailById(OverviewStatusDetailVM model);
        List<USPProjectSummaryReportVM> GetUSPProjectSummaryReport(SearchParameterVM model);
        List<ProjectMilestoneTaskReportModel> GetProjectMilestoneTaskReportById(ProjectMilestoneTaskReportModel projectTask);
        List<USPWorkSupplyOrderReportVM> GetUSPWorkSupplyOrderReportDetail(SearchParameterVM model);
        List<USPWorkSupplyOrderSummaryReportVM> GetUSPWorkSupplyOrderSummaryReportDetail(SearchParameterVM model);
        DataSourceResult GetUSPProjectOverviewReportAsDataSource(DataSourceRequest request, SearchParameterVM model);
        DataSourceResult GetUSPProjectPaymentSummaryReportAsDataSource(DataSourceRequest request, SearchParameterVM model);
        List<USP_ProjectPaidInvoiceSummaryReportVM> GetProjectPaidBillInvoiceReport(USP_ProjectPaidInvoiceSummaryReportVM usp_model);
        DataSourceResult GetVUProjectPaymentSummaryReportAsDataSource(DataSourceRequest request, SearchParameterVM model);
        List<USP_ContractBondTransactionVM> GetProjectPaymentTransactionList(SearchParameterVM model);
        List<USP_DivisionalProjectReportVM> GetUSPDivisionalProjectReport(SearchParameterVM model);
        DataSourceResult GetBudgetTypeListAsDataSource(DataSourceRequest request, SearchParameterVM model);
        DataSourceResult GetUSPProjectsStatusReportAsDataSource(DataSourceRequest request, SearchParameterVM model);
        DataSourceResult GetUSPDivisionalProjectSummaryReportAsDataSource(DataSourceRequest request, SearchParameterVM model);
    }
}
