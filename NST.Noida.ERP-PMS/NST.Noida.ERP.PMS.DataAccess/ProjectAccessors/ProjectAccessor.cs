using NST.Noida.ERP.PMS.Entities;
using NST.Noida.ERP.PMS.Common;
using NST.Noida.ERP.PMS.Models.BusinessModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NST.Noida.ERP.PMS.DataAccess.GeneralAccessors;
using NST.Noida.ERP.PMS.Common.Constants;
using NST.Noida.ERP.PMS.DataAccess.ProjectTasksAccessors;
using NST.Noida.ERP.PMS.DataAccess.ProjectMilestoneAccessors;
using NST.Noida.ERP.PMS.DataAccess.ProjectPaymentAccessors;
using NST.Noida.ERP.PMS.Models.Common;
using Kendo.Mvc.Extensions;
using System.Web;
using Kendo.Mvc.UI;
using NST.Noida.ERP.PMS.Models;

namespace NST.Noida.ERP.PMS.DataAccess.ProjectAccessors
{
    public class ProjectAccessors : IProjectAccessor
    {
        IGeneralAccessor generalAccessor = null;
        IProjectTasksAccessor projectTasksAccessor = null;
        IProjectMilestoneAccessor projectMilestoneAccessor = null;
        IProjectPaymentAccessor projectPaymentAccessor = null;
        public ProjectAccessors()
        {
            projectMilestoneAccessor = new ProjectMilestoneAccessor();
            projectPaymentAccessor = new ProjectPaymentAccessor();
        }

        #region New Code after 09 November 2018. 
        public int AddNewProject(ProjectMaster projectMaster)
        {
            var projectId = 0;
            try
            {
                using (var dbContext = new NoidaPMSEntities())
                {

                    var dbProjectInfo = new ProjectInfo();
                    #region Update
                    if (projectMaster.projectInfo.pro_ProjectId > 0)
                    {
                        dbProjectInfo = dbContext.ProjectInfoes.FirstOrDefault(r => r.pro_ProjectId == projectMaster.projectInfo.pro_ProjectId);
                        dbProjectInfo = MapperService.AutoMapperGenericsHelper<ProjectInfoVM, ProjectInfo>.MappingToEdit(projectMaster.projectInfo, dbProjectInfo);

                        if (projectMaster.projectInfo.pro_Is_VillageValue != null)
                        {
                            if (projectMaster.projectInfo.pro_Is_VillageValue == "0")
                            {
                                dbProjectInfo.pro_Is_Village = false;
                            }
                            else
                            {
                                dbProjectInfo.pro_Is_Village = true;
                            }
                        }

                        if (projectMaster.projectInfo.pro_SpecialProjectValue != null)
                        {
                            if (projectMaster.projectInfo.pro_SpecialProjectValue == "1")
                            {
                                dbProjectInfo.pro_SpecialProject = true;
                            }
                            else
                            {
                                dbProjectInfo.pro_SpecialProject = false;
                            }
                        }

                        // New Code by 17 Jan 2019

                        List<int> lstQuery = projectMaster.projectInfo.proVillageSectorIdLst;
                        string SectorVillage = string.Empty;
                        foreach (var x in lstQuery)
                        {
                            if (x != 0)
                            {
                                int newValue = Convert.ToInt32(x);
                                SectorVillage = newValue + "," + SectorVillage;
                            }
                        }
                        SectorVillage = SectorVillage.Substring(0, (SectorVillage.Length - 1));
                        dbProjectInfo.pro_Village_Sector_Id = SectorVillage.ToString();
                        if (projectMaster.projectInfo.ApprovedBy.ToString() == projectMaster.projectInfo.pro_AddedBy.ToString())
                        {
                            dbProjectInfo.ApprovedFlag = true;
                            dbProjectInfo.ApproveDate = DateTime.Now;
                            dbProjectInfo.Remark = "Admin Request Approved";
                        }
                        else
                        {
                            dbProjectInfo.ApprovedFlag = null;
                            dbProjectInfo.ApproveDate = null;
                            dbProjectInfo.Remark = null;
                        }
                        // New Code by 17 Jan 2019

                        // Old Methid
                        //dbProjectInfo.ApprovedFlag = null;
                        //dbProjectInfo.ApproveDate = null;
                        //dbProjectInfo.Remark = null;
                        // Old Methid


                        var HistoryLog = new pro_ApprovedLogHistory();
                        
                        if (projectMaster.projectInfo.Is_Draft == true && projectMaster.projectInfo.ApprovedFlag == null)
                        {
                            HistoryLog.Status = PMSConstant.STATUS_DRAFT_ID;
                        }
                        else if (projectMaster.projectInfo.Is_Draft == false && projectMaster.projectInfo.ApprovedFlag == null)
                        {
                            HistoryLog.Status = PMSConstant.STATUS_SUBMIT_ID;
                        }
                        else if (projectMaster.projectInfo.Is_Draft == false && projectMaster.projectInfo.ApprovedFlag != null)
                        {
                            HistoryLog.Status = PMSConstant.STATUS_APPROVED_ID;
                        }


                        HistoryLog.ApprovedBy = projectMaster.projectInfo.ApprovedBy;
                        HistoryLog.CreatedDate = DateTime.Now;
                        HistoryLog.pro_ProjectId = projectMaster.projectInfo.pro_ProjectId;
                        HistoryLog.TabMenuId = projectMaster.projectInfo.TabMenuId;

                        dbContext.pro_ApprovedLogHistory.Add(HistoryLog);


                        dbContext.SaveChanges();
                        projectId = projectMaster.projectInfo.pro_ProjectId;

                        #region Code added on 2nd April 2019 for changes in mielstone on change of Tender Amount
                        decimal? tenderCBAmt = 0;
                        if (projectMaster.projectInfo.pro_EstimatedCostNegotiated != null && projectMaster.projectInfo.pro_EstimatedCostNegotiated > 0)
                            tenderCBAmt = projectMaster.projectInfo.pro_EstimatedCostNegotiated;
                        else
                            tenderCBAmt = projectMaster.projectInfo.pro_EstimatedCost;
                        decimal? OldCBAmt = null;
                        //decimal variationInCBAmt = 0;
                        //decimal totalWorkPercent = 0;
                        var milestones = dbContext.ProjectMileStones.Where(x => x.mil_pro_ProjectId == projectId && x.mil_IsActive == 1).ToList();

                        var projectInfoById = dbContext.ProjectInfoes.Where(i => i.pro_ProjectId == projectId).FirstOrDefault();
                        foreach (var milestone in milestones)
                        {
                            milestone.mil_OriginalWorkAmt = (Convert.ToDecimal(milestone.mil_TotalWorkPercentage) * Convert.ToDecimal(projectInfoById.pro_EstimatedCost)) / 100;
                        }
                        dbContext.SaveChanges();

                        foreach (var item in milestones)
                        {
                            if (item.NewCB_TenderAmount != null)
                            {
                                OldCBAmt = item.NewCB_TenderAmount;
                                break;
                            }
                        }
                        if (OldCBAmt != null && OldCBAmt != tenderCBAmt)
                        {
                            var projectInfoDb = dbContext.ProjectInfoes.Where(x => x.pro_ProjectId == projectId).FirstOrDefault();
                            var milestonesDb = dbContext.ProjectMileStones.Where(x => x.mil_pro_ProjectId == projectId && x.mil_IsActive == 1).OrderBy(x => x.mil_Id).ToList();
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
                                if (mile.NewCBAmount != null)
                                {
                                    workPercentage += Math.Round((decimal)(((mile.NewCBAmount) / projectInfoDb.pro_Revised_Contractor_Bond_Amount) * 100), 0);
                                    mile.WorkPercentAfterVariation = workPercentage;
                                }
                                else
                                {
                                    workPercentage += Math.Round((decimal)(((mile.mil_OriginalWorkAmt) / projectInfoDb.pro_Revised_Contractor_Bond_Amount) * 100), 0);
                                    mile.WorkPercentAfterVariation = workPercentage;
                                }
                                mile.NewCB_TenderAmount = tenderCBAmt;
                            }
                            ////decimal remainingCBAmt = 0;
                            //decimal percentWork = 0;
                            //decimal workremainig = 0;
                            //var maxWorkPercent = milestones.Max(x => x.mil_ActualWorkPercentage);
                            //workremainig = Math.Round(((decimal)maxWorkPercent - (percentWork)), 0);
                            //var countMile = milestones.Count();
                            //var addpercent = 0;
                            //addpercent += (int)percentWork;
                            //foreach (var mile in milestones)
                            //{
                            //    if (mile.NewCBAmount != null)
                            //    {
                            //        addpercent += (int)(Math.Round((decimal)((mile.NewCBAmount / tenderCBAmt) * 100), 0));
                            //        workremainig -= Math.Round((decimal)((mile.NewCBAmount / tenderCBAmt) * 100), 0);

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
                            //    mile.NewCB_TenderAmount = tenderCBAmt;
                            //}

                            dbContext.SaveChanges();
                        }
                        #endregion

                    }
                    #endregion

                    #region Add
                    else // Add
                    {
                        dbProjectInfo = MapperService.AutoMapperGenericsHelper<ProjectInfoVM, ProjectInfo>.ConvertToSingleViewEntity(projectMaster.projectInfo);
                        if (projectMaster.projectInfo.pro_Is_VillageValue != null)
                        {
                            if (projectMaster.projectInfo.pro_Is_VillageValue == "0")
                            {
                                dbProjectInfo.pro_Is_Village = false;
                            }
                            else
                            {
                                dbProjectInfo.pro_Is_Village = true;
                            }
                        }

                        if (projectMaster.projectInfo.pro_SpecialProjectValue != null)
                        {
                            if (projectMaster.projectInfo.pro_SpecialProjectValue == "1")
                            {
                                dbProjectInfo.pro_SpecialProject = true;
                            }
                            else
                            {
                                dbProjectInfo.pro_SpecialProject = false;
                            }
                        }

                        List<int> lstQuery = projectMaster.projectInfo.proVillageSectorIdLst;
                        string SectorVillage = string.Empty;
                        foreach (var x in lstQuery)
                        {
                            if (x != 0)
                            {
                                int newValue = Convert.ToInt32(x);
                                SectorVillage = newValue + "," + SectorVillage;
                            }
                        }
                        SectorVillage = SectorVillage.Substring(0, (SectorVillage.Length - 1));
                        dbProjectInfo.pro_Village_Sector_Id = SectorVillage.ToString();


                        dbContext.ProjectInfoes.Add(dbProjectInfo);
                        dbContext.SaveChanges();

                        projectId = dbProjectInfo.pro_ProjectId;

                        var HistoryLog = new pro_ApprovedLogHistory();
                        
                        if (projectMaster.projectInfo.Is_Draft == true && projectMaster.projectInfo.ApprovedFlag == null)
                        {
                            HistoryLog.Status = PMSConstant.STATUS_DRAFT_ID;
                        }
                        else if (projectMaster.projectInfo.Is_Draft == false && projectMaster.projectInfo.ApprovedFlag == null)
                        {
                            HistoryLog.Status = PMSConstant.STATUS_SUBMIT_ID;
                        }
                        else if (projectMaster.projectInfo.Is_Draft == false && projectMaster.projectInfo.ApprovedFlag != null)
                        {
                            HistoryLog.Status = PMSConstant.STATUS_APPROVED_ID;
                        }

                        HistoryLog.ApprovedBy = projectMaster.projectInfo.ApprovedBy;
                        HistoryLog.CreatedDate = DateTime.Now;
                        HistoryLog.pro_ProjectId = projectId;
                        HistoryLog.TabMenuId = projectMaster.projectInfo.TabMenuId;

                        dbContext.pro_ApprovedLogHistory.Add(HistoryLog);
                        dbContext.SaveChanges();
                    }
                    #endregion
                    int projectCategoryId = dbProjectInfo.pro_Category != null ? (int)dbProjectInfo.pro_Category : 0;

                    if (projectId > 0)
                    {
                        if (projectCategoryId > 0)
                        {
                            SaveProjectSubCategory(projectMaster.projectInfo.pro_SubCategoryList, projectId, projectCategoryId);
                        }
                        dbContext.SaveChanges();
                    }
                    var ProImage = SaveProjectImages(projectMaster.projectImageVM, projectId);

                }
                //}
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return projectId;
        }


        public bool UpdateProject(int ProjectId)
        {
            var updateStatus = false;
            try
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    var dbProjectInfo = new ProjectInfo();
                    if (ProjectId > 0)
                    {
                        dbProjectInfo = dbContext.ProjectInfoes.Where(r => r.pro_ProjectId == ProjectId).FirstOrDefault();
                        dbProjectInfo.Is_Draft = false;
                        //dbProjectInfo = MapperService.AutoMapperGenericsHelper<ProjectInfoVM, ProjectInfo>.MappingToEdit(projectMaster.projectInfo, dbProjectInfo);
                        dbContext.SaveChanges();
                        updateStatus = true;
                    }
                }
            }
            catch (Exception)
            {

                throw;
            }
            return updateStatus;

        }
        public bool AddUpdateNITRates(ProjectInfo_NITVM nitRateList)
        {
            bool resultUpdate = false;
            try
            {

                ProjectMaster projectMaster = new ProjectMaster();
                using (var dbContext = new NoidaPMSEntities())
                {

                    var dbProjectInfo = new ProjectInfo();
                    if (nitRateList.pro_ProjectId > 0)
                    {
                        dbProjectInfo = dbContext.ProjectInfoes.Where(r => r.pro_ProjectId == nitRateList.pro_ProjectId).FirstOrDefault();


                        dbProjectInfo.pro_Nit_Amount = nitRateList.pro_Nit_Amount;
                        dbProjectInfo.pro_Nit_Approval_Date = nitRateList.pro_Nit_Approval_Date;
                        dbProjectInfo.pro_Justification_Amount = nitRateList.pro_Justification_Amount;



                        dbProjectInfo.BOQAmount = nitRateList.BOQAmount;
                        dbProjectInfo.CessRate = nitRateList.CessRate;
                        dbProjectInfo.pro_JustificationRate = nitRateList.pro_JustificationRate;
                        dbProjectInfo.pro_Tender_Below_Nit_Amount = nitRateList.pro_Nit_BelowAbove;
                        dbProjectInfo.pro_Tender_Below_Justification_Amount = nitRateList.pro_Justification_BelowAbove;
                        dbProjectInfo.pro_VendorName = nitRateList.pro_VendorName;
                        dbProjectInfo.pro_Nit_Rate = nitRateList.pro_Nit_Rate;


                        dbProjectInfo.ApprovedBy = nitRateList.ApprovedBy;
                        dbProjectInfo.Is_Draft = nitRateList.Is_Draft;
                        //dbProjectInfo.ApprovedFlag = null;
                        //dbProjectInfo.ApprovedFlag = nitRateList.ApprovedFlag;

                        if (dbProjectInfo.ApprovedBy.ToString() == dbProjectInfo.pro_AddedBy.ToString())
                        {
                            dbProjectInfo.ApprovedFlag = true;
                            dbProjectInfo.ApproveDate = DateTime.Now;
                            dbProjectInfo.Remark = "Admin Request Approved";
                        }
                        else
                        {
                            dbProjectInfo.ApprovedFlag = null;
                            dbProjectInfo.ApproveDate = null;
                            dbProjectInfo.Remark = null;
                        }

                        var HistoryLog = new pro_ApprovedLogHistory();
                        
                        if (nitRateList.Is_Draft == true && nitRateList.ApprovedFlag == null)
                        {
                            HistoryLog.Status = PMSConstant.STATUS_DRAFT_ID;
                        }
                        else if (nitRateList.Is_Draft == false && nitRateList.ApprovedFlag == null)
                        {
                            HistoryLog.Status = PMSConstant.STATUS_SUBMIT_ID;
                        }
                        else if (nitRateList.Is_Draft == false && nitRateList.ApprovedFlag != null)
                        {
                            HistoryLog.Status = PMSConstant.STATUS_APPROVED_ID;
                        }

                        HistoryLog.ApprovedBy = nitRateList.ApprovedBy;
                        HistoryLog.CreatedDate = DateTime.Now;
                        HistoryLog.pro_ProjectId = nitRateList.pro_ProjectId;
                        HistoryLog.TabMenuId = nitRateList.TabMenuId;

                        dbContext.pro_ApprovedLogHistory.Add(HistoryLog);

                        //dbProjectInfo = MapperService.AutoMapperGenericsHelper<ProjectInfoVM, ProjectInfo>.MappingToEdit(projectMaster.projectInfo, dbProjectInfo);

                        // dbContext.Entry(dbProjectInfo).State = System.Data.Entity.EntityState.Modified;
                        dbContext.SaveChanges();
                        resultUpdate = true;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return resultUpdate;
        }


        public bool AddUpdateProjectTeam(ProjectInfo_TeamVM projectInfo_TeamVM)
        {
            bool resultUpdate = false;
            try
            {

                ProjectMaster projectMaster = new ProjectMaster();
                using (var dbContext = new NoidaPMSEntities())
                {

                    var dbProjectInfo = new ProjectInfo();
                    if (projectInfo_TeamVM.pro_ProjectId > 0)
                    {
                        dbProjectInfo = dbContext.ProjectInfoes.Where(r => r.pro_ProjectId == projectInfo_TeamVM.pro_ProjectId).FirstOrDefault();


                        dbProjectInfo.ProjectEr = projectInfo_TeamVM.ProjectEr;
                        dbProjectInfo.ProjectJuniorEr = projectInfo_TeamVM.ProjectJuniorEr;
                        dbProjectInfo.ProjectAsstEr = projectInfo_TeamVM.ProjectAsstEr;
                        dbProjectInfo.ProjectErName = projectInfo_TeamVM.ProjectErName;
                        dbProjectInfo.ProjectJuniorErName = projectInfo_TeamVM.ProjectJuniorErName;
                        dbProjectInfo.ProjectAsstErName = projectInfo_TeamVM.ProjectAsstErName;
                        dbProjectInfo.NITApproveCommitteeFirstMember = projectInfo_TeamVM.NITApproveCommitteeFirstMember;
                        dbProjectInfo.NITApproveCommitteeSecondMember = projectInfo_TeamVM.NITApproveCommitteeSecondMember;
                        dbProjectInfo.NITApproveCommitteeThirdMember = projectInfo_TeamVM.NITApproveCommitteeThirdMember;
                        dbProjectInfo.NITApproveCommitteeFourthMember = projectInfo_TeamVM.NITApproveCommitteeFourthMember;
                        dbProjectInfo.NITApproveCommitteeFifthMember = projectInfo_TeamVM.NITApproveCommitteeFifthMember;

                        dbProjectInfo.ApprovedBy = projectInfo_TeamVM.ApprovedBy;
                        dbProjectInfo.Is_Draft = projectInfo_TeamVM.Is_Draft;
                        //dbProjectInfo.ApprovedFlag = null;
                        //if (projectInfo_TeamVM.ApprovedFlag == null)
                        //{ dbProjectInfo.ApprovedFlag = projectInfo_TeamVM.ApprovedFlag;  }
                        //else
                        //{ 
                        //dbProjectInfo.ApprovedFlag = projectInfo_TeamVM.ApprovedFlag;
                        //}
                        if (projectInfo_TeamVM.ApprovedBy.ToString() == dbProjectInfo.pro_AddedBy.ToString())
                        {
                            dbProjectInfo.ApprovedFlag = true;
                            dbProjectInfo.ApproveDate = DateTime.Now;
                            dbProjectInfo.Remark = "Admin Request Approved";
                        }
                        else
                        {
                            dbProjectInfo.ApprovedFlag = null;
                            dbProjectInfo.ApproveDate = null;
                            dbProjectInfo.Remark = null;
                        }
                        dbProjectInfo = MapperService.AutoMapperGenericsHelper<ProjectInfoVM, ProjectInfo>.MappingToEdit(projectMaster.projectInfo, dbProjectInfo);

                        //dbContext.Entry(dbProjectInfo).State = System.Data.Entity.EntityState.Modified;

                        var HistoryLog = new pro_ApprovedLogHistory();
                        
                        if (projectInfo_TeamVM.Is_Draft == true && projectInfo_TeamVM.ApprovedFlag == false)
                        {
                            HistoryLog.Status = PMSConstant.STATUS_DRAFT_ID;
                        }
                        else if (projectInfo_TeamVM.Is_Draft == false && projectInfo_TeamVM.ApprovedFlag == false)
                        {
                            HistoryLog.Status = PMSConstant.STATUS_SUBMIT_ID;
                        }
                        else if (projectInfo_TeamVM.Is_Draft == false && projectInfo_TeamVM.ApprovedFlag == true)
                        {
                            HistoryLog.Status = PMSConstant.STATUS_APPROVED_ID;
                        }
                        else if (projectInfo_TeamVM.Is_Draft == false && projectInfo_TeamVM.ApprovedFlag == false)
                        {
                            HistoryLog.Status = PMSConstant.STATUS_REJECTED_ID;
                        }
                        HistoryLog.ApprovedBy = projectInfo_TeamVM.ApprovedBy;
                        HistoryLog.CreatedDate = DateTime.Now;
                        HistoryLog.pro_ProjectId = projectInfo_TeamVM.pro_ProjectId;
                        HistoryLog.TabMenuId = projectInfo_TeamVM.TabMenuId;

                        dbContext.pro_ApprovedLogHistory.Add(HistoryLog);

                        dbContext.SaveChanges();
                        resultUpdate = true;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return resultUpdate;
        }


        public int AddUdateWorkCodeDetails(pro_Tran_WorkCodeVM workCodeList)
        {
            int resultUpdate = 0;
            int projectId = (int)workCodeList.TranWork_pro_ProjectId;
            resultUpdate = SaveProjectWorkCodeDetails(workCodeList, projectId);
            return resultUpdate;
        }
        //public int AddUdateContractorDetails(pro_Tran_ProjectVM contractorDetails)
        public int ContractorBondAlreadyExist(ContractorWithPDFVM contractorDetails)
        {
            int resultUpdate = 0;
            try
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    int projectId = (int)contractorDetails.pro_Tran_Project.TranPro_pro_ProjectId;
                    //var project = dbContext.pro_Tran_Project.Where(r => r.TranPro_pro_ProjectId == projectId).FirstOrDefault();

                    var cbExist = dbContext.pro_Tran_Project.Where(r => r.TranPro_CBNumber == contractorDetails.pro_Tran_Project.TranPro_CBNumber && r.TranPro_pro_ProjectId != contractorDetails.pro_Tran_Project.TranPro_pro_ProjectId).FirstOrDefault();
                    if (cbExist != null)
                    {
                        resultUpdate = 1;
                    }

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return resultUpdate;
        }

        public int AddUdateContractorDetails(ContractorWithPDFVM contractorDetails)
        {
            int resultUpdate = 0;
            //int projectId = (int)contractorDetails.TranPro_pro_ProjectId;
            //resultUpdate = SaveProjectContractorDetails(contractorDetails, projectId);
            int projectId = (int)contractorDetails.pro_Tran_Project.TranPro_pro_ProjectId;
            resultUpdate = SaveProjectContractorDetails(contractorDetails.pro_Tran_Project, projectId);

            bool ProImage = SaveProjectImages(contractorDetails.projectImageVM, projectId);

            // bool SaveProjectImages(List<ProjectImageVM> projectImageVM, int projectId);
            return resultUpdate;
        }

        #endregion New Code after 09 November 2018. 

        #region Old Code before 09 November 2018. 
        //public int AddNewProjectOld(ProjectMaster projectMaster)
        //{
        //    var projectId = 0;
        //    try
        //    {
        //        using (var dbContext = new NoidaPMSEntities())
        //        {
        //            var projectWithGivenCBNumber = new List<pro_Tran_Project>();
        //            //var projectWithGivenjobNumber = new List<ProjectInfo>();
        //            if (!string.IsNullOrEmpty(projectMaster.pro_Tran_Project.TranPro_CBNumber))
        //            {
        //                projectWithGivenCBNumber = dbContext.pro_Tran_Project.Where(i => i.TranPro_CBNumber == projectMaster.pro_Tran_Project.TranPro_CBNumber && i.TranPro_pro_ProjectId != projectMaster.projectInfo.pro_ProjectId).ToList();
        //            }

        //            //if (!string.IsNullOrEmpty(projectMaster.projectInfo.pro_Job))
        //            //{
        //            //    projectWithGivenjobNumber = dbContext.ProjectInfoes.Where(i => i.pro_Job == projectMaster.projectInfo.pro_Job && i.pro_ProjectId != projectMaster.projectInfo.pro_ProjectId).ToList();
        //            //}

        //            if (projectWithGivenCBNumber.Count() > 0)
        //            {
        //                projectId = -1;// Unique CB Number
        //            }
        //            //else if (projectWithGivenjobNumber.Count() > 0)
        //            //{
        //            //    projectId = -2;// Unique Job Number
        //            //}
        //            else
        //            {
        //                var dbProjectInfo = new ProjectInfo();
        //                if (projectMaster.projectInfo.pro_ProjectId > 0)
        //                {
        //                    dbProjectInfo = dbContext.ProjectInfoes.FirstOrDefault(r => r.pro_ProjectId == projectMaster.projectInfo.pro_ProjectId);

        //                    dbProjectInfo = MapperService.AutoMapperGenericsHelper<ProjectInfoVM, ProjectInfo>.MappingToEdit(projectMaster.projectInfo, dbProjectInfo);
        //                    dbContext.Entry(dbProjectInfo).State = System.Data.Entity.EntityState.Modified;
        //                    dbContext.SaveChanges();
        //                }
        //                else
        //                {
        //                    dbProjectInfo = MapperService.AutoMapperGenericsHelper<ProjectInfoVM, ProjectInfo>.ConvertToSingleViewEntity(projectMaster.projectInfo);
        //                    dbContext.ProjectInfoes.Add(dbProjectInfo);
        //                }
        //                dbContext.SaveChanges();

        //                projectId = dbProjectInfo.pro_ProjectId;
        //                int projectCategoryId = dbProjectInfo.pro_Category != null ? (int)dbProjectInfo.pro_Category : 0;

        //                if (projectId > 0)
        //                {
        //                    var wc = SaveProjectWorkCodeDetails(projectMaster.pro_Tran_WorkCode, projectId);
        //                    var sw = SaveProjectScopeOfWorkDetails(projectMaster.pro_Tran_ScopeOfWork, projectId);
        //                    var nit = SaveProjectNITRateDetails(projectMaster.pro_Tran_NIT, projectId);
        //                    var cont = SaveProjectContractorDetails(projectMaster.pro_Tran_Project, projectId);
        //                    var ProImage = SaveProjectImages(projectMaster.projectImageVM, projectId);
        //                    if (projectCategoryId > 0)
        //                    {
        //                        SaveProjectSubCategory(projectMaster.projectInfo.pro_SubCategoryList, projectId, projectCategoryId);
        //                    }
        //                    dbContext.SaveChanges();
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //    return projectId;
        //}
        #endregion Old Code before 09 November 2018. 

        public List<NST.Noida.ERP.PMS.Models.AdminModel.UmUserDepartmentTran> GetUserDepartmentList(int loginId)
        {
            //using (var dbContext = new NoidaMigrationEntities())
            //{
            //    var deptList = (from dept in dbContext.UmUserDepartmentTrans
            //                    where dept.UserRefId == loginId && dept.Status == true
            //                    select new NST.Noida.ERP.PMS.Models.AdminModel.UmUserDepartmentTran
            //                    {
            //                        Id=dept.Id,
            //                        UserRefId=dept.UserRefId,
            //                        DepartmentId=dept.DepartmentId,
            //                        Status=dept.Status
            //                    }).ToList();
            //    return deptList;
            //}

            using (var dbContext = new NoidaPMSEntities())
            {
                var _DepartmentList = dbContext.USP_UserDepartmentList(loginId, null, null, null, null).ToList();
                //var departmentList = MapperService.AutoMapperGenericsHelper<USP_UserDepartmentList_Result, USP_UserDepartmentListVM>.ConvertToListViewEntity(_DepartmentList);
                var departmentList = (from usr in _DepartmentList
                                      select new NST.Noida.ERP.PMS.Models.AdminModel.UmUserDepartmentTran
                                      {
                                          Id = usr.UserRefId,
                                          UserRefId = usr.UserRefId,
                                          DepartmentId = usr.DepartmentId,
                                          Status = usr.IsActive
                                      }).ToList();
                return departmentList;
            }
        }


        public List<ProjectInfoVM> GetAllProjects()
        {
            var allProject = new List<ProjectInfoVM>();
            try
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    allProject = (from pi in dbContext.ProjectInfoes
                                  join vwProjSector in dbContext.Sector_deatil_withprojectid on pi.pro_ProjectId equals vwProjSector.pro_projectid
                                  select new ProjectInfoVM
                                  {
                                      pro_ProjectId = pi.pro_ProjectId,
                                      pro_ParentProjectId = pi.pro_ParentProjectId,
                                      pro_Name = pi.pro_Name,
                                      pro_StartDate = pi.pro_StartDate,
                                      pro_EndDate = pi.pro_EndDate,
                                      //pro_StackholderName = dbContext.MasterDataConfig_PMS.FirstOrDefault(con => con.config_Id == pi.ProjectDriven).config_MasterDataValue,
                                      pro_ContractorCode = pi.pro_ContractorCode,
                                      //pro_ContractorName = dbContext.Contractors.FirstOrDefault(con => con.con_ContractorId == pi.pro_ContractorCode).con_Name,
                                      pro_ContractorName = (from c in dbContext.PartyMasters join trns in dbContext.pro_Tran_Project on c.PartyId equals trns.TranPro_con_ContractorId where trns.TranPro_pro_ProjectId == pi.pro_ProjectId select c.PartyName).FirstOrDefault(), //dbContext.Contractors.FirstOrDefault(con => con.con_ContractorId == pi.pro_ContractorCode).con_Name,
                                      Is_Draft = pi.Is_Draft,
                                      mileStoneExists = (dbContext.ProjectMileStones.FirstOrDefault(con => con.mil_pro_ProjectId == pi.pro_ProjectId) == null) ? 0 : 1,
                                      pro_status = pi.pro_status,
                                      pro_Status_Name = pi.pro_status == PMSConstant.STATUS_ACTIVE_ID ? PMSConstant.STATUS_ACTIVE : (pi.pro_status == PMSConstant.STATUS_MONITORED_ID ? PMSConstant.STATUS_MONITORED : ((pi.pro_status == PMSConstant.STATUS_CLOSED_ID && pi.ApprovedFlag != null) ? PMSConstant.STATUS_CLOSED : PMSConstant.STATUS_ACTIVE)),
                                      //is_Draft_Name = pi.Is_Draft == true ? StatusType.s_draft : string.Empty
                                      pro_IsActive = (dbContext.pro_ApprovedLogHistory.Where(x => x.pro_ProjectId == pi.pro_ProjectId && x.Status == PMSConstant.STATUS_APPROVED_ID).ToList().Count > 0) ? 1 : 0,
                                      is_Draft_Name = pi.Is_Draft == true ? PMSConstant.STATUS_DRAFT : (pi.ApprovedFlag == true ? "Approved" : (pi.ApprovedFlag == false ? "Rejected" : "Waiting for Approval")),
                                      ApprovedFlag = pi.ApprovedFlag,
                                      pro_AddedBy = pi.pro_AddedBy,
                                      ApprovedBy = pi.ApprovedBy,
                                      pro_Department = pi.EngineeringDepartment,
                                      Work_circle_name = vwProjSector.SectorName,
                                      //dep_Name = pi.EngineeringDepartment > 0 ? dbContext.MasterDataConfig_PMS.Where(x => x.config_Id == pi.EngineeringDepartment).Select(x => x.config_MasterDataValue).FirstOrDefault() : string.Empty,
                                      IsVillage = pi.pro_Is_Village == true ? "Yes" : "No",
                                      WorkCircleName = dbContext.DivisionMasters.Where(x => x.DivisionId == pi.CircleCodeUID).Select(c => c.DivisionName).FirstOrDefault()
                                  }).ToList();
                }
                return allProject;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #region Code to get constractor details from contractor table - have to delete noww
        //public ProjectInfoVM GetProjectDetailsByProjectId(int projectId)
        //{
        //    generalAccessor = new GeneralAccessor();
        //    var projDetailsVM = new ProjectInfoVM();
        //    try
        //    {
        //        using (var dbContext = new NoidaPMSEntities())
        //        {
        //            projDetailsVM = (from pi in dbContext.ProjectInfoes
        //                             join di in dbContext.Contractors on pi.pro_ContractorCode equals di.con_ContractorId into pd
        //                             from yi in pd.DefaultIfEmpty()

        //                             join md in dbContext.MasterDataConfig_PMS on pi.EngineeringDepartment equals md.config_Id into pm
        //                             from xi in pm.DefaultIfEmpty()

        //                             join po in dbContext.pro_Tran_Project on pi.pro_ProjectId equals po.TranPro_pro_ProjectId into pt
        //                             from zi in pt.DefaultIfEmpty()
        //                             where pi.pro_ProjectId == projectId
        //                             select new ProjectInfoVM
        //                             {
        //                                 pro_StackholderName = xi.config_MasterDataValue,
        //                                 pro_EstimatedCost = pi.pro_EstimatedCost,
        //                                 pro_TenderDate = pi.pro_TenderDate,
        //                                 TranPro_ContractorBondAmount = zi.TranPro_ContractorBondAmount,
        //                                 pro_StartDate = pi.pro_StartDate,
        //                                 pro_EndDate = pi.pro_EndDate,
        //                                 pro_Job = pi.pro_Job,
        //                                 pro_ProjectId = pi.pro_ProjectId,
        //                                 pro_Name = pi.pro_Name,
        //                                 pro_ContractorName = (pi.pro_ContractorCode != null) ? yi.con_Name + " (" + yi.con_GSTNo + ")" : null,
        //                                 cbNumber = zi.TranPro_CBNumber,
        //                                 pro_status = pi.pro_status,
        //                                 pro_VariationAmount_tran = zi.TranPro_Variance,
        //                                 pro_VariationAmount = pi.pro_VariationAmount,
        //                                 pro_ClosureDate = pi.pro_ClosureDate,
        //                                 pro_ClosureAmount = pi.pro_ClosureAmount,
        //                                 pro_Remarks = pi.pro_Remarks,
        //                                 pro_SpecialProject = pi.pro_SpecialProject,
        //                                 Address = pi.Address,
        //                                 pro_Is_Village = pi.pro_Is_Village
        //                                 ,
        //                                 WorkCodeId = (int)pi.WorkCodeId
        //                                 //pro_VariationAmount_info = pi.pro_VariationAmount.ToString() == null ?  zi.TranPro_Variance : pi.pro_VariationAmount.ToString()
        //                             }).FirstOrDefault();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //    return projDetailsVM;
        //}
        #endregion
        public ProjectInfoVM GetProjectDetailsByProjectId(int projectId)
        {
            generalAccessor = new GeneralAccessor();
            var projDetailsVM = new ProjectInfoVM();
            try
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    projDetailsVM = (from pi in dbContext.vwProjectInfoes
                                     join di in dbContext.PartyMasters on pi.pro_ContractorCode equals di.PartyId into pd
                                     from yi in pd.DefaultIfEmpty()

                                     //join md in dbContext.MasterDataConfig_PMS on pi.EngineeringDepartment equals md.config_Id into pm
                                     //from xi in pm.DefaultIfEmpty()

                                     join po in dbContext.pro_Tran_Project on pi.pro_ProjectId equals po.TranPro_pro_ProjectId into pt
                                     from zi in pt.DefaultIfEmpty()
                                     where pi.pro_ProjectId == projectId
                                     select new ProjectInfoVM
                                     {
                                         //pro_StackholderName = xi.config_MasterDataValue,
                                         pro_EstimatedCost = pi.pro_EstimatedCost,
                                         pro_TenderDate = pi.pro_TenderDate,
                                         TranPro_ContractorBondAmount = zi.TranPro_ContractorBondAmount,
                                         pro_StartDate = pi.pro_StartDate,
                                         pro_EndDate = pi.pro_EndDate,
                                         pro_Job = pi.pro_Job,
                                         pro_ProjectId = pi.pro_ProjectId,
                                         pro_Name = pi.pro_Name,
                                         pro_ContractorName = (pi.pro_ContractorCode != null) ? (yi.PartyName + (string.IsNullOrEmpty(yi.GSTNo) ? "" : " (" + yi.GSTNo + ")")) : null,
                                         cbNumber = zi.TranPro_CBNumber,
                                         pro_status = pi.pro_status,
                                         pro_VariationAmount_tran = zi.TranPro_Variance,
                                         pro_VariationAmount = pi.pro_VariationAmount,
                                         pro_ClosureDate = pi.pro_ClosureDate,
                                         Bond_ClosureDate = dbContext.ProjectInfoes.FirstOrDefault(m => m.pro_ProjectId == pi.pro_ProjectId).Bond_ClosureDate,
                                         pro_ClosureAmount = pi.pro_ClosureAmount,
                                         pro_Remarks = pi.pro_Remarks,
                                         pro_SpecialProject = pi.pro_SpecialProject,
                                         Address = pi.Address,
                                         pro_Is_Village = pi.pro_Is_Village,
                                         WorkCodeId = (int)pi.WorkCodeId,
                                         pro_Closure_ActualCompletionDate = pi.pro_Closure_ActualCompletionDate,
                                         pro_Closure_PanaltyTimeExtention = pi.pro_Closure_PanaltyTimeExtention,
                                         pro_Closure_DefaultMemo = pi.pro_Closure_DefaultMemo,
                                         pro_Closure_AnyOtherRecovery = pi.pro_Closure_AnyOtherRecovery,
                                         pro_Closure_JuniorManager = pi.pro_Closure_JuniorManager,
                                         pro_Closure_Manager = pi.pro_Closure_Manager,
                                         pro_Closure_SeniorManager = pi.pro_Closure_SeniorManager,
                                         pro_Closure_SecurityWithHeldAmount = pi.pro_Closure_SecurityWithHeldAmount,
                                         pro_EstimatedCostNegotiated = pi.pro_EstimatedCostNegotiated,
                                         pro_BudgetAmount = pi.BudgetAmount,
                                         pro_PaidAmount = pi.PaidAmount
                                     }).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return projDetailsVM;
        }

        public int GetViewAllProjectDetailsByProjectIde_Enabled(int projectId)
        {
            int resultcount = 0;

            using (var dbContext = new NoidaPMSEntities())
            {
                var projects = dbContext.ProjectInfoes.Where(x => x.pro_ProjectId == projectId).FirstOrDefault();
                var workcodes = dbContext.pro_Tran_WorkCode.Where(x => x.TranWork_pro_ProjectId == projectId).FirstOrDefault();
                var contractors = dbContext.pro_Tran_Project.Where(x => x.TranPro_pro_ProjectId == projectId).FirstOrDefault();

                if (projects != null)
                {

                    if (projects.pro_ProjectId != null || projects.pro_ProjectId != 0) //Project Details
                    {
                        resultcount = 1;
                    }

                    if (projects.ProjectErName != null || projects.ProjectAsstErName != null || projects.ProjectJuniorErName != null) // project Team
                    {
                        resultcount = resultcount + 1;
                    }
                    else
                    {
                        resultcount = resultcount + 1;
                    }

                    if (projects.pro_Nit_Amount != null || projects.pro_Nit_Approval_Date != null || projects.pro_Justification_Amount != null) // NIT Rates
                    {
                        resultcount = resultcount + 1;
                    }
                    else
                    {
                        resultcount = resultcount + 1;
                    }

                    if (workcodes != null) // WorkCode
                    {
                        resultcount = resultcount + 1;
                    }
                    else { resultcount = resultcount + 1; }// new for optional

                    if (contractors != null) // Contractor
                    {
                        resultcount = resultcount + 1;
                    }
                }

            }
            return resultcount;
        }

        public List<ApprovedRejectCommentVM> ApproveRejectComments(int projectId)
        {
            List<ApprovedRejectCommentVM> lst = new List<ApprovedRejectCommentVM>();
            using (var dbContext = new NoidaPMSEntities())
            {
                if (projectId > 0)
                {
                    //var details = dbContext.pro_ApprovedLogHistory.Where(x => x.pro_ProjectId == projectId && x.TabMenuId == TabMenuId && x.Remark != null && (x.Status == ApproveStatusHistory.Approved || x.Status == ApproveStatusHistory.Rejected)).ToList();
                    var details = dbContext.pro_ApprovedLogHistory.Where(x => x.pro_ProjectId == projectId && x.Remark != null && x.Remark != "" && (x.Status == PMSConstant.STATUS_APPROVED_ID || x.Status == PMSConstant.STATUS_REJECTED_ID)).ToList();
                    //var details = dbContext.pro_ApprovedLogHistory.Where(x => x.Remark != null && (x.Status == ApproveStatusHistory.Approved || x.Status == ApproveStatusHistory.Rejected)).ToList();

                    if (details != null)
                    {
                        foreach (var x in details)
                        {
                            var comments = new ApprovedRejectCommentVM();
                            comments.ApproveLog_Id = x.ApproveLog_Id;
                            comments.pro_ProjectId = x.pro_ProjectId;
                            comments.ApprovedBy = x.ApprovedBy;
                            comments.ApproveDate = x.ApproveDate;
                            comments.ApprovedFlag = x.Status;
                            comments.Remark = x.Remark;
                            comments.TabMenuId = x.TabMenuId;
                            lst.Add(comments);
                        }
                    }
                }
            }
            return lst;
        }
        public ProjectMaster GetAllProjectDetailsByProjectId(int projectId)
        {
            var ProjectMaster = new ProjectMaster();
            try
            {
                using (var dbContext = new NoidaPMSEntities())
                {


                    //ProjectInfo dbProjectInfo = dbContext.ProjectInfoes.FirstOrDefault(p => p.pro_ProjectId == projectId);
                    //ProjectMaster.projectInfo = MapperService.AutoMapperGenericsHelper<ProjectInfo, ProjectInfoVM>.ConvertToSingleViewEntity(dbProjectInfo);
                    ProjectInfoVM vm = new ProjectInfoVM();

                    var historyVariation = dbContext.pro_ApprovedLogHistory.Where(x => x.pro_ProjectId == projectId && x.TabMenuId == Common.Constants.MenuMaster.TentativeVariation).OrderByDescending(x => x.ApproveLog_Id).FirstOrDefault();
                    var historyClosure = dbContext.pro_ApprovedLogHistory.Where(x => x.pro_ProjectId == projectId && x.TabMenuId == Common.Constants.MenuMaster.ProjectClosure).OrderByDescending(x => x.ApproveLog_Id).FirstOrDefault();

                    ProjectMaster.projectInfo = (from x in dbContext.ProjectInfoes
                                                 join d in dbContext.DepartmentMasters on x.pro_Department equals d.DepartmentId into pd
                                                 from y in pd.DefaultIfEmpty()

                                                 //join m in dbContext.MasterDataConfig_PMS on x.ProjectDriven equals m.config_Id into pm
                                                 //from x1 in pm.DefaultIfEmpty()

                                                 //join eng in dbContext.MasterDataConfig_PMS on x.EngineeringDepartment equals eng.config_Id into engm
                                                 //from e in engm.DefaultIfEmpty()

                                                 where x.pro_ProjectId == projectId
                                                 select new ProjectInfoVM()
                                                 {
                                                     WorkCodeId = (int)x.WorkCodeId,
                                                     pro_ProjectId = x.pro_ProjectId,
                                                     pro_Name = x.pro_Name,
                                                     pro_Desc = x.pro_Desc,
                                                     pro_Job = x.pro_Job,
                                                     pro_Duration = x.pro_Duration,
                                                     pro_StartDate = x.pro_StartDate,
                                                     pro_EndDate = x.pro_EndDate,
                                                     pro_ApprovalDate = x.pro_ApprovalDate,

                                                     pro_TenderDate = x.pro_TenderDate,
                                                     pro_EstimatedCost = x.pro_EstimatedCost,
                                                     pro_ContractorCode = x.pro_ContractorCode,
                                                     pro_SytemCreatedDate = x.pro_SytemCreatedDate,
                                                     pro_LastModifiedDate = x.pro_LastModifiedDate,
                                                     pro_AddedBy = x.pro_AddedBy,
                                                     pro_UpdatedBy = x.pro_UpdatedBy,
                                                     pro_IsActive = x.pro_IsActive,
                                                     pro_Stackholder = x.pro_Stackholder,
                                                     pro_Department = x.pro_Department,
                                                     pro_Remarks = x.pro_Remarks,
                                                     pro_VariationAmount = x.pro_VariationAmount,
                                                     pro_CBAmount = x.pro_CBAmount,
                                                     pro_ClosureDate = x.pro_ClosureDate,
                                                     Bond_ClosureDate = x.Bond_ClosureDate,
                                                     pro_ClosureAmount = x.pro_ClosureAmount,
                                                     pro_status = x.pro_status,
                                                     pro_Type = x.pro_Type,
                                                     pro_Category = x.pro_Category,
                                                     pro_SubCategory = x.pro_SubCategory,
                                                     EngineeringDepartment = x.EngineeringDepartment,
                                                     pro_VillageName = x.pro_VillageName,
                                                     pro_FinancialYear = x.pro_FinancialYear,
                                                     ProjectEr = x.ProjectEr,
                                                     ProjectAsstEr = x.ProjectAsstEr,
                                                     ProjectJuniorEr = x.ProjectJuniorEr,

                                                     //ProjectEr = x.ProjectEr,
                                                     //ProjectAsstEr = x.ProjectAsstEr,
                                                     //ProjectJuniorEr = x.ProjectJuniorEr,

                                                     pro_Closure_ActualCompletionDate = x.pro_Closure_ActualCompletionDate,
                                                     pro_Closure_PanaltyTimeExtention = x.pro_Closure_PanaltyTimeExtention,
                                                     pro_Closure_DefaultMemo = x.pro_Closure_DefaultMemo,
                                                     pro_Closure_AnyOtherRecovery = x.pro_Closure_AnyOtherRecovery,
                                                     pro_Closure_JuniorManager = x.pro_Closure_JuniorManager,
                                                     pro_Closure_Manager = x.pro_Closure_Manager,
                                                     pro_Closure_SeniorManager = x.pro_Closure_SeniorManager,
                                                     pro_Closure_SecurityWithHeldAmount = x.pro_Closure_SecurityWithHeldAmount,
                                                     ProjectCME = x.ProjectCME,
                                                     ProjectDriven = x.ProjectDriven,
                                                     Is_Draft = x.Is_Draft,
                                                     pro_ParentProjectId = x.pro_ParentProjectId,
                                                     dep_Name = y.DepartmentName,
                                                     //ProjectDriven_Name = x1.config_MasterDataValue,
                                                     pro_DetailedProjectReportPath = x.pro_DetailedProjectReportPath,
                                                     mileStoneExists = (dbContext.ProjectMileStones.FirstOrDefault(con => con.mil_pro_ProjectId == projectId) == null) ? 0 : 1,
                                                     pro_Is_Village = x.pro_Is_Village,
                                                     pro_Village_Sector_Id = x.pro_Village_Sector_Id,
                                                     pro_Variation_Approval_Date = x.pro_Variation_Approval_Date,
                                                     //pro_Variation_Approved_By = x.pro_Variation_Approved_By,
                                                     pro_Variation_Approved_By = x.ApprovedBy.ToString(),
                                                     pro_Extended_Date_Completion = x.pro_Extended_Date_Completion,
                                                     pro_Variation_Initiation_Date = x.pro_Variation_Initiation_Date,
                                                     //EngineeringDepartmentName = e.config_MasterDataValue,
                                                     pro_Sanction_Estimation_Date = x.pro_Sanction_Estimation_Date,
                                                     pro_Tender_Below_Justification_Amount = x.pro_Tender_Below_Justification_Amount,
                                                     pro_Revised_Contractor_Bond_Amount = x.pro_Revised_Contractor_Bond_Amount,
                                                     pro_Nit_Amount = x.pro_Nit_Amount,

                                                     BOQAmount = x.BOQAmount,
                                                     CessRate = x.CessRate == null ? 0 : x.CessRate,
                                                     pro_JustificationRate = x.pro_JustificationRate,
                                                     pro_Justification_BelowAbove = x.pro_Tender_Below_Justification_Amount,
                                                     pro_Nit_BelowAbove = x.pro_Tender_Below_Nit_Amount,
                                                     pro_VendorName = x.pro_VendorName,
                                                     pro_Nit_Rate = x.pro_Nit_Rate,

                                                     pro_Nit_Approval_Date = x.pro_Nit_Approval_Date,
                                                     pro_Justification_Amount = x.pro_Justification_Amount == null ? 0 : x.pro_Justification_Amount,
                                                     pro_Tentative = x.pro_Tentative,
                                                     pro_SpecialProject = x.pro_SpecialProject,
                                                     pro_Tender_Below_Nit_Amount = x.pro_Tender_Below_Nit_Amount,
                                                     Address = x.Address,

                                                     ApprovedBy = (int)x.ApprovedBy,
                                                     ApproveDate = x.ApproveDate,
                                                     ApprovedFlag = (bool)x.ApprovedFlag,
                                                     Remark = x.Remark,
                                                     CircleCodeUID = x.CircleCodeUID,

                                                     pro_EstimatedCostNegotiated = x.pro_EstimatedCostNegotiated,
                                                     pro_Work_Awarded_Through = x.pro_Work_Awarded_Through

                                                     //ApprovedByVariation = historyVariation!=null?(historyVariation.ApprovedBy.ToString() == null ? 0 : historyVariation.ApprovedBy):0,
                                                     //ApproveDateVariation = historyVariation != null ? (historyVariation.ApproveDate.ToString() == null ? null : historyVariation.ApproveDate) : null,
                                                     //ApprovedFlagVariation = historyVariation != null ? (historyVariation.Status.ToString() == null ? 0 : historyVariation.Status) : 0,

                                                     //ApprovedByClosure = historyClosure != null ? (historyClosure.ApprovedBy.ToString() == null ? 0 : historyClosure.ApprovedBy):0,
                                                     //ApproveDateClosure = historyClosure != null ? (historyClosure.ApproveDate.ToString() == null ? null : historyClosure.ApproveDate) : null,
                                                     //ApprovedFlagClosure = historyClosure != null ? (historyClosure.Status.ToString() == null ? 0 : historyClosure.Status) : 0

                                                 }).FirstOrDefault();

                    //var historyNegotation = dbContext.pro_ApprovedLogHistory.Where(x => x.pro_ProjectId == projectId && x.TabMenuId == Common.Constants.MenuMaster.NegotiationRate).OrderByDescending(x => x.CreatedDate).FirstOrDefault();
                    //if (historyNegotation !=null)
                    //{ 
                    //ProjectMaster.projectInfo.ApprovedByNegotation = historyNegotation.ApprovedBy.ToString() == null ? 0 : historyNegotation.ApprovedBy;
                    //ProjectMaster.projectInfo.ApproveDateNegotation = historyNegotation.ApproveDate.ToString() == null ? null : historyNegotation.ApproveDate;
                    //ProjectMaster.projectInfo.ApprovedFlagNegotation = historyNegotation.Status.ToString() == null ? null : historyNegotation.Status;
                    //}
                    if (historyVariation != null)
                    {

                        ProjectMaster.projectInfo.ApprovedByVariation = historyVariation != null ? (historyVariation.ApprovedBy.ToString() == null ? 0 : historyVariation.ApprovedBy) : 0;
                        ProjectMaster.projectInfo.ApproveDateVariation = historyVariation != null ? (historyVariation.ApproveDate.ToString() == null ? null : historyVariation.ApproveDate) : null;
                        ProjectMaster.projectInfo.ApprovedFlagVariation = historyVariation != null ? (historyVariation.Status.ToString() == null ? 0 : historyVariation.Status) : 0;


                    }
                    if (historyClosure != null)
                    {
                        ProjectMaster.projectInfo.ApprovedByClosure = historyClosure != null ? (historyClosure.ApprovedBy.ToString() == null ? 0 : historyClosure.ApprovedBy) : 0;
                        ProjectMaster.projectInfo.ApproveDateClosure = historyClosure != null ? (historyClosure.ApproveDate.ToString() == null ? null : historyClosure.ApproveDate) : null;
                        ProjectMaster.projectInfo.ApprovedFlagClosure = historyClosure != null ? (historyClosure.Status.ToString() == null ? 0 : historyClosure.Status) : 0;
                    }
                    List<pro_Tran_WorkCode> wcList = dbContext.pro_Tran_WorkCode.Where(p => p.TranWork_pro_ProjectId == projectId).ToList();
                    ProjectMaster.pro_Tran_WorkCode = MapperService.AutoMapperGenericsHelper<pro_Tran_WorkCode, pro_Tran_WorkCodeVM>.ConvertToListViewEntity(wcList);

                    ProjectMaster.projTeamDetailsVM = (from x in dbContext.ProjectInfoes

                                                           //comment by keshav on 22 jan 2019.. Since we are not getting details from masterdataconfigs file
                                                           //join eng in dbContext.MasterDataConfigs on x.EngineeringDepartment equals eng.config_Id into engm
                                                           //from e in engm.DefaultIfEmpty()

                                                       where x.pro_ProjectId == projectId
                                                       select new ProjectInfo_TeamVM
                                                       {
                                                           pro_ProjectId = x.pro_ProjectId,
                                                           ProjectEr = x.ProjectEr,
                                                           ProjectAsstEr = x.ProjectAsstEr,
                                                           ProjectJuniorEr = x.ProjectJuniorEr,
                                                           ProjectErName = x.ProjectErName,
                                                           ProjectAsstErName = x.ProjectAsstErName,
                                                           ProjectJuniorErName = x.ProjectJuniorErName,



                                                           NITApproveCommitteeFirstMember = x.NITApproveCommitteeFirstMember,
                                                           NITApproveCommitteeSecondMember = x.NITApproveCommitteeSecondMember,
                                                           NITApproveCommitteeThirdMember = x.NITApproveCommitteeThirdMember,
                                                           NITApproveCommitteeFourthMember = x.NITApproveCommitteeFourthMember,
                                                           NITApproveCommitteeFifthMember = x.NITApproveCommitteeFifthMember

                                                       }).FirstOrDefault();

                    //List<pro_Tran_ScopeOfWork> swList = dbContext.pro_Tran_ScopeOfWork.Where(p => p.TranScop_pro_ProjectId == projectId).ToList();
                    //ProjectMaster.pro_Tran_ScopeOfWork = MapperService.AutoMapperGenericsHelper<pro_Tran_ScopeOfWork, pro_Tran_ScopeOfWorkVM>.ConvertToListViewEntity(swList);

                    //List<pro_Tran_NIT> nitList = dbContext.pro_Tran_NIT.Where(p => p.TranNit_pro_ProjectId == projectId).ToList();
                    ////ProjectMaster.pro_Tran_NIT = MapperService.AutoMapperGenericsHelper<pro_Tran_NIT, pro_Tran_NITVM>.ConvertToListViewEntity(nitList);
                    //ProjectMaster.pro_Tran_NIT = (from ni in nitList
                    //                              select new pro_Tran_NITVM
                    //                              {
                    //                                  TranNit_ItemCode = ni.TranNit_ItemCode,
                    //                                  TranNit_Description = ni.TranNit_Description,
                    //                                  TranNit_Units = ni.TranNit_Units,
                    //                                  TranNit_Quantity = ni.TranNit_Quantity,
                    //                                  TranNit_Amount = ni.TranNit_Amount,
                    //                                  TranNit_Grandtotal = ni.TranNit_Grandtotal,
                    //                                  SlNo = ni.TranNit_Id,
                    //                                  Nit_IsDone = true
                    //                              }).ToList();

                    pro_Tran_Project Tran_Project = dbContext.pro_Tran_Project.FirstOrDefault(p => p.TranPro_pro_ProjectId == projectId);
                    if (Tran_Project != null)
                        ProjectMaster.pro_Tran_Project = MapperService.AutoMapperGenericsHelper<pro_Tran_Project, pro_Tran_ProjectVM>.ConvertToSingleViewEntity(Tran_Project);

                    List<ProjectImages_PMS> projectImage = dbContext.ProjectImages_PMS.Where(p => p.proImage_ProjectId == projectId).ToList();
                    ProjectMaster.projectImageVM = MapperService.AutoMapperGenericsHelper<ProjectImages_PMS, ProjectImageVM>.ConvertToListViewEntity(projectImage);

                    //List<ProjectSubCategory> sCList = dbContext.ProjectSubCategories.Where(p => p.ProjectSubCategory_ProjectId == projectId).ToList();
                    //ProjectMaster.projectSubCategoryVM = MapperService.AutoMapperGenericsHelper<ProjectSubCategory, ProjectSubCategoryVM>.ConvertToListViewEntity(sCList);

                    //ProjectMaster.projectInfo.pro_SubCategoryList = ProjectMaster.projectSubCategoryVM.Select(m => (int)m.ProjectSubCategory_Id).ToList();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ProjectMaster;

        }

        public ProjectInfoVM GetDataForButtonsByProjectId(int projectId)
        {
            var ProjectMaster = new ProjectInfoVM();
            try
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    ProjectInfoVM vm = new ProjectInfoVM();
                    ProjectMaster = (from x in dbContext.ProjectInfoes
                                     where x.pro_ProjectId == projectId
                                     select new ProjectInfoVM()
                                     {
                                         pro_ProjectId = x.pro_ProjectId,
                                         pro_AddedBy = x.pro_AddedBy,
                                         pro_UpdatedBy = x.pro_UpdatedBy,
                                         Is_Draft = x.Is_Draft,
                                         ApprovedBy = (int)x.ApprovedBy,
                                         ApproveDate = x.ApproveDate,
                                         ApprovedFlag = (bool)x.ApprovedFlag,
                                         Remark = x.Remark
                                     }).FirstOrDefault();





                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ProjectMaster;
        }

        public ProjectMaster GetViewAllProjectDetailsByProjectId(int projectId)
        {
            var ProjectMaster = new ProjectMaster();
            GeneralAccessor generalAccessor = new GeneralAccessor();
            var user = generalAccessor.GetPIMSUsers();


            try
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    ProjectInfoVM vm = new ProjectInfoVM();
                    ProjectMaster.projectInfo = (from project in dbContext.ProjectInfoes
                                                 join dept in dbContext.DepartmentMasters on project.pro_Department equals dept.DepartmentId into projdept
                                                 from departments in projdept.DefaultIfEmpty()

                                                 //join m in dbContext.MasterDataConfig_PMS on project.ProjectDriven equals m.config_Id into pm
                                                 //from x1 in pm.DefaultIfEmpty()

                                                 //join eng in dbContext.MasterDataConfig_PMS on project.EngineeringDepartment equals eng.config_Id into engm
                                                 //from e in engm.DefaultIfEmpty()

                                                 //join ab in dbContext.MasterDataConfig_PMS on project.pro_Variation_Approved_By equals ab.config_Id.ToString() into abm
                                                 //from a in abm.DefaultIfEmpty()

                                                 join wc in dbContext.DivisionMasters on project.CircleCodeUID equals wc.DivisionId into _lwc
                                                 from lwc in _lwc.DefaultIfEmpty()

                                                 join wcode in dbContext.WorkCodes on project.WorkCodeId equals wcode.WorkId into _lwcode
                                                 from lwcode in _lwcode.DefaultIfEmpty()

                                                 where project.pro_ProjectId == projectId
                                                 select new ProjectInfoVM()
                                                 {
                                                     WorkCode = lwcode.WorkCodeId,
                                                     Address = project.Address,
                                                     WorkCircleCode = lwc.DivisionName,
                                                     pro_ProjectId = project.pro_ProjectId,
                                                     pro_Name = project.pro_Name,
                                                     pro_Desc = project.pro_Desc,
                                                     pro_Job = project.pro_Job,
                                                     pro_Duration = project.pro_Duration,
                                                     pro_StartDate = project.pro_StartDate,
                                                     pro_EndDate = project.pro_EndDate,
                                                     pro_ApprovalDate = project.pro_ApprovalDate,
                                                     pro_TenderDate = project.pro_TenderDate,
                                                     //pro_EstimatedCost = project.pro_EstimatedCost,
                                                     pro_ContractorCode = project.pro_ContractorCode,
                                                     pro_SytemCreatedDate = project.pro_SytemCreatedDate,
                                                     pro_LastModifiedDate = project.pro_LastModifiedDate,
                                                     pro_AddedBy = project.pro_AddedBy,
                                                     pro_UpdatedBy = project.pro_UpdatedBy,
                                                     pro_IsActive = project.pro_IsActive,
                                                     pro_Stackholder = project.pro_Stackholder,
                                                     pro_Department = project.pro_Department,
                                                     pro_Remarks = project.pro_Remarks,
                                                     pro_VariationAmount = project.pro_VariationAmount,
                                                     pro_CBAmount = project.pro_CBAmount,
                                                     pro_ClosureDate = project.pro_ClosureDate,
                                                     Bond_ClosureDate = project.Bond_ClosureDate,
                                                     pro_ClosureAmount = project.pro_ClosureAmount,
                                                     pro_status = project.pro_status,
                                                     pro_Type = project.pro_Type,
                                                     pro_Category = project.pro_Category,
                                                     pro_SubCategory = project.pro_SubCategory,
                                                     EngineeringDepartment = project.EngineeringDepartment,
                                                     pro_VillageName = project.pro_VillageName,
                                                     pro_FinancialYear = project.pro_FinancialYear,
                                                     ProjectErName = project.ProjectErName,
                                                     ProjectAsstErName = project.ProjectAsstErName,
                                                     ProjectJuniorErName = project.ProjectJuniorErName,

                                                     NITApproveCommitteeFirstMember = project.NITApproveCommitteeFirstMember,
                                                     NITApproveCommitteeSecondMember = project.NITApproveCommitteeSecondMember,
                                                     NITApproveCommitteeThirdMember = project.NITApproveCommitteeThirdMember,
                                                     NITApproveCommitteeFourthMember = project.NITApproveCommitteeFourthMember,
                                                     NITApproveCommitteeFifthMember = project.NITApproveCommitteeFifthMember,
                                                     
                                                     pro_Closure_ActualCompletionDate = project.pro_Closure_ActualCompletionDate,
                                                     pro_Closure_PanaltyTimeExtention = project.pro_Closure_PanaltyTimeExtention,
                                                     pro_Closure_DefaultMemo = project.pro_Closure_DefaultMemo,
                                                     pro_Closure_AnyOtherRecovery = project.pro_Closure_AnyOtherRecovery,
                                                     pro_Closure_JuniorManager = project.pro_Closure_JuniorManager,
                                                     pro_Closure_Manager = project.pro_Closure_Manager,
                                                     pro_Closure_SeniorManager = project.pro_Closure_SeniorManager,
                                                     pro_Closure_SecurityWithHeldAmount = project.pro_Closure_SecurityWithHeldAmount,
                                                     
                                                     ProjectCME = project.ProjectCME,
                                                     ProjectDriven = project.ProjectDriven,
                                                     Is_Draft = project.Is_Draft,
                                                     pro_ParentProjectId = project.pro_ParentProjectId,
                                                     dep_Name = departments.DepartmentName,
                                                     //ProjectDriven_Name = x1.config_MasterDataValue,
                                                     pro_DetailedProjectReportPath = project.pro_DetailedProjectReportPath,
                                                     // pro_DetailedProjectReportPath = project.,
                                                     mileStoneExists = (dbContext.ProjectMileStones.FirstOrDefault(con => con.mil_pro_ProjectId == projectId) == null) ? 0 : 1,
                                                     pro_Is_Village = project.pro_Is_Village,
                                                     pro_Village_Sector_Id = project.pro_Village_Sector_Id,
                                                     pro_Variation_Approval_Date = project.pro_Variation_Approval_Date,
                                                     //pro_Variation_Approved_By = a.config_MasterDataValue,// project.pro_Variation_Approved_By,
                                                     //pro_Variation_Approved_By = project.ApprovedBy == 0 || project.ApprovedBy == null ? string.Empty : user.Where(x => x.UserRefId.ToString() == project.ApprovedBy.ToString()).Select(x => x.UserName).FirstOrDefault(),
                                                     pro_Variation_Approved_By = project.ApprovedBy.ToString(),

                                                     pro_Extended_Date_Completion = project.pro_Extended_Date_Completion,
                                                     pro_Variation_Initiation_Date = project.pro_Variation_Initiation_Date,
                                                     //EngineeringDepartmentName = e.config_MasterDataValue,
                                                     pro_Sanction_Estimation_Date = project.pro_Sanction_Estimation_Date,
                                                     //pro_Tender_Below_Justification_Amount = project.pro_Tender_Below_Justification_Amount,
                                                     pro_Revised_Contractor_Bond_Amount = project.pro_Revised_Contractor_Bond_Amount,
                                                     //pro_Nit_Amount = project.pro_Nit_Amount,
                                                     //pro_Nit_Approval_Date = project.pro_Nit_Approval_Date,
                                                     //pro_Justification_Amount = project.pro_Justification_Amount,
                                                     pro_Tentative = project.pro_Tentative,
                                                     pro_SpecialProject = project.pro_SpecialProject,
                                                     //pro_Tender_Below_Nit_Amount = project.pro_Tender_Below_Nit_Amount,
                                                     pro_Status_Name = project.pro_status == PMSConstant.STATUS_ACTIVE_ID ? PMSConstant.STATUS_ACTIVE : (project.pro_status == PMSConstant.STATUS_MONITORED_ID ? PMSConstant.STATUS_MONITORED : (project.pro_status == PMSConstant.STATUS_CLOSED_ID ? PMSConstant.STATUS_CLOSED : string.Empty)),

                                                     pro_EstimatedCost = project.pro_EstimatedCost,
                                                     pro_Tender_Below_Nit_Amount = project.pro_Tender_Below_Nit_Amount,
                                                     pro_Tender_Below_Justification_Amount = project.pro_Tender_Below_Justification_Amount,
                                                     pro_Nit_Amount = project.pro_Nit_Amount,
                                                     pro_Nit_Approval_Date = project.pro_Nit_Approval_Date,
                                                     pro_Justification_Amount = project.pro_Justification_Amount,
                                                     BOQAmount = project.BOQAmount,
                                                     CessRate = project.CessRate,
                                                     pro_JustificationRate = project.pro_JustificationRate,
                                                     pro_VendorName = project.pro_VendorName,
                                                     pro_Nit_Rate = project.pro_Nit_Rate,
                                                     pro_EstimatedCostNegotiated = project.pro_EstimatedCostNegotiated
                                                 }).FirstOrDefault();
                    int UserId = 0;
                    if (ProjectMaster.projectInfo.pro_Variation_Approved_By != "" && ProjectMaster.projectInfo.pro_Variation_Approved_By != null && ProjectMaster.projectInfo.pro_Variation_Approved_By != "0")
                    {
                        UserId = Convert.ToInt32(ProjectMaster.projectInfo.pro_Variation_Approved_By);
                        var vname = user.Where(x => x.UserRefId == UserId).Select(x => x.UserName).FirstOrDefault();
                        ProjectMaster.projectInfo.pro_Variation_Approved_By = vname;
                    }
                    List<pro_Tran_WorkCode> wcList = dbContext.pro_Tran_WorkCode.Where(p => p.TranWork_pro_ProjectId == projectId).ToList();
                    ProjectMaster.pro_Tran_WorkCode = MapperService.AutoMapperGenericsHelper<pro_Tran_WorkCode, pro_Tran_WorkCodeVM>.ConvertToListViewEntity(wcList);

                    //List<pro_Tran_ScopeOfWork> swList = dbContext.pro_Tran_ScopeOfWork.Where(p => p.TranScop_pro_ProjectId == projectId).ToList();
                    //ProjectMaster.pro_Tran_ScopeOfWork = MapperService.AutoMapperGenericsHelper<pro_Tran_ScopeOfWork, pro_Tran_ScopeOfWorkVM>.ConvertToListViewEntity(swList);

                    List<pro_Tran_NIT> nitList = dbContext.pro_Tran_NIT.Where(p => p.TranNit_pro_ProjectId == projectId).ToList();
                    ProjectMaster.pro_Tran_NIT = (from ni in nitList
                                                  select new pro_Tran_NITVM
                                                  {
                                                      TranNit_ItemCode = ni.TranNit_ItemCode,
                                                      TranNit_Description = ni.TranNit_Description,
                                                      TranNit_Units = ni.TranNit_Units,
                                                      TranNit_Quantity = ni.TranNit_Quantity,
                                                      TranNit_Amount = ni.TranNit_Amount,
                                                      TranNit_Grandtotal = ni.TranNit_Grandtotal,
                                                      SlNo = ni.TranNit_Id,
                                                      Nit_IsDone = true
                                                  }).ToList();


                    pro_Tran_Project Tran_Project = dbContext.pro_Tran_Project.FirstOrDefault(p => p.TranPro_pro_ProjectId == projectId);
                    if (Tran_Project != null)
                        ProjectMaster.pro_Tran_Project = MapperService.AutoMapperGenericsHelper<pro_Tran_Project, pro_Tran_ProjectVM>.ConvertToSingleViewEntity(Tran_Project);

                    List<ProjectImages_PMS> projectImage = dbContext.ProjectImages_PMS.Where(p => p.proImage_ProjectId == projectId).ToList();
                    ProjectMaster.projectImageVM = MapperService.AutoMapperGenericsHelper<ProjectImages_PMS, ProjectImageVM>.ConvertToListViewEntity(projectImage);

                    //List<ProjectSubCategory> sCList = dbContext.ProjectSubCategories.Where(p => p.ProjectSubCategory_ProjectId == projectId).ToList();
                    //ProjectMaster.projectSubCategoryVM = MapperService.AutoMapperGenericsHelper<ProjectSubCategory, ProjectSubCategoryVM>.ConvertToListViewEntity(sCList);
                    //ProjectMaster.projectInfo.pro_SubCategoryList = ProjectMaster.projectSubCategoryVM.Select(m => (int)m.ProjectSubCategory_Id).ToList();

                    generalAccessor = new GeneralAccessor();
                    var fetchedMilestones = projectMilestoneAccessor.FetchAllMilestonesById(projectId);
                    var milCompletionPercentage = generalAccessor.GetConfigValuesListByTypeName(PMSConstant.CONFIG_MILESTONE_COMPLETION);
                    var inspectedBy = generalAccessor.GetConfigValuesListByTypeName(PMSConstant.CONFIG_ASSIGNEDTO);
                    var ispectedStatus = generalAccessor.GetConfigValuesListByTypeName(PMSConstant.CONFIG_STATUS_MASTER);

                    fetchedMilestones = (from mileStone in fetchedMilestones
                                         select new ProjectMileStoneVM
                                         {
                                             mil_Id = mileStone.mil_Id,
                                             mil_Name = mileStone.mil_Name,
                                             mil_StartDate = mileStone.mil_StartDate,
                                             mil_EndDate = mileStone.mil_EndDate,
                                             mil_TotalWorkPercentage = mileStone.mil_TotalWorkPercentage,
                                             mil_IsActive = mileStone.mil_IsActive,
                                             mil_pro_ProjectId = mileStone.mil_pro_ProjectId,
                                             mil_InspectedBy = mileStone.mil_InspectedBy,
                                             mil_InspectedDate = mileStone.mil_InspectedDate,
                                             mil_InspectedStatus = mileStone.mil_InspectedStatus,
                                             mil_CompletionPercentage = mileStone.mil_CompletionPercentage,
                                             mil_Remarks = mileStone.mil_Remarks,
                                             mil_ActualWorkPercentage = mileStone.mil_ActualWorkPercentage,
                                             mil_InspectedBy_Name = mileStone.mil_InspectedBy != null ? (inspectedBy.Where(m => m.config_Id == mileStone.mil_InspectedBy).FirstOrDefault() != null ? inspectedBy.Where(m => m.config_Id == mileStone.mil_InspectedBy).FirstOrDefault().config_MasterDataValue : string.Empty) : string.Empty,
                                             mil_CompletionPercentage_Name = mileStone.mil_CompletionPercentage != null ? (milCompletionPercentage.Where(m => m.config_Id.ToString() == mileStone.mil_CompletionPercentage).FirstOrDefault() != null ? milCompletionPercentage.Where(m => m.config_Id.ToString() == mileStone.mil_CompletionPercentage).FirstOrDefault().config_MasterDataValue : string.Empty) : string.Empty,
                                             mil_InspectedStatus_Name = mileStone.mil_InspectedStatus != null ? (ispectedStatus.Where(m => m.config_Id == mileStone.mil_InspectedStatus).FirstOrDefault() != null ? ispectedStatus.Where(m => m.config_Id == mileStone.mil_InspectedStatus).FirstOrDefault().config_MasterDataValue : string.Empty) : string.Empty
                                         }).ToList();

                    ProjectMaster.projectMileStoneVM = fetchedMilestones;

                    //List<ProjectRiskVM> listRiskVM = new List<ProjectRiskVM>();
                    //listRiskVM = (from risk in dbContext.ProjectRisks
                    //              join st in dbContext.Status on risk.ris_Status equals st.stat_Id into pd
                    //              from yi in pd.DefaultIfEmpty()
                    //              where risk.ris_pro_ProjectId == projectId && risk.ris_IsActive == ActiveInactivePMSConstant.STATUS_ACTIVE_ID
                    //              select new ProjectRiskVM
                    //              {
                    //                  ris_Id = risk.ris_Id,
                    //                  ris_pro_ProjectId = risk.ris_pro_ProjectId,
                    //                  ris_Risk_Issue = risk.ris_Risk_Issue,
                    //                  ris_Mitigation = risk.ris_Mitigation,
                    //                  ris_AssignedTo = risk.ris_AssignedTo,
                    //                  ris_SytemCreatedDate = risk.ris_SytemCreatedDate,
                    //                  ris_LastModifiedDate = risk.ris_LastModifiedDate,
                    //                  ris_AddedBy = risk.ris_AddedBy,
                    //                  ris_UpdatedBy = risk.ris_UpdatedBy,
                    //                  ris_IsActive = risk.ris_IsActive,
                    //                  ris_Status = risk.ris_Status,
                    //                  ris_StatusName = yi.stat_Name
                    //              }).ToList();
                    //ProjectMaster.projectRiskVM = listRiskVM;

                    projectTasksAccessor = new ProjectTasksAccessor();
                    var projectTask = projectTasksAccessor.GetProjectTasksByProjectId(projectId);
                    List<ProjectTaskVM> listTaskVM = new List<ProjectTaskVM>();
                    listTaskVM = (from projTask in projectTask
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
                                      tas_assignedTo_name = projTask.tas_AssignedTo,
                                      //tas_assignedTo_name = dbContext.MasterDataConfig_PMS.Where(x => x.config_Id.ToString() == projTask.tas_AssignedTo).Select(x => x.config_MasterDataValue).FirstOrDefault(),// projTask.tas_AssignedTo != null ? (assignedTo.Where(m => m.config_Id.ToString() == projTask.tas_AssignedTo).FirstOrDefault() != null ? assignedTo.Where(m => m.config_Id.ToString() == projTask.tas_AssignedTo).FirstOrDefault().config_MasterDataValue : string.Empty) : string.Empty,
                                      tas_mil_name = dbContext.ProjectMileStones.Where(x => x.mil_Id == projTask.tas_mil_id).Select(x => x.mil_Name).FirstOrDefault(),//projTask.tas_mil_id > 0 ? projectMilestone.Where(m => m.mil_Id == projTask.tas_mil_id).FirstOrDefault().mil_Name : string.Empty,
                                      tas_status_name = dbContext.PMSConfigurations.Where(x => x.ConfigId == projTask.tas_Status && x.ConfigType=="STATUS_MASTER").Select(x => x.ConfigValue).FirstOrDefault() // projTask.tas_Status > 0 ? status.Where(m => m.stat_Id == projTask.tas_Status).FirstOrDefault().stat_Name : string.Empty
                                  }).ToList();

                    ProjectMaster.projectTaskVM = listTaskVM;


                    var payments = new List<InvoiceDetailVM>();
                    var inprocessName = generalAccessor.GetConfigValuesListByTypeName(PMSConstant.CONFIG_INVOICE_STATUS);
                    payments = projectPaymentAccessor.GetAllPayments(projectId);
                    payments = (from invoiceDetail in payments
                                select new InvoiceDetailVM
                                {
                                    inv_Id = invoiceDetail.inv_Id,
                                    inv_pro_ProjectId = invoiceDetail.inv_pro_ProjectId,
                                    inv_InvoiceNo = invoiceDetail.inv_InvoiceNo,
                                    inv_InvoiceDate = invoiceDetail.inv_InvoiceDate,
                                    inv_InvoiceAmount = invoiceDetail.inv_InvoiceAmount,
                                    inv_CGST = invoiceDetail.inv_CGST,
                                    inv_SGST = invoiceDetail.inv_SGST,
                                    inv_IGST = invoiceDetail.inv_IGST,
                                    inv_TotalAmount = invoiceDetail.inv_TotalAmount,
                                    inv_AmountPaid = invoiceDetail.inv_AmountPaid,
                                    inv_InvoicePath = invoiceDetail.inv_InvoicePath,
                                    inv_AmountPaidDate = invoiceDetail.inv_AmountPaidDate,
                                    inv_Process = invoiceDetail.inv_Process,
                                    inv_SystemCreatedDate = invoiceDetail.inv_SystemCreatedDate,
                                    inv_LastModifiedDate = invoiceDetail.inv_LastModifiedDate,
                                    inv_AddedBy = invoiceDetail.inv_AddedBy,
                                    inv_UpdatedBy = invoiceDetail.inv_UpdatedBy,
                                    inv_IsActive = invoiceDetail.inv_IsActive,
                                    inv_Process_Name = invoiceDetail.inv_Process != null ? (inprocessName.Where(m => m.config_Id == invoiceDetail.inv_Process).FirstOrDefault() != null ? inprocessName.Where(m => m.config_Id == invoiceDetail.inv_Process).FirstOrDefault().config_MasterDataValue : string.Empty) : string.Empty,


                                    GrossAmount = invoiceDetail.GrossAmount,
                                    IncomeTax = invoiceDetail.IncomeTax,
                                    LabourCess = invoiceDetail.LabourCess,
                                    CGST = invoiceDetail.CGST,
                                    SGST = invoiceDetail.SGST,
                                    IGST = invoiceDetail.IGST,
                                    Security = invoiceDetail.Security,
                                    MiscellaneousDeposit = invoiceDetail.MiscellaneousDeposit,
                                    OtherDeductionOrRecoveryAmount = invoiceDetail.OtherDeductionOrRecoveryAmount,
                                    NetAmount = invoiceDetail.NetAmount
                                }).ToList();
                    ProjectMaster.invoiceDetailVM = payments;

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ProjectMaster;
        }

        public List<ProjectImageVM> DeleteAllImagesById(int[] idToDelete)
        {
            List<ProjectImageVM> projectImageVal = new List<ProjectImageVM>();
            try
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    foreach (var id in idToDelete)
                    {
                        var imageRowToBeDeleted = dbContext.ProjectImages_PMS.FirstOrDefault(i => i.proImage_Id == id);
                        if (imageRowToBeDeleted != null)
                        {
                            var imageValues = MapperService.AutoMapperGenericsHelper<ProjectImages_PMS, ProjectImageVM>.ConvertToSingleViewEntity(imageRowToBeDeleted);
                            projectImageVal.Add(imageValues);
                            dbContext.ProjectImages_PMS.Remove(imageRowToBeDeleted);
                            dbContext.SaveChanges();
                        }
                    }
                }

                return projectImageVal;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #region Private Methods

        private bool SaveProjectSubCategory(List<int> pro_SubCategoryList, int projectId, int CategoryId)
        {
            var flag = false;
            try
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    var ProSubCat = dbContext.ProjectSubCategories.Where(m => m.ProjectSubCategory_ProjectId == projectId && m.ProjectSubCategory_CategoryId == CategoryId).ToList();
                    if (ProSubCat.Count() > 0 && ProSubCat != null)
                    {
                        dbContext.ProjectSubCategories.RemoveRange(ProSubCat);
                        dbContext.SaveChanges();
                    }

                    var ProjectCatVM = (from cc in pro_SubCategoryList.ToList()
                                        select new ProjectSubCategoryVM
                                        {
                                            ProjectSubCategory_Id = cc,
                                            ProjectSubCategory_CategoryId = CategoryId,
                                            ProjectSubCategory_ProjectId = projectId
                                        }).ToList();

                    var ProjectCat = MapperService.AutoMapperGenericsHelper<ProjectSubCategoryVM, ProjectSubCategory>.ConvertToListViewEntity(ProjectCatVM);

                    dbContext.ProjectSubCategories.AddRange(ProjectCat);
                    dbContext.SaveChanges();
                }
            }
            catch (Exception ex) { }
            return flag;
        }

        private bool SaveProjectImages(List<ProjectImageVM> projectImageVM, int projectId)
        {
            var flag = false;
            try
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    var xprojectImageVM = projectImageVM.Select(o => new
                    {
                        o.proImage_Id,
                        o.proImage_IsActive,
                        o.proImage_Name,
                        o.proImage_ProjectId,
                        o.proImage_Type

                    }).Distinct().ToList();

                    if (projectImageVM.Count() > 0 && projectImageVM != null)
                    {
                        var proImage = dbContext.ProjectImages_PMS.Where(m => m.proImage_ProjectId == projectId).ToList();
                        if (proImage.Count() > 0 && proImage != null)
                        {
                            if (projectImageVM.Where(m => m.proImage_Type == PMSConstant.IMAGE_PROJECT).ToList().Count() > 0)
                            {
                                var projectImages = proImage.Where(m => m.proImage_Type == PMSConstant.IMAGE_PROJECT).ToList();
                                dbContext.ProjectImages_PMS.RemoveRange(projectImages);
                            }

                            if (projectImageVM.Where(m => m.proImage_Type == PMSConstant.IMAGE_CONTRACTOR).ToList().Count() > 0)
                            {
                                var contractorImages = proImage.Where(m => m.proImage_Type == PMSConstant.IMAGE_CONTRACTOR).ToList();
                                dbContext.ProjectImages_PMS.RemoveRange(contractorImages);
                                dbContext.SaveChanges();

                                //var pImages1 = MapperService.AutoMapperGenericsHelper<ProjectImageVM, ProjectImage>.ConvertToListViewEntity(projectImageVM);
                                //pImages1 = pImages1.Where(x => x.proImage_Type == "C").ToList();
                                //var pImages21 = pImages1.LastOrDefault();
                                ////pImages.ForEach(m => m.proImage_ProjectId = projectId);
                                //dbContext.ProjectImages.Add(pImages21);
                                //dbContext.SaveChanges();

                            }

                            if (projectImageVM.Where(m => m.proImage_Type == PMSConstant.IMAGE_EXTENSION).ToList().Count() > 0)
                            {
                                var ExtendedAppImages = proImage.Where(m => m.proImage_Type == PMSConstant.IMAGE_EXTENSION).ToList();
                                dbContext.ProjectImages_PMS.RemoveRange(ExtendedAppImages);
                            }

                            if (projectImageVM.Where(m => m.proImage_Type == PMSConstant.IMAGE_TENDER).ToList().Count() > 0)
                            {
                                var tenderImages = proImage.Where(m => m.proImage_Type == PMSConstant.IMAGE_TENDER).ToList();
                                dbContext.ProjectImages_PMS.RemoveRange(tenderImages);
                            }

                            if (projectImageVM.Where(m => m.proImage_Type == PMSConstant.IMAGE_BOQ).ToList().Count() > 0)
                            {
                                var BOQImages = proImage.Where(m => m.proImage_Type == PMSConstant.IMAGE_BOQ).ToList();
                                dbContext.ProjectImages_PMS.RemoveRange(BOQImages);
                            }

                            dbContext.SaveChanges();
                        }

                        var pImages = MapperService.AutoMapperGenericsHelper<ProjectImageVM, ProjectImages_PMS>.ConvertToListViewEntity(projectImageVM);


                        pImages.ForEach(m => m.proImage_ProjectId = projectId);
                        dbContext.ProjectImages_PMS.AddRange(pImages);
                        dbContext.SaveChanges();
                    }
                }
            }
            catch (Exception ex) { }
            return flag;
        }

        private int SaveProjectWorkCodeDetails(pro_Tran_WorkCodeVM workCodeList, int projectId)
        {
            var TranWork_Id = 0;
            try
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    pro_Tran_WorkCode workCode = new pro_Tran_WorkCode();
                    List<pro_Tran_WorkCode> wcList = new List<pro_Tran_WorkCode>();
                    //// Comment Code here showind multiple entity
                    //if (workCodeList.TranWork_Id > 0) // Update
                    //{
                    //    workCode = dbContext.pro_Tran_WorkCode.FirstOrDefault(r => r.TranWork_Id == workCodeList.TranWork_Id);
                    //    //if (workCodeList.TranWork_IsDeleted)
                    //    //    dbContext.pro_Tran_WorkCode.Remove(workCode);
                    //    //else
                    //    //{
                    //        workCode = MapperService.AutoMapperGenericsHelper<pro_Tran_WorkCodeVM, pro_Tran_WorkCode>.MappingToEdit(workCodeList, workCode);
                    //        dbContext.Entry(workCode).State = System.Data.Entity.EntityState.Modified;
                    //    TranWork_Id = workCodeList.TranWork_Id;
                    //    //}
                    //}
                    //else // Add
                    //{
                    //    if (!string.IsNullOrEmpty(workCodeList.TranWork_WorkCodeId.Trim()))
                    //    {
                    //        workCode = MapperService.AutoMapperGenericsHelper<pro_Tran_WorkCodeVM, pro_Tran_WorkCode>.ConvertToSingleViewEntity(workCodeList);
                    //        workCode.TranWork_pro_ProjectId = projectId;
                    //        dbContext.pro_Tran_WorkCode.Add(workCode);
                    //        dbContext.SaveChanges();
                    //        TranWork_Id = workCode.TranWork_Id;
                    //    }
                    //}
                    //// Comment Code here showind multiple entity

                    workCode = dbContext.pro_Tran_WorkCode.FirstOrDefault(r => r.TranWork_pro_ProjectId == workCodeList.TranWork_pro_ProjectId);
                    if (workCode == null)
                    {
                        workCode = MapperService.AutoMapperGenericsHelper<pro_Tran_WorkCodeVM, pro_Tran_WorkCode>.ConvertToSingleViewEntity(workCodeList);
                        workCode.TranWork_pro_ProjectId = projectId;
                        dbContext.pro_Tran_WorkCode.Add(workCode);
                        dbContext.SaveChanges();
                        TranWork_Id = workCode.TranWork_Id;
                    }
                    else
                    {
                        //workCode = MapperService.AutoMapperGenericsHelper<pro_Tran_WorkCodeVM, pro_Tran_WorkCode>.MappingToEdit(workCodeList, workCode);
                        ////dbContext.Entry(workCode).State = System.Data.Entity.EntityState.Modified;
                        //TranWork_Id = workCodeList.TranWork_Id;
                        workCode.TranWork_WorkCodeId = workCodeList.TranWork_WorkCodeId;
                        workCode.TransWork_AccountCode = workCodeList.TransWork_AccountCode;
                        workCode.TranWork_WorkCodeDesc = workCodeList.TranWork_WorkCodeDesc;

                    }


                    var dbProjectInfo = new ProjectInfo();
                    dbProjectInfo = dbContext.ProjectInfoes.Where(r => r.pro_ProjectId == workCodeList.TranWork_pro_ProjectId).FirstOrDefault();
                    dbProjectInfo.ApprovedBy = workCodeList.ApprovedBy;
                    dbProjectInfo.Is_Draft = workCodeList.Is_Draft;
                    //dbProjectInfo.ApprovedFlag = null;
                    if (workCodeList.ApprovedBy.ToString() == dbProjectInfo.pro_AddedBy.ToString())
                    {
                        dbProjectInfo.ApprovedFlag = true;
                        dbProjectInfo.ApproveDate = DateTime.Now;
                        dbProjectInfo.Remark = "Admin Request Approved";
                    }
                    else
                    {
                        dbProjectInfo.ApprovedFlag = null;
                        dbProjectInfo.ApproveDate = null;
                        dbProjectInfo.Remark = null;
                    }


                    var HistoryLog = new pro_ApprovedLogHistory();
                    if (workCodeList.Is_Draft == true && workCodeList.ApprovedFlag == false)
                    {
                        HistoryLog.Status = PMSConstant.STATUS_DRAFT_ID;
                    }
                    else if (workCodeList.Is_Draft == false && workCodeList.ApprovedFlag == false)
                    {
                        HistoryLog.Status = PMSConstant.STATUS_SUBMIT_ID;
                    }
                    else if (workCodeList.Is_Draft == false && workCodeList.ApprovedFlag == true)
                    {
                        HistoryLog.Status = PMSConstant.STATUS_APPROVED_ID;
                    }
                    else if (workCodeList.Is_Draft == false && workCodeList.ApprovedFlag == false)
                    {
                        HistoryLog.Status = PMSConstant.STATUS_REJECTED_ID;
                    }

                    HistoryLog.ApprovedBy = workCodeList.ApprovedBy;
                    HistoryLog.CreatedDate = DateTime.Now;
                    HistoryLog.pro_ProjectId = workCodeList.TranWork_pro_ProjectId;
                    HistoryLog.TabMenuId = workCodeList.TabMenuId;

                    dbContext.pro_ApprovedLogHistory.Add(HistoryLog);

                    dbContext.SaveChanges();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return TranWork_Id;
        }

        private bool SaveProjectScopeOfWorkDetails(List<pro_Tran_ScopeOfWorkVM> scopeOfWorkList, int projectId)
        {
            var flag = false;
            try
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    pro_Tran_ScopeOfWork scopeOfWork = new pro_Tran_ScopeOfWork();
                    List<pro_Tran_ScopeOfWork> swList = new List<pro_Tran_ScopeOfWork>();

                    foreach (var item in scopeOfWorkList)
                    {
                        if (item.TranScop_Id > 0)
                        {
                            scopeOfWork = dbContext.pro_Tran_ScopeOfWork.FirstOrDefault(r => r.TranScop_Id == item.TranScop_Id);
                            if (item.TranScop_IsDeleted)
                                dbContext.pro_Tran_ScopeOfWork.Remove(scopeOfWork);
                            else
                            {
                                scopeOfWork = MapperService.AutoMapperGenericsHelper<pro_Tran_ScopeOfWorkVM, pro_Tran_ScopeOfWork>.MappingToEdit(item, scopeOfWork);
                                dbContext.Entry(scopeOfWork).State = System.Data.Entity.EntityState.Modified;
                            }
                        }
                        else
                        {
                            if (!string.IsNullOrEmpty(item.TranScop_ScopeName.Trim()))
                            {
                                scopeOfWork = MapperService.AutoMapperGenericsHelper<pro_Tran_ScopeOfWorkVM, pro_Tran_ScopeOfWork>.ConvertToSingleViewEntity(item);
                                scopeOfWork.TranScop_pro_ProjectId = projectId;
                                dbContext.pro_Tran_ScopeOfWork.Add(scopeOfWork);
                            }
                        }
                    }
                    dbContext.SaveChanges();
                    flag = true;
                }
            }
            catch (Exception ex)
            {
            }
            return flag;
        }

        private bool SaveProjectNITRateDetails(List<pro_Tran_NITVM> nitRateList, int projectId)
        {
            var flag = false;
            try
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    //delete
                    var nits = dbContext.pro_Tran_NIT.Where(tNit => tNit.TranNit_pro_ProjectId == projectId).ToList();
                    if (nits.Any())
                        dbContext.pro_Tran_NIT.RemoveRange(nits);


                    List<pro_Tran_NIT> nitList = new List<pro_Tran_NIT>();
                    nitList = MapperService.AutoMapperGenericsHelper<pro_Tran_NITVM, pro_Tran_NIT>.ConvertToListViewEntity(nitRateList);

                    foreach (var item in nitList)
                    {
                        if (!string.IsNullOrEmpty(item.TranNit_ItemCode.Trim()))
                        {
                            item.TranNit_pro_ProjectId = projectId;
                            dbContext.pro_Tran_NIT.Add(item);
                        }
                    }
                    flag = true;

                    dbContext.SaveChanges();
                }
            }
            catch (Exception ex)
            {
            }
            return flag;
        }

        //private int SaveProjectContractorDetails(pro_Tran_ProjectVM pro_Tran_Project, int projectId)
        //{
        //    var flag = 0;
        //    try
        //    {
        //        using (var dbContext = new NoidaPMSEntities())
        //        {
        //            pro_Tran_Project project = new pro_Tran_Project();
        //            project = dbContext.pro_Tran_Project.Where(r => r.TranPro_pro_ProjectId == projectId).FirstOrDefault();

        //            var cbExist = dbContext.pro_Tran_Project.Where(r => r.TranPro_CBNumber == pro_Tran_Project.TranPro_CBNumber).FirstOrDefault();
        //            if (project != null)
        //            {
        //                if (cbExist != null)
        //                {
        //                    if (cbExist.TranPro_pro_ProjectId == projectId)
        //                    {

        //                        project.TranPro_CBNumber  = project.TranPro_CBNumber;
        //                        project.TranPro_EMD = project.TranPro_EMD;
        //                        project.TranPro_TransactionNumber= project.TranPro_TransactionNumber;
        //                        project.TranPro_DepositDate = project.TranPro_DepositDate;
        //                        project.TranPro_AccountsPartyUniqueID = project.TranPro_AccountsPartyUniqueID;
        //                        project.TranPro_AccountsPartyUniqueID = project.TranPro_AccountsPartyUniqueID;
        //                        project.TranPro_ContractorBondAmount = project.TranPro_ContractorBondAmount;

        //                        //project = MapperService.AutoMapperGenericsHelper<pro_Tran_ProjectVM, pro_Tran_Project>.MappingToEdit(pro_Tran_Project, project);
        //                        //dbContext.Entry(project).State = System.Data.Entity.EntityState.Modified;




        //                        var dbProjectInfo = new ProjectInfo();
        //                        dbProjectInfo = dbContext.ProjectInfoes.Where(r => r.pro_ProjectId == projectId).FirstOrDefault();
        //                        dbProjectInfo.ApprovedBy = pro_Tran_Project.ApprovedBy;
        //                        dbProjectInfo.Is_Draft = pro_Tran_Project.Is_Draft;


        //                        var HistoryLog = new pro_ApprovedLogHistory();
        //                        HistoryLog.ApprovedBy = pro_Tran_Project.ApprovedBy;
        //                        HistoryLog.CreatedDate = DateTime.Now;
        //                        HistoryLog.pro_ProjectId = projectId;
        //                        HistoryLog.TabMenuId = pro_Tran_Project.TabMenuId;

        //                        dbContext.pro_ApprovedLogHistory.Add(HistoryLog);
        //                        dbContext.SaveChanges();
        //                        flag = 1;
        //                    }
        //                }
        //                else
        //                {
        //                    flag = 1;
        //                }

        //            }
        //            else
        //            {
        //                if (cbExist == null)
        //                {
        //                    project = MapperService.AutoMapperGenericsHelper<pro_Tran_ProjectVM, pro_Tran_Project>.ConvertToSingleViewEntity(pro_Tran_Project);
        //                    project.TranPro_pro_ProjectId = projectId;
        //                    dbContext.pro_Tran_Project.Add(project);
        //                    dbContext.SaveChanges();
        //                    flag = 1;


        //                    var dbProjectInfo = new ProjectInfo();
        //                    dbProjectInfo = dbContext.ProjectInfoes.Where(r => r.pro_ProjectId == projectId).FirstOrDefault();
        //                    dbProjectInfo.ApprovedBy = pro_Tran_Project.ApprovedBy;
        //                    dbProjectInfo.Is_Draft = pro_Tran_Project.Is_Draft;


        //                    var HistoryLog = new pro_ApprovedLogHistory();
        //                    HistoryLog.ApprovedBy = pro_Tran_Project.ApprovedBy;
        //                    HistoryLog.CreatedDate = DateTime.Now;
        //                    HistoryLog.pro_ProjectId = projectId;
        //                    HistoryLog.TabMenuId = pro_Tran_Project.TabMenuId;

        //                    dbContext.pro_ApprovedLogHistory.Add(HistoryLog);
        //                }
        //            }

        //            if(flag == 1)
        //            {
        //                var projectInfoVal = dbContext.ProjectInfoes.Where(i => i.pro_ProjectId == projectId).FirstOrDefault();
        //                if(projectInfoVal != null)
        //                {
        //                    projectInfoVal.pro_ContractorCode = project.TranPro_con_ContractorId;
        //                    dbContext.SaveChanges();
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex.InnerException;
        //    }
        //    return flag;
        //}

        private int SaveProjectContractorDetails(pro_Tran_ProjectVM pro_Tran_Project, int projectId)
        {
            var flag = 0;
            try
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    pro_Tran_Project project = new pro_Tran_Project();
                    project = dbContext.pro_Tran_Project.Where(r => r.TranPro_pro_ProjectId == projectId).FirstOrDefault();

                    var cbExist = dbContext.pro_Tran_Project.Where(r => r.TranPro_CBNumber == pro_Tran_Project.TranPro_CBNumber).FirstOrDefault();
                    if (project != null)
                    {
                        if (cbExist != null)
                        {
                            if (cbExist.TranPro_pro_ProjectId == projectId)
                            {

                                project.TranPro_CBNumber = pro_Tran_Project.TranPro_CBNumber;
                                project.TranPro_EMD = pro_Tran_Project.TranPro_EMD;
                                project.TranPro_TransactionNumber = pro_Tran_Project.TranPro_TransactionNumber;
                                project.TranPro_DepositDate = pro_Tran_Project.TranPro_DepositDate;
                                project.TranPro_AccountsPartyUniqueID = pro_Tran_Project.TranPro_AccountsPartyUniqueID;
                                project.TranPro_con_ContractorId = pro_Tran_Project.TranPro_con_ContractorId;
                                project.TranPro_ContractorBondAmount = pro_Tran_Project.TranPro_ContractorBondAmount;
                                project.TranPro_DocumentReference = pro_Tran_Project.TranPro_DocumentReference;
                                project.TranPro_LastModifiedDate = System.DateTime.Now;
                                //dbContext.pro_Tran_Project.Add(project);
                                //project = MapperService.AutoMapperGenericsHelper<pro_Tran_ProjectVM, pro_Tran_Project>.MappingToEdit(pro_Tran_Project, project);
                                //dbContext.Entry(project).State = System.Data.Entity.EntityState.Modified;




                                var dbProjectInfo = new ProjectInfo();
                                dbProjectInfo = dbContext.ProjectInfoes.Where(r => r.pro_ProjectId == projectId).FirstOrDefault();
                                if (pro_Tran_Project.ApprovedBy.ToString() == dbProjectInfo.pro_AddedBy.ToString())
                                {
                                    dbProjectInfo.ApprovedFlag = true;
                                    dbProjectInfo.ApproveDate = DateTime.Now;
                                    dbProjectInfo.Remark = "Admin Request Approved";
                                }
                                else
                                {
                                    dbProjectInfo.ApprovedFlag = null;
                                    dbProjectInfo.ApproveDate = null;
                                    dbProjectInfo.Remark = null;
                                    dbProjectInfo.ApprovedBy = pro_Tran_Project.ApprovedBy;
                                }
                                dbProjectInfo.Is_Draft = pro_Tran_Project.Is_Draft;
                                //dbContext.ProjectInfoes.Add(dbProjectInfo);

                                var HistoryLog = new pro_ApprovedLogHistory();

                                if (pro_Tran_Project.Is_Draft == true && pro_Tran_Project.ApprovedFlag == false)
                                {
                                    HistoryLog.Status = PMSConstant.STATUS_DRAFT_ID;
                                }
                                else if (pro_Tran_Project.Is_Draft == false && pro_Tran_Project.ApprovedFlag == false)
                                {
                                    HistoryLog.Status = PMSConstant.STATUS_SUBMIT_ID;
                                }
                                else if (pro_Tran_Project.Is_Draft == false && pro_Tran_Project.ApprovedFlag == true)
                                {
                                    HistoryLog.Status = PMSConstant.STATUS_APPROVED_ID;
                                }
                                else if (pro_Tran_Project.Is_Draft == false && pro_Tran_Project.ApprovedFlag == false)
                                {
                                    HistoryLog.Status = PMSConstant.STATUS_REJECTED_ID;
                                }

                                HistoryLog.ApprovedBy = pro_Tran_Project.ApprovedBy;
                                HistoryLog.CreatedDate = DateTime.Now;
                                HistoryLog.pro_ProjectId = pro_Tran_Project.TranPro_pro_ProjectId;
                                HistoryLog.TabMenuId = pro_Tran_Project.TabMenuId;

                                dbContext.pro_ApprovedLogHistory.Add(HistoryLog);
                                dbContext.SaveChanges();
                                flag = 1;
                            }
                        }
                        else
                        {
                            project.TranPro_CBNumber = pro_Tran_Project.TranPro_CBNumber;
                            project.TranPro_EMD = pro_Tran_Project.TranPro_EMD;
                            project.TranPro_TransactionNumber = pro_Tran_Project.TranPro_TransactionNumber;
                            project.TranPro_DepositDate = pro_Tran_Project.TranPro_DepositDate;
                            project.TranPro_AccountsPartyUniqueID = pro_Tran_Project.TranPro_AccountsPartyUniqueID;
                            project.TranPro_con_ContractorId = pro_Tran_Project.TranPro_con_ContractorId;
                            project.TranPro_ContractorBondAmount = pro_Tran_Project.TranPro_ContractorBondAmount;
                            project.TranPro_DocumentReference = pro_Tran_Project.TranPro_DocumentReference;
                            //dbContext.pro_Tran_Project.Add(project);
                            //project = MapperService.AutoMapperGenericsHelper<pro_Tran_ProjectVM, pro_Tran_Project>.MappingToEdit(pro_Tran_Project, project);
                            //dbContext.Entry(project).State = System.Data.Entity.EntityState.Modified;




                            //var dbProjectInfo = new ProjectInfo();
                            //dbProjectInfo = dbContext.ProjectInfoes.Where(r => r.pro_ProjectId == projectId).FirstOrDefault();
                            //dbProjectInfo.ApprovedBy = pro_Tran_Project.ApprovedBy;
                            //dbProjectInfo.Is_Draft = pro_Tran_Project.Is_Draft;


                            var dbProjectInfo = new ProjectInfo();
                            dbProjectInfo = dbContext.ProjectInfoes.Where(r => r.pro_ProjectId == projectId).FirstOrDefault();
                            if (pro_Tran_Project.ApprovedBy.ToString() == dbProjectInfo.pro_AddedBy.ToString())
                            {
                                dbProjectInfo.ApprovedFlag = true;
                                dbProjectInfo.ApproveDate = DateTime.Now;
                                dbProjectInfo.Remark = "Admin Request Approved";
                            }
                            else
                            {
                                dbProjectInfo.ApprovedFlag = null;
                                dbProjectInfo.ApproveDate = null;
                                dbProjectInfo.Remark = null;
                                dbProjectInfo.ApprovedBy = pro_Tran_Project.ApprovedBy;
                            }
                            dbProjectInfo.Is_Draft = pro_Tran_Project.Is_Draft;



                            //dbContext.ProjectInfoes.Add(dbProjectInfo);

                            //var HistoryLog = new pro_ApprovedLogHistory();
                            //HistoryLog.ApprovedBy = pro_Tran_Project.ApprovedBy;
                            //HistoryLog.CreatedDate = DateTime.Now;
                            //HistoryLog.pro_ProjectId = projectId;
                            //HistoryLog.TabMenuId = pro_Tran_Project.TabMenuId;

                            //dbContext.pro_ApprovedLogHistory.Add(HistoryLog);

                            var HistoryLog = new pro_ApprovedLogHistory();
                            
                            if (pro_Tran_Project.Is_Draft == true && pro_Tran_Project.ApprovedFlag == false)
                            {
                                HistoryLog.Status = PMSConstant.STATUS_DRAFT_ID;
                            }
                            else if (pro_Tran_Project.Is_Draft == false && pro_Tran_Project.ApprovedFlag == false)
                            {
                                HistoryLog.Status = PMSConstant.STATUS_SUBMIT_ID;
                            }
                            else if (pro_Tran_Project.Is_Draft == false && pro_Tran_Project.ApprovedFlag == true)
                            {
                                HistoryLog.Status = PMSConstant.STATUS_APPROVED_ID;
                            }
                            else if (pro_Tran_Project.Is_Draft == false && pro_Tran_Project.ApprovedFlag == false)
                            {
                                HistoryLog.Status = PMSConstant.STATUS_REJECTED_ID;
                            }
                            HistoryLog.ApprovedBy = pro_Tran_Project.ApprovedBy;
                            HistoryLog.CreatedDate = DateTime.Now;
                            HistoryLog.pro_ProjectId = pro_Tran_Project.TranPro_pro_ProjectId;
                            HistoryLog.TabMenuId = pro_Tran_Project.TabMenuId;

                            dbContext.pro_ApprovedLogHistory.Add(HistoryLog);

                            dbContext.SaveChanges();
                            flag = 1;
                        }

                    }
                    else
                    {
                        if (cbExist == null)
                        {
                            project = MapperService.AutoMapperGenericsHelper<pro_Tran_ProjectVM, pro_Tran_Project>.ConvertToSingleViewEntity(pro_Tran_Project);
                            project.TranPro_pro_ProjectId = projectId;
                            project.TranPro_SytemCreatedDate = System.DateTime.Now;
                            dbContext.pro_Tran_Project.Add(project);
                            dbContext.SaveChanges();
                            flag = 1;


                            var dbProjectInfo = new ProjectInfo();
                            dbProjectInfo = dbContext.ProjectInfoes.Where(r => r.pro_ProjectId == projectId).FirstOrDefault();
                            //dbProjectInfo.ApprovedBy = pro_Tran_Project.ApprovedBy;
                            dbProjectInfo.Is_Draft = pro_Tran_Project.Is_Draft;

                            if (pro_Tran_Project.ApprovedBy.ToString() == dbProjectInfo.pro_AddedBy.ToString())
                            {
                                dbProjectInfo.ApprovedFlag = true;
                                dbProjectInfo.ApproveDate = DateTime.Now;
                                dbProjectInfo.Remark = "Admin Request Approved";
                            }
                            else
                            {
                                dbProjectInfo.ApprovedFlag = null;
                                dbProjectInfo.ApproveDate = null;
                                dbProjectInfo.Remark = null;
                                dbProjectInfo.ApprovedBy = pro_Tran_Project.ApprovedBy;
                            }

                            //dbContext.pro_ApprovedLogHistory.Add(HistoryLog);

                            var HistoryLog = new pro_ApprovedLogHistory();
                            
                            if (pro_Tran_Project.Is_Draft == true && pro_Tran_Project.ApprovedFlag == false)
                            {
                                HistoryLog.Status = PMSConstant.STATUS_DRAFT_ID;
                            }
                            else if (pro_Tran_Project.Is_Draft == false && pro_Tran_Project.ApprovedFlag == false)
                            {
                                HistoryLog.Status = PMSConstant.STATUS_SUBMIT_ID;
                            }
                            else if (pro_Tran_Project.Is_Draft == false && pro_Tran_Project.ApprovedFlag == true)
                            {
                                HistoryLog.Status = PMSConstant.STATUS_APPROVED_ID;
                            }
                            else if (pro_Tran_Project.Is_Draft == false && pro_Tran_Project.ApprovedFlag == false)
                            {
                                HistoryLog.Status = PMSConstant.STATUS_REJECTED_ID;
                            }

                            HistoryLog.ApprovedBy = pro_Tran_Project.ApprovedBy;
                            HistoryLog.CreatedDate = DateTime.Now;
                            HistoryLog.pro_ProjectId = pro_Tran_Project.TranPro_pro_ProjectId;
                            HistoryLog.TabMenuId = pro_Tran_Project.TabMenuId;

                            dbContext.pro_ApprovedLogHistory.Add(HistoryLog);
                        }
                        else
                        {
                            flag = -1;
                        }
                    }


                    if (flag == 1)
                    {
                        var projectInfoVal = dbContext.ProjectInfoes.Where(i => i.pro_ProjectId == projectId).FirstOrDefault();
                        if (projectInfoVal != null)
                        {
                            projectInfoVal.pro_ContractorCode = pro_Tran_Project.TranPro_con_ContractorId;
                            //dbContext.ProjectInfoes.Add(projectInfoVal);
                            dbContext.SaveChanges();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return flag;
        }

        #endregion

        #region Delete NIT rate

        public void DeleteProTranNIT(List<pro_Tran_NITVM> proTranNITs)
        {
            try
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    foreach (var nit in proTranNITs)
                    {
                        var nitExists = dbContext.pro_Tran_NIT.Where(i => i.TranNit_Id == nit.TranNit_Id).FirstOrDefault();
                        if (nitExists != null)
                        {
                            dbContext.pro_Tran_NIT.Remove(nitExists);
                            dbContext.SaveChanges();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public ProjectInfo_TeamVM GetProjectTeamDataByProjectId(int projectId)
        {
            generalAccessor = new GeneralAccessor();
            var projTeamDetailsVM = new ProjectInfo_TeamVM();
            try
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    projTeamDetailsVM = (from x in dbContext.ProjectInfoes

                                         //join eng in dbContext.MasterDataConfig_PMS on x.EngineeringDepartment equals eng.config_Id into engm
                                         //from e in engm.DefaultIfEmpty()

                                         where x.pro_ProjectId == projectId
                                         select new ProjectInfo_TeamVM
                                         {
                                             ProjectEr = x.ProjectEr,
                                             ProjectAsstEr = x.ProjectAsstEr,
                                             ProjectJuniorEr = x.ProjectJuniorEr,
                                             ProjectErName = x.ProjectErName,
                                             ProjectAsstErName = x.ProjectAsstErName,
                                             ProjectJuniorErName = x.ProjectJuniorErName,
                                             pro_ProjectId = x.pro_ProjectId
                                         }).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return projTeamDetailsVM;
        }

        public ProjectInfo_NITVM GetNITRatesDataByProjectId(int projectId)
        {
            generalAccessor = new GeneralAccessor();
            var projNITRatesVM = new ProjectInfo_NITVM();
            try
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    projNITRatesVM = (from x in dbContext.ProjectInfoes
                                      where x.pro_ProjectId == projectId
                                      select new ProjectInfo_NITVM
                                      {
                                          pro_Justification_Amount = x.pro_Justification_Amount,
                                          pro_Nit_Amount = x.pro_Nit_Amount,
                                          pro_Nit_Approval_Date = x.pro_Nit_Approval_Date,
                                          TenderAmount = x.pro_EstimatedCostNegotiated > 0 ? x.pro_EstimatedCostNegotiated : x.pro_EstimatedCost,
                                          BOQAmount = x.BOQAmount,
                                          CessRate = x.CessRate,
                                          pro_JustificationRate = x.pro_JustificationRate,
                                          pro_Justification_BelowAbove = x.pro_Tender_Below_Justification_Amount,
                                          pro_Nit_BelowAbove = x.pro_Tender_Below_Nit_Amount,
                                          pro_VendorName = x.pro_VendorName,
                                          pro_Nit_Rate = x.pro_Nit_Rate
                                      }).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return projNITRatesVM;
        }

        public pro_Tran_ProjectVM GetContractorpro_Tran_ProjectDataByProjectId(int projectId)
        {
            generalAccessor = new GeneralAccessor();
            var pro_Tran_Project = new pro_Tran_ProjectVM();
            try
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    var historyNegotation = dbContext.pro_ApprovedLogHistory.Where(x => x.pro_ProjectId == projectId && x.TabMenuId == (int)Common.Constants.MenuMaster.NegotiationRate).OrderByDescending(x => x.ApproveLog_Id).FirstOrDefault();

                    var historyContractor = dbContext.pro_ApprovedLogHistory.Where(x => x.pro_ProjectId == projectId && x.TabMenuId == (int)Common.Constants.MenuMaster.ContractorDetails).OrderByDescending(x => x.ApproveLog_Id).FirstOrDefault();

                    pro_Tran_Project = (from pi in dbContext.pro_Tran_Project

                                        where pi.TranPro_pro_ProjectId == projectId
                                        select new pro_Tran_ProjectVM
                                        {
                                            TranPro_Id = pi.TranPro_Id,
                                            TranPro_pro_ProjectId = pi.TranPro_pro_ProjectId,
                                            TranPro_con_ContractorId = pi.TranPro_con_ContractorId,
                                            TranPro_CBNumber = pi.TranPro_CBNumber,
                                            TranPro_EMD = pi.TranPro_EMD,
                                            TranPro_TransactionNumber = pi.TranPro_TransactionNumber,
                                            TranPro_DepositDate = pi.TranPro_DepositDate,
                                            TranPro_AccountsPartyUniqueID = pi.TranPro_AccountsPartyUniqueID,
                                            TranPro_ContractorBondAmount = pi.TranPro_ContractorBondAmount,
                                            TranPro_Negotiation = pi.TranPro_Negotiation,
                                            TranPro_NegotiationRate = pi.TranPro_NegotiationRate,
                                            TranPro_NegotiationInitiatedDate = pi.TranPro_NegotiationInitiatedDate
                                            //ApprovedByNegotation = historyNegotation!=null?(historyNegotation.ApprovedBy.ToString() == null ? 0 : historyNegotation.ApprovedBy):null
                                            //ApproveDateNegotation = historyNegotation.ApproveDate.ToString() == null ? null : historyNegotation.ApproveDate,
                                            //ApprovedFlagNegotation = historyNegotation.Status.ToString() == null ? null : historyNegotation.Status,
                                            //ApprovedByContractor = historyContractor.ApprovedBy.ToString() == null ? 0 : historyNegotation.ApprovedBy,
                                            //ApproveDateContractor = historyContractor.ApproveDate.ToString() == null ? null : historyNegotation.ApproveDate,
                                            //ApprovedFlagContractor = historyContractor.Status.ToString() == null ? null : historyNegotation.Status
                                            //pro_VariationAmount_info = pi.pro_VariationAmount.ToString() == null ? zi.TranPro_Variance : pi.pro_VariationAmount.ToString()
                                        }).FirstOrDefault();


                    if (historyNegotation != null)
                    {

                        pro_Tran_Project.ApprovedByNegotation = historyNegotation != null ? (historyNegotation.ApprovedBy.ToString() == null ? 0 : historyNegotation.ApprovedBy) : 0;
                        pro_Tran_Project.ApproveDateNegotation = historyNegotation != null ? (historyNegotation.ApproveDate.ToString() == null ? null : historyNegotation.ApproveDate) : null;
                        pro_Tran_Project.ApprovedFlagNegotation = historyNegotation != null ? (historyNegotation.Status.ToString() == null ? 0 : historyNegotation.Status) : 0;


                    }
                    if (historyContractor != null)
                    {
                        pro_Tran_Project.ApprovedByContractor = historyContractor != null ? (historyContractor.ApprovedBy.ToString() == null ? 0 : historyContractor.ApprovedBy) : 0;
                        pro_Tran_Project.ApproveDateContractor = historyContractor != null ? (historyContractor.ApproveDate.ToString() == null ? null : historyContractor.ApproveDate) : null;
                        pro_Tran_Project.ApprovedFlagContractor = historyContractor != null ? (historyContractor.Status.ToString() == null ? 0 : historyContractor.Status) : 0;
                    }
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return pro_Tran_Project;
        }

        public int AddUpdateVariation(TentativeVariationVM tentativeVariationVM)
        {
            int resultUpdate = 0;
            try
            {

                ProjectMaster projectMaster = new ProjectMaster();
                using (var dbContext = new NoidaPMSEntities())
                {

                    var dbProjectInfo = new ProjectInfo();
                    if (tentativeVariationVM.pro_ProjectId > 0)
                    {
                        dbProjectInfo = dbContext.ProjectInfoes.Where(r => r.pro_ProjectId == tentativeVariationVM.pro_ProjectId).FirstOrDefault();


                        dbProjectInfo.pro_VariationAmount = tentativeVariationVM.pro_VariationAmount;
                        dbProjectInfo.pro_Variation_Approved_By = tentativeVariationVM.pro_Variation_Approved_By;
                        dbProjectInfo.pro_Variation_Approval_Date = tentativeVariationVM.pro_Variation_Approval_Date;
                        dbProjectInfo.pro_Extended_Date_Completion = tentativeVariationVM.pro_Extended_Date_Completion;
                        dbProjectInfo.pro_Variation_Initiation_Date = tentativeVariationVM.pro_Variation_Initiation_Date;
                        dbProjectInfo.ApprovedBy = tentativeVariationVM.ApprovedBy;
                        dbProjectInfo.Is_Draft = tentativeVariationVM.Is_Draft;
                        //dbProjectInfo.ApprovedFlag = null; //tentativeVariationVM.ApprovedFlag;


                        if (tentativeVariationVM.ApprovedBy.ToString() == dbProjectInfo.pro_AddedBy.ToString())
                        {
                            dbProjectInfo.ApprovedBy = tentativeVariationVM.ApprovedBy;
                            dbProjectInfo.ApprovedFlag = true;
                            dbProjectInfo.ApproveDate = DateTime.Now;
                            dbProjectInfo.Remark = "Admin Request Approved";
                        }
                        else
                        {
                            dbProjectInfo.ApprovedFlag = null;
                            dbProjectInfo.ApproveDate = null;
                            dbProjectInfo.Remark = null;
                            dbProjectInfo.ApprovedBy = tentativeVariationVM.ApprovedBy;
                        }

                        var HistoryLog = new pro_ApprovedLogHistory();
                        
                        if (tentativeVariationVM.Is_Draft == true && tentativeVariationVM.ApprovedFlag == false)
                        {
                            HistoryLog.Status = PMSConstant.STATUS_DRAFT_ID;
                        }
                        else if (tentativeVariationVM.Is_Draft == false && tentativeVariationVM.ApprovedFlag == false)
                        {
                            HistoryLog.Status = PMSConstant.STATUS_SUBMIT_ID;
                        }
                        else if (tentativeVariationVM.Is_Draft == false && tentativeVariationVM.ApprovedFlag == true)
                        {
                            HistoryLog.Status = PMSConstant.STATUS_APPROVED_ID;
                        }
                        else if (tentativeVariationVM.Is_Draft == false && tentativeVariationVM.ApprovedFlag == false)
                        {
                            HistoryLog.Status = PMSConstant.STATUS_REJECTED_ID;
                        }


                        HistoryLog.ApprovedBy = tentativeVariationVM.ApprovedBy;
                        HistoryLog.CreatedDate = DateTime.Now;
                        HistoryLog.pro_ProjectId = tentativeVariationVM.pro_ProjectId;
                        HistoryLog.TabMenuId = tentativeVariationVM.TabMenuId;

                        dbContext.pro_ApprovedLogHistory.Add(HistoryLog);

                        //dbProjectInfo = MapperService.AutoMapperGenericsHelper<ProjectInfoVM, ProjectInfo>.MappingToEdit(projectMaster.projectInfo, dbProjectInfo);

                        //dbContext.Entry(dbProjectInfo).State = System.Data.Entity.EntityState.Modified;
                        dbContext.SaveChanges();
                        resultUpdate = dbProjectInfo.pro_ProjectId;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return resultUpdate;
        }

        public int AddUpdateNegotiationRate(NegotiationRateVM negotiationRateVM)
        {
            int resultUpdate = 0;
            try
            {

                pro_Tran_Project projectMaster = new pro_Tran_Project();
                using (var dbContext = new NoidaPMSEntities())
                {

                    var dbProjectInfo = new pro_Tran_Project();
                    if (negotiationRateVM.TranPro_pro_ProjectId > 0)
                    {
                        dbProjectInfo = dbContext.pro_Tran_Project.Where(r => r.TranPro_pro_ProjectId == negotiationRateVM.TranPro_pro_ProjectId).FirstOrDefault();


                        dbProjectInfo.TranPro_NegotiationRate = negotiationRateVM.TranPro_NegotiationRate;
                        dbProjectInfo.TranPro_NegotiationInitiatedDate = negotiationRateVM.TranPro_NegotiationInitiatedDate;
                        //dbProjectInfo.ApprovedBy = negotiationRateVM.ApprovedBy;
                        //dbProjectInfo.ApprovedFlag = negotiationRateVM.ApprovedFlag;
                        dbProjectInfo.TranPro_NegotiationInitiatedDate = negotiationRateVM.TranPro_NegotiationInitiatedDate;

                        //dbProjectInfo = MapperService.AutoMapperGenericsHelper<NegotiationRateVM, pro_Tran_Project>.MappingToEdit(negotiationRateVM, dbProjectInfo);

                        //dbContext.Entry(dbProjectInfo).State = System.Data.Entity.EntityState.Modified;

                        #region log
                        var dbProjectInfoMain = new ProjectInfo();
                        dbProjectInfoMain = dbContext.ProjectInfoes.Where(r => r.pro_ProjectId == negotiationRateVM.TranPro_pro_ProjectId).FirstOrDefault();
                        if (dbProjectInfoMain != null)
                        {
                            dbProjectInfoMain.ApprovedBy = negotiationRateVM.ApprovedBy;
                            dbProjectInfoMain.Is_Draft = negotiationRateVM.Is_Draft;
                            // dbProjectInfoMain.ApprovedFlag = null;
                            dbProjectInfoMain.ApprovedFlag = negotiationRateVM.ApprovedFlag;
                            dbProjectInfoMain.pro_ApprovalDate = negotiationRateVM.ApproveDate;
                        }

                        var HistoryLog = new pro_ApprovedLogHistory();
                        
                        if (negotiationRateVM.Is_Draft == true && negotiationRateVM.ApprovedFlag == null)
                        {
                            HistoryLog.Status = PMSConstant.STATUS_DRAFT_ID;
                        }
                        else if (negotiationRateVM.Is_Draft == false && negotiationRateVM.ApprovedFlag == null)
                        {
                            HistoryLog.Status = PMSConstant.STATUS_SUBMIT_ID;
                        }
                        else if (negotiationRateVM.Is_Draft == false && negotiationRateVM.ApprovedFlag != null)
                        {
                            HistoryLog.Status = PMSConstant.STATUS_APPROVED_ID;
                        }
                        HistoryLog.ApprovedBy = negotiationRateVM.ApprovedBy;
                        HistoryLog.CreatedDate = DateTime.Now;
                        HistoryLog.pro_ProjectId = negotiationRateVM.TranPro_pro_ProjectId;
                        HistoryLog.TabMenuId = negotiationRateVM.TabMenuId;

                        dbContext.pro_ApprovedLogHistory.Add(HistoryLog);
                        #endregion

                        dbContext.SaveChanges();
                        resultUpdate = Convert.ToInt32(dbProjectInfo.TranPro_pro_ProjectId);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return resultUpdate;
        }

        public int AddUpdateVariationRemark(TentativeVariationVM tentativeVariationVM)
        {
            int resultUpdate = 0;
            try
            {

                ProjectMaster projectMaster = new ProjectMaster();
                using (var dbContext = new NoidaPMSEntities())
                {

                    var dbProjectInfo = new ProjectInfo();
                    if (tentativeVariationVM.pro_ProjectId > 0)
                    {
                        dbProjectInfo = dbContext.ProjectInfoes.Where(r => r.pro_ProjectId == tentativeVariationVM.pro_ProjectId).FirstOrDefault();


                        dbProjectInfo.pro_Variation_Approved_Flag = tentativeVariationVM.pro_Variation_Approved_Flag;
                        dbProjectInfo.pro_Variation_Remark = tentativeVariationVM.pro_Variation_Remark;

                        //dbProjectInfo = MapperService.AutoMapperGenericsHelper<ProjectInfoVM, ProjectInfo>.MappingToEdit(projectMaster.projectInfo, dbProjectInfo);

                        //dbContext.Entry(dbProjectInfo).State = System.Data.Entity.EntityState.Modified;
                        dbContext.SaveChanges();
                        resultUpdate = dbProjectInfo.pro_ProjectId;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return resultUpdate;
        }

        public int AddUpdateNegotiationRemark(NegotiationRateVM negotiationRateVM)
        {
            int resultUpdate = 0;
            try
            {

                pro_Tran_Project projectMaster = new pro_Tran_Project();
                using (var dbContext = new NoidaPMSEntities())
                {

                    var dbProjectInfo = new pro_Tran_Project();
                    if (negotiationRateVM.TranPro_pro_ProjectId > 0)
                    {
                        dbProjectInfo = dbContext.pro_Tran_Project.Where(r => r.TranPro_pro_ProjectId == negotiationRateVM.TranPro_pro_ProjectId).FirstOrDefault();


                        dbProjectInfo.Remark = negotiationRateVM.Remark;
                        dbProjectInfo.ApprovedFlag = negotiationRateVM.ApprovedFlag;

                        //dbProjectInfo = MapperService.AutoMapperGenericsHelper<NegotiationRateVM, pro_Tran_Project>.MappingToEdit(negotiationRateVM, dbProjectInfo);

                        //dbContext.Entry(dbProjectInfo).State = System.Data.Entity.EntityState.Modified;
                        dbContext.SaveChanges();
                        resultUpdate = Convert.ToInt32(dbProjectInfo.TranPro_pro_ProjectId);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return resultUpdate;
        }

        public int AddUpdateProjectRemark(ProjectInfoVM projectInfovm)
        {
            int resultUpdate = 0;
            try
            {

                ProjectInfo projectMaster = new ProjectInfo();
                using (var dbContext = new NoidaPMSEntities())
                {

                    var dbProjectInfo = new ProjectInfo();
                    var dbpro_ApprovedLogHistory = new pro_ApprovedLogHistory();
                    var dbpro_ApprovedLogHistoryVM = new pro_ApprovedLogHistoryVM();
                    if (projectInfovm.pro_ProjectId > 0)
                    {
                        dbProjectInfo = dbContext.ProjectInfoes.Where(r => r.pro_ProjectId == projectInfovm.pro_ProjectId).FirstOrDefault();


                        dbProjectInfo.Remark = projectInfovm.Remark;
                        dbProjectInfo.ApprovedFlag = projectInfovm.ApprovedFlag;
                        dbProjectInfo.ApproveDate = DateTime.Now;


                        dbpro_ApprovedLogHistory.pro_ProjectId = projectInfovm.pro_ProjectId;
                        dbpro_ApprovedLogHistory.TabMenuId = projectInfovm.TabMenuId;
                        dbpro_ApprovedLogHistory.Remark = projectInfovm.Remark;

                        if (projectInfovm.ApprovedFlag == true)
                        { dbpro_ApprovedLogHistory.Status = PMSConstant.STATUS_APPROVED_ID; }
                        else if (projectInfovm.ApprovedFlag == false) { dbpro_ApprovedLogHistory.Status = PMSConstant.STATUS_REJECTED_ID; }

                        dbpro_ApprovedLogHistory.ApproveDate = DateTime.Now;
                        dbpro_ApprovedLogHistory.CreatedDate = DateTime.Now;


                        dbContext.pro_ApprovedLogHistory.Add(dbpro_ApprovedLogHistory);

                        dbContext.SaveChanges();
                        resultUpdate = Convert.ToInt32(dbProjectInfo.pro_ProjectId);
                    }

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return resultUpdate;
        }

        #endregion



        #region workcode
        public List<ProjectInfoVM> GetAllPropertiesDetails()
        {
            var allPropertyVM = new List<ProjectInfoVM>();
            try
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    var allProperty = dbContext.ProjectInfoes.ToList();
                    allPropertyVM = MapperService.AutoMapperGenericsHelper<ProjectInfo, ProjectInfoVM>.ConvertToListViewEntity(allProperty);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return allPropertyVM;
        }
        public List<SelectList> GetWorkCodeCategoryId(int ProjectCategory, int workCircleId)
        {
            var getAllConfigVal = new List<SelectList>();
            try
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    if (ProjectCategory != 0)
                    {
                        getAllConfigVal = (from wc in dbContext.WorkCodes
                                               //join eng in dbContext.MasterDataConfigs on wc.ProjectType equals eng.config_Id into engm
                                           join pbad in dbContext.PrimaryBudgetAllocationDetails on wc.WorkId equals pbad.WorkCodeId
                                           where pbad.DepartmentId == ProjectCategory && pbad.WorkCircleId == workCircleId// && pbad .IsActive== true 
                                           select new SelectList
                                           {
                                               Value = wc.WorkId,
                                               Text = wc.WorkCodeId
                                           }).Distinct().ToList();
                    }
                    else
                    {
                        getAllConfigVal = (from wc in dbContext.WorkCodes
                                               //join eng in dbContext.MasterDataConfigs on wc.ProjectType equals eng.config_Id into engm
                                           join pbad in dbContext.PrimaryBudgetAllocationDetails on wc.WorkId equals pbad.WorkCodeId
                                           //where pbad.DepartmentId == ProjectCategory// && pbad .IsActive== true 
                                           select new SelectList
                                           {
                                               Value = wc.WorkId,
                                               Text = wc.WorkCodeId
                                           }).Distinct().ToList();
                    }

                    return getAllConfigVal;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public List<SelectList> GetProjectTypeByCategoryId(int ProjectCategory)
        {
            try
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    //var WorkCircleMasterDetails = dbContext.WorkCircleMasters.Where(i => i.ProjectCategory == ProjectCategory).ToList();
                    //WorkCircleMasterVM = MapperService.AutoMapperGenericsHelper<WorkCircleMaster, WorkCircleMasterVM>.ConvertToListViewEntity(WorkCircleMasterDetails);
                    var getAllConfigVal = (from wc in dbContext.PMSConfigurations
                                               //join m in dbContext.MasterDataConfigs on wc.ProjectType equals m.config_Id

                                           //join eng in dbContext.MasterDataConfig_PMS on wc.ProjectType equals eng.config_Id into engm
                                           //from e in engm.DefaultIfEmpty()

                                           where wc.ConfigType == "ProjectType"
                                           select new SelectList
                                           {
                                               Value = wc.ConfigId.Value,
                                               Text = wc.ConfigValue
                                           }).Distinct().ToList();

                    return getAllConfigVal;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            //return getAllConfigVal;
        }



        public List<SelectList> GetProjectTypeByCategoryId()
        {
            try
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    var getAllConfigVal = (from eng in dbContext.PMSConfigurations
                                           where eng.ConfigType == "ProjectType"
                                           select new SelectList
                                           {
                                               Value = eng.ConfigId.Value,
                                               Text = eng.ConfigValue
                                           }).Distinct().ToList();

                    return getAllConfigVal;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public List<SelectList> GetVillSectorFlagForDropDown(int ProjectCategory, int ProjectType)
        {

            try
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    var getAllConfigVal = (from wc in dbContext.DivisionMasters
                                           join details in dbContext.DivisionAreaMasters on wc.DivisionId equals details.DivisionId into detailsleft
                                           from e in detailsleft.DefaultIfEmpty()
                                           where wc.DivisionId == ProjectCategory //&& wc.ProjectType == ProjectType
                                           select new SelectList
                                           {
                                               Value = e.VillageId != null ? 1 : 0,
                                               Text = e.VillageId != null ? "Village" : "Sector"
                                           }).Distinct().ToList();

                    return getAllConfigVal;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            //return getAllConfigVal;
        }



        public List<SelectList> GetWorkCircleByCategoryId(int ProjectCategory)
        {
            try
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    //var WorkCircleMasterDetails = dbContext.WorkCircleMasters.Where(i => i.ProjectCategory == ProjectCategory).ToList();
                    //WorkCircleMasterVM = MapperService.AutoMapperGenericsHelper<WorkCircleMaster, WorkCircleMasterVM>.ConvertToListViewEntity(WorkCircleMasterDetails);
                    var getAllConfigVal = (from wc in dbContext.DivisionMasters
                                           where wc.DivisionId == ProjectCategory
                                           select new SelectList
                                           {
                                               Value = wc.DivisionId,
                                               Text = wc.DivisionName
                                           }).ToList();

                    return getAllConfigVal;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }



        public List<SelectList> GetWorkCircleByCategoryId(int VillSectorValue, int ProjectCategory, int ProjectType, string SectorVillage, int CurrentUserId)
        {
            List<int?> doc = new List<int?>();
            var DepartmentList = GetUserDepartmentList(CurrentUserId);
            if (DepartmentList.Count > 0)
            {
                foreach (var item in DepartmentList)
                {
                    doc.Add(item.DepartmentId);
                }
            }

            using (var dbContext = new NoidaPMSEntities())
            {

                List<int> arraySectorVillage = new List<int>();
                var lstQuery = SectorVillage.Split(',');
                foreach (var x in lstQuery)
                {
                    if (x != "" && x != "0")
                    {
                        int newValue = Convert.ToInt32(x);
                        arraySectorVillage.Add(Convert.ToInt32(newValue));
                    }
                }

                // Commend the logic. since on others tab, balank values comes. i.e 2,,,5
                //List<int> arraySectorVillage = SectorVillage.Split(',').Select(Int32.Parse).ToList();

                if (VillSectorValue == 0)
                {

                    var getAllConfigVal = (from wc in dbContext.DivisionMasters
                                               //join wcd in dbContext.WorkCircleDetails_PMS on wc.WorkCircleCode equals wcd.WorkCircleCode
                                           where wc.DivisionId == ProjectCategory
                                           // //&& wc.ProjectType == ProjectType
                                           //&& arraySectorVillage.Contains((int)wcd.SectorID)
                                           && doc.Contains(wc.PIMSDeptId)
                                           && wc.IsActive == true
                                           select new SelectList
                                           {
                                               Value = wc.DivisionId,
                                               Text = wc.DivisionName
                                           }).Distinct().ToList();

                    //getAllConfigVal = getAllConfigVal.Where(x => arraySectorVillage.Contains(x.SectorID));
                    return getAllConfigVal;

                }
                else
                {
                    var getAllConfigVal = (from wc in dbContext.DivisionMasters
                                               //join wcd in dbContext.WorkCircleDetails_PMS on wc.WorkCircleCode equals wcd.WorkCircleCode
                                           where wc.DivisionId == ProjectCategory
                                           // // && wc.ProjectType == ProjectType
                                           //&& arraySectorVillage.Contains((int)wcd.VillageID)
                                           && wc.IsActive == true
                                           && doc.Contains(wc.PIMSDeptId)
                                           select new SelectList
                                           {
                                               Value = wc.DivisionId,
                                               Text = wc.DivisionName
                                           }).Distinct().ToList();
                    return getAllConfigVal;
                }

            }
        }
        //var sectorvillageArray = SectorVillage.Split(',');
        //var lst = new List<SelectList>(); 
        //try
        //{
        //    using (var dbContext = new NoidaPMSEntities())
        //    {
        //        if (VillSectorValue == 0)
        //        {
        //            foreach (var x in sectorvillageArray)
        //            {
        //                var getAllConfigVal = (from wc in dbContext.WorkCircleMasters
        //                                       join wcd in dbContext.WorkCircleDetails on wc.WorkCircleCode equals wcd.WorkCircleCode
        //                                       where wc.ProjectCategory == ProjectCategory
        //                                       && wc.ProjectType == ProjectType
        //                                       && wcd.SectorID.ToString() == x.ToString()
        //                                       select new SelectList
        //                                       {
        //                                           Value = wc.WorkCircleCode,
        //                                           Text = wc.WorkCircle
        //                                       }).ToList();
        //                lst.Union(getAllConfigVal);
        //            }
        //            return lst;
        //        }
        //        else
        //        {
        //            foreach (var x in sectorvillageArray)
        //            {
        //                var getAllConfigVal = (from wc in dbContext.WorkCircleMasters
        //                                       join wcd in dbContext.WorkCircleDetails on wc.WorkCircleCode equals wcd.WorkCircleCode
        //                                       where wc.ProjectCategory == ProjectCategory
        //                                       && wc.ProjectType == ProjectType
        //                                       && wcd.VillageID.ToString() == x.ToString()
        //                                       select new SelectList
        //                                       {
        //                                           Value = wc.WorkCircleCode,
        //                                           Text = wc.WorkCircle
        //                                       }).ToList();
        //                lst.Union(getAllConfigVal);
        //            }
        //            return lst;
        //        }
        //    }
        //}
        //catch (Exception ex)
        //{
        //    throw ex;
        //}

        public List<int?> GetAllSectorsFromWorkCircle(int VillSectorValue, int ProjectCategory, int ProjectType, int ProjectID)
        {
            try
            {
                var _sectorString = "";
                var _sectorLst = new List<int?>();
                using (var dbContext = new NoidaPMSEntities())
                {
                    //if(VillSectorValue ==1)
                    if (VillSectorValue == 0)
                    {
                        _sectorLst = (from wc in dbContext.DivisionMasters
                                      join wcd in dbContext.DivisionAreaMasters on wc.DivisionId equals wcd.DivisionId
                                      where wc.DivisionId == ProjectCategory //&& wc.ProjectType == ProjectType
                                      && wcd.SectorId != null && wcd.SectorId != 0
                                      select wcd.SectorId != null ? (wcd.SectorId) : 0
                                               ).Distinct().ToList();
                    }
                    else
                    {
                        _sectorLst = (from wc in dbContext.DivisionMasters
                                      join wcd in dbContext.DivisionAreaMasters on wc.DivisionId equals wcd.DivisionId
                                      where wc.DivisionId == ProjectCategory //&& wc.ProjectType == ProjectType
                                      && wcd.VillageId != null && wcd.VillageId != 0
                                      select wcd.VillageId != null ? (wcd.VillageId) : 0
                                         ).Distinct().ToList();
                    }
                    return _sectorLst;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #endregion

        public List<SelectList> GetPMSCategory() // List
        {
            try
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    var DepartmentMaster = dbContext.DepartmentMasters.Where(i => i.IsWorkCircle == true).ToList();
                    //WorkCircleMasterVM = MapperService.AutoMapperGenericsHelper<WorkCircleMaster, WorkCircleMasterVM>.ConvertToListViewEntity(WorkCircleMasterDetails);
                    var getAllConfigVal = (from dm in DepartmentMaster
                                           select new SelectList
                                           {
                                               Value = dm.DepartmentId,
                                               Text = dm.DepartmentName
                                           }).ToList();

                    return getAllConfigVal;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public string ProjectDraftTypeName(int ProjectID)
        {
            try
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    var project = dbContext.ProjectInfoes.Where(x => x.pro_ProjectId == ProjectID).FirstOrDefault();
                    var draftName = project.Is_Draft == true ? PMSConstant.STATUS_DRAFT : (project.ApprovedFlag == true ? "A" : (project.ApprovedFlag == false ? "R" : "W"));
                    return draftName;
                }
            }
            catch (Exception)
            {

                throw;
            }
        }

        public List<int?> GetWorkCircleMasterList(List<int?> deptlist)
        {
            List<int?> list = new List<int?>();
            using (var dbContext = new NoidaPMSEntities())
            {
                var data = dbContext.DivisionMasters.Where(m => m.IsActive == true && deptlist.Contains(m.PIMSDeptId)).ToList();
                foreach (var item in data)
                {
                    list.Add(item.DivisionId);
                }
                return list;
            }
        }

        public List<ProjectInfoVM> GetAllProjectDataByDept(int loginUserId, int? Type)
        {
            List<int?> doc = new List<int?>();
            var DepartmentList = GetUserDepartmentList(loginUserId);
            var list = new List<ProjectInfoVM>();
            if (DepartmentList.Count > 0)
            {
                foreach (var item in DepartmentList)
                {
                    doc.Add(item.DepartmentId);
                }
            }
            var workCircleList = GetWorkCircleMasterList(doc);
            try
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    var allProject = (from pi in dbContext.ProjectInfoes
                                      join vwProjSector in dbContext.Sector_deatil_withprojectid on pi.pro_ProjectId equals vwProjSector.pro_projectid
                                      where workCircleList.Contains(pi.CircleCodeUID)
                                      select new ProjectInfoVM
                                      {
                                          pro_ProjectId = pi.pro_ProjectId,
                                          pro_ParentProjectId = pi.pro_ParentProjectId,
                                          pro_Name = pi.pro_Name,
                                          pro_StartDate = pi.pro_StartDate,
                                          pro_EndDate = pi.pro_EndDate,
                                          //pro_StackholderName = dbContext.MasterDataConfig_PMS.FirstOrDefault(con => con.config_Id == pi.ProjectDriven).config_MasterDataValue,
                                          pro_ContractorCode = pi.pro_ContractorCode,
                                          //pro_ContractorName = dbContext.Contractors.FirstOrDefault(con => con.con_ContractorId == pi.pro_ContractorCode).con_Name,
                                          pro_ContractorName = (from c in dbContext.PartyMasters join trns in dbContext.pro_Tran_Project on c.PartyId equals trns.TranPro_con_ContractorId where trns.TranPro_pro_ProjectId == pi.pro_ProjectId select c.PartyName).FirstOrDefault(), //dbContext.Contractors.FirstOrDefault(con => con.con_ContractorId == pi.pro_ContractorCode).con_Name,
                                          Is_Draft = pi.Is_Draft,
                                          mileStoneExists = (dbContext.ProjectMileStones.FirstOrDefault(con => con.mil_pro_ProjectId == pi.pro_ProjectId) == null) ? 0 : 1,
                                          pro_status = pi.pro_status,
                                          pro_Status_Name = pi.pro_status == PMSConstant.STATUS_ACTIVE_ID ? PMSConstant.STATUS_ACTIVE : (pi.pro_status == PMSConstant.STATUS_MONITORED_ID ? PMSConstant.STATUS_MONITORED : ((pi.pro_status == PMSConstant.STATUS_CLOSED_ID && pi.ApprovedFlag != null) ? PMSConstant.STATUS_CLOSED : (pi.pro_status == PMSConstant.STATUS_TENDER_PROCESS_ID ? PMSConstant.STATUS_TENDER_PROCESS : PMSConstant.STATUS_ACTIVE))),
                                          //is_Draft_Name = pi.Is_Draft == true ? StatusType.s_draft : string.Empty
                                          pro_IsActive = (dbContext.pro_ApprovedLogHistory.Where(x => x.pro_ProjectId == pi.pro_ProjectId && x.Status == PMSConstant.STATUS_APPROVED_ID).ToList().Count > 0) ? 1 : 0,
                                          is_Draft_Name = pi.Is_Draft == true ? PMSConstant.STATUS_DRAFT : (pi.ApprovedFlag == true ? "Approved" : (pi.ApprovedFlag == false ? "Rejected" : "Waiting for Approval")),
                                          ApprovedFlag = pi.ApprovedFlag,
                                          pro_AddedBy = pi.pro_AddedBy,
                                          ApprovedBy = pi.ApprovedBy,
                                          pro_Department = pi.EngineeringDepartment,
                                          Work_circle_name = vwProjSector.SectorName,
                                          //dep_Name = pi.EngineeringDepartment > 0 ? dbContext.MasterDataConfig_PMS.Where(x => x.config_Id == pi.EngineeringDepartment).Select(x => x.config_MasterDataValue).FirstOrDefault() : string.Empty,
                                          IsVillage = pi.pro_Is_Village == true ? "Yes" : "No",
                                          WorkCircleName = dbContext.DivisionMasters.Where(x => x.DivisionId == pi.CircleCodeUID).Select(c => c.DivisionName).FirstOrDefault()
                                      }).ToList();
                    if (Type == 1)
                    {
                        list = allProject.Where(a => (a.pro_Status_Name == PMSConstant.STATUS_ACTIVE || a.pro_Status_Name == PMSConstant.STATUS_MONITORED) && a.is_Draft_Name != PMSConstant.STATUS_REJECTED).ToList();
                    }
                    else if (Type == 2)
                    {
                        list = allProject.Where(a => a.pro_Status_Name == PMSConstant.STATUS_CLOSED && a.is_Draft_Name != PMSConstant.STATUS_REJECTED).ToList();
                    }
                    else if (Type == 3)
                    {
                        list = allProject.Where(a => a.is_Draft_Name == PMSConstant.STATUS_REJECTED).ToList();
                    }
                    else
                    {
                        list = allProject;
                    }
                    return list;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSourceResult GetInvoiceDataListAsDataSource(DataSourceRequest request, InvoiceViewModel invoice)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                //var inprocessName = generalAccessor.GetConfigValuesListByTypeName(MasterDataTypeName.Invoice_Process);
                var list = (from invoiceDetail in dbContext.InvoiceDetails
                            join dept in dbContext.DepartmentMasters on invoiceDetail.CategoryID equals dept.DepartmentId
                            join wcode in dbContext.WorkCodes on invoiceDetail.WorkCodeID equals wcode.WorkId
                            from wcircle in dbContext.DivisionMasters.Where(c => c.DivisionId == wcode.WorkDepartmentId).DefaultIfEmpty()
                            select new InvoiceViewModel
                            {
                                InvoiceId = invoiceDetail.inv_Id,
                                //InvoiceProjectId = invoiceDetail.inv_pro_ProjectId,
                                InvoiceNo = invoiceDetail.inv_InvoiceNo,
                                InvoiceEntryDate = invoiceDetail.inv_InvoiceDate,
                                //InvoiceAmount = invoiceDetail.inv_InvoiceAmount,
                                //CGST_Input = invoiceDetail.inv_CGST,
                                //SGST_Input = invoiceDetail.inv_SGST,
                                //IGST_Input = invoiceDetail.inv_IGST,
                                //InvoiceTotalAmount = invoiceDetail.inv_TotalAmount,
                                //InvoicePaidAmount = invoiceDetail.inv_AmountPaid,
                                //InvoiceDocumentPath = invoiceDetail.inv_InvoicePath,
                                //AmountPaidDate = invoiceDetail.inv_AmountPaidDate,
                                //InvoiceProcessId = invoiceDetail.inv_Process,
                                //InvoiceCreatedDate = invoiceDetail.inv_SystemCreatedDate,
                                //InvoiceModifiedDate = invoiceDetail.inv_LastModifiedDate,
                                //InvoiceAddedBy = invoiceDetail.inv_AddedBy,
                                //InvoiceUpdatedBy = invoiceDetail.inv_UpdatedBy,
                                //IsInvoiceActive = invoiceDetail.inv_IsActive,
                                //InvoiceProcessName = invoiceDetail.inv_Process != null ? (inprocessName.Where(m => m.config_Id == invoiceDetail.inv_Process).FirstOrDefault() != null ? inprocessName.Where(m => m.config_Id == invoiceDetail.inv_Process).FirstOrDefault().config_MasterDataValue : string.Empty) : string.Empty,

                                //GrossAmount = invoiceDetail.GrossAmount,
                                //IncomeTax = invoiceDetail.IncomeTax,
                                //LabourCess = invoiceDetail.LabourCess,
                                ////CGST = invoiceDetail.inv_CGST, //invoiceDetail.CGST,
                                ////SGST = invoiceDetail.SGST,
                                ////IGST = invoiceDetail.IGST,
                                //Security = invoiceDetail.Security,
                                //MiscellaneousDeposit = invoiceDetail.MiscellaneousDeposit,
                                //OtherDeductionOrRecoveryAmount = invoiceDetail.OtherDeductionOrRecoveryAmount,
                                //NetAmount = invoiceDetail.NetAmount,
                                //Department = dept.DepartmentName,
                                DepartmentId = dept.DepartmentId,
                                WorkCodeId = wcode.WorkCodeId,
                                //WorkCodeDescription = wcode.WorkCodeDescription,
                                WorkCircle = wcircle.DivisionName,
                                //WorkCircleId = wcircle.WorkCircleCode
                            });
                return list?.ToDataSourceResult(request);
            }
        }

        public List<SelectList> GetProjectAwardedThroughList()
        {
            try
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    //var getAllConfigVal = (from eng in dbContext.MasterDataConfig_PMS
                    //                       where eng.config_MasterDataTypeName == FilterTypeName.Work_Award_Through
                    //                       select new SelectList
                    //                       {
                    //                           Value = eng.config_Id,
                    //                           Text = eng.config_MasterDataValue
                    //                       }).ToList();

                    var getAllConfigVal = (from eng in dbContext.PMSConfigurations
                                           where eng.ConfigType.ToUpper() == PMSConstant.CONFIG_WORK_AWARD_THROUGH.ToUpper()
                                           select new SelectList
                                           {
                                               Value = eng.ConfigId.Value,
                                               Text = eng.ConfigValue
                                           }).ToList();

                    return getAllConfigVal;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
