using NST.Noida.ERP.PMS.BusinessLogics.ProjectTasksService;
using NST.Noida.ERP.PMS.Common.Constants;
using NST.Noida.ERP.PMS.DataAccess.GeneralAccessors;
using NST.Noida.ERP.PMS.DataAccess.ProjectMilestoneAccessors;
using NST.Noida.ERP.PMS.DataAccess.ProjectTasksAccessors;
using NST.Noida.ERP.PMS.Models.BusinessModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.PMS.BusinessLogics.ProjectTasksService
{
    public class ProjectTasksService : IProjectTasksService
    {
        IProjectTasksAccessor projectTasksAccessor = null;
        IProjectMilestoneAccessor projectMilestoneAccessor = null;
        IGeneralAccessor generalAccessor = null;
        public ProjectTasksService()
        {
            projectTasksAccessor = new ProjectTasksAccessor();
            projectMilestoneAccessor = new ProjectMilestoneAccessor();
            generalAccessor = new GeneralAccessor();
        }

        #region Project Task Service

        public List<ProjectTaskVM> GetProjectTasksByProjectId(int projectId)
        {
            var projectTask = projectTasksAccessor.GetProjectTasksByProjectId(projectId);
            var projectMilestone = projectMilestoneAccessor.FetchAllMilestonesById(projectId);
            var status = generalAccessor.GetAllStatus();
            var assignedTo = generalAccessor.GetConfigValuesListByTypeName(PMSConstant.CONFIG_ASSIGNEDTO);

            projectTask = (from projTask in projectTask
                           select new ProjectTaskVM
                           {
                               tas_Id = projTask.tas_Id,
                               tas_mil_id = projTask.tas_mil_id,
                               tas_pro_ProjectId = projTask.tas_pro_ProjectId,
                               tas_Name = projTask.tas_Name,
                               tas_PlannedStartDate = projTask.tas_PlannedStartDate,
                               tas_PlannedEndDate = projTask.tas_PlannedEndDate,
                               tas_ActualStartDate = projTask.tas_ActualStartDate,
                               tas_ActualEndDate = projTask.tas_ActualEndDate,
                               tas_AssignedTo = projTask.tas_AssignedTo,
                               tas_IsActive = projTask.tas_IsActive,
                               tas_Status = projTask.tas_Status,
                               tas_assignedTo_name = projTask.tas_AssignedTo != null ? (assignedTo.Where(m => m.config_Id.ToString() == projTask.tas_AssignedTo).FirstOrDefault() != null ? assignedTo.Where(m => m.config_Id.ToString() == projTask.tas_AssignedTo).FirstOrDefault().config_MasterDataValue : string.Empty) : string.Empty,
                               tas_mil_name = projTask.tas_mil_id > 0 ? projectMilestone.Where(m => m.mil_Id == projTask.tas_mil_id).FirstOrDefault().mil_Name : string.Empty,
                               tas_status_name = projTask.tas_Status > 0 ? status.Where(m => m.stat_Id == projTask.tas_Status).FirstOrDefault().stat_Name : string.Empty,
                               tas_Image = projTask.tas_Image != null ? projTask.tas_Image : string.Empty
                           }).ToList();

            return projectTask;
        }

        public bool AddEditProjectTask(List<ProjectTaskVM> projectTaskVM)
        {
            var flag = false;

            if (projectTaskVM != null)
            {
                var projectTask_Deleted = projectTaskVM.Where(m => m.data_Type == PMSConstant.STATUS_DELETED).ToList();
                if (projectTask_Deleted != null && projectTask_Deleted.Count() > 0)
                {
                    flag = RemoveProjectTasks(projectTask_Deleted);
                }

                var projectTask_Updated = projectTaskVM.Where(m => m.data_Type == PMSConstant.STATUS_UPDATED).ToList();

                if (projectTask_Updated != null && projectTask_Updated.Count() > 0)
                {
                    for (int i = 0; i < projectTask_Updated.Count(); i++)
                    {
                        if (projectTaskVM[i].tas_Id > 0)
                        {
                            flag = UpdateProjectTask(projectTaskVM[i]);
                        }
                    }
                }

                var projectTask_Created = projectTaskVM.Where(m => m.data_Type == PMSConstant.STATUS_CREATED).ToList();
                if (projectTask_Created != null && projectTask_Created.Count() > 0)
                {
                    flag = AddProjectTasks(projectTask_Created);
                }
            }
            return flag;
        }

        public bool GetProjectTasksByMileStoneId(int milestoneId)
        {
            var flag = false;
            flag = projectTasksAccessor.IsProjectTasksByMileStoneIdExists(milestoneId);
            return flag;
        }

        public List<ProjectTaskVM> GetProjectTasksForOverviewByMileStoneId(int milestoneId)
        {
            List<ProjectTaskVM> TaskData = new List<ProjectTaskVM>();
            TaskData = projectTasksAccessor.GetProjectTasksForOverviewByMileStoneId(milestoneId);
            return TaskData;
        }

        #endregion

        #region Private Methods

        private bool AddProjectTasks(List<ProjectTaskVM> projectTaskVM)
        {
            var projectTasks = (from projTask in projectTaskVM
                                where projTask.tas_Id == 0
                                select projTask).ToList();

            return projectTasksAccessor.AddProjectTasks(projectTasks);
        }

        private bool UpdateProjectTask(ProjectTaskVM projectTaskVM)
        {
            var result = false;

            if (projectTaskVM.tas_Id > 0)
            {
                var projTaskVM = projectTasksAccessor.GetProjectTasksByTaskId(projectTaskVM.tas_Id);

                //The system will restrict user to edit any task if it's status already closed.
                if (projTaskVM.tas_Status != PMSConstant.STATUS_CLOSED_ID)
                {
                    result = projectTasksAccessor.UpdateProjectTask(projectTaskVM);
                }
            }
            return result;
        }

        private bool RemoveProjectTasks(List<ProjectTaskVM> projectTaskVM)
        {
            var flag = false;
            var taskIds = (from projTask in projectTaskVM
                           where projTask.tas_Id > 0
                           select projTask.tas_Id).ToList();
            int? projectId = projectTaskVM.FirstOrDefault().tas_pro_ProjectId;

            if (taskIds.Count() > 0 && projectId > 0)
            {
                flag = projectTasksAccessor.RemoveProjectTasks(taskIds, projectId);
            }
            return flag;
        }

        #endregion
    }
}
