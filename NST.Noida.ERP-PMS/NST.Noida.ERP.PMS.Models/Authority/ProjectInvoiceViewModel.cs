using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.PMS.Models
{
    public class ProjectInvoiceViewModel
    {
        public int Id { get; set; }
        public Nullable<int> ProjectId { get; set; }
        public string ContractBondNo { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public Nullable<int> WorkCodeId { get; set; }
        public Nullable<int> PartyId { get; set; }
        public string BankName { get; set; }
        public string BranchAddress { get; set; }
        public string IFSC { get; set; }
        public string AccountNo { get; set; }
        public string InvoiceNo { get; set; }
        public Nullable<System.DateTime> InvoiceDate { get; set; }
        public Nullable<decimal> TotalUptodateAmount { get; set; }
        public Nullable<decimal> LastPaidAmount { get; set; }
        public Nullable<decimal> PayableAmount { get; set; }
        public Nullable<decimal> TaxableAmount { get; set; }
        public Nullable<decimal> GSTAmount { get; set; }
        public Nullable<decimal> GrossAmount { get; set; }
        public Nullable<decimal> PermanentDeduction { get; set; }
        public string PermanentDeductionReason { get; set; }
        public Nullable<decimal> WithheldAmount { get; set; }
        public string WithheldReason { get; set; }
        public Nullable<int> StatusId { get; set; }
        public Nullable<int> IsActive { get; set; }
        public Nullable<int> IsFinalBill { get; set; }
        public Nullable<int> BillNo { get; set; }
        public string Description { get; set; }
        public Nullable<System.DateTime> EntryDate { get; set; }
        public Nullable<int> OriginatorId { get; set; }
        public Nullable<int> ApproverId { get; set; }
        public Nullable<System.DateTime> ApprovalDate { get; set; }
        public string ApproverRemarks { get; set; }
        public string CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public Nullable<int> BondTypeId { get; set; }
        public string FinancialYearCode { get; set; }
        public Nullable<int> RefundTypeId { get; set; }
        public Nullable<decimal> EMD { get; set; }
        public Nullable<decimal> SecurityAmount { get; set; }
        public Nullable<decimal> WithheldRefund { get; set; }
        public string InvoiceCode { get; set; }
        public Nullable<int> InvoiceTypeId { get; set; }
        public Nullable<decimal> BudgetAmount { get; set; }
        public Nullable<decimal> BudgetBalance { get; set; }
        public Nullable<decimal> BondAmount { get; set; }
        public Nullable<decimal> BondBalance { get; set; }

        public string ProjectName { get; set; }
        public string Department { get; set; }
        public string Division { get; set; }
        public string WorkCode { get; set; }
        public string WorkCodeDescription { get; set; }
        public string PartyCode { get; set; }
        public string PartyName { get; set; }
        public string PAN { get; set; }
        public string GSTNo { get; set; }
        public string MobileNo { get; set; }
        public string Email { get; set; }
        public string Status { get; set; }
        public string BondType { get; set; }
        public string RefundType { get; set; }
        public string Originator { get; set; }
        public string Approver { get; set; }
        public string ActionType { get; set; }
        public string ReturnType { get; set; }
        public string Message { get; set; }
        public string ProjectStatus { get; set; }
        public Nullable<int> ProjectStatusId { get; set; }
        public Nullable<int> ApproverStatusId { get; set; }

        public Nullable<DateTime> StartDate { get; set; }
        public Nullable<DateTime> EndDate { get; set; }
        public Nullable<DateTime> CompletionDate { get; set; }

        //public Nullable<decimal> BondAmount { get; set; }
        public Nullable<decimal> BondGSTAmount { get; set; }
        public Nullable<decimal> TotalBondAmount { get; set; }
        public Nullable<decimal> TotalRefundAmount { get; set; }
        public Nullable<decimal> TotalPaidAmount { get; set; }

        public string InvoiceDocPath { get; set; }

        public Nullable<int> UserRefId { get; set; }
        
        public string InvoiceType { get; set; }
    }

    public class ProjectInvoiceAssessmentVM
    {
        public int Id { get; set; }
        public Nullable<int> ProjectId { get; set; }
        public string ContractBondNo { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public Nullable<int> WorkCodeId { get; set; }
        public Nullable<int> PartyId { get; set; }
        public string MBAndPageNo { get; set; }
        public Nullable<System.DateTime> CompletionDate { get; set; }
        public string MBNo { get; set; }
        public string PageNo { get; set; }
        public Nullable<decimal> VariationAmount { get; set; }
        public Nullable<decimal> TimeExtensionCharge { get; set; }
        public Nullable<decimal> ExtraItemAmount { get; set; }
        public Nullable<decimal> WorkMeasuredValue { get; set; }
        public Nullable<decimal> WorkUnmeasuredValue { get; set; }
        public Nullable<decimal> AdvanceAmount { get; set; }
        public Nullable<decimal> OtherRecoveries { get; set; }
        public Nullable<decimal> TotalAmount { get; set; }
        public Nullable<int> APECheckedWork { get; set; }
        public Nullable<int> PECheckedWork { get; set; }
        public Nullable<int> WorkStatusId { get; set; }
        public string WorkStatus { get; set; }
        public string OtherInformation { get; set; }
        public Nullable<int> StatusId { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<bool> IsStatementAttached { get; set; }
        public Nullable<bool> IsAccomplishmentBill { get; set; }
        public Nullable<int> ApproverLevelId { get; set; }
        public string Description { get; set; }
        public Nullable<System.DateTime> EntryDate { get; set; }
        public Nullable<int> OriginatorId { get; set; }
        public Nullable<int> ApproverId { get; set; }
        public Nullable<System.DateTime> ApprovalDate { get; set; }
        public string ApproverRemarks { get; set; }
        public string CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public Nullable<int> BondTypeId { get; set; }
        public string FinancialYearCode { get; set; }
    }
    public class PaymentVoucherPartAVM
    {
        public int Id { get; set; }
        public Nullable<int> ProjectId { get; set; }
        public string ContractBondNo { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public Nullable<int> WorkCodeId { get; set; }
        public Nullable<int> PartyId { get; set; }
        public string MBAndPageNo { get; set; }
        public Nullable<System.DateTime> CompletionDate { get; set; }
        public string MBNo { get; set; }
        public string PageNo { get; set; }
        public Nullable<decimal> VariationAmount { get; set; }
        public Nullable<decimal> TimeExtensionCharge { get; set; }
        public Nullable<decimal> ExtraItemAmount { get; set; }
        public Nullable<decimal> WorkMeasuredValue { get; set; }
        public Nullable<decimal> WorkUnmeasuredValue { get; set; }
        public Nullable<decimal> AdvanceAmount { get; set; }
        public Nullable<decimal> OtherRecoveries { get; set; }
        public Nullable<decimal> TotalAmount { get; set; }
        public Nullable<int> APECheckedWork { get; set; }
        public Nullable<int> PECheckedWork { get; set; }
        public Nullable<int> WorkStatusId { get; set; }
        public string WorkStatus { get; set; }
        public string OtherInformation { get; set; }
        public Nullable<int> StatusId { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<bool> IsStatementAttached { get; set; }
        public Nullable<bool> IsAccomplishmentBill { get; set; }
        public Nullable<int> ApproverLevelId { get; set; }
        public string Description { get; set; }
        public Nullable<System.DateTime> EntryDate { get; set; }
        public Nullable<int> OriginatorId { get; set; }
        public Nullable<int> ApproverId { get; set; }
        public Nullable<System.DateTime> ApprovalDate { get; set; }
        public string ApproverRemarks { get; set; }
        public string CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public Nullable<int> BondTypeId { get; set; }
        public string FinancialYearCode { get; set; }
    }

    public class ApprovalLimitRightVM
    {
        public int Id { get; set; }
        public Nullable<int> TypeId { get; set; }
        public string OrderType { get; set; }
        public string Designation { get; set; }
        public Nullable<decimal> MinimumLimit { get; set; }
        public Nullable<decimal> MaximumLimit { get; set; }
        public Nullable<decimal> AnnualLimit { get; set; }
        public string Description { get; set; }
        public string FinancialYear { get; set; }
        public string ReferenceLetterNo { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public Nullable<int> ModifiedBy { get; set; }

        public string WorkType { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public Nullable<int> OrderTypeId { get; set; }
        public Nullable<decimal> QuarterExpense { get; set; }
        public Nullable<decimal> AnnualExpense { get; set; }
        public Boolean IsExceedingQuarter { get; set; }
        public Boolean IsExceedingAnnual { get; set; }
        public string Status { get; set; }
        public string Message { get; set; }
    }
    public class AdminApprovalRightVM
    {
        public int Id { get; set; }
        public Nullable<int> TypeId { get; set; }
        public string OrderType { get; set; }
        public string Designation { get; set; }
        public Nullable<decimal> MinimumLimit { get; set; }
        public Nullable<decimal> MaximumLimit { get; set; }
        public Nullable<decimal> AnnualLimit { get; set; }
        public string Description { get; set; }
        public string FinancialYear { get; set; }
        public string ReferenceLetterNo { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public Nullable<int> ModifiedBy { get; set; }

        public string WorkType { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public Nullable<int> OrderTypeId { get; set; }
        public Nullable<decimal> QuarterExpense { get; set; }
        public Nullable<decimal> AnnualExpense { get; set; }
        public Boolean IsExceedingQuarter { get; set; }
        public Boolean IsExceedingAnnual { get; set; }
        public string Status { get; set; }
        public string Message { get; set; }
    }
}
