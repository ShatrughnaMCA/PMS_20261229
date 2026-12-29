using Kendo.Mvc.UI;
using NST.Noida.ERP.PMS.Models;
using NST.Noida.ERP.PMS.Models.BusinessModels;
using NST.Noida.ERP.PMS.Models.Common;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NST.Noida.ERP.PMS.BusinessLogics.GeneralServices
{
    public interface IGeneralService
    {
        #region Departments

        List<DepartmentVM> GetAllDepartments();

        #endregion

        #region Master Data Config

        DataSourceResult GetMasterDataTypeNameList(DataSourceRequest request);

        DataSourceResult GetAllConfigValuesByTypeName(DataSourceRequest request, string masterDataTypeName);

        List<SelectList> GetConfigValuesListByTypeName(string masterDataType);

        List<MasterDataConfigVM> AddNewConfigValue(MasterDataConfigVM masterData);

        List<MasterDataConfigVM> UpdateConfigValue(MasterDataConfigVM masterData);

        List<MasterDataConfigVM> DeleteConfigValue(MasterDataConfigVM masterData);

        #endregion

        #region Status

        List<SelectList> GetAllStatus();

        #endregion

        #region Contractor Methods

        //List<ContractorVM> GetAllContractors();
        List<PartyMasterVM> GetAllContractors();

        bool SaveContractor(ContractorVM contractor);
        ContractorVM GetContractorById(int con_Id);
        bool DeleteContractorById(int con_Id);

        DataSourceResult GetPartyData(DataSourceRequest request);
        PartyMasterVM GetPartyDropDown();
        List<COACategoryMasterVM> GetAccountCategoryDropDown();
        List<COALedgerDetailVM> GetAllHeadDropDown(int? accountCategoryId);
        List<COALedgerDetailVM> GetPrimaryDropDown(int? accountHeadId);
        PartyMasterVM GetPartyById(int id);
        PartyMasterVM SaveParty(PartyMasterVM partyVM);

        #endregion

        #region Dashboard Charts

        List<DashBoardChartsVM> GetDashboardCharts(DashBoardChartsVM dashBoardChartsData);

        #endregion

        List<SelectList> GetPIMSUsers();
        List<DDList> GetApproversListByApplicationId(int logedInUserId, int applicationId);
        List<StateMasterVM> GetStateList();
        List<SelectList> GetProjectYears();

        //List<SelectList> GetAllSector(string baseUrl);

        //List<SelectList> GetAllVillages(string baseUrl);

        List<SelectList> GetAllVillages(); List<SelectList> GetAllSectors();
        List<ProjectReportDepartmentVM> ProjectReports(ProjectReportParameterVM projectReportParameterVM);
        List<ProjectReportWorkCircleVM> ProjectReportsByCategory(ProjectReportParameterVM projectReportParameterVM);
        List<ProjectDetailsReportVM> ProjectDetailsByWorkCircles(ProjectReportParameterVM projectReportParameterVM);
        List<ProjectReportLocationVM> ProjectReportsLocations(ProjectReportParameterVM projectReportParameterVM);
        List<PartyMasterVM> GetContractorList();
        PartyMasterVM GetContractorDetailsById(int? con_Id);
        List<WebAppProjectReportVM> GetProjectReportsForWebApplication(ProjectReportParameterVM projectReportParameterVM);
        List<WebAppProjectReportVM> ProjectReportsByCategoryForWebApplication(ProjectReportParameterVM projectReportParameterVM);
    }
}
