using NST.Noida.ERP.PMS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NST.Noida.ERP.PMS.Web.Models
{
    public class PMSReportModel
    {
        private List<USPProjectSummaryReportVM> _USPProjectSummaryReportVM;
        public List<USPProjectSummaryReportVM> USPProjectSummaryReportModel() { return _USPProjectSummaryReportVM; }

        private List<USP_DivisionalProjectReportVM> _USPDivisionalProjectReportVM;
        public List<USP_DivisionalProjectReportVM> USPDivisionalProjectReportModel() { return _USPDivisionalProjectReportVM; }

        private List<ProjectInformationViewModel> _ProjectInformationViewModel;
        public List<ProjectInformationViewModel> ProjectInformationViewModel() { return _ProjectInformationViewModel; }

        private List<ProjectInvoiceViewModel> _ProjectInvoiceViewModel;
        public List<ProjectInvoiceViewModel> ProjectInvoiceViewModel() { return _ProjectInvoiceViewModel; }

        private List<WorkSupplyOrderViewModel> _WorkSupplyOrderViewModel;
        public List<WorkSupplyOrderViewModel> WorkSupplyOrderViewModel() { return _WorkSupplyOrderViewModel; }

        private List<ProjectMilestoneTaskReportModel> _ProjectMilestoneTaskReportModel;
        public List<ProjectMilestoneTaskReportModel> ProjectMilestoneTaskReportModel() { return _ProjectMilestoneTaskReportModel; }

        private List<ProjectEstimationVM> _ProjectEstimationVM;
        public List<ProjectEstimationVM> ProjectEstimationReportModel() { return _ProjectEstimationVM; }


        private List<USPWorkSupplyOrderReportVM> _USPWorkSupplyOrderReportVM;
        public List<USPWorkSupplyOrderReportVM> USPWorkSupplyOrderReportModel() { return _USPWorkSupplyOrderReportVM; }

        private List<USPWorkSupplyOrderSummaryReportVM> _USPWorkSupplyOrderSummaryReportVM;
        public List<USPWorkSupplyOrderSummaryReportVM> USPWorkSupplyOrderSummaryReportModel() { return _USPWorkSupplyOrderSummaryReportVM; }

        private List<USP_ProjectPaidInvoiceSummaryReportVM> _USPProjectPaidInvoiceSummaryReportVM;
        public List<USP_ProjectPaidInvoiceSummaryReportVM> USPProjectPaidInvoiceSummaryReportModel() { return _USPProjectPaidInvoiceSummaryReportVM; }

        private List<USP_ProjectStatusReportVM> _USP_ProjectStatusReportVM;
        public List<USP_ProjectStatusReportVM> USP_ProjectStatusReportModel() { return _USP_ProjectStatusReportVM; }
    }
}