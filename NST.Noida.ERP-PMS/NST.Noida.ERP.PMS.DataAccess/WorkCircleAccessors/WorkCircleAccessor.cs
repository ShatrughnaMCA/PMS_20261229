using NST.Noida.ERP.PMS.Models.BusinessModels;
using NST.Noida.ERP.PMS.Entities;
using NST.Noida.ERP.PMS.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using NST.Noida.ERP.PMS.Models.Common;
using NST.Noida.ERP.PMS.Common.Constants;

namespace NST.Noida.ERP.PMS.DataAccess.WorkCircleAccessors
{
    public class WorkCircleAccessor : IWorkCircleAccessor
    {

        //public List<ResultMessage> SaveWorkCircleDetails(List<WorkCircleVM> workCircleList)
        //{
        //    var isSaved = false;
        //    var results = new List<ResultMessage>();
        //    try
        //    {
        //        using (var dbContext = new NoidaPMSEntities())
        //        {
        //            foreach (var workCircle in workCircleList)
        //            {
        //                var resultMsg = new ResultMessage();
        //                var workCircleMasterExist = dbContext.WorkCircleMaster_PMS.Where(i => i.WorkCircleCode != workCircle.workcirclemaster.WorkCircleCode && i.WorkCircle == workCircle.workcirclemaster.WorkCircle && i.ProjectCategory == workCircle.workcirclemaster.ProjectCategory && i.ProjectType == workCircle.workcirclemaster.ProjectType && i.IsActive == true).FirstOrDefault();
        //                if (workCircleMasterExist == null)
        //                {
        //                    var _workCircle = dbContext.WorkCircleMaster_PMS.Where(i => i.WorkCircleCode == workCircle.workcirclemaster.WorkCircleCode && i.IsActive == true).FirstOrDefault();

        //                    var projectInfo = dbContext.ProjectInfoes.Where(m => m.CircleCodeUID == workCircle.workcirclemaster.WorkCircleCode && m.Is_Draft == false).FirstOrDefault();
        //                    if (projectInfo == null)
        //                    {
        //                        if (_workCircle != null)
        //                        {
        //                            if (_workCircle.WorkCircleDetails_PMS != null)
        //                            {
        //                                dbContext.WorkCircleDetails_PMS.RemoveRange(_workCircle.WorkCircleDetails_PMS);
        //                                dbContext.SaveChanges();
        //                            }
        //                            _workCircle = MapWorkCircleMaster(_workCircle, workCircle.workcirclemaster);

        //                            //workCircle.workcircledetailslist.ForEach(m => m.WorkCircleCode = workCircle.workcirclemaster.WorkCircleCode);
        //                            //workCircle.workcircledetailslist.ForEach(m => m.BlockID = m.BlockList.Count() > 0 ? string.Join(",", m.BlockList) : string.Empty);

        //                            foreach (var item in workCircle.workcircledetailslist)
        //                            {
        //                                item.WorkCircleCode = workCircle.workcirclemaster.WorkCircleCode;
        //                                if (item.IsVillage != true)
        //                                {
        //                                    item.BlockID = item.BlockList != null ? (item.BlockList.Count() > 0 ? string.Join(",", item.BlockList) : string.Empty) : string.Empty;
        //                                    item.VillageID = null;
        //                                }
        //                                else
        //                                {
        //                                    item.SectorID = null;
        //                                }
        //                            }

        //                            var data_details = MapperService.AutoMapperGenericsHelper<WorkCircleDetailsVM, WorkCircleDetails_PMS>.ConvertToListViewEntity(workCircle.workcircledetailslist);
        //                            dbContext.WorkCircleDetails_PMS.AddRange(data_details);
        //                            dbContext.SaveChanges();
        //                            isSaved = true;
        //                            resultMsg.Message = "Updated.";
        //                        }
        //                        else
        //                        {
        //                            resultMsg.Message = "Work circle / Division already exists.";
        //                            isSaved = false;
        //                        }
        //                    }
        //                    else
        //                    {
        //                        resultMsg.Message = "Work circle / Division is linked with project.";
        //                        isSaved = false;
        //                    }
        //                }
        //                else
        //                {
        //                    resultMsg.Message = "This Work Circle / Division having project category & type is already exists.";
        //                    isSaved = false;
        //                }

        //                resultMsg.Name = workCircle.workcirclemaster.WorkCircle;
        //                resultMsg.Status = isSaved;
        //                resultMsg.Id = workCircle.workcirclemaster.WorkCircleCode;

        //                results.Add(resultMsg);
        //            }

        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //    return results;
        //}

        //public bool AddWorkCircle(WorkCircleVM workCircle)
        //{
        //    var isSaved = false;
        //    try
        //    {
        //        using (var dbContext = new NoidaPMSEntities())
        //        {
        //            //var workCircleMasterExist = dbContext.WorkCircleMasters.Where(i => i.WorkCircle == workCircle.workcirclemaster.WorkCircle && i.ProjectCategory == workCircle.workcirclemaster.ProjectCategory && i.ProjectType == workCircle.workcirclemaster.ProjectType && i.IsActive == true).FirstOrDefault();
        //            var workCircleMasterExist = dbContext.WorkCircleMaster_PMS.Where(i => i.WorkCircle == workCircle.workcirclemaster.WorkCircle && i.IsActive == true).FirstOrDefault();

        //            if (workCircleMasterExist == null)
        //            {
        //                workCircle.workcirclemaster.CreatedDate = System.DateTime.Now;
        //                workCircle.workcirclemaster.IsActive = true;
        //                var data = MapperService.AutoMapperGenericsHelper<WorkCircleMasterVM, WorkCircleMaster_PMS>.ConvertToSingleViewEntity(workCircle.workcirclemaster);
        //                dbContext.WorkCircleMaster_PMS.Add(data);
        //                dbContext.SaveChanges();

        //                foreach (var item in workCircle.workcircledetailslist)
        //                {
        //                    item.WorkCircleCode = data.WorkCircleCode;
        //                    if (item.IsVillage != true)
        //                    {
        //                        item.BlockID = item.BlockList != null ? (item.BlockList.Count() > 0 ? string.Join(",", item.BlockList) : string.Empty) : string.Empty;
        //                        item.VillageID = null;
        //                    }
        //                    else
        //                    {
        //                        item.SectorID = null;
        //                    }
        //                }


        //                var data_details = MapperService.AutoMapperGenericsHelper<WorkCircleDetailsVM, WorkCircleDetails_PMS>.ConvertToListViewEntity(workCircle.workcircledetailslist);
        //                dbContext.WorkCircleDetails_PMS.AddRange(data_details);
        //                dbContext.SaveChanges();

        //                isSaved = true;
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //    return isSaved;
        //}

        //public WorkCircleMaster_PMS MapWorkCircleMaster(WorkCircleMaster_PMS _WorkCircleMasters, WorkCircleMasterVM _WorkCircleMastersVM)
        //{
        //    _WorkCircleMasters.ProjectCategory = _WorkCircleMastersVM.ProjectCategory;
        //    _WorkCircleMasters.ProjectType = _WorkCircleMastersVM.ProjectType;
        //    _WorkCircleMasters.WorkCircle = _WorkCircleMastersVM.WorkCircle;
        //    _WorkCircleMasters.IsActive = _WorkCircleMastersVM.IsActive;
        //    return _WorkCircleMasters;
        //}

        //public WorkCircleDetails_PMS MapWorkCircleDetail(WorkCircleDetails_PMS _WorkCircleDetail, WorkCircleDetailsVM _WorkCircleDetailVM)
        //{
        //    _WorkCircleDetail.BlockID = _WorkCircleDetailVM.BlockID;
        //    _WorkCircleDetail.SectorID = _WorkCircleDetailVM.SectorID;
        //    _WorkCircleDetail.WorkCircleCode = _WorkCircleDetailVM.WorkCircleCode;
        //    _WorkCircleDetail.IsVillage = _WorkCircleDetailVM.IsVillage;
        //    _WorkCircleDetail.VillageID = _WorkCircleDetailVM.VillageID;
        //    _WorkCircleDetail.IsActive = _WorkCircleDetailVM.IsActive;
        //    return _WorkCircleDetail;
        //}

        //public List<WorkCircleMasterVM> GetAllWorkCircleMaster()
        //{
        //    var allWorkCircleVM = new List<WorkCircleMasterVM>();
        //    try
        //    {
        //        using (var dbContext = new NoidaPMSEntities())
        //        {
        //            var allworkCircle = dbContext.WorkCircleMaster_PMS.Where(i => i.IsActive == true).ToList();
        //            allWorkCircleVM = MapperService.AutoMapperGenericsHelper<WorkCircleMaster_PMS, WorkCircleMasterVM>.ConvertToListViewEntity(allworkCircle);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //    return allWorkCircleVM;
        //}

        //public List<WorkCircleDetailsVM> GetAllWorkCircleDetails()
        //{
        //    var allWorkCircleVM = new List<WorkCircleDetailsVM>();
        //    try
        //    {
        //        using (var dbContext = new NoidaPMSEntities())
        //        {
        //            var allworkCircle = dbContext.WorkCircleDetails_PMS.ToList();
        //            allWorkCircleVM = MapperService.AutoMapperGenericsHelper<WorkCircleDetails_PMS, WorkCircleDetailsVM>.ConvertToListViewEntity(allworkCircle);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //    return allWorkCircleVM;
        //}

        //public List<WorkCircleVM> GetAllWorkCircles()
        //{
        //    var data = new List<WorkCircleVM>();
        //    using (var dbContext = new NoidaPMSEntities())
        //    {
        //        data = (from work_master in dbContext.WorkCircleMaster_PMS
        //                join wm_category in dbContext.MasterDataConfig_PMS on work_master.ProjectCategory equals wm_category.config_Id into pm_wm_category
        //                from pm_wm_category_config in pm_wm_category.DefaultIfEmpty()

        //                join cm_type in dbContext.MasterDataConfig_PMS on work_master.ProjectType equals cm_type.config_Id into pm_cm_type
        //                from pm_cm_type_config in pm_cm_type.DefaultIfEmpty()
        //                where work_master.IsActive == true
        //                select new WorkCircleVM
        //                {
        //                    workcirclemaster = new WorkCircleMasterVM
        //                    {
        //                        WorkCircleCode = work_master.WorkCircleCode,
        //                        ProjectCategory = work_master.ProjectCategory,
        //                        ProjectType = work_master.ProjectType,
        //                        WorkCircle = work_master.WorkCircle,
        //                        ProjectCategoryName = pm_wm_category_config.config_MasterDataValue,
        //                        ProjectTypeName = pm_cm_type_config.config_MasterDataValue,
        //                        isVisible = false
        //                        ,
        //                        IsActive = work_master.IsActive
        //                    },
        //                    workcircledetailslist = work_master.WorkCircleDetails_PMS.Select(m => new WorkCircleDetailsVM
        //                    {
        //                        BlockID = m.BlockID,
        //                        CircleCodeUID = m.CircleCodeUID,
        //                        SectorID = m.SectorID,
        //                        WorkCircleCode = m.WorkCircleCode,
        //                        IsVillage = m.IsVillage,
        //                        IsActive = m.IsActive,
        //                        VillageID = m.VillageID,
        //                        BlockName = string.Empty,
        //                        SectorName = string.Empty,
        //                        isVisible = false,
        //                        IsVillageName = m.IsVillage != null ? (m.IsVillage == true ? PMSConstant.VILLAGE : PMSConstant.SECTOR) : string.Empty
        //                    }).ToList(),
        //                    isVisible = false,
        //                    IsTaskCollapsable = true

        //                }).ToList();
        //        foreach (var item in data)
        //        {
        //            //item.workcircledetailslist.ForEach(m => (m.BlockID != null ? m.BlockID.Split(',').Select(int.Parse).ToList() : null));
        //            if (item.workcircledetailslist != null)
        //            {
        //                var ShowFirstRow = true;
        //                foreach (var det in item.workcircledetailslist)
        //                {
        //                    det.IsFirstRow = ShowFirstRow;
        //                    if (det.BlockID != null && !string.IsNullOrEmpty(det.BlockID))
        //                    {

        //                        det.BlockList = det.BlockID != null ? (det.BlockID).Split(',').Select(int.Parse).ToList() : null;
        //                    }
        //                    ShowFirstRow = false;
        //                }
        //            }
        //        }
        //    }
        //    return data;

        //}

        //public WorkCircleMasterVM GetWorkCircleMaster(string WorkCircle)
        //{
        //    var workCircleMasterVM = new WorkCircleMasterVM();
        //    try
        //    {
        //        using (var dbContext = new NoidaPMSEntities())
        //        {
        //            var WorkCircleMaster = dbContext.WorkCircleMaster_PMS.Where(i => i.WorkCircle == WorkCircle && i.IsActive == true).FirstOrDefault();
        //            workCircleMasterVM = MapperService.AutoMapperGenericsHelper<WorkCircleMaster_PMS, WorkCircleMasterVM>.ConvertToSingleViewEntity(WorkCircleMaster);
        //        }
        //        return workCircleMasterVM;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}

        //public List<WorkCircleDetailsVM> GetAllWorkCircleDetails(int sectorId)
        //{
        //    var workCircleDetailsVM = new List<WorkCircleDetailsVM>();
        //    try
        //    {
        //        using (var dbContext = new NoidaPMSEntities())
        //        {
        //            var WorkCircleDetails = dbContext.WorkCircleDetails_PMS.Where(i => i.SectorID == sectorId).ToList();
        //            workCircleDetailsVM = MapperService.AutoMapperGenericsHelper<WorkCircleDetails_PMS, WorkCircleDetailsVM>.ConvertToListViewEntity(WorkCircleDetails);
        //        }
        //        return workCircleDetailsVM;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}
        public bool AddWorkCircle(DivisionMasterVM workCircle)
        {
            throw new NotImplementedException();
        }

        public List<DivisionAreaMasterVM> GetAllWorkCircleDetails()
        {
            throw new NotImplementedException();
        }

        public List<DivisionAreaMasterVM> GetAllWorkCircleDetails(int sectorId)
        {
            throw new NotImplementedException();
        }

        public List<DivisionMasterVM> GetAllWorkCircleMaster()
        {
            throw new NotImplementedException();
        }

        public List<DivisionMasterVM> GetAllWorkCircles()
        {
            throw new NotImplementedException();
        }

        public DivisionMasterVM GetWorkCircleMaster(string WorkCircle)
        {
            throw new NotImplementedException();
        }

        public List<ResultMessage> SaveWorkCircleDetails(List<DivisionMasterVM> workCircleList)
        {
            throw new NotImplementedException();
        }
    }
}
