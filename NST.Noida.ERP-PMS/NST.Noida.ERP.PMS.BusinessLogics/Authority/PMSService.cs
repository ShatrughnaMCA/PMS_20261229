using Kendo.Mvc.UI;
using NST.Noida.ERP.PMS.DataAccess;
using NST.Noida.ERP.PMS.Models;
using NST.Noida.ERP.PMS.Models.BusinessModels;
using NST.Noida.ERP.PMS.Models.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace NST.Noida.ERP.PMS.BusinessLogics
{
    public class PMSService : IPMSService
    {
        IPMSRepository _pmsRepository = null;
        public PMSService()
        {
            _pmsRepository = new PMSRepository();
        }

        public List<OverviewStatusDetailVM> EditProjectOverviewStatus(List<OverviewStatusDetailVM> statuslist)
        {
            return _pmsRepository.EditProjectOverviewStatus(statuslist);
        }

        public AdminApprovalRightVM GetAdminApprovalRightByDesignation(AdminApprovalRightVM model)
        {
            return _pmsRepository.GetAdminApprovalRightByDesignation(model);
        }

        public DataSourceResult GetApproverListAsDataSource(DataSourceRequest request, DropDownViewModel model)
        {
            return _pmsRepository.GetApproverListAsDataSource(request, model);
        }

        public DataSourceResult GetConfigurationDataByTypeAsDataSource(DataSourceRequest request, DropDownViewModel model)
        {
            return _pmsRepository.GetConfigurationDataByTypeAsDataSource(request, model);
        }

        public DataSourceResult GetConfigurationMasterListAsDataSource(DataSourceRequest request, DropDownViewModel model)
        {
            return _pmsRepository.GetConfigurationMasterListAsDataSource(request, model);
        }

        public pro_Tran_ProjectVM GetContractBondDetailByProjectId(pro_Tran_ProjectVM model)
        {
            return _pmsRepository.GetContractBondDetailByProjectId(model);
        }

        public DataSourceResult GetContractBondDropDownAsDataSource(DataSourceRequest request, DropDownViewModel model)
        {
            return _pmsRepository.GetContractBondDropDownAsDataSource(request, model);
        }

        public VendorViewModel GetContractorDetailById(int id)
        {
            return _pmsRepository.GetContractorDetailById(id);
        }

        public DataSourceResult GetContractorListAsDataSource(DataSourceRequest request, VendorViewModel model)
        {
            return _pmsRepository.GetContractorListAsDataSource(request, model);
        }

        public DataSourceResult GetDepartmentListAsDataSource(DataSourceRequest request, DropDownViewModel model)
        {
            return _pmsRepository.GetDepartmentListAsDataSource(request, model);
        }

        public DataSourceResult GetDivisionListAsDataSource(DataSourceRequest request, DropDownViewModel model)
        {
            return _pmsRepository.GetDivisionListAsDataSource(request, model);
        }

        public DataSourceResult GetFinancialYearAsDataSource(DataSourceRequest request, DropDownViewModel model)
        {
            return _pmsRepository.GetFinancialYearAsDataSource(request, model);
        }

        public DataSourceResult GetFinancialYearDropDownAsDataSource(DataSourceRequest request, DropDownViewModel model)
        {
            return _pmsRepository.GetFinancialYearDropDownAsDataSource(request, model);
        }

        public DataSourceResult GetFMSConfigurationDataByTypeAsDataSource(DataSourceRequest request, DropDownViewModel model)
        {
            return _pmsRepository.GetFMSConfigurationDataByTypeAsDataSource(request, model);
        }

        public DataSourceResult GetFMSFinancialYearListAsDataSource(DataSourceRequest request, DropDownViewModel model)
        {
            return _pmsRepository.GetFMSFinancialYearListAsDataSource(request, model);
        }

        public DataSourceResult GetJobNoDropDownListAsDataSource(DataSourceRequest request, DropDownViewModel model)
        {
            return _pmsRepository.GetJobNoDropDownListAsDataSource(request, model);
        }

        public DataSourceResult GetMasterDataConfigValueByTypeAsDataSource(DataSourceRequest request, DropDownViewModel model)
        {
            return _pmsRepository.GetMasterDataConfigValueByTypeAsDataSource(request, model);
        }

        public List<USP_ProjectPaidInvoiceSummaryReportVM> GetPaidInvoiceVoucherListByProjectId(USP_ProjectPaidInvoiceSummaryReportVM model)
        {
            return _pmsRepository.GetPaidInvoiceVoucherListByProjectId(model);
        }

        public PartyInfoViewModel GetPartyInfoDetailById(int id)
        {
            return _pmsRepository.GetPartyInfoDetailById(id);
        }

        public DataSourceResult GetPartyInfoListAsDataSource(DataSourceRequest request, PartyInfoViewModel model)
        {
            return _pmsRepository.GetPartyInfoListAsDataSource(request, model);
        }

        public DataSourceResult GetPMSConfigurationDataByTypeAsDataSource(DataSourceRequest request, DropDownViewModel model)
        {
            return _pmsRepository.GetPMSConfigurationDataByTypeAsDataSource(request, model);
        }

        public DataSourceResult GetProjectCategoriesAsDataSource(DataSourceRequest request, DropDownViewModel model)
        {
            return _pmsRepository.GetProjectCategoriesAsDataSource(request, model);
        }

        public ProjectInfoVM GetProjectClosureDetailById(ProjectInfoVM model)
        {
            return _pmsRepository.GetProjectClosureDetailById(model);
        }

        public DataSourceResult GetProjectCommentsByTypeIdAsDataSource(DataSourceRequest request, ApprovedRejectCommentVM model)
        {
            return _pmsRepository.GetProjectCommentsByTypeIdAsDataSource(request, model);
        }

        public DataSourceResult GetProjectDocumentListAsDataSource(DataSourceRequest request, ProjectDocumentViewModel model)
        {
            return _pmsRepository.GetProjectDocumentListAsDataSource(request, model);
        }

        public DataSourceResult GetProjectDSRListAsDataSource(DataSourceRequest request, ProjectWorkDSRViewModel model)
        {
            return _pmsRepository.GetProjectDSRListAsDataSource(request, model);
        }

        public DataSourceResult GetProjectEstimationDetailAsDataSource(DataSourceRequest request, ProjectEstimationVM model)
        {
            return _pmsRepository.GetProjectEstimationDetailAsDataSource(request, model);
        }

        public ProjectEstimationVM GetProjectEstimationDetailById(ProjectEstimationVM model)
        {
            return _pmsRepository.GetProjectEstimationDetailById(model);
        }

        public ProjectInformationViewModel GetProjectEstimationForContractBondByJobNo(ProjectInformationViewModel model)
        {
            return _pmsRepository.GetProjectEstimationForContractBondByJobNo(model);
        }

        public WorkSupplyOrderViewModel GetProjectEstimationForWorkOrderByJobNo(WorkSupplyOrderViewModel model)
        {
            return _pmsRepository.GetProjectEstimationForWorkOrderByJobNo(model);
        }

        public ProjectGISLocationVM GetProjectGISDetailById(ProjectGISLocationVM model)
        {
            return _pmsRepository.GetProjectGISDetailById(model);
        }

        public ProjectInfoVM GetProjectInfoDetailById(ProjectInfoVM model)
        {
            return _pmsRepository.GetProjectInfoDetailById(model);
        }

        public DataSourceResult GetProjectInformationAsDataSource(DataSourceRequest request, ProjectInformationViewModel model)
        {
            return _pmsRepository.GetProjectInformationAsDataSource(request, model);
        }

        public ProjectInformationViewModel GetProjectInformationDetailById(ProjectInformationViewModel model)
        {
            return _pmsRepository.GetProjectInformationDetailById(model);
        }

        public ProjectInvoiceViewModel GetProjectInformationForBillInvoice(ProjectInvoiceViewModel model)
        {
            return _pmsRepository.GetProjectInformationForBillInvoice(model);
        }

        public ProjectsInspectionInfoVM GetProjectInspectionDetailById(ProjectsInspectionInfoVM model)
        {
            return _pmsRepository.GetProjectInspectionDetailById(model);
        }

        public DataSourceResult GetProjectInvoiceAsDataSource(DataSourceRequest request, ProjectInvoiceViewModel model)
        {
            return _pmsRepository.GetProjectInvoiceAsDataSource(request, model);
        }

        public ProjectInvoiceViewModel GetProjectInvoiceDetailById(ProjectInvoiceViewModel model)
        {
            return _pmsRepository.GetProjectInvoiceDetailById(model);
        }

        public DataSourceResult GetProjectListAsDataSource(DataSourceRequest request, ProjectViewModel model)
        {
            return _pmsRepository.GetProjectListAsDataSource(request, model);
        }

        public DataSourceResult GetProjectListForInvoiceAsDataSource(DataSourceRequest request, ProjectInformationViewModel model)
        {
            return _pmsRepository.GetProjectListForInvoiceAsDataSource(request, model);
        }

        public DataSourceResult GetProjectMilestoneListAsDataSource(DataSourceRequest request, ProjectMileStoneVM model)
        {
            return _pmsRepository.GetProjectMilestoneListAsDataSource(request, model);
        }

        public ProjectOverViewsVM GetProjectOverViewDetail(ProjectOverViewsVM model)
        {
            return _pmsRepository.GetProjectOverViewDetail(model);
        }

        public DataSourceResult GetProjectOverviewStatusAsDataSource(DataSourceRequest request, OverviewStatusDetailVM model)
        {
            return _pmsRepository.GetProjectOverviewStatusAsDataSource(request, model);
        }

        public DataSourceResult GetProjectsInspectionInfoAsDataSource(DataSourceRequest request, ProjectsInspectionInfoVM model)
        {
            return _pmsRepository.GetProjectsInspectionInfoAsDataSource(request, model);
        }

        public DataSourceResult GetProjectsMilestoneAsDataSource(DataSourceRequest request, ProjectsMilestoneVM model)
        {
            return _pmsRepository.GetProjectsMilestoneAsDataSource(request, model);
        }

        public DataSourceResult GetProjectStatusIdAsDataSource(DataSourceRequest request, DropDownViewModel model)
        {
            return _pmsRepository.GetProjectStatusIdAsDataSource(request, model);
        }

        public DataSourceResult GetProjectTasksForOverviewByMileStoneId(DataSourceRequest request, ProjectTaskVM model)
        {
            return _pmsRepository.GetProjectTasksForOverviewByMileStoneId(request, model);
        }

        public ProjectInfoVM GetProjectTentativeVariationById(ProjectInfoVM model)
        {
            return _pmsRepository.GetProjectTentativeVariationById(model);
        }

        public DataSourceResult GetProjectTypesAsDataSource(DataSourceRequest request, DropDownViewModel model)
        {
            return _pmsRepository.GetProjectTypesAsDataSource(request, model);
        }

        public DataSourceResult GetProjectVariationAsDataSource(DataSourceRequest request, ProjectVariationViewModel model)
        {
            return _pmsRepository.GetProjectVariationAsDataSource(request, model);
        }

        public DataSourceResult GetProjectWorkInfoListAsDataSource(DataSourceRequest request, ProjectWorkInfoViewModel model)
        {
            return _pmsRepository.GetProjectWorkInfoListAsDataSource(request, model);
        }

        public DataSourceResult GetProjectWorkSpecificationAsDataSource(DataSourceRequest request, ProjectWorkSpecificationVM model)
        {
            return _pmsRepository.GetProjectWorkSpecificationAsDataSource(request, model);
        }

        public DataSourceResult GetSectorListAsDataSource(DataSourceRequest request, DropDownViewModel model)
        {
            return _pmsRepository.GetSectorListAsDataSource(request, model);
        }

        public ProjectInfoVM GetUserInfoForProjectAction(ProjectInfoVM model)
        {
            return _pmsRepository.GetUserInfoForProjectAction(model);
        }

        public DataSourceResult GetVillageListAsDataSource(DataSourceRequest request, DropDownViewModel model)
        {
            return _pmsRepository.GetVillageListAsDataSource(request, model);
        }

        public DataSourceResult GetWorkCodeIdAsDataSource(DataSourceRequest request, DropDownViewModel model)
        {
            return _pmsRepository.GetWorkCodeIdAsDataSource(request, model);
        }

        public DataSourceResult GetWorkSupplyOrderAsDataSource(DataSourceRequest request, WorkSupplyOrderViewModel model)
        {
            return _pmsRepository.GetWorkSupplyOrderAsDataSource(request, model);
        }

        public WorkSupplyOrderViewModel GetWorkSupplyOrderDetailById(WorkSupplyOrderViewModel model)
        {
            return _pmsRepository.GetWorkSupplyOrderDetailById(model);
        }

        public VendorViewModel SaveContractorDetail(VendorViewModel model)
        {
            return _pmsRepository.SaveContractorDetail(model);
        }

        public PartyInfoViewModel SavePartyInfoDetail(PartyInfoViewModel model)
        {
            return _pmsRepository.SavePartyInfoDetail(model);
        }

        public ProjectInfoVM SaveProjectClosureDetail(ProjectInfoVM model)
        {
            return _pmsRepository.SaveProjectClosureDetail(model);
        }

        public pro_Tran_ProjectVM SaveProjectContractBond(pro_Tran_ProjectVM model)
        {
            return _pmsRepository.SaveProjectContractBond(model);
        }

        public NegotiationRateVM SaveProjectContractBondNegotiationRate(NegotiationRateVM model)
        {
            return _pmsRepository.SaveProjectContractBondNegotiationRate(model);
        }

        public ProjectInformationViewModel SaveProjectDocuments(ProjectInformationViewModel model, HttpPostedFileBase projectDocument, HttpPostedFileBase bOQDocument, HttpPostedFileBase tenderDocument, HttpPostedFileBase extensionDocument, HttpPostedFileBase bondDocument, HttpPostedFileBase nITDocument)
        {
            return _pmsRepository.SaveProjectDocuments(model, projectDocument, bOQDocument, tenderDocument, extensionDocument, bondDocument, nITDocument);
        }

        public ProjectWorkDSRViewModel SaveProjectDSR(ProjectWorkDSRViewModel model)
        {
            return _pmsRepository.SaveProjectDSR(model);
        }

        public ProjectEstimationVM SaveProjectEstimationInfo(ProjectEstimationVM model)
        {
            return _pmsRepository.SaveProjectEstimationInfo(model);
        }

        public ProjectGISLocationVM SaveProjectGISDetail(ProjectGISLocationVM model)
        {
            return _pmsRepository.SaveProjectGISDetail(model);
        }

        public ProjectInfoVM SaveProjectInfoDetail(ProjectInfoVM model)
        {
            return _pmsRepository.SaveProjectInfoDetail(model);
        }

        public ProjectInformationViewModel SaveProjectInformation(ProjectInformationViewModel model)
        {
            return _pmsRepository.SaveProjectInformation(model);
        }

        public ProjectInfoVM SaveProjectInfoStatusDetail(ProjectInfoVM model)
        {
            return _pmsRepository.SaveProjectInfoStatusDetail(model);
        }

        public ProjectsInspectionInfoVM SaveProjectInspectionInfo(ProjectsInspectionInfoVM model, HttpPostedFileBase imgfile)
        {
            return _pmsRepository.SaveProjectInspectionInfo(model,imgfile);
        }

        public ProjectInvoiceViewModel SaveProjectInvoice(ProjectInvoiceViewModel model, HttpPostedFileBase invoiceDocument)
        {
            return _pmsRepository.SaveProjectInvoice(model, invoiceDocument);
        }

        public ProjectTaskVM SaveProjectMilestonesTasks(ProjectTaskVM model, HttpPostedFileBase statusFile)
        {
            return _pmsRepository.SaveProjectMilestonesTasks(model,statusFile);
        }

        public ProjectMileStoneVM SaveProjectMilteStone(ProjectMileStoneVM model)
        {
            return _pmsRepository.SaveProjectMilteStone(model);
        }

        public pro_Tran_NITVM SaveProjectNITData(pro_Tran_NITVM model)
        {
            return _pmsRepository.SaveProjectNITData(model);
        }

        public OverviewStatusDetailVM SaveProjectOverviewStatus(OverviewStatusDetailVM model)
        {
            return _pmsRepository.SaveProjectOverviewStatus(model);
        }

        public ProjectInfoVM SaveProjectTentativeVariation(ProjectInfoVM model)
        {
            return _pmsRepository.SaveProjectTentativeVariation(model);
        }

        public ProjectVariationViewModel SaveProjectVariation(ProjectVariationViewModel model, HttpPostedFileBase variationDocument)
        {
            return _pmsRepository.SaveProjectVariation(model, variationDocument);
        }

        public ProjectWorkInfoViewModel SaveProjectWorkInfo(ProjectWorkInfoViewModel model)
        {
            return _pmsRepository.SaveProjectWorkInfo(model);
        }

        public ActionResponseViewModel SaveProjectWorkSpecification(List<ProjectWorkSpecificationVM> list)
        {
            return _pmsRepository.SaveProjectWorkSpecification(list);
        }

        public WorkSupplyOrderViewModel SaveWorkSupplyOrder(WorkSupplyOrderViewModel model, HttpPostedFileBase tenderDocument, HttpPostedFileBase bOQDocument, HttpPostedFileBase orderDocument)
        {
            return _pmsRepository.SaveWorkSupplyOrder(model, tenderDocument, bOQDocument, orderDocument);
        }

        public ProjectEstimationVM ValidateProjectEstimationDetail(ProjectEstimationVM model)
        {
            return _pmsRepository.ValidateProjectEstimationDetail(model);
        }

        public ProjectInvoiceViewModel ValidateProjectInvoice(ProjectInvoiceViewModel model)
        {
            return _pmsRepository.ValidateProjectInvoice(model);
        }

        public AdminApprovalRightVM ValidateWorkAndSupplyOrdeApprovalByDesignation(AdminApprovalRightVM model)
        {
            return _pmsRepository.ValidateWorkAndSupplyOrdeApprovalByDesignation(model);
        }

        public WorkSupplyOrderViewModel ValidateWorkSupplyOrder(WorkSupplyOrderViewModel model)
        {
            return _pmsRepository.ValidateWorkSupplyOrder(model);
        }
    }
}
