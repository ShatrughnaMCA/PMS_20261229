using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NST.Noida.ERP.PMS.Common;
using NST.Noida.ERP.PMS.Common.Constants;
using NST.Noida.ERP.PMS.Entities;
using NST.Noida.ERP.PMS.Models.BusinessModels;

namespace NST.Noida.ERP.PMS.DataAccess.ProjectRiskAccessors
{
    public class ProjectRiskAccessor : IProjectRiskAccessor
    {
        #region Member Variables
        //List<ProjectRisk> fetchedRisks;
        #endregion

        #region Accessor Public Methods
        public List<ProjectRiskVM> FetchAllRisksByProjectId(int projectId)
        {
            try
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    //fetchedRisks = (from risk in dbContext.ProjectRisks
                    //                where risk.ris_pro_ProjectId == projectId && risk.ris_IsActive == ActiveInactiveStatusType.active
                    //                select risk).ToList();
                    //var result = MapperService.AutoMapperGenericsHelper<ProjectRisk, ProjectRiskVM>.ConvertToListViewEntity(fetchedRisks);
                    //return result;

                    var fetchedRisks = (from risk in dbContext.ProjectRisks
                                        //join st in dbContext.PMSConfigurations on risk.ris_Status equals st.ConfigId into pd
                                        //from yi in pd.DefaultIfEmpty()
                                        where risk.ris_pro_ProjectId == projectId && risk.ris_IsActive == PMSConstant.STATUS_ACTIVE_ID
                                        select new ProjectRiskVM
                                        {
                                            ris_Id = risk.ris_Id,
                                            ris_pro_ProjectId = risk.ris_pro_ProjectId,
                                            ris_Risk_Issue = risk.ris_Risk_Issue,
                                            ris_Mitigation = risk.ris_Mitigation,
                                            ris_AssignedTo = risk.ris_AssignedTo,
                                            ris_SytemCreatedDate = risk.ris_SytemCreatedDate,
                                            ris_LastModifiedDate = risk.ris_LastModifiedDate,
                                            ris_AddedBy = risk.ris_AddedBy,
                                            ris_UpdatedBy = risk.ris_UpdatedBy,
                                            ris_IsActive = risk.ris_IsActive,
                                            ris_Status = risk.ris_Status,
                                            ris_StatusName = dbContext.PMSConfigurations.FirstOrDefault(x=>x.ConfigId == risk.ris_Status && x.ConfigType == "STATUS_MASTER").ConfigValue
                                        }).ToList();
                    //var result = MapperService.AutoMapperGenericsHelper<ProjectRisk, ProjectRiskVM>.ConvertToListViewEntity(fetchedRisks);
                    return fetchedRisks;

                }
            }
            catch (Exception)
            {
                throw;
            }

        }

        public bool InsertRisks(List<ProjectRiskVM> projectRiskVM)
        {
            var isInserted = false;
            try
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    var risksToBeInserted = MapperService.AutoMapperGenericsHelper<ProjectRiskVM, ProjectRisk>.ConvertToListViewEntity(projectRiskVM);
                    dbContext.ProjectRisks.AddRange(risksToBeInserted);
                    if (dbContext.SaveChanges() > 0)
                        isInserted = true;
                }
                return isInserted;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public bool UpdateRisks(List<ProjectRiskVM> projectRiskVM)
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
                            var risksToBeUpdated = MapperService.AutoMapperGenericsHelper<ProjectRiskVM, ProjectRisk>.ConvertToListViewEntity(projectRiskVM);
                            foreach (var risk in risksToBeUpdated)
                            {                                
                                    var riskIfExists = dbContext.ProjectRisks.Where(i => i.ris_Id == risk.ris_Id).FirstOrDefault();
                                    if (riskIfExists != null)
                                    {
                                        riskIfExists.ris_Risk_Issue = risk.ris_Risk_Issue;
                                        riskIfExists.ris_Mitigation = risk.ris_Mitigation;
                                        riskIfExists.ris_Status = risk.ris_Status;
                                        riskIfExists.ris_UpdatedBy = risk.ris_UpdatedBy;
                                        riskIfExists.ris_LastModifiedDate = risk.ris_LastModifiedDate;
                                        riskIfExists.ris_AssignedTo = risk.ris_AssignedTo;
                                        riskIfExists.ris_IsActive = risk.ris_IsActive;
                                        if (dbContext.SaveChanges() > 0)
                                            isUpdated = true;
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
            catch (Exception)
            {
                throw;
            }
        }

        public bool DeleteRisks(List<ProjectRiskVM> projectRiskVM)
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
                            var risksToBeDeleted = MapperService.AutoMapperGenericsHelper<ProjectRiskVM, ProjectRisk>.ConvertToListViewEntity(projectRiskVM);
                            foreach (var risk in risksToBeDeleted)
                            {
                                var riskIfExists = dbContext.ProjectRisks.Where(i => i.ris_Id == risk.ris_Id).FirstOrDefault();
                                if (riskIfExists != null)
                                {
                                    dbContext.ProjectRisks.Remove(riskIfExists);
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
            catch (Exception)
            {
                throw;
            }
        }

        public bool SaveRisks(List<ProjectRiskVM> projectRiskVM)
        {
            var newRisks = projectRiskVM.Where(r => r.ris_Id == 0).ToList();
            var isRiskAdded = InsertRisks(newRisks);
            var editedRisks = projectRiskVM.Where(r => r.ris_Id != 0).ToList();
            var isRiskUpdated = UpdateRisks(editedRisks);
            return isRiskAdded || isRiskUpdated;
        }
        #endregion
    }
}
