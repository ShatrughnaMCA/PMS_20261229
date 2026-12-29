using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.PMS.Models
{
    public class VUProjectPaymentSummaryVM
    {
        public string FinancialYear { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public string Division { get; set; }
        public Nullable<int> ProjectId { get; set; }
        public string ContractBondNo { get; set; }
        public int VoucherCode { get; set; }
        public string VoucherNumber { get; set; }
        public Nullable<System.DateTime> VoucherDate { get; set; }
        public Nullable<System.DateTime> PaymentDate { get; set; }
        public Nullable<int> InvoiceNo { get; set; }
        public Nullable<decimal> TaxableAmount { get; set; }
        public Nullable<decimal> TotalGST { get; set; }
        public Nullable<decimal> TotalTDS { get; set; }
        public Nullable<decimal> GrossAmount { get; set; }
        public Nullable<decimal> TotalDeduction { get; set; }
        public Nullable<decimal> NetPayable { get; set; }
        public Nullable<bool> IsWorkCode { get; set; }
        public Nullable<int> WorkId { get; set; }
        public string ExpWorkCode { get; set; }
        public string ProjectWorkCode { get; set; }
        public string WorkCodeDescription { get; set; }
        public Nullable<int> PartyId { get; set; }
        public string PartyCode { get; set; }
        public string PartyName { get; set; }
        public string PAN { get; set; }
        public string GSTNo { get; set; }
        public string PartyAddress { get; set; }
    }

    public class VUWorkCodeBudgetBalanceVM
    {
        public int FinancialYearId { get; set; }
        public string FinancialYearCode { get; set; }
        public int PrimaryBudgetId { get; set; }
        public int DepartmentId { get; set; }
        public string Department { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public string Division { get; set; }
        public string AccountHead { get; set; }
        public Nullable<int> AccountHeadId { get; set; }
        public string PrimaryAccount { get; set; }
        public Nullable<int> PrimaryAccountId { get; set; }
        public Nullable<int> IntermediateAccountId { get; set; }
        public string IntermediateAccount { get; set; }
        public Nullable<int> DivisionalAccountId { get; set; }
        public string DivisionalAccount { get; set; }
        public Nullable<int> BudgetTypeId { get; set; }
        public string BudgetType { get; set; }
        public int WorkCodeId { get; set; }
        public string WorkCode { get; set; }
        public string WorkCodeDescription { get; set; }
        public Nullable<decimal> ProposedBudget { get; set; }
        public Nullable<decimal> RevisedBudget { get; set; }
        public Nullable<decimal> BudgetExpense { get; set; }
        public Nullable<decimal> BudgetBalance { get; set; }
        public Nullable<decimal> EstimatedBudgetExpense { get; set; }
        public Nullable<decimal> EstimatedBudgetBalance { get; set; }
    }

    public class VUProjectBondSummaryVM
    {
        public Nullable<int> ProjectId { get; set; }
        public Nullable<int> BondTypeId { get; set; }
        public Nullable<int> PartyId { get; set; }
        public Nullable<int> ProjectTypeId { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public string JobNo { get; set; }
        public string ContractBondNo { get; set; }
        public string ProjectName { get; set; }
        public Nullable<int> WorkCodeId { get; set; }
        public Nullable<System.DateTime> StartDate { get; set; }
        public Nullable<System.DateTime> EndDate { get; set; }
        public Nullable<decimal> BondAmount { get; set; }
        public Nullable<decimal> GSTAmount { get; set; }
        public Nullable<decimal> TotalBondAmount { get; set; }
        public Nullable<decimal> RevisedBondAmount { get; set; }
        public Nullable<int> ApproverId { get; set; }
        public Nullable<System.DateTime> ApprovalDate { get; set; }
        public Nullable<int> PMS_ProjectId { get; set; }
        public int PMS_WSOrderId { get; set; }
    }

    public class VUContractBondPaymentSummaryVM
    {
        public Nullable<int> DivisionId { get; set; }
        public string Division { get; set; }
        public Nullable<int> ProjectId { get; set; }
        public Nullable<int> ExV_ProjectId { get; set; }
        public string JobNo { get; set; }
        public string ContractBondNo { get; set; }
        public string ProjectName { get; set; }
        public Nullable<System.DateTime> StartDate { get; set; }
        public Nullable<System.DateTime> EndDate { get; set; }
        public Nullable<System.DateTime> CompletionDate { get; set; }
        public Nullable<decimal> BondAmount { get; set; }
        public Nullable<decimal> GSTAmount { get; set; }
        public Nullable<decimal> TotalBondAmount { get; set; }
        public Nullable<decimal> RevisedBondAmount { get; set; }
        public Nullable<decimal> ProjectGrossAmount { get; set; }
        public string FinancialYearCode { get; set; }
        public Nullable<int> ProjectStatusId { get; set; }
        public Nullable<decimal> EMD_Amount { get; set; }
        public string ExV_ContractBondNo { get; set; }
        public Nullable<int> ExV_PartyId { get; set; }
        public string ExV_PartyCode { get; set; }
        public string ExV_PartyName { get; set; }
        public Nullable<int> ExV_BondTypeId { get; set; }
        public Nullable<int> ExV_DivisionId { get; set; }
        public string ExV_Division { get; set; }
        public Nullable<decimal> ExV_TaxableAmount { get; set; }
        public Nullable<decimal> ExV_CGST { get; set; }
        public Nullable<decimal> ExV_SGST { get; set; }
        public Nullable<decimal> ExV_IGST { get; set; }
        public Nullable<decimal> ExV_GrossAmount { get; set; }
        public Nullable<decimal> ExV_TDS { get; set; }
        public Nullable<decimal> ExV_PayableAmount { get; set; }
        public Nullable<decimal> ExV_Deduction { get; set; }
        public Nullable<decimal> ExV_PaidAmount { get; set; }
        public Nullable<int> Total_ExV { get; set; }
    }
}
