using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.PMS.Models
{
    public class WorkSupplyOrderViewModel
    {
        public int OrderId { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public Nullable<int> WorkCodeId { get; set; }
        public Nullable<int> OrderTypeId { get; set; }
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
        public Nullable<int> PartyId { get; set; }
        public string ApproverI { get; set; }
        public string ApproverII { get; set; }
        public string ApproverIII { get; set; }
        public Nullable<int> IsActive { get; set; }
        public Nullable<int> StatusId { get; set; }
        public Nullable<int> ApproverId { get; set; }
        public Nullable<System.DateTime> ApprovalDate { get; set; }
        public string Remarks { get; set; }
        public string FinancialYearCode { get; set; }
        public string CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public string InvoiceCode { get; set; }
        public string SanctionBy { get; set; }
        public string SanctionOfficer { get; set; }
        public string OrderCode { get; set; }
        public Nullable<int> OrderNo { get; set; }
        public Nullable<System.DateTime> SanctionDate { get; set; }
        public string GISurl { get; set; }
        public Nullable<decimal> BudgetAmount { get; set; }
        public Nullable<decimal> BudgetBalance { get; set; }
        public Nullable<decimal> TaxableAmount { get; set; }
        public Nullable<decimal> GSTAmount { get; set; }
        public Nullable<decimal> GrossAmount { get; set; }
        public string OrderFYCode { get; set; }
        public Nullable<decimal> EstimatedBalance { get; set; }
        public Nullable<decimal> CommisionRate { get; set; }
        public Nullable<decimal> EmployerCommission { get; set; }
        public Nullable<decimal> Compensation { get; set; }
        public Nullable<decimal> Allowance { get; set; }
        public Nullable<decimal> DebitAdjustment { get; set; }
        public Nullable<decimal> CreditAdjustment { get; set; }
        public string AdjustmentRemark { get; set; }

        public string OrderType { get; set; }
        public string OrderTypeCode { get; set; }
        public string Department { get; set; }
        public string Division { get; set; }
        public string DivisionCode { get; set; }
        public string WorkCode { get; set; }
        public string WorkCodeDescription { get; set; }
        public string PartyCode { get; set; }
        public string PartyName { get; set; }
        public string PartyAddress { get; set; }
        public string PAN { get; set; }
        public string GSTNo { get; set; }
        public string MobileNo { get; set; }
        public string Email { get; set; }
        public string BankName { get; set; }
        public string BranchAddress { get; set; }
        public string IFSC { get; set; }
        public string AccountNo { get; set; }
        public string Status { get; set; }
        public string BondType { get; set; }
        public string BondTypeCode { get; set; }
        public string RefundType { get; set; }
        public string Initiator { get; set; }
        public string Approver { get; set; }

        public Nullable<int> JobId { get; set; }
        public Nullable<int> BondTypeId { get; set; }
        public Nullable<int> ProjectId { get; set; }

        public Nullable<decimal> ApprovedBudget { get; set; }
        public Nullable<decimal> RevisedBudget { get; set; }
        //public Nullable<decimal> BudgetAmount { get; set; }
        public Nullable<decimal> BalanceAmount { get; set; }

        public string TenderDocPath { get; set; }
        public string BOQDocPath { get; set; }
        public string OrderDocPath { get; set; }

        public string ActionType { get; set; }
        public string ReturnType { get; set; }
        public string Message { get; set; }
        public Nullable<int> UserRefId { get; set; }
    }
}
