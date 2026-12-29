using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.PMS.Models.Common
{
    public class CommonViewModel
    {

    }
    public class DDList
    {
        public int id { get; set; }
        public string text { get; set; }
    }
    public class SelectList
    {
        public int Value { get; set; }
        public string Text { get; set; }
        public string SValue { get; set; }
    }

    public class ResultMessage
    {
        public string Message { get; set; }
        public int? Id { get; set; }
        public string Name { get; set; }
        public bool Status { get; set; }
    }

    public class VillageSector
    {
        public int? VillSectorValue { get; set; }
        public int? CategoryValue { get; set; }
        public int? ProjectTypeValue { get; set; }
        public string SectorVillageCode { get; set; }
        public int? ProjectID { get; set; }
        public int? LoginId { get; set; }
    }

    public class DropDownViewModel
    {
        public Nullable<int> Id { get; set; }
        public Nullable<int> RefId { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public string Text { get; set; }
        public string Value { get; set; }
        public string RefName { get; set; }
        public string RefCode { get; set; }
        public string NameAndCode { get; set; }
        public string Division { get; set; }
        public string Prefix { get; set; }
        public string Suffix { get; set; }
        public string JobNo { get; set; }
        public string FilterType { get; set; }
        public string ActionType { get; set; }
        public Nullable<decimal> ApprovedBudget { get; set; }
        public Nullable<decimal> RevisedBudget { get; set; }
        public Nullable<decimal> BudgetAmount { get; set; }
        public Nullable<decimal> BalanceAmount { get; set; }
        public Nullable<decimal> EstimatedBalance { get; set; }
        public Nullable<int> LedgerId { get; set; }
        public Nullable<DateTime> StartDate { get; set; }
        public Nullable<DateTime> EndDate { get; set; }
        public Nullable<bool> IsActive { get; set; }
    }

    public class ActionResponseViewModel
    {
        public Nullable<int> Id { get; set; }
        public Nullable<int> StatusId { get; set; }
        public string Message { get; set; }
        public string OtherInfo { get; set; }
        public string Status { get; set; }
        public string FilterType { get; set; }
        public string ActionType { get; set; }
    }

    public class SearchParameterVM
    {
        public Nullable<int> Id { get; set; }
        public Nullable<int> ProjectId { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public Nullable<int> WorkCodeId { get; set; }
        public Nullable<int> ProjectTypeId { get; set; }
        public Nullable<int> PartyId { get; set; }
        public Nullable<int> WorkCodeTypeId { get; set; }
        public Nullable<int> StatusId { get; set; }
        public Nullable<int> ProjectStatusId { get; set; }
        public Nullable<int> TaskStatusId { get; set; }
        public Nullable<int> BondTypeId { get; set; }
        public Nullable<int> ReportTypeId { get; set; }
        public Nullable<int> FilterTypeId { get; set; }
        public Nullable<int> ActionTypeId { get; set; }

        public Nullable<DateTime> StartDate { get; set; }
        public Nullable<DateTime> EndDate { get; set; }

        public string ProjectType { get; set; }
        public string Department { get; set; }
        public string Division { get; set; }
        public string WorkCode { get; set; }
        public string PartyCode { get; set; }
        public string MobileNo { get; set; }
        public string PAN { get; set; }
        public string AccountNo { get; set; }
        public string FilterType { get; set; }
        public string ActionType { get; set; }
        public string ReportType { get; set; }
        public string FinancialYearCode { get; set; }
    }
}
