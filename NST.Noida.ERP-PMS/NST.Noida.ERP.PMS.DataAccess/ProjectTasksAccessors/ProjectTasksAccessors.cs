using System;
using System.Collections.Generic;
using System.Linq;
using NST.Noida.ERP.PMS.Entities;
using NST.Noida.ERP.PMS.Models.BusinessModels;
using NST.Noida.ERP.PMS.Common;
using NST.Noida.ERP.PMS.Common.Constants;


namespace NST.Noida.ERP.PMS.DataAccess.ProjectTasksAccessors
{
    public class ProjectTasksAccessor : IProjectTasksAccessor
    {
        #region Project Task

        public List<ProjectTaskVM> GetProjectTasksByProjectId(int projectId)
        {
            var projectTaskVM = new List<ProjectTaskVM>();

            try
            {
                using (var dbcontext = new NoidaPMSEntities())
                {
                    var projectTasks = (from projTask in dbcontext.ProjectTasks
                                        where projTask.tas_IsActive == PMSConstant.STATUS_ACTIVE_ID && projTask.tas_pro_ProjectId == projectId
                                        select projTask).ToList();

                    if (projectTasks != null && projectTasks.Count() > 0)
                    {
                        projectTaskVM = MapperService.AutoMapperGenericsHelper<ProjectTask, ProjectTaskVM>.ConvertToListViewEntity(projectTasks);
                    }
                }
            }
            catch (Exception ex)
            {

            }

            return projectTaskVM;
        }

        public ProjectTaskVM GetProjectTasksByTaskId(int taskId)
        {
            var projectTaskVM = new ProjectTaskVM();

            try
            {
                using (var dbcontext = new NoidaPMSEntities())
                {
                    var projectTasks = (from projTask in dbcontext.ProjectTasks
                                        where projTask.tas_IsActive == PMSConstant.STATUS_ACTIVE_ID && projTask.tas_Id == taskId
                                        select projTask).FirstOrDefault();

                    if (projectTasks != null)
                    {
                        projectTaskVM = MapperService.AutoMapperGenericsHelper<ProjectTask, ProjectTaskVM>.ConvertToSingleViewEntity(projectTasks);
                    }
                }
            }
            catch (Exception ex)
            {

            }

            return projectTaskVM;
        }

        public ProjectTaskVM GetProjectTasksByMileStoneId(int milestoneId)
        {
            var projectTaskVM = new ProjectTaskVM();

            try
            {
                using (var dbcontext = new NoidaPMSEntities())
                {
                    var projectTasks = (from projTask in dbcontext.ProjectTasks
                                        where projTask.tas_mil_id == milestoneId && projTask.tas_IsActive == PMSConstant.STATUS_ACTIVE_ID
                                        select projTask).FirstOrDefault();

                    if (projectTasks != null)
                    {
                        projectTaskVM = MapperService.AutoMapperGenericsHelper<ProjectTask, ProjectTaskVM>.ConvertToSingleViewEntity(projectTasks);
                    }
                }
            }
            catch (Exception ex)
            {

            }

            return projectTaskVM;
        }

        public bool AddProjectTasks(List<ProjectTaskVM> projectTaskVM)
        {
            var flag = false;

            try
            {
                using (var dbcontext = new NoidaPMSEntities())
                {
                    var projectTask = new List<ProjectTask>();

                    projectTask = MapperService.AutoMapperGenericsHelper<ProjectTaskVM, ProjectTask>.ConvertToListViewEntity(projectTaskVM);
                    projectTask.ForEach(m => m.tas_SytemCreatedDate = DateTime.Now);
                    projectTask.ForEach(m => m.tas_IsActive = PMSConstant.STATUS_ACTIVE_ID);
                   // projectTask.ForEach(m => m.tas_mil_id = 0);

                    dbcontext.ProjectTasks.AddRange(projectTask);
                    if (dbcontext.SaveChanges() > 0)
                        flag = true;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return flag;
        }

        public bool UpdateProjectTask(ProjectTaskVM projectTaskVM)
        {
            var flag = false;

            try
            {
                using (var dbcontext = new NoidaPMSEntities())
                {
                    var projectTask = (from projTask in dbcontext.ProjectTasks
                                       where projTask.tas_IsActive == PMSConstant.STATUS_ACTIVE_ID && projTask.tas_Id == projectTaskVM.tas_Id
                                       select projTask).FirstOrDefault();

                    if (projectTask != null)
                    {
                        //map project task from project task vm
                        MapProjectTask(projectTask, projectTaskVM);

                        projectTask.tas_LastModifiedDate = DateTime.Now;

                        if (dbcontext.SaveChanges() > 0)
                            flag = true;
                    }
                }
            }
            catch (Exception ex)
            {
            }

            return flag;
        }

        public bool RemoveProjectTasks(List<int> taskIds, int? projectId)
        {
            var flag = false;

            try
            {
                using (var dbcontext = new NoidaPMSEntities())
                {
                    var projectTask = (from projTask in dbcontext.ProjectTasks
                                       where projTask.tas_IsActive == PMSConstant.STATUS_ACTIVE_ID && projTask.tas_pro_ProjectId == projectId && taskIds.Contains(projTask.tas_Id)
                                       select projTask).ToList();

                    if (projectTask != null)
                    {
                        projectTask.ForEach(m => m.tas_IsActive = PMSConstant.STATUS_INACTIVE_ID);

                        if (dbcontext.SaveChanges() > 0)

                            flag = true;
                    }

                }
            }
            catch (Exception ex)
            {
            }

            return flag;
        }


        public bool IsProjectTasksByMileStoneIdExists(int milestoneId)
        {
            var flag = false;
            var projTaskMilestoneDetails = GetProjectTasksByMileStoneId(milestoneId);
            if (projTaskMilestoneDetails.tas_IsActive != PMSConstant.STATUS_INACTIVE_ID && projTaskMilestoneDetails.tas_Id > 0) { flag = true; }
            return flag;
        }

        public List<ProjectTaskVM> GetProjectTasksForOverviewByMileStoneId(int milestoneId)
        {
            var projectTaskVM = new List<ProjectTaskVM>();

            try
            {
                using (var dbcontext = new NoidaPMSEntities())
                {
                    var projectTasks = (from projTask in dbcontext.ProjectTasks
                                        where projTask.tas_mil_id == milestoneId && projTask.tas_IsActive == PMSConstant.STATUS_ACTIVE_ID
                                        select projTask).ToList();

                    if (projectTasks != null)
                    {
                        projectTaskVM = MapperService.AutoMapperGenericsHelper<ProjectTask, ProjectTaskVM>.ConvertToListViewEntity(projectTasks);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return projectTaskVM;
        }

        public int? GetProjectTasksStatusByMileStoneId(int milestoneId)
        {
            int? result = 0;
            var projTaskMilestoneDetails = GetProjectTasksByMileStoneId(milestoneId);
            if (projTaskMilestoneDetails.tas_IsActive != PMSConstant.STATUS_INACTIVE_ID && projTaskMilestoneDetails.tas_Id > 0) { result = projTaskMilestoneDetails.tas_Status; }
            return result;
        }

        #region Private methods

        private void MapProjectTask(ProjectTask projectTask, ProjectTaskVM projectTaskVM)
        {
            projectTask.tas_Name = projectTaskVM.tas_Name;
            projectTask.tas_PlannedStartDate = projectTaskVM.tas_PlannedStartDate;
            projectTask.tas_PlannedEndDate = projectTaskVM.tas_PlannedEndDate;
            projectTask.tas_ActualStartDate = projectTaskVM.tas_ActualStartDate;
            projectTask.tas_ActualEndDate = projectTaskVM.tas_ActualEndDate;
            projectTask.tas_AssignedTo = projectTaskVM.tas_AssignedTo;
            projectTask.tas_IsActive = projectTaskVM.tas_IsActive;
            projectTask.tas_Status = projectTaskVM.tas_Status;
            projectTask.tas_mil_id = projectTaskVM.tas_mil_id;
            projectTask.tas_Image = projectTaskVM.tas_Image;
        }

        #endregion

        #endregion
    }
}
