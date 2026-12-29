using System;
using System.Collections.Generic;

namespace NST.Noida.ERP.PMS.Models.BusinessModels
{
    public class ProjectMilestoneTasksVM
    {
        public ProjectMilestoneTasksVM()
        {
            this.ProjectTasks = new List<ProjectTaskVM>();
        }

        public int mil_Id { get; set; }
        public string mil_Name { get; set; }
        public DateTime? mil_StartDate { get; set; }
        public DateTime? mil_EndDate { get; set; }
        public string mil_TotalWorkPercentage { get; set; }
        public Nullable<DateTime> mil_InspectedDate { get; set; }
        public Nullable<int> mil_InspectedBy { get; set; }
        public string mil_Remarks { get; set; }
        public Nullable<int> mil_pro_ProjectId { get; set; }
        public Nullable<System.DateTime> mil_SytemCreatedDate { get; set; }
        public Nullable<System.DateTime> mil_LastModifiedDate { get; set; }
        public string mil_AddedBy { get; set; }
        public string mil_UpdatedBy { get; set; }
        public Nullable<int> mil_IsActive { get; set; }
        public Nullable<int> mil_InspectedStatus { get; set; }
        public string mil_CompletionPercentage { get; set; }

        public bool mil_IsDone { get; set; }
        public bool mil_IsEdited { get; set; }
        public string data_Type { get; set; }
        public int mil_index { get { return mil_Id; } }

        public string mil_InspectedBy_Name { get; set; }
        public string mil_InspectedStatus_Name { get; set; }
        public string mil_CompletionPercentage_Name { get; set; }

        public bool isClosedTask { get; set; }

        public List<ProjectTaskVM> ProjectTasks;

        public int mil_ActualWorkPercentage { get; set; }

        public Nullable<int> ApprovedBy { get; set; }
        public Nullable<System.DateTime> ApproveDate { get; set; }
        public Nullable<bool> ApprovedFlag { get; set; }
        public string Remark { get; set; }

        public bool IsTaskCollapsable { get; set; }
        public int? TabMenuId { get; set; }
        public bool? Is_Draft { get; set; }

        public Nullable<int> ApprovedByMileStone { get; set; }
        public Nullable<DateTime> ApproveDateMileStone { get; set; }
        public Nullable<int> ApprovedFlagMileStone   { get; set; }

        public string TentativeFileName { get; set; }
        public Nullable<decimal> NewCB_TenderAmount { get; set; }
        public Nullable<decimal> NewCBAmount { get; set; }
        public Nullable<decimal> AboveBelowCBAmt { get; set; }
        public Nullable<decimal> WorkPercentageAfterVariation { get; set; }

    }



}
