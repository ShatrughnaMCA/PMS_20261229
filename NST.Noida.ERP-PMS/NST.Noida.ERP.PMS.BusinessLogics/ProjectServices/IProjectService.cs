using Kendo.Mvc.UI;
using NST.Noida.ERP.PMS.Models.BusinessModels;
using NST.Noida.ERP.PMS.Models.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.PMS.BusinessLogics.ProjectServices
{
    public interface IProjectService
    {
        int AddNewProject(ProjectMaster projectMaster);

        //List<ProjectInfoVM> BindProjects();
        List<ProjectInfoVM> BindProjects(int logedInUserId = 0);

        //DataSourceResult GetAllProjects(int projectParentId, DataSourceRequest request);
        DataSourceResult GetAllProjects(int projectParentId, int loginUserId, DataSourceRequest request);

        ProjectInfoVM GetProjectDetailsByProjectId(int projectId);

        ProjectMaster GetAllProjectDetailsByProjectId(int projectId);

        ProjectInfoVM GetDataForButtonsByProjectId(int projectId);

        ProjectMaster GetViewAllProjectDetailsByProjectId(int projectId);

        List<ProjectImageVM> DeleteAllImagesById(int[] imageId);


        #region new Code on 09 November 2018
        bool AddUpdateNITRates(ProjectInfo_NITVM nitRateList);
        bool AddUpdateProjectTeam(ProjectInfo_TeamVM projectInfo_TeamVM);
        //bool AddUdateWorkCodeDetails(List<pro_Tran_WorkCodeVM> workCodeList);
        int AddUdateWorkCodeDetails(pro_Tran_WorkCodeVM workCodeList);
        //int AddUdateContractorDetails(pro_Tran_ProjectVM contractorDetails);
        int AddUdateContractorDetails(ContractorWithPDFVM contractorDetails);
        int ContractorBondAlreadyExist(ContractorWithPDFVM contractorDetails);
        int EnabledDisabledSubmit(int projectid);

        ProjectInfo_TeamVM GetProjectTeamDataByProjectId(int projectId);
        ProjectInfo_NITVM GetNITRatesDataByProjectId(int projectId);
        pro_Tran_ProjectVM GetContractorpro_Tran_ProjectDataByProjectId(int projectId);
        #endregion
        bool UpdateProject(int ProjectId);

        int AddUpdateVariation(TentativeVariationVM tentativeVariationVM);
        int AddUpdateNegotiationRate(NegotiationRateVM negotiationRateVM);

        int AddUpdateVariationRemark(TentativeVariationVM tentativeVariationVM);

        int AddUpdateNegotiationRemark(NegotiationRateVM negotiationRateVM);

        int AddUpdateProjectRemark(ProjectInfoVM projectInfoVM);

        List<SelectList> GetProjectTypeByCategoryId(int ProjectCategory);
        List<SelectList> GetProjectTypeByCategoryId();
        List<SelectList> GetVillSectorFlagForDropDown(int ProjectCategory, int ProjectType);


        List<SelectList> GetWorkCircleByCategoryId(int ProjectCategory);
        //List<ApprovedRejectCommentVM> ApproveRejectComments(int projectId, int TabMenuId);
        List<SelectList> GetWorkCodeCategoryId(int ProjectCategory, int WorkCircleId);
        DataSourceResult ApproveRejectComments(DataSourceRequest request, int projectId);

        List<int?> GetAllSectorsFromWorkCircle(int VillSectorValue, int ProjectCategory, int ProjectType, int ProjectID);
        List<SelectList> GetWorkCircleByCategoryId(int CategoryValue, int VillSectorValue, int ProjectTypeValue, string SectorVillage,int CurrentUserId);

        List<SelectList> GetPMSCategory();

        string ProjectDraftTypeName(int ProjectID);
        DataSourceResult GetAllProjectDataByDept(int parentProjId, int loginUserId, DataSourceRequest request,int? Type);
        DataSourceResult GetInvoiceDataListAsDataSource(DataSourceRequest request, InvoiceViewModel invoice);
        List<SelectList> GetProjectAwardedThroughList();
    }
}
