using NST.Noida.ERP.PMS.Common.Constants;
using NST.Noida.ERP.PMS.DataAccess.GeneralAccessors;
using NST.Noida.ERP.PMS.DataAccess.ProjectMilestoneAccessors;
using NST.Noida.ERP.PMS.DataAccess.ProjectTasksAccessors;
using NST.Noida.ERP.PMS.Models.BusinessModels;
using NST.Noida.ERP.PMS.Models.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.PMS.BusinessLogics.ProjectMilestoneService
{
    public class ProjectMilestoneService : IProjectMilestoneService
    {
        IProjectMilestoneAccessor projectMilestoneAccessor = null;
        IGeneralAccessor generalAccessor = null;
        IProjectTasksAccessor projectTasksAccessor = null;
        public ProjectMilestoneService()
        {
            projectMilestoneAccessor = new ProjectMilestoneAccessor();
            generalAccessor = new GeneralAccessor();
            projectTasksAccessor = new ProjectTasksAccessor();
        }

        #region Project Milestone

        public List<ProjectMileStoneVM> FetchAllMilestonesById(int projectId)
        {
            var fetchedMilestones = projectMilestoneAccessor.FetchAllMilestonesById(projectId);
            var milCompletionPercentage = generalAccessor.GetConfigValuesListByTypeName(PMSConstant.CONFIG_MILESTONE_COMPLETION);
            var inspectedBy = generalAccessor.GetConfigValuesListByTypeName(PMSConstant.CONFIG_ASSIGNEDTO);
            var ispectedStatus = generalAccessor.GetConfigValuesListByTypeName(PMSConstant.CONFIG_STATUS_MASTER);

            //fetchedMilestones = (from mileStone in fetchedMilestones



            //                     select new ProjectMileStoneVM
            //                     {
            //                         mil_Id = mileStone.mil_Id,
            //                         mil_Name = mileStone.mil_Name,
            //                         mil_StartDate = mileStone.mil_StartDate,
            //                         mil_EndDate = mileStone.mil_EndDate,
            //                         mil_TotalWorkPercentage = mileStone.mil_TotalWorkPercentage,
            //                         mil_ActualWorkPercentage = mileStone.mil_ActualWorkPercentage,
            //                         mil_IsActive = mileStone.mil_IsActive,
            //                         mil_pro_ProjectId = mileStone.mil_pro_ProjectId,

            //                         mil_InspectedBy = mileStone.mil_InspectedBy,
            //                         mil_InspectedDate = mileStone.mil_InspectedDate,
            //                         mil_InspectedStatus = mileStone.mil_InspectedStatus,

            //                         mil_CompletionPercentage = mileStone.mil_CompletionPercentage,
            //                         mil_Remarks = mileStone.mil_Remarks,
            //                         mil_InspectedBy_Name = mileStone.mil_InspectedBy != null ? (inspectedBy.Where(m => m.config_Id == mileStone.mil_InspectedBy).FirstOrDefault() != null ? inspectedBy.Where(m => m.config_Id == mileStone.mil_InspectedBy).FirstOrDefault().config_MasterDataValue : string.Empty) : string.Empty,
            //                         mil_CompletionPercentage_Name = mileStone.mil_CompletionPercentage != null ? (milCompletionPercentage.Where(m => m.config_Id.ToString() == mileStone.mil_CompletionPercentage).FirstOrDefault() != null ? milCompletionPercentage.Where(m => m.config_Id.ToString() == mileStone.mil_CompletionPercentage).FirstOrDefault().config_MasterDataValue : string.Empty) : string.Empty,
            //                         mil_InspectedStatus_Name = mileStone.mil_InspectedStatus != null ? (ispectedStatus.Where(m => m.config_Id == mileStone.mil_InspectedStatus).FirstOrDefault() != null ? ispectedStatus.Where(m => m.config_Id == mileStone.mil_InspectedStatus).FirstOrDefault().config_MasterDataValue : string.Empty) : string.Empty,
            //                         isClosedTask = projectTasksAccessor.GetProjectTasksStatusByMileStoneId(mileStone.mil_Id) > 0 ? (projectTasksAccessor.GetProjectTasksStatusByMileStoneId(mileStone.mil_Id) == StatusType.closed ? true : false) : false
            //                     }).ToList();

            return fetchedMilestones;
        }


        public List<ProjectMilestoneTasksVM> GetAllMilestoneWithTasksById(int projectId)
        {
            return projectMilestoneAccessor.GetAllMilestoneWithTasksById(projectId);
        }

        public List<SelectList> GetMilestonesListByProjectId(int projectId)
        {
            var milestoneList = (from mile in projectMilestoneAccessor.FetchAllMilestonesById(projectId)
                                 select new SelectList
                                 {
                                     Text = mile.mil_Name,
                                     Value = mile.mil_Id
                                 }).ToList();
            return milestoneList;

        }

        public bool AddAllMilestonesService(ProjectInfoVM projectInfoVM)
        {
            //bool result = false;
            //var newMilestones = new List<ProjectMileStoneVM>();

            //int milestone_percentage = 100 / mileStone.totalmilestone;
            //int add_milestone_percentage = 0;
            //for (int i = 0; i < mileStone.totalmilestone; i++)
            //{
            //    var ProjectMileStoneVM = new ProjectMileStoneVM();
            //    ProjectMileStoneVM.mil_TotalWorkPercentage = milestone_percentage.ToString();
            //    ProjectMileStoneVM.mil_pro_ProjectId = projectInfoVM.pro_ProjectId;
            //    ProjectMileStoneVM.mil_StartDate = projectInfoVM.pro_StartDate;
            //    ProjectMileStoneVM.mil_EndDate = projectInfoVM.pro_EndDate;

            //    ProjectMileStoneVM.mil_Name = "Milestone" + (i + 1).ToString();
            //    add_milestone_percentage += milestone_percentage;
            //    ProjectMileStoneVM.mil_IsActive = PMSConstant.STATUS_ACTIVE_ID;
            //    ProjectMileStoneVM.mil_ActualWorkPercentage = add_milestone_percentage;

            //    newMilestones.Add(ProjectMileStoneVM);
            //}

            //var IsMilestonesSaved = projectMilestoneAccessor.InsertMilestone(newMilestones);
            //return result;
            
            bool result = false;
            var newMilestones = new List<ProjectMileStoneVM>();

            int milestone_percentage = 100;
            int add_milestone_percentage = 0;
            //for (int i = 0; i < mileStone.totalmilestone; i++)
            //{
            var ProjectMileStoneVM = new ProjectMileStoneVM();
            ProjectMileStoneVM.mil_TotalWorkPercentage = milestone_percentage.ToString();
            ProjectMileStoneVM.mil_pro_ProjectId = projectInfoVM.pro_ProjectId;
            ProjectMileStoneVM.mil_StartDate = projectInfoVM.pro_StartDate;
            ProjectMileStoneVM.mil_EndDate = projectInfoVM.pro_EndDate;

            ProjectMileStoneVM.mil_Name = "Milestone" + "1".ToString();
            //add_milestone_percentage += milestone_percentage;
            ProjectMileStoneVM.mil_IsActive = PMSConstant.STATUS_ACTIVE_ID;
            ProjectMileStoneVM.mil_ActualWorkPercentage = milestone_percentage;

            newMilestones.Add(ProjectMileStoneVM);
            //}

            var IsMilestonesSaved = projectMilestoneAccessor.InsertMilestone(newMilestones);
            return result;


        }

        public bool SaveAllMilestonesService(List<ProjectMileStoneVM> allMilestones)
        {
            bool result = false;
            allMilestones.ForEach(m => m.ApproveDate = null);
            var newMilestones = new List<ProjectMileStoneVM>();
            var editedMilestones = new List<ProjectMileStoneVM>();
            var deleteMilestones = new List<ProjectMileStoneVM>();
            foreach (var milestone in allMilestones)
            {
                if (milestone.mil_IsEdited && milestone.mil_Id != 0 && milestone.mil_IsActive != 2)
                {
                    milestone.mil_LastModifiedDate = System.DateTime.Today.Date;
                    editedMilestones.Add(milestone);
                }
                else if (milestone.mil_IsActive == 2)
                {
                    deleteMilestones.Add(milestone);
                }
                else
                {
                    milestone.mil_SytemCreatedDate = System.DateTime.Today.Date;
                    newMilestones.Add(milestone);
                }

            }
            var IsMilestonesSaved = projectMilestoneAccessor.InsertMilestone(newMilestones);
            var IsMilesStonesUpdated = projectMilestoneAccessor.UpdateMilestone(editedMilestones);
            var IsMilestoneDeleted = projectMilestoneAccessor.DeleteMilestone(deleteMilestones);
            if (IsMilesStonesUpdated || IsMilestonesSaved || IsMilestoneDeleted)
                result = true;

            return result;
        }

        public bool SaveProjectMilestoneWithTasks(List<ProjectMilestoneTasksVM> allMilestonesWithTasks)
        {
            var result = false;
            var allMilestones = new List<ProjectMileStoneVM>();
            allMilestones = MapMilestones(allMilestonesWithTasks);
            if (allMilestones.Count() > 0)
            {
                var Updatemile = allMilestones.Where(i => i.mil_Id > 0).ToList();
                if (Updatemile.Count() > 0)
                {
                    var tasks = allMilestonesWithTasks.Where(m => m.mil_Id > 0).Select(m => m.ProjectTasks).ToList();
                    if (tasks.Count() > 0)
                    {
                        tasks.ForEach(m => AddEditProjectTask(m));
                    }
                    result = SaveAllMilestonesService(allMilestones);
                }

                var Addmile = allMilestonesWithTasks.Where(i => i.mil_Id == 0).ToList();
                if (Addmile.Count() > 0)
                {
                    int milId = projectMilestoneAccessor.AddMilestone(Addmile);
                    result = milId > 0 ? true : false;
                }
            }

            return result;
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
                        if (projectTask_Updated[i].tas_Id > 0)
                        {
                            flag = UpdateProjectTask(projectTask_Updated[i]);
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

        #region Private Methods Tasks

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
                //if (projTaskVM.tas_Status != StatusType.closed)
                //{
                result = projectTasksAccessor.UpdateProjectTask(projectTaskVM);
                //}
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

        public List<ProjectMileStoneVM> MapMilestones(List<ProjectMilestoneTasksVM> allMilestonesWithTasks)
        {
            var allMilestones = new List<ProjectMileStoneVM>();
            allMilestones = (from mile in allMilestonesWithTasks
                             select new ProjectMileStoneVM
                             {
                                 mil_Id = mile.mil_Id,
                                 mil_Name = mile.mil_Name,
                                 mil_StartDate = mile.mil_StartDate,
                                 mil_EndDate = mile.mil_EndDate,
                                 mil_TotalWorkPercentage = mile.mil_TotalWorkPercentage,
                                 mil_InspectedDate = mile.mil_InspectedDate,
                                 mil_InspectedBy = mile.mil_InspectedBy,
                                 mil_Remarks = mile.mil_Remarks,
                                 mil_pro_ProjectId = mile.mil_pro_ProjectId,
                                 mil_SytemCreatedDate = mile.mil_SytemCreatedDate,
                                 mil_LastModifiedDate = mile.mil_LastModifiedDate,
                                 mil_AddedBy = mile.mil_AddedBy,
                                 mil_UpdatedBy = mile.mil_UpdatedBy,
                                 mil_IsActive = mile.mil_IsActive,
                                 mil_InspectedStatus = mile.mil_InspectedStatus,
                                 mil_CompletionPercentage = mile.mil_CompletionPercentage,
                                 mil_IsDone = mile.mil_IsDone,
                                 mil_IsEdited = mile.mil_IsEdited,
                                 data_Type = mile.data_Type,
                                 mil_InspectedBy_Name = mile.mil_InspectedBy_Name,
                                 mil_InspectedStatus_Name = mile.mil_InspectedStatus_Name,
                                 mil_CompletionPercentage_Name = mile.mil_CompletionPercentage_Name,
                                 isClosedTask = mile.isClosedTask,
                                 mil_ActualWorkPercentage = mile.mil_ActualWorkPercentage,
                                 ApprovedBy = mile.ApprovedBy,
                                 ApproveDate = mile.ApproveDate,
                                 ApprovedFlag = mile.ApprovedFlag,
                                 Remark = mile.Remark,
                                 Is_Draft = mile.Is_Draft,
                                 TabMenuId = mile.TabMenuId
                             }).ToList();
            return allMilestones;
        }

        #endregion

        #region Project Milestone Status

        public bool UpdateProjectStatus(List<ProjectMileStoneVM> projectMilestonesStatus)
        {
            bool result = false;
            //.Where(m => m.mil_InspectedStatus != MilestoneInspectedStatus.completed)
            var ProjMilestone = projectMilestonesStatus.ToList();
            if (ProjMilestone != null && ProjMilestone.Count() > 0)
            {
                // No update/Delete in case of project milestone status is completed
                var milIds = new List<int>();
                for (int i = 0; i < ProjMilestone.Count(); i++)
                {
                    var completed_projectStatus = projectMilestoneAccessor.GetMilestonesByMilId(ProjMilestone[i].mil_Id);
                    completed_projectStatus = completed_projectStatus.Where(m => m.mil_InspectedStatus == PMSConstant.STATUS_MILESTONE_COMPLETED).ToList();
                    milIds.AddRange(completed_projectStatus.Select(m => m.mil_Id).ToList());
                }

                var projectStatus = ProjMilestone.Where(m => !milIds.Contains(m.mil_Id)).ToList();

                if (projectStatus != null && projectStatus.Count() > 0)
                {
                    var updatedProjectStatus = projectStatus.Where(m => m.data_Type == PMSConstant.STATUS_UPDATED).ToList();

                    if (updatedProjectStatus != null && updatedProjectStatus.Count() > 0)
                    {
                        result = projectMilestoneAccessor.UpdateMilestone(updatedProjectStatus);
                    }

                    var removeProjectMileStone = projectStatus.Where(m => m.data_Type == PMSConstant.STATUS_DELETED).ToList();
                    if (removeProjectMileStone != null && removeProjectMileStone.Count() > 0)
                    {
                        var projectId = removeProjectMileStone.FirstOrDefault().mil_pro_ProjectId;
                        result = projectMilestoneAccessor.RemoveProjectMilestone(removeProjectMileStone.Select(m => m.mil_Id).ToList(), projectId);
                    }
                }
            }

            return result;
        }

        #endregion

        #region Tentative Variation Milestone
        public bool SaveTentativeVaritionMilestone(ProjectMilestoneVariationVM TentativeVariationVM)
        {
            bool IsSaved = projectMilestoneAccessor.SaveTentativeVaritionMilestone(TentativeVariationVM);
            return IsSaved;
        }
        #endregion
    }
}
