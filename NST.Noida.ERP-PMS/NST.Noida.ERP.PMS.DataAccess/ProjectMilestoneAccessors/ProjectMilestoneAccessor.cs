using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NST.Noida.ERP.PMS.Entities;
using NST.Noida.ERP.PMS.Models.BusinessModels;
using NST.Noida.ERP.PMS.Common;
using NST.Noida.ERP.PMS.Common.Constants;
using NST.Noida.ERP.PMS.DataAccess.GeneralAccessors;
using NST.Noida.ERP.PMS.DataAccess.ProjectTasksAccessors;

namespace NST.Noida.ERP.PMS.DataAccess.ProjectMilestoneAccessors
{
    public class ProjectMilestoneAccessor : IProjectMilestoneAccessor
    {
        GeneralAccessor generalAccessor = new GeneralAccessor();
        ProjectTasksAccessor projectTasksAccessor = new ProjectTasksAccessor();

        public List<ProjectMileStoneVM> FetchAllMilestonesById(int projectId)
        {
            List<ProjectMileStoneVM> fetchedMilestones = new List<ProjectMileStoneVM>();
            try
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    var historyMileStone = dbContext.pro_ApprovedLogHistory.Where(y => y.pro_ProjectId == projectId && y.TabMenuId == Common.Constants.MenuMaster.ProjectMilestone).OrderByDescending(y => y.ApproveLog_Id).FirstOrDefault();
                    var milestone = (dbContext.ProjectMileStones.Where(x => x.mil_pro_ProjectId == projectId && x.mil_IsActive == PMSConstant.STATUS_ACTIVE_ID)).ToList();
                    foreach (var x in milestone)
                    {
                        ProjectMileStoneVM fet = new ProjectMileStoneVM();
                        var overv = dbContext.OverviewStatusDetails.Where(m => m.MilestoneId == x.mil_Id).OrderBy(m => m.MilestoneId).ThenByDescending(y => y.StatusId).FirstOrDefault();
                        if (overv != null)
                        {

                            fet.mil_Id = x.mil_Id;
                            fet.mil_Name = x.mil_Name;
                            fet.mil_StartDate = x.mil_StartDate;
                            fet.mil_EndDate = x.mil_EndDate;
                            fet.mil_TotalWorkPercentage = x.mil_TotalWorkPercentage;
                            fet.mil_ActualWorkPercentage = x.mil_ActualWorkPercentage;
                            fet.mil_IsActive = x.mil_IsActive;
                            fet.mil_pro_ProjectId = x.mil_pro_ProjectId;

                            fet.mil_InspectedBy = x.mil_InspectedBy;
                            fet.mil_InspectedDate = overv.InspectionDate;
                            fet.mil_InspectedStatus = x.mil_InspectedStatus;
                            fet.mil_CompletionPercentage_Name = overv.WorkCompletion;
                            fet.mil_CompletionPercentage = overv.WorkCompletion;
                            fet.mil_Remarks = overv.Description;
                            //tas_assignedTo_name = dbContext.MasterDataConfigs.Where(i => i.config_Id.ToString() == m.tas_AssignedTo).FirstOrDefault().config_MasterDataValue,
                            //tas_status_name = dbContext.Status.Where(i => i.stat_Id == m.tas_Status).FirstOrDefault().stat_Name
                            //fet.mil_InspectedBy_Name = dbContext.MasterDataConfig_PMS.Where(p => p.config_Id == overv.InspectedBy).FirstOrDefault() != null ? dbContext.MasterDataConfig_PMS.Where(p => p.config_Id == overv.InspectedBy).FirstOrDefault().config_MasterDataValue : string.Empty;
                            //fet.mil_InspectedStatus_Name = dbContext.MasterDataConfig_PMS.Where(p => p.config_Id == overv.StatusId).FirstOrDefault().config_MasterDataValue;
                            fet.isClosedTask = (overv.WorkCompletion == "100" && overv.StatusId == 1) ? true : false;



                            if (historyMileStone != null)
                            {
                                fet.ApprovedByMileStone = historyMileStone.ApprovedBy.ToString() == null ? 0 : historyMileStone.ApprovedBy;
                                fet.ApproveDateMileStone = historyMileStone.ApproveDate.ToString() == null ? null : historyMileStone.ApproveDate;
                                fet.ApprovedFlagMileStone = historyMileStone.Status.ToString() == null ? null : historyMileStone.Status;
                            }

                            fetchedMilestones.Add(fet);
                        }
                        else
                        {
                            fet.mil_Id = x.mil_Id;
                            fet.mil_Name = x.mil_Name;
                            fet.mil_StartDate = x.mil_StartDate;
                            fet.mil_EndDate = x.mil_EndDate;
                            fet.mil_TotalWorkPercentage = x.mil_TotalWorkPercentage;
                            fet.mil_ActualWorkPercentage = x.mil_ActualWorkPercentage;
                            fet.mil_IsActive = x.mil_IsActive;
                            fet.mil_pro_ProjectId = x.mil_pro_ProjectId;
                            fet.mil_Remarks = x.mil_Remarks;
                            fet.mil_InspectedBy = x.mil_InspectedBy;
                            fet.mil_InspectedDate = x.mil_InspectedDate;
                            fet.mil_InspectedStatus = x.mil_InspectedStatus;
                            if (historyMileStone != null)
                            {
                                fet.ApprovedByMileStone = historyMileStone.ApprovedBy.ToString() == null ? 0 : historyMileStone.ApprovedBy;
                                fet.ApproveDateMileStone = historyMileStone.ApproveDate.ToString() == null ? null : historyMileStone.ApproveDate;
                                fet.ApprovedFlagMileStone = historyMileStone.Status.ToString() == null ? null : historyMileStone.Status;
                            }
                            fetchedMilestones.Add(fet);
                        }

                    }
                }
            }
            catch (Exception)
            {

                throw;
            }
            return fetchedMilestones;
        }


        //public List<ProjectMileStoneVM> FetchAllMilestonesById_old(int projectId)
        //{
        //    List<ProjectMileStoneVM> fetchedMilestones = new List<ProjectMileStoneVM>();

        //    try
        //    {
        //        using (var dbContext = new NoidaPMSEntities())
        //        {
        //            //var inspectedBy = generalAccessor.GetConfigValuesListByTypeName(MasterDataTypeName.AssignedTo);
        //            //var ispectedStatus = generalAccessor.GetConfigValuesListByTypeName(MasterDataTypeName.MIL_IStatus);

        //            fetchedMilestones = (from milestone in dbContext.ProjectMileStones

        //                                 join overview in dbContext.OverviewStatusDetails on milestone.mil_Id equals overview.mil_Id into overviewleft
        //                                 from overviewleft1 in overviewleft.DefaultIfEmpty()

        //                                 join m in dbContext.MasterDataConfigs on overviewleft1.CurrentStatusId equals m.config_Id into pm
        //                                 from x1 in pm.DefaultIfEmpty()

        //                                 join m1 in dbContext.MasterDataConfigs on overviewleft1.InspectedBy equals m1.config_Id into pm1
        //                                 from x11 in pm1.DefaultIfEmpty()


        //                                 where milestone.mil_pro_ProjectId == projectId && milestone.mil_IsActive == PMSConstant.STATUS_ACTIVE_ID
        //                                 select new ProjectMileStoneVM
        //                                 {
        //                                     Status_Id = overviewleft1.Status_Id,
        //                                     mil_Id=milestone.mil_Id,
        //                                     mil_Name = milestone.mil_Name,
        //                                     mil_StartDate = milestone.mil_StartDate,
        //                                     mil_EndDate = milestone.mil_EndDate,
        //                                     mil_TotalWorkPercentage = milestone.mil_TotalWorkPercentage,
        //                                     mil_ActualWorkPercentage = milestone.mil_ActualWorkPercentage,
        //                                     mil_IsActive = milestone.mil_IsActive,
        //                                     mil_pro_ProjectId = milestone.mil_pro_ProjectId,

        //                                     mil_InspectedBy = overviewleft1.InspectedBy,
        //                                     mil_InspectedDate = overviewleft1.InspectedDate,
        //                                     mil_InspectedStatus = x1.config_Id,

        //                                     mil_CompletionPercentage = overviewleft1.CompletionPercentage,
        //                                     mil_Remarks = overviewleft1.ProDescription,


        //                                    // mil_InspectedBy_Name = overviewleft1.InspectedBy != null ? (inspectedBy.Where(m => m.config_Id == overviewleft1.InspectedBy).FirstOrDefault() != null ? inspectedBy.Where(m => m.config_Id == overviewleft1.InspectedBy).FirstOrDefault().config_MasterDataValue : string.Empty) : string.Empty
        //                                     mil_InspectedBy_Name =  overviewleft1.InspectedBy !=null ? x11.config_MasterDataValue: string.Empty,
        //                                     mil_InspectedStatus_Name = overviewleft1.CurrentStatusId !=null ? x1.config_MasterDataValue : string.Empty,

        //                                     mil_CompletionPercentage_Name = overviewleft1.CompletionPercentage,
        //                                    //mil_InspectedStatus_Name = overviewleft1.CurrentStatusId != null ? (ispectedStatus.Where(m => m.config_Id == overviewleft1.CurrentStatusId).FirstOrDefault() != null ? ispectedStatus.Where(m => m.config_Id == overviewleft1.CurrentStatusId).FirstOrDefault().config_MasterDataValue : string.Empty) : string.Empty,
        //                                    //isClosedTask = projectTasksAccessor.GetProjectTasksStatusByMileStoneId(milestone.mil_Id) > 0 ? (projectTasksAccessor.GetProjectTasksStatusByMileStoneId(milestone.mil_Id) == StatusType.closed ? true : false) : false
        //                                    isClosedTask = (overviewleft1.CompletionPercentage == "100" && overviewleft1.CurrentStatusId == 2085) ? true:false
        //                                 }).ToList();
        //        }

        //        //var fetchedMilestone = MapperService.AutoMapperGenericsHelper<ProjectMileStone, ProjectMileStoneVM>.ConvertToListViewEntity(fetchedMilestones);

        //        int milestoneid = 0;
        //        List<ProjectMileStoneVM> fetchedMilestonesfinal = new List<ProjectMileStoneVM>();


        //        var bb = fetchedMilestones.OrderBy(x => x.mil_Id).ThenByDescending(y => y.Status_Id).ToList();
        //        foreach (var x in bb)
        //        {
        //            ProjectMileStoneVM fet = new ProjectMileStoneVM();
        //            if (milestoneid != x.mil_Id)
        //            {
        //                fet.mil_Id = x.mil_Id;
        //                fet.mil_Name = x.mil_Name;
        //                fet.mil_StartDate = x.mil_StartDate;
        //                fet.mil_EndDate = x.mil_EndDate;
        //                fet.mil_TotalWorkPercentage = x.mil_TotalWorkPercentage;
        //                fet.mil_ActualWorkPercentage = x.mil_ActualWorkPercentage;
        //                fet.mil_IsActive = x.mil_IsActive;
        //                fet.mil_pro_ProjectId = x.mil_pro_ProjectId;

        //                fet.mil_InspectedBy = x.mil_InspectedBy;
        //                fet.mil_InspectedDate = x.mil_InspectedDate;
        //                fet.mil_InspectedStatus = x.mil_InspectedStatus;
        //                fet.mil_CompletionPercentage_Name = x.mil_CompletionPercentage_Name;
        //                fet.mil_CompletionPercentage = x.mil_CompletionPercentage;
        //                fet.mil_Remarks = x.mil_Remarks;

        //                fet.mil_InspectedBy_Name = x.mil_InspectedBy_Name;
        //                fet.mil_InspectedStatus_Name = x.mil_InspectedStatus_Name;
        //                fet.isClosedTask = x.isClosedTask;

        //                milestoneid = x.mil_Id;
        //                fetchedMilestonesfinal.Add(fet);
        //            }
        //        }

        //        return fetchedMilestonesfinal;
        //    }

        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}

        public List<ProjectMileStoneVM> GetMilestonesByMilId(int milId)
        {
            var projectMilestones = new List<ProjectMileStoneVM>();

            try
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    var projMilestones = (from milestone in dbContext.ProjectMileStones
                                          where milestone.mil_Id == milId && milestone.mil_IsActive == PMSConstant.STATUS_ACTIVE_ID
                                          select milestone).ToList();

                    projectMilestones = MapperService.AutoMapperGenericsHelper<ProjectMileStone, ProjectMileStoneVM>.ConvertToListViewEntity(projMilestones);
                }

                return projectMilestones;
            }

            catch (Exception ex)
            {
                throw ex;
            }
        }

        public bool InsertMilestone(List<ProjectMileStoneVM> projectInsertVM)
        {
            var isInserted = false;
            try
            {
                if (projectInsertVM.Count() > 0)
                {
                    using (var dbContext = new NoidaPMSEntities())
                    {
                        var milestonesToInsert = MapperService.AutoMapperGenericsHelper<ProjectMileStoneVM, ProjectMileStone>.ConvertToListViewEntity(projectInsertVM);
                        var projectId = Convert.ToInt32(projectInsertVM[0].mil_pro_ProjectId);
                        var projectInfoById = dbContext.ProjectInfoes.Where(i => i.pro_ProjectId == projectId).FirstOrDefault();
                        foreach (var milestone in milestonesToInsert)
                        {
                            milestone.mil_OriginalWorkAmt = (Convert.ToDecimal(milestone.mil_TotalWorkPercentage) * Convert.ToDecimal(projectInfoById.pro_EstimatedCost)) / 100;
                        }
                        dbContext.ProjectMileStones.AddRange(milestonesToInsert);

                        var DbProjectInfo = new ProjectInfo();

                        //DbProjectInfo.ApprovedFlag = null; before 23 jan 2019
                        DbProjectInfo.ApprovedFlag = projectInsertVM[0].ApprovedFlag;

                        var HistoryLog = new pro_ApprovedLogHistory();
                        
                        if (projectInsertVM[0].Is_Draft == true && projectInsertVM[0].ApprovedFlag == null)
                        {
                            HistoryLog.Status = PMSConstant.STATUS_DRAFT_ID;
                        }
                        else if (projectInsertVM[0].Is_Draft == false && projectInsertVM[0].ApprovedFlag == null)
                        {
                            HistoryLog.Status = PMSConstant.STATUS_SUBMIT_ID;
                        }
                        else if (projectInsertVM[0].Is_Draft == false && projectInsertVM[0].ApprovedFlag != null)
                        {
                            HistoryLog.Status = PMSConstant.STATUS_APPROVED_ID;
                        }


                        HistoryLog.ApprovedBy = projectInsertVM[0].ApprovedBy;
                        HistoryLog.CreatedDate = DateTime.Now;
                        HistoryLog.pro_ProjectId = projectInsertVM[0].mil_pro_ProjectId;
                        HistoryLog.TabMenuId = projectInsertVM[0].TabMenuId;

                        dbContext.pro_ApprovedLogHistory.Add(HistoryLog);

                        dbContext.SaveChanges();
                        isInserted = true;
                    }
                }
                return isInserted;
            }
            catch (Exception ex)
            {

                throw ex;
            }

        }

        public int AddMilestone(List<ProjectMilestoneTasksVM> projectInsertVM)
        {
            var MilId_Inserted = 0;
            int milestoneId = 0;
            try
            {
                if (projectInsertVM != null)
                {
                    using (var dbContext = new NoidaPMSEntities())
                    {
                        foreach (var item in projectInsertVM)
                        {
                            var milestone = MapMilestone(item);
                            var isExists = dbContext.ProjectMileStones.Where(m => m.mil_Name.ToLower() == milestone.mil_Name.ToLower() && m.mil_IsActive == 1 && m.mil_pro_ProjectId == milestone.mil_pro_ProjectId).FirstOrDefault();
                            if (isExists == null)
                            {
                                var milestonesToInsert = MapperService.AutoMapperGenericsHelper<ProjectMileStoneVM, ProjectMileStone>.ConvertToSingleViewEntity(milestone);
                                milestonesToInsert.ApproveDate = null;
                                dbContext.ProjectMileStones.Add(milestonesToInsert);

                                var HistoryLog = new pro_ApprovedLogHistory();
                                
                                if (item.Is_Draft == true && item.ApprovedFlag == null)
                                {
                                    HistoryLog.Status = PMSConstant.STATUS_DRAFT_ID;
                                }
                                else if (item.Is_Draft == false && item.ApprovedFlag == null)
                                {
                                    HistoryLog.Status = PMSConstant.STATUS_SUBMIT_ID;
                                }
                                else if (item.Is_Draft == false && item.ApprovedFlag != null)
                                {
                                    HistoryLog.Status = PMSConstant.STATUS_APPROVED_ID;
                                }
                                HistoryLog.ApprovedBy = item.ApprovedBy;
                                HistoryLog.CreatedDate = DateTime.Now;
                                HistoryLog.pro_ProjectId = item.mil_pro_ProjectId;
                                HistoryLog.TabMenuId = item.TabMenuId;
                                dbContext.pro_ApprovedLogHistory.Add(HistoryLog);

                                dbContext.SaveChanges();
                                milestoneId = milestonesToInsert.mil_Id;
                                MilId_Inserted = 1;
                            }
                            else
                            {
                                milestoneId = isExists.mil_Id;
                            }
                            if (item.ProjectTasks.Count() > 0)
                            {

                                item.ProjectTasks.ForEach(m => m.tas_mil_id = milestoneId);
                                projectTasksAccessor.AddProjectTasks(item.ProjectTasks);
                                dbContext.SaveChanges();
                                MilId_Inserted = 1;
                            }
                        }
                    }
                }
                return MilId_Inserted;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public bool UpdateMilestone(List<ProjectMileStoneVM> projectUpdateVM)
        {
            var isUpdated = false;

            try
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    using (var dbContextTransaction = dbContext.Database.BeginTransaction())
                    {
                        try
                        {
                            if (projectUpdateVM.Count() > 0)
                            {
                                var projectId = Convert.ToInt32(projectUpdateVM[0].mil_pro_ProjectId);
                                var projectInfoById = dbContext.ProjectInfoes.Where(i => i.pro_ProjectId == projectId).FirstOrDefault();
                                var milestonesToUpdate = MapperService.AutoMapperGenericsHelper<ProjectMileStoneVM, ProjectMileStone>.ConvertToListViewEntity(projectUpdateVM);
                                foreach (var mileStoneData in milestonesToUpdate)
                                {
                                    var milstoneIfExists = dbContext.ProjectMileStones.Where(i => i.mil_Id == mileStoneData.mil_Id).FirstOrDefault();
                                    if (milstoneIfExists != null)
                                    {
                                        milstoneIfExists.mil_Name = mileStoneData.mil_Name;
                                        milstoneIfExists.mil_StartDate = mileStoneData.mil_StartDate;
                                        milstoneIfExists.mil_EndDate = mileStoneData.mil_EndDate;
                                        milstoneIfExists.mil_TotalWorkPercentage = mileStoneData.mil_TotalWorkPercentage;
                                        milstoneIfExists.mil_ActualWorkPercentage = mileStoneData.mil_ActualWorkPercentage;

                                        //Update through Project Status
                                        milstoneIfExists.mil_InspectedDate = mileStoneData.mil_InspectedDate != null ? mileStoneData.mil_InspectedDate : milstoneIfExists.mil_InspectedDate;
                                        milstoneIfExists.mil_InspectedStatus = mileStoneData.mil_InspectedStatus > 0 ? mileStoneData.mil_InspectedStatus : milstoneIfExists.mil_InspectedStatus;
                                        milstoneIfExists.mil_CompletionPercentage = mileStoneData.mil_CompletionPercentage != null ? mileStoneData.mil_CompletionPercentage : milstoneIfExists.mil_CompletionPercentage;
                                        milstoneIfExists.mil_InspectedBy = mileStoneData.mil_InspectedBy > 0 ? mileStoneData.mil_InspectedBy : milstoneIfExists.mil_InspectedBy;
                                        milstoneIfExists.mil_Remarks = mileStoneData.mil_Remarks != null ? mileStoneData.mil_Remarks : milstoneIfExists.mil_Remarks;
                                        milstoneIfExists.mil_OriginalWorkAmt = (Convert.ToDecimal(milstoneIfExists.mil_TotalWorkPercentage) * Convert.ToDecimal(projectInfoById.pro_EstimatedCost)) / 100;

                                        var HistoryLog = new pro_ApprovedLogHistory();

                                        if (projectUpdateVM[0].Is_Draft == true)
                                        {
                                            HistoryLog.Status = PMSConstant.STATUS_DRAFT_ID;
                                        }
                                        else if (projectUpdateVM[0].Is_Draft == false)
                                        {
                                            HistoryLog.Status = PMSConstant.STATUS_SUBMIT_ID;
                                        }

                                        //var ProjectInfo = new ProjectInfo();
                                        var projectid = projectUpdateVM[0].mil_pro_ProjectId;
                                        var projectinfo = dbContext.ProjectInfoes.Where(x => x.pro_ProjectId == projectid).FirstOrDefault();
                                        if (projectinfo != null)
                                        {
                                            projectinfo.ApproveDate = projectUpdateVM[0].ApproveDate;
                                            projectinfo.ApprovedBy = projectUpdateVM[0].ApprovedBy;
                                            //projectinfo.ApprovedFlag = null;
                                            projectinfo.ApprovedFlag = projectUpdateVM[0].ApprovedFlag;
                                            projectinfo.Is_Draft = projectUpdateVM[0].Is_Draft;
                                        }

                                        HistoryLog.ApprovedBy = projectUpdateVM[0].ApprovedBy;
                                        HistoryLog.CreatedDate = DateTime.Now;
                                        HistoryLog.pro_ProjectId = projectUpdateVM[0].mil_pro_ProjectId;
                                        HistoryLog.TabMenuId = projectUpdateVM[0].TabMenuId;

                                        dbContext.pro_ApprovedLogHistory.Add(HistoryLog);

                                        dbContext.SaveChanges();
                                        isUpdated = true;
                                    }
                                }
                            }
                        }
                        catch (Exception)
                        {
                            dbContextTransaction.Rollback();
                        }
                        dbContextTransaction.Commit();
                    }
                }
                return isUpdated;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public bool DeleteMilestone(List<ProjectMileStoneVM> milestone)
        {
            bool isDeleted = false;
            try
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    using (var dbContextTransaction = dbContext.Database.BeginTransaction())
                    {
                        try
                        {
                            var milestoneToBeDeleted = MapperService.AutoMapperGenericsHelper<ProjectMileStoneVM, ProjectMileStone>.ConvertToListViewEntity(milestone);
                            foreach (var mile in milestoneToBeDeleted)
                            {
                                var milestoneIfExists = dbContext.ProjectMileStones.Where(i => i.mil_Id == mile.mil_Id).FirstOrDefault();
                                if (milestoneIfExists != null)
                                {
                                    if (milestoneIfExists.ProjectTasks.Count() > 0)
                                    {
                                        milestoneIfExists.mil_IsActive = PMSConstant.STATUS_INACTIVE_ID;
                                    }
                                    else
                                    {
                                        dbContext.ProjectMileStones.Remove(milestoneIfExists);
                                    }
                                    if (dbContext.SaveChanges() > 0)
                                        isDeleted = true;
                                }
                            }
                        }
                        catch (Exception)
                        {
                            dbContextTransaction.Rollback();
                        }
                        dbContextTransaction.Commit();
                    }
                }
                return isDeleted;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public bool RemoveProjectMilestone(List<int> milIds, int? projectId)
        {
            var flag = false;

            try
            {
                using (var dbcontext = new NoidaPMSEntities())
                {
                    var projectMil = (from projMil in dbcontext.ProjectMileStones
                                      where projMil.mil_IsActive == PMSConstant.STATUS_ACTIVE_ID && projMil.mil_pro_ProjectId == projectId && milIds.Contains(projMil.mil_Id)
                                      select projMil).ToList();

                    if (projectMil != null)
                    {
                        projectMil.ForEach(m => m.mil_IsActive = PMSConstant.STATUS_INACTIVE_ID);

                        if (dbcontext.SaveChanges() > 0)
                            flag = true;
                    }

                }
            }
            catch (Exception ex)
            {
                throw ex.InnerException;
            }

            return flag;
        }

        public List<ProjectMilestoneTasksVM> GetAllMilestoneWithTasksById(int projectId)
        {
            var projectMilestoneTasks = new List<ProjectMilestoneTasksVM>();
            try
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    var milhistory = dbContext.pro_ApprovedLogHistory.Where(x => x.pro_ProjectId == projectId && x.TabMenuId == MenuMaster.ProjectMilestone).OrderByDescending(x => x.ApproveLog_Id).FirstOrDefault();

                    projectMilestoneTasks = (from mileStone in dbContext.ProjectMileStones
                                             //join cm_percentage in dbContext.MasterDataConfig_PMS on mileStone.mil_CompletionPercentage equals cm_percentage.config_Id.ToString() into pm_cm_percentage
                                             //from pm_cm_percentage_config in pm_cm_percentage.DefaultIfEmpty()

                                             //join cm_inspected in dbContext.MasterDataConfig_PMS on mileStone.mil_InspectedBy equals cm_inspected.config_Id into pm_cm_inspected
                                             //from pm_cm_inspected_config in pm_cm_inspected.DefaultIfEmpty()

                                             join cm_inspected_status in dbContext.PMSConfigurations on mileStone.mil_InspectedStatus equals cm_inspected_status.ConfigId into pm_cm_inspected_status
                                             from pm_cm_inspected_status_config in pm_cm_inspected_status.DefaultIfEmpty()

                                             where mileStone.mil_pro_ProjectId == projectId && mileStone.mil_IsActive == PMSConstant.STATUS_ACTIVE_ID
                                             select new ProjectMilestoneTasksVM
                                             {
                                                 mil_Id = mileStone.mil_Id,
                                                 mil_Name = mileStone.mil_Name,
                                                 mil_StartDate = mileStone.mil_StartDate,
                                                 mil_EndDate = mileStone.mil_EndDate,
                                                 mil_TotalWorkPercentage = mileStone.mil_TotalWorkPercentage,
                                                 mil_ActualWorkPercentage = mileStone.mil_ActualWorkPercentage != null ? (int)mileStone.mil_ActualWorkPercentage : 0,
                                                 mil_IsActive = mileStone.mil_IsActive,
                                                 mil_pro_ProjectId = mileStone.mil_pro_ProjectId,
                                                 mil_InspectedBy = mileStone.mil_InspectedBy,
                                                 mil_InspectedDate = mileStone.mil_InspectedDate,
                                                 mil_InspectedStatus = mileStone.mil_InspectedStatus,
                                                 mil_CompletionPercentage = mileStone.mil_CompletionPercentage,
                                                 mil_Remarks = mileStone.mil_Remarks,
                                                 //mil_InspectedBy_Name = pm_cm_inspected_config.config_MasterDataTypeName,
                                                 //mil_CompletionPercentage_Name = pm_cm_percentage_config.config_MasterDataTypeName,
                                                 mil_InspectedStatus_Name = pm_cm_inspected_status_config.ConfigValue,
                                                 TentativeFileName = mileStone.TentativeFileName,
                                                 NewCB_TenderAmount = mileStone.NewCB_TenderAmount,
                                                 NewCBAmount = mileStone.NewCBAmount,
                                                 AboveBelowCBAmt = mileStone.AboveBelowCBAmt,
                                                 WorkPercentageAfterVariation = mileStone.WorkPercentAfterVariation != null ? mileStone.WorkPercentAfterVariation : mileStone.mil_ActualWorkPercentage,
                                                 //ApprovedByMileStone =milhistory.ApprovedBy.ToString()==null?0:milhistory.ApprovedBy,
                                                 //ApproveDateMileStone=milhistory.ApproveDate.ToString()==null?null:milhistory.ApproveDate,
                                                 //ApprovedFlagMileStone=milhistory.Status.ToString()==null?null:milhistory.Status,

                                                 //ApprovedByNegotation = historyNegotation != null ? (historyNegotation.ApprovedBy.ToString() == null ? 0 : historyNegotation.ApprovedBy) : null,

                                                 ProjectTasks = mileStone.ProjectTasks.Where(m => m.tas_IsActive == PMSConstant.STATUS_ACTIVE_ID).Select(m => new ProjectTaskVM
                                                 {
                                                     tas_Id = m.tas_Id,
                                                     tas_mil_name = mileStone.mil_Name,
                                                     tas_pro_ProjectId = m.tas_pro_ProjectId,
                                                     tas_Name = m.tas_Name,
                                                     tas_AssignedTo = m.tas_AssignedTo,
                                                     tas_PlannedStartDate = m.tas_PlannedStartDate,
                                                     tas_PlannedEndDate = m.tas_PlannedEndDate,
                                                     tas_ActualStartDate = m.tas_ActualStartDate,
                                                     tas_ActualEndDate = m.tas_ActualEndDate,
                                                     tas_SytemCreatedDate = m.tas_SytemCreatedDate,
                                                     tas_LastModifiedDate = m.tas_LastModifiedDate,
                                                     tas_AddedBy = m.tas_AddedBy,
                                                     tas_UpdatedBy = m.tas_UpdatedBy,
                                                     tas_IsActive = m.tas_IsActive,
                                                     tas_Status = m.tas_Status,
                                                     tas_mil_id = m.tas_mil_id,
                                                     tas_Image = m.tas_Image,
                                                     tas_assignedTo_name=m.tas_AssignedTo,
                                                     //tas_assignedTo_name = dbContext.MasterDataConfig_PMS.Where(i => i.config_Id.ToString() == m.tas_AssignedTo).FirstOrDefault().config_MasterDataValue,
                                                     tas_status_name = dbContext.PMSConfigurations.Where(i => i.ConfigId == m.tas_Status && i.ConfigType == "STATUS_MASTER").FirstOrDefault().ConfigValue
                                                 }).ToList()
                                             }).ToList();
                    if (milhistory != null)
                    {
                        foreach (var x in projectMilestoneTasks)
                        {
                            x.ApprovedByMileStone = milhistory != null ? (milhistory.ApprovedBy.ToString() == null ? 0 : milhistory.ApprovedBy) : 0;
                            x.ApproveDateMileStone = milhistory != null ? (milhistory.ApproveDate.ToString() == null ? null : milhistory.ApproveDate) : null;
                            x.ApprovedFlagMileStone = milhistory != null ? (milhistory.Status.ToString() == null ? 0 : milhistory.Status) : 0;
                        }


                    }


                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return projectMilestoneTasks;
        }

        public bool SaveTentativeVaritionMilestone(ProjectMilestoneVariationVM TentativeVariationVM)
        {
            bool IsSaved = false;
            //decimal percentWork = 0;
            //decimal workremainig = 0;
            var projectMilestoneTasks = new List<ProjectMilestoneTasksVM>();
            try
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    var milestone = dbContext.ProjectMileStones.Where(x => x.mil_Id == TentativeVariationVM.MilestoneId).FirstOrDefault();
                    if (milestone != null)
                    {
                        milestone.AboveBelowCBAmt = TentativeVariationVM.AboveBelowCBAmt;
                        milestone.NewCBAmount = TentativeVariationVM.NewCBAmount;
                        milestone.NewCB_TenderAmount = TentativeVariationVM.NewCB_TenderAmount;
                        milestone.TentativeFileName = TentativeVariationVM.TentativeExcelFileName;

                        dbContext.SaveChanges();
                        IsSaved = true;
                    }
                    if (IsSaved)
                    {
                        var projectInfoDb = dbContext.ProjectInfoes.Where(x => x.pro_ProjectId == milestone.mil_pro_ProjectId).FirstOrDefault();
                        var milestonesDb = dbContext.ProjectMileStones.Where(x => x.mil_pro_ProjectId == milestone.mil_pro_ProjectId && x.mil_IsActive == 1).OrderBy(x => x.mil_Id).ToList();
                        decimal? revisedContractorBondAmt = 0;
                        if (projectInfoDb.pro_EstimatedCostNegotiated != null && projectInfoDb.pro_EstimatedCostNegotiated > 0)
                            revisedContractorBondAmt = revisedContractorBondAmt + projectInfoDb.pro_EstimatedCostNegotiated;
                        else
                            revisedContractorBondAmt = revisedContractorBondAmt + projectInfoDb.pro_EstimatedCost;

                        foreach (var mile in milestonesDb)
                        {
                            if (mile.NewCBAmount != null)
                            {
                                revisedContractorBondAmt += (mile.NewCBAmount - mile.mil_OriginalWorkAmt);
                            }
                        }
                        projectInfoDb.pro_Revised_Contractor_Bond_Amount = revisedContractorBondAmt;
                        decimal? workPercentage = 0;
                        foreach (var mile in milestonesDb)
                        {
                            if (mile.NewCBAmount != null || mile.mil_Id == TentativeVariationVM.MilestoneId)
                            {
                                workPercentage += Math.Round((decimal)(((mile.NewCBAmount) / projectInfoDb.pro_Revised_Contractor_Bond_Amount) * 100), 0);
                                mile.WorkPercentAfterVariation = workPercentage;
                            }
                            else
                            {
                                workPercentage += Math.Round((decimal)(((mile.mil_OriginalWorkAmt) / projectInfoDb.pro_Revised_Contractor_Bond_Amount) * 100), 0);
                                mile.WorkPercentAfterVariation = workPercentage;
                            }
                        }

                        //percentWork = Math.Round((decimal)((milestone.NewCBAmount / milestone.NewCB_TenderAmount) * 100), 0);
                        //var milestones = dbContext.ProjectMileStones.Where(x => x.mil_pro_ProjectId == milestone.mil_pro_ProjectId && x.mil_IsActive == 1).OrderBy(x => x.mil_Id).ToList();
                        //var maxWorkPercent = milestones.Max(x => x.mil_ActualWorkPercentage);
                        //decimal percentToAdd = 0;
                        //foreach (var mile in milestones)
                        //{
                        //    if (mile.mil_Id < milestone.mil_Id)
                        //    {
                        //        if (mile.WorkPercentAfterVariation != null)
                        //            percentToAdd = Convert.ToDecimal(mile.WorkPercentAfterVariation);
                        //        else
                        //            percentToAdd = Convert.ToDecimal(mile.mil_ActualWorkPercentage);
                        //    }
                        //    else
                        //        break;
                        //}
                        //percentWork += percentToAdd;
                        //milestone.WorkPercentAfterVariation = percentWork;
                        //var milestoneupdated = milestones.Where(x => x.mil_Id > milestone.mil_Id).ToList();
                        //workremainig = Math.Round(((decimal)maxWorkPercent - (percentWork)), 0);
                        //var countMile = milestoneupdated.Count();
                        //var addpercent = 0;
                        //addpercent += (int)percentWork;
                        //foreach (var mile in milestoneupdated)
                        //{
                        //    if (mile.NewCBAmount != null)
                        //    {
                        //        addpercent += (int)(Math.Round((decimal)((mile.NewCBAmount / mile.NewCB_TenderAmount) * 100), 0));
                        //        workremainig -= Math.Round((decimal)((mile.NewCBAmount / mile.NewCB_TenderAmount) * 100), 0);

                        //    }
                        //    else
                        //    {
                        //        addpercent += (int)Math.Round((workremainig / countMile), 0);
                        //        workremainig -= (int)Math.Round((workremainig / countMile), 0);
                        //        if (addpercent >= 99)
                        //            addpercent = 100;
                        //    }
                        //    --countMile;
                        //    mile.WorkPercentAfterVariation = addpercent;
                        //    //percentWork += workremainig;
                        //}
                        dbContext.SaveChanges();
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return IsSaved;
        }

        #region Private Method

        public ProjectMileStoneVM MapMilestone(ProjectMilestoneTasksVM mile)
        {
            var allMilestones = new ProjectMileStoneVM();
            allMilestones.mil_Id = mile.mil_Id;
            allMilestones.mil_Name = mile.mil_Name;
            allMilestones.mil_StartDate = mile.mil_StartDate;
            allMilestones.mil_EndDate = mile.mil_EndDate;
            allMilestones.mil_TotalWorkPercentage = mile.mil_TotalWorkPercentage;
            allMilestones.mil_InspectedDate = mile.mil_InspectedDate;
            allMilestones.mil_InspectedBy = mile.mil_InspectedBy;
            allMilestones.mil_Remarks = mile.mil_Remarks;
            allMilestones.mil_pro_ProjectId = mile.mil_pro_ProjectId;
            allMilestones.mil_SytemCreatedDate = mile.mil_SytemCreatedDate;
            allMilestones.mil_LastModifiedDate = mile.mil_LastModifiedDate;
            allMilestones.mil_AddedBy = mile.mil_AddedBy;
            allMilestones.mil_UpdatedBy = mile.mil_UpdatedBy;
            allMilestones.mil_IsActive = mile.mil_IsActive;
            allMilestones.mil_InspectedStatus = mile.mil_InspectedStatus;
            allMilestones.mil_CompletionPercentage = mile.mil_CompletionPercentage;
            allMilestones.mil_IsDone = mile.mil_IsDone;
            allMilestones.mil_IsEdited = mile.mil_IsEdited;
            allMilestones.data_Type = mile.data_Type;
            allMilestones.mil_InspectedBy_Name = mile.mil_InspectedBy_Name;
            allMilestones.mil_InspectedStatus_Name = mile.mil_InspectedStatus_Name;
            allMilestones.mil_CompletionPercentage_Name = mile.mil_CompletionPercentage_Name;
            allMilestones.isClosedTask = mile.isClosedTask;
            allMilestones.mil_ActualWorkPercentage = mile.mil_ActualWorkPercentage;
            allMilestones.ApprovedBy = mile.ApprovedBy;
            allMilestones.ApproveDate = mile.ApproveDate;
            allMilestones.ApprovedFlag = mile.ApprovedFlag;
            allMilestones.Remark = mile.Remark;
            return allMilestones;
        }


        #endregion
    }
}
