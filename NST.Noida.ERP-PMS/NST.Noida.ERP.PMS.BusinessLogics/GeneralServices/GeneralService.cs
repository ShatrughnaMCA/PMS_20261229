using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using NST.Noida.ERP.PMS.BusinessLogics.GeneralServices;
using NST.Noida.ERP.PMS.Common.Caching;
using NST.Noida.ERP.PMS.Common.Constants;
using NST.Noida.ERP.PMS.DataAccess.GeneralAccessors;
using NST.Noida.ERP.PMS.Models;
using NST.Noida.ERP.PMS.Models.BusinessModels;
using NST.Noida.ERP.PMS.Models.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace NST.Noida.ERP.PMS.BusinessLogics.GeneralService
{
    public class GeneralService : IGeneralService
    {
        IGeneralAccessor generalAccessor = null;
        public GeneralService()
        {
            generalAccessor = new GeneralAccessor();
        }

        #region Departments

        public List<DepartmentVM> GetAllDepartments()
        {
            return generalAccessor.GetAllDepartments();
        }

        #endregion

        #region Master Data Config

        public DataSourceResult GetMasterDataTypeNameList(DataSourceRequest request)
        {
            var cacheManager = new MemoryCacheManager();
            return cacheManager.Get(PMSConstant.PMS_CONFIGURATION, () => GetMasterDataTypeName(request));
        }

        private DataSourceResult GetMasterDataTypeName(DataSourceRequest request)
        {
            return generalAccessor.GetMasterDataTypeNameList(request);
        }

        public DataSourceResult GetAllConfigValuesByTypeName(DataSourceRequest request, string masterDataTypeName)
        {
            var cacheManager = new MemoryCacheManager();
            return cacheManager.Get(masterDataTypeName, () => GetConfigValuesByTypeName(request, masterDataTypeName));
        }

        private DataSourceResult GetConfigValuesByTypeName(DataSourceRequest request, string masterDataTypeName)
        {
            return generalAccessor.GetAllConfigValuesByTypeName(request, masterDataTypeName);
        }

        public List<SelectList> GetConfigValuesListByTypeName(string masterDataType)
        {
            //var getAllConfigVal = (from getAllConfig in generalAccessor.GetConfigValuesListByTypeName(masterDataType)
            //                       where getAllConfig.config_MasterDataId != null
            //                       select new SelectList
            //                       {
            //                           Value = getAllConfig.config_Id,
            //                           Text = getAllConfig.config_MasterDataValue
            //                       }).ToList();

            var getAllConfigVal = (from getAllConfig in generalAccessor.GetConfigValuesListByTypeName(masterDataType)
                                   where getAllConfig.config_MasterDataId != null
                                   select new SelectList
                                   {
                                       Value = getAllConfig.config_Id,
                                       Text = getAllConfig.config_MasterDataValue
                                   }).ToList();



            return getAllConfigVal;
        }

        public List<MasterDataConfigVM> AddNewConfigValue(MasterDataConfigVM masterData)
        {
            var cacheManager = new MemoryCacheManager();
            cacheManager.Remove(masterData.config_MasterDataTypeName);
            return generalAccessor.AddNewConfigValue(masterData);

        }

        public List<MasterDataConfigVM> UpdateConfigValue(MasterDataConfigVM masterData)
        {
            var cacheManager = new MemoryCacheManager();
            cacheManager.Remove(masterData.config_MasterDataTypeName);
            return generalAccessor.UpdateConfigValue(masterData);
        }

        public List<MasterDataConfigVM> DeleteConfigValue(MasterDataConfigVM masterData)
        {
            var cacheManager = new MemoryCacheManager();
            cacheManager.Remove(masterData.config_MasterDataTypeName);
            return generalAccessor.DeleteConfigValue(masterData);
        }

        #endregion

        #region Status

        public List<SelectList> GetAllStatus()
        {
            var getAllStatus = (from status in generalAccessor.GetAllStatus()
                                select new SelectList
                                {
                                    Value = status.stat_Id,
                                    Text = status.stat_Name
                                }).ToList();
            return getAllStatus;
        }

        #endregion

        #region Contractor Methods
        //public List<ContractorVM> GetAllContractors()
        //{
        //    List<ContractorVM> contractors = new List<ContractorVM>();
        //    contractors = generalAccessor.GetAllContractors();
        //    return contractors;
        //}


        public DataSourceResult GetPartyData(DataSourceRequest request)
        {
            return generalAccessor.GetPartyData(request);
        }

        public PartyMasterVM GetPartyDropDown()
        {
            var data = generalAccessor.GetPartyDropDown();
            return data;
        }

        public List<COACategoryMasterVM> GetAccountCategoryDropDown()
        {
            var data = generalAccessor.GetAccountCategoryDropDown();
            return data;
        }

        public List<COALedgerDetailVM> GetAllHeadDropDown(int? accountCategoryId)
        {
            var result = generalAccessor.GetAllHeadDropDown(accountCategoryId);
            return result;
        }

        public List<COALedgerDetailVM> GetPrimaryDropDown(int? accountHeadId)
        {
            var result = generalAccessor.GetPrimaryDropDown(accountHeadId);
            return result;
        }

        public PartyMasterVM GetPartyById(int id)
        {
            var result = generalAccessor.GetPartyById(id);
            return result;
        }

        public PartyMasterVM SaveParty(PartyMasterVM partyVM)
        {
            var data = generalAccessor.SaveParty(partyVM);
            return data;
        }

        public List<PartyMasterVM> GetAllContractors()
        {
            List<PartyMasterVM> contractors = new List<PartyMasterVM>();
            contractors = generalAccessor.GetAllContractors();
            return contractors;
        }
        public bool SaveContractor(ContractorVM contractorVM)
        {
            bool isSaved = false;
            if (contractorVM.con_ContractorId == 0)
            {
                contractorVM.con_SytemCreatedDate = DateTime.Now;
            }
            else
            {
                contractorVM.con_LastModifiedDate = DateTime.Now;
            }
            isSaved = generalAccessor.SaveContractor(contractorVM);
            return isSaved;
        }

        public ContractorVM GetContractorById(int con_Id)
        {
            ContractorVM contractorVM = new ContractorVM();
            contractorVM = generalAccessor.GetContractorById(con_Id);
            return contractorVM;
        }

        public bool DeleteContractorById(int con_Id)
        {
            bool isDeleted = false;
            isDeleted = generalAccessor.DeleteContractorById(con_Id);
            return isDeleted;
        }

        #endregion

        #region Dashboard Charts

        public List<DashBoardChartsVM> GetDashboardCharts(DashBoardChartsVM dashBoardChartsData)
        {
            return generalAccessor.GetDashboardCharts(dashBoardChartsData);
        }

        public List<SelectList> GetPIMSUsers()
        {
            var pimsUsers = (from users in generalAccessor.GetPIMSUsers()
                             select new SelectList
                             {
                                 Text = users.UserName,
                                 Value = users.UserRefId
                             }).ToList();
            return pimsUsers;
        }
        public List<DDList> GetApproversListByApplicationId(int logedInUserId, int applicationId)
        {
            return generalAccessor.GetApproversListByApplicationId(logedInUserId, applicationId);
        }
        public List<StateMasterVM> GetStateList()
        {
            return generalAccessor.GetStateList();
        }



        #endregion

        public List<SelectList> GetProjectYears()
        {
            return generalAccessor.GetProjectYears();
        }

        //public List<SelectList> GetAllSector(string baseUrl)
        //{
        //    return generalAccessor.GetAllSector(baseUrl);
        //}

        //public List<SelectList> GetAllVillages(string baseUrl)
        //{
        //    return generalAccessor.GetAllVillages(baseUrl);
        //}
        public List<SelectList> GetAllVillages()
        {
            // return generalAccessor.GetAllVillages();
            var pimsUsers = (from users in generalAccessor.GetAllVillages()
                             select new SelectList
                             {
                                 Text = users.VillageName,
                                 Value = users.VillageId
                             }).ToList();
            return pimsUsers;
        }
        public List<SelectList> GetAllSectors()
        {
            // return generalAccessor.GetAllVillages();
            var pimsUsers = (from users in generalAccessor.GetAllSectors()
                             select new SelectList
                             {
                                 Text = users.SectorName,
                                 Value = users.SectorId
                             }).ToList();
            return pimsUsers;
        }

        public List<ProjectReportDepartmentVM> ProjectReports(ProjectReportParameterVM projectReportParameterVM)
        {
            return generalAccessor.ProjectReports(projectReportParameterVM);
        }
        public List<ProjectReportWorkCircleVM> ProjectReportsByCategory(ProjectReportParameterVM projectReportParameterVM)
        {
            return generalAccessor.ProjectReportsByCategory(projectReportParameterVM);
        }

        public List<ProjectDetailsReportVM> ProjectDetailsByWorkCircles(ProjectReportParameterVM projectReportParameterVM)
        {
            return generalAccessor.ProjectDetailsByWorkCircles(projectReportParameterVM);
        }

        public List<ProjectReportLocationVM> ProjectReportsLocations(ProjectReportParameterVM projectReportParameterVM)
        {
            return generalAccessor.ProjectReportsLocations(projectReportParameterVM);
        }

        public List<PartyMasterVM> GetContractorList()
        {
            List<PartyMasterVM> contractors = new List<PartyMasterVM>();
            contractors = generalAccessor.GetContractorList();
            return contractors;
        }

        public PartyMasterVM GetContractorDetailsById(int? con_Id)
        {
            PartyMasterVM contractorVM = new PartyMasterVM();
            contractorVM = generalAccessor.GetContractorDetailsById(con_Id);
            return contractorVM;
        }

        public List<WebAppProjectReportVM> GetProjectReportsForWebApplication(ProjectReportParameterVM projectReportParameterVM)
        {
            return generalAccessor.GetProjectReportsForWebApplication(projectReportParameterVM);
        }

        public List<WebAppProjectReportVM> ProjectReportsByCategoryForWebApplication(ProjectReportParameterVM projectReportParameterVM)
        {
            return generalAccessor.ProjectReportsByCategoryForWebApplication(projectReportParameterVM);
        }
    }
}
