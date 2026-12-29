using Kendo.Mvc.UI;
using NST.Noida.ERP.PMS.Models.AdminModel;
using NST.Noida.ERP.PMS.Models.BusinessModels;
using NST.Noida.ERP.PMS.Models.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.PMS.DataAccess.ProjectAccessors
{
    public interface IProjectAccessor
    {
        int AddNewProject(ProjectMaster projectMaster);
        List<ProjectInfoVM> GetAllProjects();
        ProjectInfoVM GetProjectDetailsByProjectId(int projectId);
        ProjectMaster GetAllProjectDetailsByProjectId(int projectId);

        ProjectInfoVM GetDataForButtonsByProjectId(int projectId);
        ProjectMaster GetViewAllProjectDetailsByProjectId(int projectId);

        void DeleteProTranNIT(List<pro_Tran_NITVM> proTranNITs);

        List<ProjectImageVM> DeleteAllImagesById(int[] imageId);


        #region New Code on 09 November 2018
        bool AddUpdateNITRates(ProjectInfo_NITVM nitRateList);
        bool AddUpdateProjectTeam(ProjectInfo_TeamVM projectTeam);
        int AddUdateWorkCodeDetails(pro_Tran_WorkCodeVM workCodeList);
        //int AddUdateContractorDetails(pro_Tran_ProjectVM contractorDetails);
        int AddUdateContractorDetails(ContractorWithPDFVM contractorDetails);
        #endregion
        int ContractorBondAlreadyExist(ContractorWithPDFVM contractorDetails);  
        ProjectInfo_TeamVM GetProjectTeamDataByProjectId(int projectId);

        ProjectInfo_NITVM GetNITRatesDataByProjectId(int projectId);

        pro_Tran_ProjectVM GetContractorpro_Tran_ProjectDataByProjectId(int projectId);

        //List<pro_Tran_WorkCodeVM> (int projectId);

        bool UpdateProject(int ProjectId);

        int AddUpdateVariation(TentativeVariationVM tentativeVariationVM);
        int AddUpdateNegotiationRate(NegotiationRateVM negotiationRateVM);

        int AddUpdateVariationRemark(TentativeVariationVM tentativeVariationVM);
        int AddUpdateNegotiationRemark(NegotiationRateVM negotiationRateVM);

        int AddUpdateProjectRemark(ProjectInfoVM projectInfo);

        #region workcode
        List<ProjectInfoVM> GetAllPropertiesDetails();
        #endregion

        int GetViewAllProjectDetailsByProjectIde_Enabled(int projectId);

        List<SelectList> GetProjectTypeByCategoryId(int ProjectCategory);
        List<SelectList> GetProjectTypeByCategoryId();
        List<SelectList> GetVillSectorFlagForDropDown(int ProjectCategory, int ProjectType);

        List<SelectList> GetWorkCircleByCategoryId(int ProjectCategory);
        List<SelectList> GetWorkCodeCategoryId(int ProjectCategory, int workCircleId);

        List<int?> GetAllSectorsFromWorkCircle(int VillSectorValue, int ProjectCategory, int ProjectType, int ProjectID);

        List<ApprovedRejectCommentVM> ApproveRejectComments(int projectId);


        List<SelectList> GetWorkCircleByCategoryId(int VillSectorValue, int ProjectCategory, int ProjectType, string SectorVillage, int CurrentUserId);
        //List<ApprovedRejectCommentVM> ApproveRejectComments();

        List<SelectList> GetPMSCategory();

        string ProjectDraftTypeName(int ProjectID);

        List<UmUserDepartmentTran> GetUserDepartmentList(int loginId);
        List<ProjectInfoVM> GetAllProjectDataByDept(int loginUserId,int? Type);
        DataSourceResult GetInvoiceDataListAsDataSource(DataSourceRequest request, InvoiceViewModel invoice);
        List<SelectList> GetProjectAwardedThroughList();
    }
}
