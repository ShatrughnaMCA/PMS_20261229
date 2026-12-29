using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.PMS.Models
{
    public class USPDashboardChartsVM
    {
        public string FilterType { get; set; }
        public Nullable<int> CountFirst { get; set; }
        public int CountSecond { get; set; }
        public string Name { get; set; }
    }
    public class USPProjectSummaryReportVM
    {
        public Nullable<int> ProjectId { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public string Department { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public string Division { get; set; }
        public string ProjectName { get; set; }
        public string JobNo { get; set; }
        public string ContractBondNo { get; set; }
        public Nullable<System.DateTime> TenderDate { get; set; }
        public Nullable<System.DateTime> StartDate { get; set; }
        public Nullable<System.DateTime> EndDate { get; set; }
        public Nullable<System.DateTime> CompletionDate { get; set; }
        public Nullable<decimal> EstimatedCost { get; set; }
        public Nullable<decimal> BOQAmount { get; set; }
        public Nullable<decimal> BondAmount { get; set; }
        public Nullable<decimal> TotalBondAmount { get; set; }
        public Nullable<int> ProjectTypeId { get; set; }
        public string ProjectType { get; set; }
        public Nullable<int> WorkCodeId { get; set; }
        public string WorkCode { get; set; }
        public string WorkCodeDescription { get; set; }
        public Nullable<System.DateTime> ClosureDate { get; set; }
        public Nullable<decimal> ClosureAmount { get; set; }
        public Nullable<decimal> EMDAmount { get; set; }
        public string EMDTransactionNo { get; set; }
        public Nullable<System.DateTime> EMDDepositDate { get; set; }
        public Nullable<int> StatusId { get; set; }
        public string Status { get; set; }
        public int PartyId { get; set; }
        public string PartyCode { get; set; }
        public string PartyName { get; set; }
        public string PartyAddress { get; set; }
        public string GSTNo { get; set; }
    }

    public class USPWorkSupplyOrderReportVM
    {
        public Nullable<int> SNo { get; set; }
        public int OrderId { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public string Department { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public string Division { get; set; }
        public Nullable<int> WorkCodeId { get; set; }
        public string WorkCode { get; set; }
        public string WorkCodeDescription { get; set; }
        public Nullable<int> WorkCodeTypeId { get; set; }
        public string WorkType { get; set; }
        public Nullable<int> OrderTypeId { get; set; }
        public string OrderType { get; set; }
        public string JobNo { get; set; }
        public string SupplyOrderName { get; set; }
        public string Description { get; set; }
        public Nullable<System.DateTime> OrderDate { get; set; }
        public Nullable<System.DateTime> StartDate { get; set; }
        public Nullable<System.DateTime> EndDate { get; set; }
        public Nullable<System.DateTime> CompletionDate { get; set; }
        public Nullable<decimal> EstimatedAmount { get; set; }
        public Nullable<decimal> VariationAmount { get; set; }
        public Nullable<decimal> OrderAmount { get; set; }
        public Nullable<decimal> EMDAmount { get; set; }
        public Nullable<decimal> EPFAmount { get; set; }
        public Nullable<decimal> ESIAmount { get; set; }
        public string ApproverI { get; set; }
        public string ApproverII { get; set; }
        public string ApproverIII { get; set; }
        public Nullable<int> ApproverId { get; set; }
        public string Approver { get; set; }
        public Nullable<System.DateTime> ApprovalDate { get; set; }
        public string Remarks { get; set; }
        public Nullable<int> IsActive { get; set; }
        public Nullable<int> StatusId { get; set; }
        public string Status { get; set; }
        public Nullable<int> PartyId { get; set; }
        public string PartyCode { get; set; }
        public string PartyName { get; set; }
        public string PartyAddress { get; set; }
        public string MobileNo { get; set; }
        public string Email { get; set; }
        public string PAN { get; set; }
        public string GSTNo { get; set; }
        public string BankName { get; set; }
        public string BranchAddress { get; set; }
        public string IFSC { get; set; }
        public string AccountNo { get; set; }
        public string FinancialYearCode { get; set; }
    }

    public class USPWorkSupplyOrderSummaryReportVM
    {
        public Nullable<int> SNo { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public string Division { get; set; }
        public Nullable<int> WorkCodeId { get; set; }
        public string WorkCode { get; set; }
        public string WorkCodeDescription { get; set; }
        public Nullable<int> OrderTypeId { get; set; }
        public string OrderType { get; set; }
        public Nullable<decimal> EstimatedAmount { get; set; }
        public Nullable<decimal> VarationAmount { get; set; }
        public Nullable<decimal> OrderAmount { get; set; }
        public Nullable<decimal> EMDAmount { get; set; }
        public Nullable<decimal> EPFAmount { get; set; }
        public Nullable<decimal> ESIAmount { get; set; }
        public Nullable<int> StatusId { get; set; }
        public string Status { get; set; }
    }

    public class USPProjectOverviewSummaryReportVM
    {
        public Nullable<int> SNo { get; set; }
        public string FinancialYearCode { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public string Department { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public string Division { get; set; }
        public Nullable<int> WorkCodeId { get; set; }
        public string WorkCode { get; set; }
        public string WorkCodeDescription { get; set; }
        public Nullable<int> ProjectId { get; set; }
        public string JobNo { get; set; }
        public string ContractBondNo { get; set; }
        public string ProjectName { get; set; }
        public string ProjectLocation { get; set; }
        public string Description { get; set; }
        public Nullable<System.DateTime> StartDate { get; set; }
        public Nullable<System.DateTime> EndDate { get; set; }
        public Nullable<System.DateTime> TenderDate { get; set; }
        public Nullable<decimal> BOQAmount { get; set; }
        public Nullable<decimal> TenderAmount { get; set; }
        public Nullable<decimal> BondAmount { get; set; }
        public Nullable<decimal> GSTAmount { get; set; }
        public Nullable<decimal> TotalBondAmount { get; set; }
        public Nullable<int> PartyId { get; set; }
        public string PartyCode { get; set; }
        public string PartyName { get; set; }
        public string AddressI { get; set; }
        public string AddressII { get; set; }
        public string MobileNo { get; set; }
        public string Email { get; set; }
        public string BankName { get; set; }
        public string BranchAddress { get; set; }
        public string AccountNo { get; set; }
        public string IFSC { get; set; }
        public string PAN { get; set; }
        public string GSTNo { get; set; }
        public Nullable<decimal> EMDAmount { get; set; }
        public string EMD_TransactionNo { get; set; }
        public Nullable<System.DateTime> EMD_DepositDate { get; set; }
        public Nullable<int> ProjectTypeId { get; set; }
        public string ProjectType { get; set; }
        public Nullable<int> StatusId { get; set; }
        public Nullable<int> IsActive { get; set; }
        public Nullable<bool> IsSpecialProject { get; set; }
        public Nullable<int> ApproverId { get; set; }
        public string Approver { get; set; }
        public Nullable<System.DateTime> ApprovalDate { get; set; }
        public string SrEngineer { get; set; }
        public string AsstEngineer { get; set; }
        public string JrEngineer { get; set; }
        public Nullable<decimal> NIT_Amount { get; set; }
        public Nullable<System.DateTime> NIT_ApprovalDate { get; set; }
        public string NIT_MemberI { get; set; }
        public string NIT_MemberII { get; set; }
        public string NIT_MemberIII { get; set; }
        public string NIT_MemberIV { get; set; }
        public string NIT_MemberV { get; set; }
        public Nullable<System.DateTime> SanctionDate { get; set; }
        public Nullable<decimal> VariationAmount { get; set; }
        public Nullable<System.DateTime> CompletionDate { get; set; }
        public Nullable<System.DateTime> Closure_Date { get; set; }
        public Nullable<decimal> Closure_Amount { get; set; }
        public Nullable<int> Closure_ApprovedBy { get; set; }
        public Nullable<System.DateTime> Closure_ApprovalDate { get; set; }
        public Nullable<bool> Closure_IsApproved { get; set; }
        public string Closure_Remarks { get; set; }
        public Nullable<System.DateTime> Closure_CompletionDate { get; set; }
        public Nullable<decimal> Closure_TimeExtPenalty { get; set; }
        public Nullable<decimal> Closure_DefaulterAmount { get; set; }
        public Nullable<decimal> Closure_OtherRecovery { get; set; }
        public Nullable<decimal> Closure_SecurityAmount { get; set; }
        public Nullable<decimal> Closure_WithheldAmount { get; set; }
        public string Closure_JrManager { get; set; }
        public string Closure_Manager { get; set; }
        public string Closure_SrManager { get; set; }
        public Nullable<int> Milestone_Id { get; set; }
        public string Milestone_Name { get; set; }
        public Nullable<System.DateTime> Milestone_StartDate { get; set; }
        public Nullable<System.DateTime> Milestone_EndDate { get; set; }
        public string Milestone_Work { get; set; }
        public Nullable<int> Task_Id { get; set; }
        public string Task_Name { get; set; }
        public Nullable<int> Task_InspectedBy { get; set; }
        public string Task_Inspected { get; set; }
        public Nullable<System.DateTime> Task_InspectionDate { get; set; }
        public Nullable<int> Task_Completion { get; set; }
        public string Task_Remarks { get; set; }
        public string Invoice_No { get; set; }
        public Nullable<System.DateTime> Invoice_Date { get; set; }
        public Nullable<int> Invoice_BillNo { get; set; }
        public Nullable<decimal> Invoice_TotalUptodateAmount { get; set; }
        public Nullable<decimal> Invoice_LastPaidAmount { get; set; }
        public Nullable<decimal> Invoice_Amount { get; set; }
        public Nullable<int> Invoice_IsFinalBill { get; set; }
        public Nullable<int> Invoice_ApproverId { get; set; }
        public Nullable<System.DateTime> Invoice_ApprovalDate { get; set; }
        public string Invoice_ApproverName { get; set; }
    }

    public class USPProjectPaymentSummaryReportVM
    {
        public Nullable<int> SNo { get; set; }
        public Nullable<int> ProjectId { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public string Division { get; set; }
        public Nullable<int> WorkCodeId { get; set; }
        public string WorkCode { get; set; }
        public string WorkCodeDescription { get; set; }
        public Nullable<int> PartyId { get; set; }
        public string PartyCode { get; set; }
        public string PartyName { get; set; }
        public string ProjectName { get; set; }
        public string ContractBond { get; set; }
        public Nullable<decimal> TenderAmount { get; set; }
        public Nullable<decimal> EstimatedAmount { get; set; }
        public Nullable<decimal> NITAmount { get; set; }
        public Nullable<decimal> BOQAmount { get; set; }
        public Nullable<decimal> BondAmount { get; set; }
        public Nullable<decimal> GSTAmount { get; set; }
        public Nullable<decimal> TotalBondAmount { get; set; }
        public Nullable<decimal> VariationAmount { get; set; }
        public Nullable<decimal> RevisedBondAmount { get; set; }
        public Nullable<decimal> EMDAmount { get; set; }
        public Nullable<decimal> SecurityAmount { get; set; }
        public Nullable<decimal> WithheldAmount { get; set; }
        public Nullable<decimal> Permanent { get; set; }
        public Nullable<decimal> Miscellaneous { get; set; }
        public Nullable<decimal> Penalty { get; set; }
        public Nullable<decimal> ClosureAmount { get; set; }
        public Nullable<decimal> TotalUptoDateAmount { get; set; }
        public Nullable<decimal> DebitAmount { get; set; }
        public Nullable<decimal> CreditAmount { get; set; }
        public Nullable<decimal> BalanceAmount { get; set; }
    }

    public class USP_ProjectPaidInvoiceSummaryReportVM
    {
        public Nullable<int> SNo { get; set; }
        public int ExVoucherCode { get; set; }
        public string ExVoucherNo { get; set; }
        public Nullable<System.DateTime> ExVoucherDate { get; set; }
        public Nullable<System.DateTime> PaymentDate { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public string Division { get; set; }
        public Nullable<int> InvoiceNo { get; set; }
        public int BillNo { get; set; }
        public Nullable<int> ProjectId { get; set; }
        public string ContractBondNo { get; set; }
        public Nullable<decimal> TotalBondAmount { get; set; }
        public Nullable<decimal> RevisedBondAmount { get; set; }
        public Nullable<int> DivisionRegisterNo { get; set; }
        public Nullable<int> CentralAccountRegisterNo { get; set; }
        public Nullable<int> PartyId { get; set; }
        public string PartyCode { get; set; }
        public string PartyName { get; set; }
        public Nullable<decimal> TaxableAmount { get; set; }
        public Nullable<decimal> GST { get; set; }
        public Nullable<decimal> GrossAmount { get; set; }
        public Nullable<decimal> TDS { get; set; }
        public Nullable<decimal> TotalDeduction { get; set; }
        public Nullable<decimal> NetPayable { get; set; }
        public string FinancialYearCode { get; set; }
    }

    public class USP_ContractBondTransactionVM
    {
        public Nullable<long> SNo { get; set; }
        public Nullable<int> VoucherCode { get; set; }
        public string VoucherNumber { get; set; }
        public string AccountHead { get; set; }
        public Nullable<decimal> Debit { get; set; }
        public Nullable<decimal> Credit { get; set; }
        public Nullable<decimal> GrossAmount { get; set; }
        public Nullable<decimal> NetPayable { get; set; }
        public string PartyCode { get; set; }
        public string PartyName { get; set; }
        public string BondNo { get; set; }
        public string WorkCodeId { get; set; }
        public string WorkCodeDescription { get; set; }
        public string Division { get; set; }
    }

    public class USP_DivisionalProjectReportVM
    {
        public Nullable<int> ProjectId { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public string Department { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public string Division { get; set; }
        public string ProjectName { get; set; }
        public string Description { get; set; }
        public string JobNo { get; set; }
        public string ContractBondNo { get; set; }
        public Nullable<System.DateTime> TenderDate { get; set; }
        public Nullable<System.DateTime> StartDate { get; set; }
        public Nullable<System.DateTime> EndDate { get; set; }
        public Nullable<System.DateTime> CompletionDate { get; set; }
        public Nullable<decimal> EstimatedCost { get; set; }
        public Nullable<decimal> BOQAmount { get; set; }
        public Nullable<decimal> BondAmount { get; set; }
        public Nullable<decimal> GSTAmount { get; set; }
        public Nullable<decimal> TotalBondAmount { get; set; }
        public Nullable<int> ProjectTypeId { get; set; }
        public string ProjectType { get; set; }
        public Nullable<int> WorkCodeId { get; set; }
        public string WorkCode { get; set; }
        public string WorkCodeDescription { get; set; }
        public Nullable<System.DateTime> ClosureDate { get; set; }
        public Nullable<decimal> ClosureAmount { get; set; }
        public Nullable<decimal> EMDAmount { get; set; }
        public Nullable<decimal> SecurityAmount { get; set; }
        public Nullable<decimal> WithheldAmount { get; set; }
        public Nullable<decimal> DefaultMemo { get; set; }
        public Nullable<decimal> TimeExtPenalty { get; set; }
        public Nullable<decimal> OtherRecovery { get; set; }
        public string SrEngineer { get; set; }
        public string AsstEngineer { get; set; }
        public string JrEngineer { get; set; }
        public Nullable<int> StatusId { get; set; }
        public string Status { get; set; }
        public int PartyId { get; set; }
        public string PartyCode { get; set; }
        public string PartyName { get; set; }
        public string AddressI { get; set; }
        public string AddressII { get; set; }
        public string MobileNo { get; set; }
        public string Email { get; set; }
        public string PAN { get; set; }
        public string GSTNo { get; set; }
        public string BankName { get; set; }
        public string BranchAddress { get; set; }
        public string IFSC { get; set; }
        public string AccountNo { get; set; }
        public string FinancialYear { get; set; }
    }

    public class USP_ProjectStatusReportVM
    {
        public Nullable<long> SNo { get; set; }
        public int DepartmentId { get; set; }
        public string Department { get; set; }
        public int DivisionId { get; set; }
        public string Division { get; set; }
        public int TotalProject { get; set; }
        public int ActiveProject { get; set; }
        public int DelayedProject { get; set; }
        public int ClosedProject { get; set; }
        public int PendingProject { get; set; }
        public int DraftProject { get; set; }
        public int InspectedProject { get; set; }
        public int NonInspectedProject { get; set; }
        public int HoldOnProject { get; set; }
        public int CompletedProject { get; set; }
    }

    public class USP_DivisionalProjectSummaryReportVM
    {
        public Nullable<long> SNo { get; set; }
        public string FinancialYear { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public string Department { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public string Division { get; set; }
        public Nullable<int> ProjectTypeId { get; set; }
        public string ProjectType { get; set; }
        public Nullable<int> ProjectId { get; set; }
        public string ContractBond { get; set; }
        public string ProjectName { get; set; }
        public Nullable<System.DateTime> StartDate { get; set; }
        public Nullable<System.DateTime> EndDate { get; set; }
        public Nullable<System.DateTime> CompletionDate { get; set; }
        public string PartyName { get; set; }
        public string PartyCode { get; set; }
        public string Contractor { get; set; }
        public Nullable<int> StatusId { get; set; }
        public string Status { get; set; }
        public Nullable<decimal> BondAmount { get; set; }
        public Nullable<decimal> DebitAmount { get; set; }
        public Nullable<decimal> CreditAmount { get; set; }
        public Nullable<decimal> BalanceAmount { get; set; }
    }
}
