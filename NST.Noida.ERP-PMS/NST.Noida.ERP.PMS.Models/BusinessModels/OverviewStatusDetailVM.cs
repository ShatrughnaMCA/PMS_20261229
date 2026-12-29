using System;
using System.Collections.Generic;

namespace NST.Noida.ERP.PMS.Models.BusinessModels
{
    public class OverviewStatusDetailVM
    {
        public int Id { get; set; }
        public Nullable<int> ProjectId { get; set; }
        public Nullable<int> MilestoneId { get; set; }
        public Nullable<int> TaskId { get; set; }
        public string Description { get; set; }
        public Nullable<System.DateTime> InspectionDate { get; set; }
        public Nullable<int> InspectedBy { get; set; }
        public string WorkCompletion { get; set; }
        public Nullable<int> StatusId { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public Nullable<decimal> Latitude { get; set; }
        public Nullable<decimal> Longitude { get; set; }

        public string ProjectName { get; set; }
        public string ContractBondNo { get; set; }
        public string Status { get; set; }
        public string Milestone { get; set; }
        public string TaskName { get; set; }
        public string ImageName { get; set; }

        public bool IsVisible { get; set; }
        public List<ProjectTaskVM> TaskDropDownOver = new List<ProjectTaskVM>();
        public List<ProjectOverViewImageVM> projectOverViewImageVM = new List<ProjectOverViewImageVM>();

        public string WorkInspectedBy { get; set; }
     
        public Nullable<decimal> TotalBondAmount { get; set; }
        public Nullable<decimal> DebitBondAmount { get; set; }
        public Nullable<decimal> CreditBondAmount { get; set; }
        public Nullable<decimal> BudgetAmount { get; set; }
        public Nullable<decimal> BudgetExpense { get; set; }
        public Nullable<decimal> BudgetBalance { get; set; }
        
        public Nullable<System.DateTime> tas_PlannedStartDate { get; set; }
        public Nullable<System.DateTime> tas_PlannedEndDate { get; set; }
        public Nullable<System.DateTime> tas_ActualStartDate { get; set; }
        public Nullable<System.DateTime> tas_ActualEndDate { get; set; }
        public string TaskStatus { get; set; }
        public string MilestoneStatus { get; set; }
        public string ProjectStatus { get; set; }
       
        public int? DivisionId { get; set; }
        public string Division { get; set; }
    }
}
