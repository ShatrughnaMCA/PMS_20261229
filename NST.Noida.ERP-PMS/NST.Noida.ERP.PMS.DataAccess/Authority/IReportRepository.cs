using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Kendo.Mvc.UI;
using NST.Noida.ERP.PMS.Models;
using NST.Noida.ERP.PMS.Models.BusinessModels;
using NST.Noida.ERP.PMS.Models.Common;

namespace NST.Noida.ERP.PMS.DataAccess
{
    public interface IReportRepository
    {
        DataSourceResult GetMasterDataConfigValueByTypeAsDataSource(DataSourceRequest request, SearchParameterVM model);
        DataSourceResult GetPartyMasterDataAsDataSource(DataSourceRequest request, SearchParameterVM model);
        DataSourceResult GetWorkcodeDataAsDataSource(DataSourceRequest request, SearchParameterVM model);
        DataSourceResult GetWorkcodeTypeAsDataSource(DataSourceRequest request, SearchParameterVM model);
        DataSourceResult GetBudgetTypeListAsDataSource(DataSourceRequest request, SearchParameterVM model);
        DataSourceResult GetPaymentReportAsDataSource(DataSourceRequest request, PaymentReportVM model);
        List<DashBoardChartsVM> GetDashboardChartsResult(string fy);
        DataSourceResult GetMilestonesAsDataSource(DataSourceRequest request, ProjectMileStoneVM model);
        DataSourceResult GetProjectOerviewsAsDataSource(DataSourceRequest request, OverviewStatusDetailVM model);
        DataSourceResult GetProjectTasksAsDataSource(DataSourceRequest request, ProjectTaskVM model);
        OverviewStatusDetailVM GetOverviewStatusDetailById(OverviewStatusDetailVM model);
        ProjectMileStoneVM GetProjectMilestoneDetailById(ProjectMileStoneVM model);
        ProjectTaskVM GetProjectTaskDetailById(ProjectTaskVM model);
        List<USPProjectSummaryReportVM> GetUSPProjectSummaryReport(SearchParameterVM model);
        List<ProjectMilestoneTaskReportModel> GetProjectMilestoneTaskReportById(ProjectMilestoneTaskReportModel model);
        DataSourceResult GetUSPProjectOverviewReportAsDataSource(DataSourceRequest request, SearchParameterVM model);
        DataSourceResult GetUSPProjectPaymentSummaryReportAsDataSource(DataSourceRequest request, SearchParameterVM model);
        List<USPWorkSupplyOrderReportVM> GetUSPWorkSupplyOrderReportDetail(SearchParameterVM model);
        List<USPWorkSupplyOrderSummaryReportVM> GetUSPWorkSupplyOrderSummaryReportDetail(SearchParameterVM model);
        List<USP_ProjectPaidInvoiceSummaryReportVM> GetProjectPaidBillInvoiceReport(USP_ProjectPaidInvoiceSummaryReportVM usp_model);
        List<USP_ContractBondTransactionVM> GetProjectPaymentTransactionList(SearchParameterVM model);
        DataSourceResult GetVUProjectPaymentSummaryReportAsDataSource(DataSourceRequest request, SearchParameterVM model);
        List<USP_DivisionalProjectReportVM> GetUSPDivisionalProjectReport(SearchParameterVM model);
        DataSourceResult GetUSPDivisionalProjectSummaryReportAsDataSource(DataSourceRequest request, SearchParameterVM model);
        DataSourceResult GetUSPProjectsStatusReportAsDataSource(DataSourceRequest request, SearchParameterVM model);
    }
}
