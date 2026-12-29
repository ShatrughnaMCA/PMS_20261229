using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.PMS.Models
{
    public class ProjectMilestoneTaskReportModel
    {
        public Nullable<int> ProjectId { get; set; }
        public Nullable<int> Milestone_Id { get; set; }
        public string Milestone_Name { get; set; }
        public Nullable<System.DateTime> Milestone_StartDate { get; set; }
        public Nullable<System.DateTime> Milestone_EndDate { get; set; }
        public string Milestone_TotalWork { get; set; }
        public Nullable<System.DateTime> Milestone_InspectionDate { get; set; }
        public Nullable<int> Milestone_InspectedBy { get; set; }
        public string Milestone_Remarks { get; set; }
        
        public Nullable<int> Milestone_IsActive { get; set; }
        public Nullable<int> Milestone_InspectedStatus { get; set; }
        public string Milestone_Completion { get; set; }
        public Nullable<int> Milestone_ActualWork { get; set; }
        public Nullable<int> Milestone_ApprovedBy { get; set; }
        public Nullable<System.DateTime> Milestone_ApprovalDate { get; set; }
        public Nullable<bool> Milestone_IsApproved { get; set; }

        public int Task_Id { get; set; }
        public string Task_Name { get; set; }
        public string Task_AssignedTo { get; set; }
        public Nullable<System.DateTime> Task_PlannedStartDate { get; set; }
        public Nullable<System.DateTime> Task_PlannedEndDate { get; set; }
        public Nullable<System.DateTime> Task_ActualStartDate { get; set; }
        public Nullable<System.DateTime> Task_ActualEndDate { get; set; }
      
        public string Task_UpdatedBy { get; set; }
        public Nullable<int> Task_IsActive { get; set; }
        public Nullable<int> Task_StatusId { get; set; }
        public string Task_Status { get; set; }
        public string Task_Inspector { get; set; }
        public Nullable<int> Task_InspectedBy { get; set; }
        public Nullable<System.DateTime> Task_InspectionDate { get; set; }
        public string Task_Remarks { get; set; }
        public Nullable<int> Task_Completion { get; set; }
    }
}
