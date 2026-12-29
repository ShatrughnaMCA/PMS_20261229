using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using NST.Noida.ERP.PMS.BusinessLogics.ProjectServices;
using NST.Noida.ERP.PMS.DataAccess.ProjectAccessors;
using NST.Noida.ERP.PMS.Models.BusinessModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NST.Noida.ERP.PMS.BusinessLogics.ProjectMilestoneService;
using NST.Noida.ERP.PMS.Models.Common;
//using NST.Noida.ERP.PMS.Common.Constants;
//using NST.Noida.ERP.FMS.Service.Setup;

namespace NST.Noida.ERP.PMS.BusinessLogics.ProjectServices
{
    public class ProjectService : IProjectService
    {
        IProjectAccessor projectAccessor = null; IProjectMilestoneService projectMilestoneService = null;
        //private readonly IFMSSetupService _fMSSetup;
        public ProjectService()
        {
            projectAccessor = new ProjectAccessors();
            projectMilestoneService = new ProjectMilestoneService.ProjectMilestoneService();
        }

        public int AddNewProject_New(ProjectMaster projectMaster)
        {
            return 1;

        }




        #region new code on 09 November 2018

        public bool AddUpdateNITRates(ProjectInfo_NITVM nitRateList)
        {
            bool resultUpdate = false;
            resultUpdate = projectAccessor.AddUpdateNITRates(nitRateList);
            return resultUpdate;
        }
        public bool AddUpdateProjectTeam(ProjectInfo_TeamVM projectInfo_TeamVM)
        {
            bool resultUpdate = false;
            resultUpdate = projectAccessor.AddUpdateProjectTeam(projectInfo_TeamVM);
            return resultUpdate;
        }

        public int AddUdateWorkCodeDetails(pro_Tran_WorkCodeVM workCodeList)
        {
            int resultUpdate = 0;
            resultUpdate = projectAccessor.AddUdateWorkCodeDetails(workCodeList);
            return resultUpdate;
        }
        //public int AddUdateContractorDetails(pro_Tran_ProjectVM workCodeList)
        public int AddUdateContractorDetails(ContractorWithPDFVM contractorList)
        {
            int resultUpdate = 0;
            resultUpdate = projectAccessor.AddUdateContractorDetails(contractorList);
            return resultUpdate;
        }
        public int ContractorBondAlreadyExist(ContractorWithPDFVM contractorList)
        {
            int resultUpdate = 0;
            resultUpdate = projectAccessor.ContractorBondAlreadyExist(contractorList);
            return resultUpdate;
        }

        public int EnabledDisabledSubmit(int projectid)
        {

            int resultcount = projectAccessor.GetViewAllProjectDetailsByProjectIde_Enabled(projectid);


            return resultcount;
        }

        #endregion


        public bool UpdateProject(int ProjectId)
        {
            bool resultUpdate = false;
            resultUpdate = projectAccessor.UpdateProject(ProjectId);
            return resultUpdate;
        }

        //public bool GetPartyData()
        //{
        //    var data = _fMSSetup.GetKendoGrid<>(1104);
        //    return data.PartyId > 0;
        //}


        public int AddNewProject(ProjectMaster projectMaster)
        {
            List<pro_Tran_NITVM> deleteNITs = new List<pro_Tran_NITVM>();
            foreach (var nit in projectMaster.pro_Tran_NIT.ToList())
            {
                if (nit.Nit_IsEdited == false)
                {
                    deleteNITs.Add(nit);
                }
            }
            projectAccessor.DeleteProTranNIT(deleteNITs);

            int projectId = projectAccessor.AddNewProject(projectMaster);


            //if (string.IsNullOrEmpty(projectMaster.projectInfo.pro_ProjectId.ToString()) || projectMaster.projectInfo.pro_ProjectId == 0)
            //{
            //    if ((bool)!projectMaster.projectInfo.Is_Draft)
            //    {
            //        projectMaster.projectInfo.pro_ProjectId = projectId;
            //        if (projectId > 0)
            //        {
            //            projectMilestoneService.AddAllMilestonesService(projectMaster.projectInfo);
            //        }
            //    }
            //}
            //else
            //{
            //    if ((bool)!projectMaster.projectInfo.Is_Draft)
            //    {
            //        if (projectMaster.projectInfo.pro_ProjectId > 0)
            //        {
            //            var IsMilestoneExists = projectMilestoneService.GetMilestonesListByProjectId(projectMaster.projectInfo.pro_ProjectId).Count() > 0;
            //            if (!IsMilestoneExists)
            //            {
            //                projectMilestoneService.AddAllMilestonesService(projectMaster.projectInfo);
            //            }
            //        }
            //    }
            //}

            if (projectId > 0)
            {
                if ((bool)projectMaster.projectInfo.Is_Draft)
                {
                    var IsMilestoneExists = projectMilestoneService.GetMilestonesListByProjectId(projectMaster.projectInfo.pro_ProjectId).Count() > 0;
                    if (!IsMilestoneExists)
                    {
                        projectMaster.projectInfo.pro_ProjectId = projectId;
                        projectMilestoneService.AddAllMilestonesService(projectMaster.projectInfo);






                    }
                }
            }

            return projectId;
        }

        // Bind Project to drop down list
        public List<ProjectInfoVM> BindProjects(int logedInUserId = 0)
        {
            #region Previous Code
            //var projectDetails = projectAccessor.GetAllProjects();
            //projectDetails = projectDetails.OrderBy(x => x.pro_Name).Where(x => x.Is_Draft == false).ToList(); // Is Draft Status
            //projectDetails = projectDetails.OrderBy(x => x.pro_Name).Where(x => x.pro_status != Common.Constants.StatusType.closed).ToList(); // Project Closure status
            //return projectDetails;
            #endregion end

            #region Now, only those project bind which once approved.
            string _logedInUserId = logedInUserId.ToString();
            var vprojectDetails = projectAccessor.GetAllProjects();//
           // vprojectDetails = vprojectDetails.Where(x => x.pro_IsActive == 1 && (x.pro_AddedBy.ToString() == logedInUserId.ToString() || x.ApprovedBy.ToString() == logedInUserId.ToString()) && x.ApprovedFlag != false).ToList();
            //projectDetails = projectDetails.OrderBy(x => x.pro_Name).Where(x => x.Is_Draft == false).ToList(); // Is Draft Status
           // vprojectDetails = vprojectDetails.OrderBy(x => x.pro_Name).Where(x => x.pro_status != Common.Constants.StatusType.closed).ToList(); // Project Closure status
            return vprojectDetails;
            #endregion end
        }

        public DataSourceResult GetAllProjects(int projectParentId, int loginUserId, DataSourceRequest request)
        {
            var projects = projectAccessor.GetAllProjects().Where(x => x.pro_AddedBy.ToString() == loginUserId.ToString() || x.ApprovedBy == loginUserId);

            int count = 0;
            foreach (var x in projects)
            {
                if (x.pro_ProjectId == 1276)
                {
                    int xq = 0;
                }
                ++count;
                x.SNo = count;
                //x.is_Draft_Name = x.is_Draft_Name == ApproveStatusHistory.Approved.ToString()
                //                                                  ? "Approved"
                //                                                  : (x.is_Draft_Name == ApproveStatusHistory.Rejected.ToString()
                //                                                  ? "Rejected"
                //                                                  : (x.is_Draft_Name == ApproveStatusHistory.Draft.ToString()
                //                                                  ? "Draft"
                //                                                  : (x.is_Draft_Name == ApproveStatusHistory.Submit.ToString()
                //                                                  ? "Sending For Approval"
                //                                                  : "")));

            }
            if (projects.Any())
            {
                // Only project no sub project
                projects = projects.Where(proj => proj.pro_ParentProjectId == projectParentId || proj.pro_ParentProjectId == null).ToList();
            }
            return projects.ToDataSourceResult(request);
        }

        // Get project basic details for partial view
        public ProjectInfoVM GetProjectDetailsByProjectId(int projectId)
        {
            return projectAccessor.GetProjectDetailsByProjectId(projectId);
        }

        // Get project all details in case of view project and edit project
        public ProjectMaster GetAllProjectDetailsByProjectId(int projectId)
        {
            var allProjectDetails = new ProjectMaster();
            if (projectId > 0)
            {
                var projectDetails = projectAccessor.GetAllProjectDetailsByProjectId(projectId);
                if (projectDetails != null)
                {
                    if (projectDetails.projectInfo != null)
                    {
                        //if in case project have milestone it should not be editable
                        //if (projectDetails.projectInfo.mileStoneExists == 0)
                        //{
                        allProjectDetails = projectDetails;
                        //}
                    }
                }
            }
            return allProjectDetails;
        }

        public ProjectInfoVM GetDataForButtonsByProjectId(int projectId)
        {
            var allProjectDetails = new ProjectInfoVM();
            if (projectId > 0)
            {
                var projectDetails = projectAccessor.GetDataForButtonsByProjectId(projectId);
                if (projectDetails != null)
                {
                    if (projectDetails != null)
                    {
                        allProjectDetails = projectDetails;
                    }
                }
            }
            return allProjectDetails;
        }

        public ProjectMaster GetViewAllProjectDetailsByProjectId(int projectId)
        {
            var allProjectDetails = new ProjectMaster();
            if (projectId > 0)
            {
                var projectDetails = projectAccessor.GetViewAllProjectDetailsByProjectId(projectId);
                if (projectDetails != null)
                {
                    if (projectDetails.projectInfo != null)
                    {
                        allProjectDetails = projectDetails;
                    }
                }
            }
            return allProjectDetails;
        }

        public ProjectMaster GetViewAllProjectDetailsByProjectIde_Enabled(int projectId)
        {
            var allProjectDetails = new ProjectMaster();
            if (projectId > 0)
            {
                var projectDetails = projectAccessor.GetViewAllProjectDetailsByProjectId(projectId);
                if (projectDetails != null)
                {
                    if (projectDetails.projectInfo != null)
                    {
                        allProjectDetails = projectDetails;
                    }
                }
            }
            return allProjectDetails;
        }

        public List<ProjectImageVM> DeleteAllImagesById(int[] idToDelete)
        {
            List<ProjectImageVM> result = new List<ProjectImageVM>();
            result = projectAccessor.DeleteAllImagesById(idToDelete);
            return result;
        }

        public ProjectInfo_TeamVM GetProjectTeamDataByProjectId(int projectId)
        {
            return projectAccessor.GetProjectTeamDataByProjectId(projectId);
        }

        public ProjectInfo_NITVM GetNITRatesDataByProjectId(int projectId)
        {
            return projectAccessor.GetNITRatesDataByProjectId(projectId);
        }

        public pro_Tran_ProjectVM GetContractorpro_Tran_ProjectDataByProjectId(int projectId)
        {
            return projectAccessor.GetContractorpro_Tran_ProjectDataByProjectId(projectId);
        }

        public int AddUpdateVariation(TentativeVariationVM tentativeVariationVM)
        {
            return projectAccessor.AddUpdateVariation(tentativeVariationVM);
        }
        public int AddUpdateNegotiationRate(NegotiationRateVM negotiationRateVM)
        {
            return projectAccessor.AddUpdateNegotiationRate(negotiationRateVM);
        }

        public int AddUpdateVariationRemark(TentativeVariationVM tentativeVariationVM)
        {
            return projectAccessor.AddUpdateVariationRemark(tentativeVariationVM);
        }

        public int AddUpdateNegotiationRemark(NegotiationRateVM negotiationRateVM)
        {
            return projectAccessor.AddUpdateNegotiationRemark(negotiationRateVM);
        }

        public int AddUpdateProjectRemark(ProjectInfoVM projectInfoVM)
        {
            return projectAccessor.AddUpdateProjectRemark(projectInfoVM);
        }

        public List<SelectList> GetProjectTypeByCategoryId(int ProjectCategory)
        {
            return projectAccessor.GetProjectTypeByCategoryId(ProjectCategory);
        }
        public List<SelectList> GetProjectTypeByCategoryId()
        {
            return projectAccessor.GetProjectTypeByCategoryId();
        }

        public List<SelectList> GetWorkCodeCategoryId(int ProjectCategory, int WorkCircleId)
        {
            return projectAccessor.GetWorkCodeCategoryId(ProjectCategory, WorkCircleId);
        }


        public List<SelectList> GetVillSectorFlagForDropDown(int ProjectCategory, int ProjectType = 0)
        {
            return projectAccessor.GetVillSectorFlagForDropDown(ProjectCategory, ProjectType);
        }

        public List<SelectList> GetWorkCircleByCategoryId(int ProjectCategory)
        {
            return projectAccessor.GetWorkCircleByCategoryId(ProjectCategory);
        }

        public DataSourceResult ApproveRejectComments(DataSourceRequest request, int projectId)
        {
            var projectremarks = projectAccessor.ApproveRejectComments(projectId);

            return projectremarks.ToDataSourceResult(request);
        }

        public List<int?> GetAllSectorsFromWorkCircle(int VillSectorValue, int ProjectCategory, int ProjectType, int ProjectID)
        {
            return projectAccessor.GetAllSectorsFromWorkCircle(VillSectorValue, ProjectCategory, ProjectType, ProjectID);
        }
        public List<SelectList> GetWorkCircleByCategoryId(int VillSectorValue, int ProjectCategory, int ProjectType, string SectorVillage,int CurrentUserId)
        {
            return projectAccessor.GetWorkCircleByCategoryId(VillSectorValue, ProjectCategory, ProjectType, SectorVillage, CurrentUserId);
        }

        public List<SelectList> GetPMSCategory() // List
        {
            var categories = projectAccessor.GetPMSCategory();
            return categories;
        }

        public string ProjectDraftTypeName(int ProjectID)
        {
            var draftName = projectAccessor.ProjectDraftTypeName(ProjectID);
            return draftName;
        }

        public DataSourceResult GetAllProjectDataByDept(int parentProjId, int loginUserId, DataSourceRequest request,int? Type)
        {
            var projects = projectAccessor.GetAllProjectDataByDept(loginUserId,Type);
            int count = 0;
            foreach (var x in projects)
            {
                if (x.pro_ProjectId == 1276)
                {
                    int xq = 0;
                }
                ++count;
                x.SNo = count;

            }
            if (projects.Any())
            {
                // Only project no sub project
                projects = projects.Where(proj => proj.pro_ParentProjectId == parentProjId || proj.pro_ParentProjectId == null).ToList();
            }
            return projects.ToDataSourceResult(request);
        }

        public DataSourceResult GetInvoiceDataListAsDataSource(DataSourceRequest request, InvoiceViewModel invoice)
        {
            return projectAccessor.GetInvoiceDataListAsDataSource(request, invoice);
        }

        public List<SelectList> GetProjectAwardedThroughList()
        {
            return projectAccessor.GetProjectAwardedThroughList();
        }
    }
}

