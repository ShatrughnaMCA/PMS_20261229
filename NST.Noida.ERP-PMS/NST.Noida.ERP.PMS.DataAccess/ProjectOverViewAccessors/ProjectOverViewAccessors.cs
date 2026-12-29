using System;
using System.Collections.Generic;
using System.Linq;
using NST.Noida.ERP.PMS.Common;
using NST.Noida.ERP.PMS.Common.Constants;
using NST.Noida.ERP.PMS.DataAccess.GeneralAccessors;
using NST.Noida.ERP.PMS.Entities;
using NST.Noida.ERP.PMS.Models.BusinessModels;

namespace NST.Noida.ERP.PMS.DataAccess.ProjectOverViewAccessors
{
    public class ProjectOverViewAccessors : IProjectOverViewAccessors
    {
        IGeneralAccessor generalAccessor = null;
        public List<OverviewStatusDetailVM> GetAllProjectOverviewStatusData(int projectId)
        {
            var overviewStatusDetailVM = new List<OverviewStatusDetailVM>();
            try
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    var alloverviewStatusDetailVM = (from osd in dbContext.OverviewStatusDetails
                                                     join pinfo in dbContext.ProjectInformations on osd.ProjectId equals pinfo.ProjectId
                                                     join mil in dbContext.ProjectMileStones on osd.MilestoneId equals mil.mil_Id
                                                     join task in dbContext.ProjectTasks on osd.TaskId equals task.tas_Id
                                                     where osd.ProjectId == projectId
                                                     //join proj in dbContext.vwProjectInfoes on pr.pro_ProjectId equals proj.pro_ProjectId into projleft
                                                     //from projl in projleft.DefaultIfEmpty()
                                                     //join mas in dbContext.MasterDataConfig_PMS on pr.CurrentStatusId equals mas.config_Id into masleft
                                                     //from catl in masleft.DefaultIfEmpty()
                                                     //join inspectedname in dbContext.MasterDataConfig_PMS on pr.InspectedBy equals inspectedname.config_Id into inspectednameleft
                                                     //from insName in inspectednameleft.DefaultIfEmpty()
                                                     //join mil in dbContext.ProjectMileStones on pr.mil_Id equals mil.mil_Id into milleft
                                                     //from mill in milleft.DefaultIfEmpty()
                                                     //join tas in dbContext.ProjectTasks on pr.tas_Id equals tas.tas_Id into tasleft
                                                     //from tasl in tasleft.DefaultIfEmpty()
                                                     //join image in dbContext.ProjectOverViewImages on pr.Status_Id equals image.proImage_Status_Id into imageleft
                                                     //from proimage in imageleft.DefaultIfEmpty()
                                                     select new OverviewStatusDetailVM
                                                     {
                                                         Id = osd.Id,
                                                         ProjectId = osd.ProjectId,
                                                         ProjectName = pinfo.ProjectName,
                                                         Status = "",// catl.config_MasterDataValue,
                                                         StatusId = osd.StatusId,
                                                         Milestone = mil.mil_Name,
                                                         MilestoneId = mil.mil_Id,
                                                         TaskId = task.tas_Id,
                                                         TaskName = task.tas_Name,
                                                         Description = osd.Description,
                                                         ImageName = "",// proimage.proImage_Name,
                                                         
                                                         CreatedDate = osd.CreatedDate,
                                                         ModifiedDate = osd.ModifiedDate,
                                                         InspectedBy = osd.InspectedBy,
                                                         InspectionDate = osd.InspectionDate,
                                                         WorkCompletion = osd.WorkCompletion,
                                                         WorkInspectedBy = "",// insName.config_MasterDataValue,
                                                         TotalBondAmount = pinfo.TotalBondAmount,
                                                         DebitBondAmount = 0,
                                                         CreditBondAmount = 0
                                                     }).Distinct().ToList();

                    foreach (var item in alloverviewStatusDetailVM)
                    {
                        if (item.MilestoneId != null)
                            item.TaskDropDownOver = GetProjectTasksForOverviewByMileStoneId((int)item.MilestoneId);
                    }
                    overviewStatusDetailVM = alloverviewStatusDetailVM;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return overviewStatusDetailVM.OrderBy(x => x.CreatedDate).ToList();
        }

        private List<ProjectTaskVM> GetProjectTasksForOverviewByMileStoneId(int milestoneId)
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

        public bool SaveData(OverviewStatusDetailVM overviewStatusDetailVM)
        {
            var isInserted = false;
            try
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    var statusInserted = MapperService.AutoMapperGenericsHelper<OverviewStatusDetailVM, OverviewStatusDetail>.ConvertToSingleViewEntity(overviewStatusDetailVM);
                    if (statusInserted != null)
                    {
                        if (statusInserted.Id == 0) //Add
                        {
                            statusInserted.CreatedDate = DateTime.Now;
                            dbContext.OverviewStatusDetails.Add(statusInserted);
                            if (dbContext.SaveChanges() > 0)
                            {
                                var overviewImage = SaveProjectImages(overviewStatusDetailVM.projectOverViewImageVM, statusInserted.Id);
                                dbContext.SaveChanges();
                                isInserted = true;
                            }
                        }
                    }
                }
                return isInserted;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public List<OverviewStatusDetailVM> EditOverviewStatus(List<OverviewStatusDetailVM> projectOverViews)
        {
            try
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    foreach (var overview in projectOverViews)
                    {
                        if (overview.WorkCompletion != "100" && overview.StatusId == 1)
                        { }
                        else if (overview.WorkCompletion == "100" && overview.StatusId != 1)
                        { }
                        else
                        {
                            var overData = dbContext.OverviewStatusDetails.Where(i => i.Id == overview.Id).FirstOrDefault();
                            if (overData != null)
                            {
                                overData.StatusId = overview.StatusId;
                                overData.ModifiedDate = DateTime.Now;
                                overData.MilestoneId = overview.MilestoneId;
                                overData.Description = overview.Description;
                                overData.TaskId = overview.TaskId;
                                overData.InspectedBy = overview.InspectedBy;
                                overData.InspectionDate = overview.InspectionDate;
                                overData.WorkCompletion = overview.WorkCompletion;
                            }
                            var imageData = dbContext.ProjectOverViewImages.Where(i => i.proImage_Status_Id == overview.Id).FirstOrDefault();
                            if (imageData != null)
                            {
                                imageData.proImage_Name = overview.ImageName;
                            }
                            else
                            {
                                var image = new ProjectOverViewImage();
                                image.proImage_Status_Id = overview.Id;
                                image.proImage_Name = overview.ImageName;
                                image.proImage_Type = "OV";
                                image.proImage_IsActive = 0;
                                dbContext.ProjectOverViewImages.Add(image);
                            }
                        }
                        dbContext.SaveChanges();
                    }
                }
                return GetAllProjectOverviewStatusData((int)projectOverViews[0].ProjectId);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public bool SaveProjectImages(List<ProjectOverViewImageVM> projectOverViewImageVM, int statusid)
        {
            var flag = false;
            try
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    if (projectOverViewImageVM.Count() > 0 && projectOverViewImageVM != null)
                    {
                        var proImage = dbContext.ProjectOverViewImages.Where(m => m.proImage_Status_Id == statusid).ToList();
                        if (proImage.Count() > 0 && proImage != null)
                        {
                            //if (projectImageVM.Where(m => m.proImage_Type == Common.Constants.ImageType.Project).ToList().Count() > 0)
                            //{
                            //    var projectImages = proImage.Where(m => m.proImage_Type == Common.Constants.ImageType.Project).ToList();
                            //    dbContext.ProjectImages.RemoveRange(projectImages);
                            //}

                            //if (projectImageVM.Where(m => m.proImage_Type == Common.Constants.ImageType.Contractor).ToList().Count() > 0)
                            //{
                            //    var contractorImages = proImage.Where(m => m.proImage_Type == Common.Constants.ImageType.Contractor).ToList();
                            //    dbContext.ProjectImages.RemoveRange(contractorImages);
                            //}

                            //if (projectImageVM.Where(m => m.proImage_Type == Common.Constants.ImageType.ExtAppDoc).ToList().Count() > 0)
                            //{
                            //    var ExtendedAppImages = proImage.Where(m => m.proImage_Type == Common.Constants.ImageType.ExtAppDoc).ToList();
                            //    dbContext.ProjectImages.RemoveRange(ExtendedAppImages);
                            //}

                            //if (projectImageVM.Where(m => m.proImage_Type == Common.Constants.ImageType.Tender).ToList().Count() > 0)
                            //{
                            //    var tenderImages = proImage.Where(m => m.proImage_Type == Common.Constants.ImageType.Tender).ToList();
                            //    dbContext.ProjectImages.RemoveRange(tenderImages);
                            //}

                            //dbContext.SaveChanges();
                        }

                        var pImages = MapperService.AutoMapperGenericsHelper<ProjectOverViewImageVM, ProjectOverViewImage>.ConvertToListViewEntity(projectOverViewImageVM);
                        pImages.ForEach(m => m.proImage_Status_Id = statusid);
                        dbContext.ProjectOverViewImages.AddRange(pImages);
                        dbContext.SaveChanges();
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return flag;
        }

        public ProjectOverViewsVM GetProjectDetailsOverview(int ProjectId, string baseUrl)
        {
            ProjectOverViewsVM projectOverviews = new ProjectOverViewsVM();
            var dataOverview = GetAllProjectOverviewStatusData(ProjectId);
            DateTime? maxDate = null;
            int statusId = 0;
            foreach (var status in dataOverview)
            {
                if (maxDate == null)
                {
                    maxDate = status.CreatedDate;
                    statusId = status.Id;
                }
                else
                {
                    if (maxDate < status.CreatedDate)
                    {
                        maxDate = status.CreatedDate;
                        statusId = status.Id;
                    }
                }
                if (status.ModifiedDate != null)
                    if (maxDate < status.ModifiedDate)
                    {
                        maxDate = status.ModifiedDate;
                        statusId = status.Id;
                    }
            }

            var imageOverviewData = dataOverview.Where(x => x.Id == statusId).FirstOrDefault();
            try
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    var masterDataConfig = dbContext.PMSConfigurations.ToList();
                    var departmentmaster = dbContext.DepartmentMasters.ToList();
                    var workCircleMaster = dbContext.DivisionMasters.ToList();
                    generalAccessor = new GeneralAccessor();

                    var allVillages = generalAccessor.GetAllVillages();
                    var allsectors = generalAccessor.GetAllSectors();
                    projectOverviews = (from x in dbContext.ProjectInfoes
                                        where ProjectId == x.pro_ProjectId
                                        join y in dbContext.pro_Tran_Project on x.pro_ProjectId equals y.TranPro_pro_ProjectId into yleft
                                        from protran in yleft.DefaultIfEmpty()
                                        join z in dbContext.PartyMasters on protran.TranPro_con_ContractorId equals z.PartyId into zleft
                                        from con in zleft.DefaultIfEmpty()

                                        //join master_config_dept in dbContext.MasterDataConfig_PMS on x.EngineeringDepartment equals master_config_dept.config_Id into master_config_dept_project
                                        //from master_config_dept_project_value in master_config_dept_project.DefaultIfEmpty()
                                        select new ProjectOverViewsVM
                                        {
                                            pro_ProjectId = x.pro_ProjectId,
                                            pro_Name = x.pro_Name,
                                            pro_StartDate = x.pro_StartDate,
                                            pro_EndDate = x.pro_EndDate,
                                            pro_Is_Village = x.pro_Is_Village,
                                            pro_EstimatedCost = x.pro_EstimatedCost,
                                            pro_Category = x.pro_Category,
                                            pro_Type = x.pro_Type,
                                            pro_Village_Sector_Id = x.pro_Village_Sector_Id,
                                            DepartmentId = x.pro_Department,
                                            WorkCircleId = x.EngineeringDepartment,
                                            WorkCircle = dbContext.DivisionMasters.Where(m => m.DivisionId == x.CircleCodeUID).Select(x => x.DivisionName).FirstOrDefault(),
                                            TranPro_CBNumber = protran.TranPro_CBNumber,
                                            TranPro_ContractorBondAmount = protran.TranPro_ContractorBondAmount,
                                            con_Name = con.PartyName,
                                            //DepartmentName = master_config_dept_project_value.config_MasterDataValue,
                                            TranPro_con_ContractorId = protran.TranPro_con_ContractorId,
                                        }).FirstOrDefault();
                    //projectOverviews = (from x in dbContext.ProjectInfoes
                    //                    where ProjectId == x.pro_ProjectId

                    //                    join y in dbContext.pro_Tran_Project on x.pro_ProjectId equals y.TranPro_pro_ProjectId into yleft
                    //                    from protran in yleft.DefaultIfEmpty()

                    //                    join z in dbContext.PartyMasters on protran.TranPro_con_ContractorId equals z.PartyId into zleft
                    //                    from con in zleft.DefaultIfEmpty()

                    //                    join master_config_dept in masterDataConfig on x.EngineeringDepartment equals master_config_dept.config_Id into master_config_dept_project
                    //                    from master_config_dept_project_value in master_config_dept_project.DefaultIfEmpty()

                    //                    select new ProjectOverViewsVM
                    //                    {
                    //                        pro_ProjectId = x.pro_ProjectId,
                    //                        pro_Name = x.pro_Name,
                    //                        pro_StartDate = x.pro_StartDate,
                    //                        pro_EndDate = x.pro_EndDate,
                    //                        pro_Is_Village = x.pro_Is_Village,
                    //                        pro_EstimatedCost = x.pro_EstimatedCost,
                    //                        TranPro_CBNumber = protran.TranPro_CBNumber,
                    //                        TranPro_ContractorBondAmount = protran.TranPro_ContractorBondAmount,
                    //                        con_Name = con.PartyName,
                    //                        TranPro_con_ContractorId = protran.TranPro_con_ContractorId,
                    //                        pro_Category = x.pro_Category,
                    //                        pro_Type = x.pro_Type,
                    //                        pro_Village_Sector_Id = x.pro_Village_Sector_Id,
                    //                        DepartmentName = master_config_dept_project_value.config_MasterDataValue,
                    //                        DepartmentId = x.pro_Department,
                    //                        WorkCircleId = x.EngineeringDepartment,
                    //                        WorkCircle = dbContext.WorkCircleMaster_PMS.Where(m => m.WorkCircleCode == x.CircleCodeUID).Select(x => x.WorkCircle).FirstOrDefault()
                    //                    }).FirstOrDefault();

                    projectOverviews.pro_CategoryName = departmentmaster.Where(i => i.DepartmentId == projectOverviews.pro_Category).Select(i => i.DepartmentName).FirstOrDefault().ToString();

                    // Project Type remove from project details
                    projectOverviews.pro_TypeName = masterDataConfig.Where(i => i.ConfigId == projectOverviews.pro_Type).Select(i => i.ConfigValue).FirstOrDefault().ToString();
                    // Project Type remove from project details
                    if (projectOverviews.pro_Village_Sector_Id != null)
                    {
                        projectOverviews.pro_Village_SectorName = string.Empty;
                        var sectorList = projectOverviews.pro_Village_Sector_Id != null ? (projectOverviews.pro_Village_Sector_Id).Split(',').Select(int.Parse).ToList() : null;
                        if (sectorList != null)
                        {
                            foreach (var item in sectorList)
                            {
                                if (projectOverviews.pro_Is_Village == false)
                                {
                                    var sectorName = allsectors.Where(m => m.SectorId == item).FirstOrDefault().SectorName;

                                    if (string.IsNullOrEmpty(projectOverviews.pro_Village_SectorName)) { projectOverviews.pro_Village_SectorName = sectorName; }
                                    else
                                    {
                                        projectOverviews.pro_Village_SectorName = projectOverviews.pro_Village_SectorName + ", " + sectorName;
                                    }
                                }
                                else
                                {
                                    //var villageName = masterDataConfig.Where(i => i.config_Id == Convert.ToInt32(item)).Select(i => i.config_MasterDataValue).FirstOrDefault().ToString();
                                    var villageName = string.Empty;
                                    var IsExitsVillage = allVillages.Where(i => i.VillageId == Convert.ToInt32(item)).Select(i => i.VillageName).FirstOrDefault();

                                    if (IsExitsVillage != null)
                                    {
                                        villageName = IsExitsVillage;
                                    }
                                    //var villageName = allVillages.Where(i => i.VillageId == Convert.ToInt32(item)).Select(i => i.VillageName).ToList();//.FirstOrDefault().ToString(); 
                                    if (string.IsNullOrEmpty(projectOverviews.pro_Village_SectorName))

                                    {
                                        projectOverviews.pro_Village_SectorName = villageName;
                                    }
                                    else
                                    {
                                        projectOverviews.pro_Village_SectorName = projectOverviews.pro_Village_SectorName + ", " + villageName;
                                    }
                                }
                            }
                        }
                    }

                    if (imageOverviewData != null)
                    {
                        projectOverviews.config_MasterDataValue = ""; //imageOverviewData.config_MasterDataValue;
                        projectOverviews.mil_Name = imageOverviewData.Milestone;
                        projectOverviews.ProDescription = imageOverviewData.Description;
                        projectOverviews.CreatedDate = imageOverviewData.CreatedDate;
                        projectOverviews.imageName = imageOverviewData.ImageName;
                        projectOverviews.InspectedDate = imageOverviewData.InspectionDate;
                    }
                    else
                    {
                        projectOverviews.InspectedDate = null;
                        projectOverviews.CreatedDate = null;
                    }

                }
                return projectOverviews;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
