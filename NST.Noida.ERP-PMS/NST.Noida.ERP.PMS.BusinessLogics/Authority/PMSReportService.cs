using Kendo.Mvc.UI;
using NST.Noida.ERP.PMS.DataAccess;
using NST.Noida.ERP.PMS.Models;
using NST.Noida.ERP.PMS.Models.BusinessModels;
using NST.Noida.ERP.PMS.Models.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.PMS.BusinessLogics
{
    public class PMSReportService : IPMSReportService
    {
        IReportRepository _repository;
        public PMSReportService()
        {
            _repository = new ReportRepository();
        }

        public DataSourceResult GetBudgetTypeListAsDataSource(DataSourceRequest request, SearchParameterVM model)
        {
            return _repository.GetBudgetTypeListAsDataSource(request, model);
        }

        public DataSourceResult GetConfigMasterDataAsDataSource(DataSourceRequest request, SearchParameterVM model)
        {
            return _repository.GetMasterDataConfigValueByTypeAsDataSource(request, model);
        }

        public List<DashBoardChartsVM> GetDashboardChartsResult(string fy)
        {
            return _repository.GetDashboardChartsResult(fy);
        }

        public DataSourceResult GetMilestonesAsDataSource(DataSourceRequest request, ProjectMileStoneVM model)
        {
            return _repository.GetMilestonesAsDataSource(request, model);
        }

        public OverviewStatusDetailVM GetOverviewStatusDetailById(OverviewStatusDetailVM model)
        {
            return _repository.GetOverviewStatusDetailById(model);
        }

        public DataSourceResult GetPartyMasterDataAsDataSource(DataSourceRequest request, SearchParameterVM model)
        {
            return _repository.GetPartyMasterDataAsDataSource(request, model);
        }

        public DataSourceResult GetPaymentReportAsDataSource(DataSourceRequest request, PaymentReportVM model)
        {
            return _repository.GetPaymentReportAsDataSource(request, model);
        }

        public ProjectMileStoneVM GetProjectMilestoneDetailById(ProjectMileStoneVM model)
        {
            return _repository.GetProjectMilestoneDetailById(model);
        }

        public List<ProjectMilestoneTaskReportModel> GetProjectMilestoneTaskReportById(ProjectMilestoneTaskReportModel model)
        {
            return _repository.GetProjectMilestoneTaskReportById(model);
        }

        public DataSourceResult GetProjectOerviewsAsDataSource(DataSourceRequest request, OverviewStatusDetailVM model)
        {
            return _repository.GetProjectOerviewsAsDataSource(request, model);
        }

        public List<USP_ProjectPaidInvoiceSummaryReportVM> GetProjectPaidBillInvoiceReport(USP_ProjectPaidInvoiceSummaryReportVM usp_model)
        {
            return _repository.GetProjectPaidBillInvoiceReport(usp_model);
        }

        public List<USP_ContractBondTransactionVM> GetProjectPaymentTransactionList(SearchParameterVM model)
        {
            return _repository.GetProjectPaymentTransactionList(model);
        }

        public ProjectTaskVM GetProjectTaskDetailById(ProjectTaskVM model)
        {
            return _repository.GetProjectTaskDetailById(model);
        }

        public DataSourceResult GetProjectTasksAsDataSource(DataSourceRequest request, ProjectTaskVM model)
        {
            return _repository.GetProjectTasksAsDataSource(request, model);
        }

        public List<USP_DivisionalProjectReportVM> GetUSPDivisionalProjectReport(SearchParameterVM model)
        {
            return _repository.GetUSPDivisionalProjectReport(model);
        }

        public DataSourceResult GetUSPDivisionalProjectSummaryReportAsDataSource(DataSourceRequest request, SearchParameterVM model)
        {
            return _repository.GetUSPDivisionalProjectSummaryReportAsDataSource(request, model);
        }

        public DataSourceResult GetUSPProjectOverviewReportAsDataSource(DataSourceRequest request, SearchParameterVM model)
        {
            return _repository.GetUSPProjectOverviewReportAsDataSource(request, model);
        }

        public DataSourceResult GetUSPProjectPaymentSummaryReportAsDataSource(DataSourceRequest request, SearchParameterVM model)
        {
            return _repository.GetUSPProjectPaymentSummaryReportAsDataSource(request, model);
        }

        public DataSourceResult GetUSPProjectsStatusReportAsDataSource(DataSourceRequest request, SearchParameterVM model)
        {
            return _repository.GetUSPProjectsStatusReportAsDataSource(request, model);
        }

        public List<USPProjectSummaryReportVM> GetUSPProjectSummaryReport(SearchParameterVM model)
        {
            return _repository.GetUSPProjectSummaryReport(model);
        }

        public List<USPWorkSupplyOrderReportVM> GetUSPWorkSupplyOrderReportDetail(SearchParameterVM model)
        {
            return _repository.GetUSPWorkSupplyOrderReportDetail(model);
        }

        public List<USPWorkSupplyOrderSummaryReportVM> GetUSPWorkSupplyOrderSummaryReportDetail(SearchParameterVM model)
        {
            return _repository.GetUSPWorkSupplyOrderSummaryReportDetail(model);
        }

        public DataSourceResult GetVUProjectPaymentSummaryReportAsDataSource(DataSourceRequest request, SearchParameterVM model)
        {
            return _repository.GetVUProjectPaymentSummaryReportAsDataSource(request, model);
        }

        public DataSourceResult GetWorkcodeDataAsDataSource(DataSourceRequest request, SearchParameterVM model)
        {
            return _repository.GetWorkcodeDataAsDataSource(request, model);
        }

        public DataSourceResult GetWorkcodeTypeAsDataSource(DataSourceRequest request, SearchParameterVM model)
        {
            return _repository.GetWorkcodeTypeAsDataSource(request, model);
        }
    }
}
