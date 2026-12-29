using NST.Noida.ERP.PMS.Common;
using NST.Noida.ERP.PMS.Entities;
using NST.Noida.ERP.PMS.Models.BusinessModels;
using System;
using System.Collections.Generic;
using System.Linq;
using Kendo.Mvc.UI;
using Kendo.Mvc.Extensions;
using NST.Noida.ERP.PMS.Common.Constants;
using NST.Noida.ERP.PMS.Models.Common;
using NST.Noida.ERP.PMS.Models;
using static NST.Noida.ERP.PMS.Models.Common.DNSModuleNames;
using System.Data.SqlClient;

namespace NST.Noida.ERP.PMS.DataAccess.GeneralAccessors
{
    public class GeneralAccessor : IGeneralAccessor
    {
        #region Department

        public List<DepartmentVM> GetAllDepartments()
        {
            var departmentVM = new List<DepartmentVM>();
            try
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    var department = dbContext.DepartmentMasters.ToList();
                    departmentVM = MapperService.AutoMapperGenericsHelper<DepartmentMaster, DepartmentVM>.ConvertToListViewEntity(department);

                }
            }
            catch (Exception ex)
            {

            }
            return departmentVM;
        }

        #endregion

        #region Master Data Config

        #region Kendo Datasource Methods

        public DataSourceResult GetMasterDataTypeNameList(DataSourceRequest request)
        {
            try
            {
                using (var dbcontext = new NoidaPMSEntities())
                {
                    //var masterData = (from masterConfig in dbcontext.MasterDataConfigs
                    //                  select new SelectList
                    //                  {
                    //                      Value = masterConfig.config_Id,
                    //                      Text = masterConfig.config_MasterDataTypeName
                    //                  });

                    //var masterData = dbcontext.MasterDataConfig_PMS.AsEnumerable()
                    //.Select(x => x.config_MasterDataTypeName)
                    //.Distinct()
                    //.ToList();
                    var masterData = dbcontext.PMSConfigurations.AsEnumerable()
                    .Select(x => x.ConfigType)
                    .Distinct()
                    .ToList();

                    return masterData.ToDataSourceResult(request);
                }
            }
            catch (Exception ex) { }
            return null;
        }

        public DataSourceResult GetAllConfigValuesByTypeName(DataSourceRequest request, string masterDataTypeName)
        {
            try
            {
                using (var dbcontext = new NoidaPMSEntities())
                {
                    var masterDataItems = (from getAllConfig in dbcontext.PMSConfigurations
                                           where getAllConfig.ConfigId != null && getAllConfig.ConfigType.ToUpper() == masterDataTypeName.ToUpper()
                                           select new ConfigurationViewModel
                                           {
                                               ConfigId = getAllConfig.ConfigId,
                                               ConfigType = getAllConfig.ConfigType,
                                               ConfigValue = getAllConfig.ConfigValue,
                                               ConfigCode = getAllConfig.ConfigCode
                                           });

                    return masterDataItems.ToDataSourceResult(request);
                }
            }
            catch (Exception ex) { }
            return null;
        }

        #endregion

        public List<MasterDataConfigVM> GetConfigValuesListByTypeName(string masterDataType)
        {
            var masterDataValuesList = new List<MasterDataConfigVM>();
            try
            {
                //using (var dbcontext = new NoidaPMSEntities())
                //{
                //    var masterDataItems =
                //        dbcontext.MasterDataConfig_PMS.Where(md => md.config_MasterDataTypeName == masterDataType).OrderBy(i => i.config_MasterDataTypeName).ToList();

                //    var OrderCondtion = masterDataItems.FirstOrDefault();
                //    if (OrderCondtion.Config_FieldDataType == "C")
                //    {
                //        masterDataItems = masterDataItems.OrderBy(x => x.config_MasterDataValue).ToList();
                //    }
                //    else
                //    {
                //        masterDataItems = masterDataItems.Where(y => y.config_MasterDataId != null).OrderBy(x => int.Parse(x.config_MasterDataValue)).ToList();
                //    }
                //    masterDataValuesList = MapperService.AutoMapperGenericsHelper<MasterDataConfig_PMS, MasterDataConfigVM>.ConvertToListViewEntity(masterDataItems);
                //}
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return masterDataValuesList;
        }

        public List<MasterDataConfigVM> AddNewConfigValue(MasterDataConfigVM masterData)
        {
            //var masterConfigValue = new MasterDataConfig_PMS();
            var masterDataValueList = new List<MasterDataConfigVM>();
            try
            {
                //using (var dbcontext = new NoidaPMSEntities())
                //{
                //    masterConfigValue.config_MasterDataTypeName = masterData.config_MasterDataTypeName;
                //    masterConfigValue.config_MasterDataValue = masterData.config_MasterDataValue;
                //    masterConfigValue.config_MasterDataId = masterData.config_MasterDataId;
                //    //masterConfigValue.config_AddedBy = Constants.LoggedInUser;
                //    masterConfigValue.config_SytemCreatedDate = DateTime.Now;
                //    dbcontext.MasterDataConfig_PMS.Add(masterConfigValue);
                //    dbcontext.SaveChanges();
                //}
            }
            catch (Exception ex)
            {
                throw;
            }
            // masterDataValueList = GetAllConfigValues(masterData.config_MasterDataTypeName);
            return masterDataValueList;
        }

        public List<MasterDataConfigVM> UpdateConfigValue(MasterDataConfigVM masterData)
        {
            //var masterConfigSection = new MasterDataConfig_PMS();
            var masterDataType = string.Empty;
            var masterDataValueList = new List<MasterDataConfigVM>();

            try
            {
                using (var dbcontext = new NoidaPMSEntities())
                {
                    //masterConfigSection =
                    //   dbcontext.MasterDataConfig_PMS.FirstOrDefault(
                    //       md => md.config_Id == masterData.config_Id);
                    //if (masterConfigSection != null)
                    //{
                    //    //masterDataType = masterConfigSection.config_MasterDataTypeName;
                    //    masterConfigSection.config_MasterDataValue = masterData.config_MasterDataValue;
                    //    // masterConfigSection.config_UpdatedBy = Constants.LoggedInUser;
                    //    // masterConfigSection.config_LastModifiedDate = DateTime.Now;                    
                    //}
                    //dbcontext.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            if (!string.IsNullOrEmpty(masterDataType))
            {
                //masterDataValueList = GetAllConfigValues(masterDataType);
            }
            return masterDataValueList;
        }

        public List<MasterDataConfigVM> DeleteConfigValue(MasterDataConfigVM masterData)
        {
            var masterDataType = string.Empty;
            var masterDataValueList = new List<MasterDataConfigVM>();
            //var masterConfigSection = new MasterDataConfig_PMS();
            try
            {
                //using (var dbcontext = new NoidaPMSEntities())
                //{
                //    masterDataType = dbcontext.MasterDataConfig_PMS.FirstOrDefault(md => md.config_MasterDataId == masterData.config_MasterDataId).config_MasterDataTypeName;
                //    masterConfigSection = dbcontext.MasterDataConfig_PMS.FirstOrDefault(md => md.config_MasterDataId == masterData.config_MasterDataId && md.config_Id == masterData.config_Id);
                //    if (masterConfigSection != null)
                //    {
                //        dbcontext.MasterDataConfig_PMS.Remove(masterConfigSection);
                //    }

                //    dbcontext.SaveChanges();
                //}
            }
            catch (Exception ex)
            {
                throw;
            }
            if (!string.IsNullOrEmpty(masterDataType))
            {
                // masterDataValueList = GetAllConfigValues(masterDataType);
            }
            return masterDataValueList;
        }

        #endregion

        #region Status

        public List<StatusVM> GetAllStatus()
        {
            List<StatusVM> statusVM = new List<StatusVM>();
            try
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    //var status = dbContext.Status_PMS.ToList();
                    //statusVM = MapperService.AutoMapperGenericsHelper<Status_PMS, StatusVM>.ConvertToListViewEntity(status);
                }
            }
            catch (Exception ex)
            {

            }
            return statusVM;
        }

        #endregion

        #region Contractor Methods

        //public List<ContractorVM> GetAllContractors()
        //{
        //    List<ContractorVM> contractors = new List<ContractorVM>();
        //    try
        //    {
        //        using (var dbContext = new NoidaPMSEntities())
        //        {
        //            var contractorList = dbContext.Contractors.Where(i => i.con_IsActive == StatusType.active).ToList();
        //            contractors = (from contractor in contractorList
        //                           orderby contractor.con_Name ascending
        //                           select new ContractorVM
        //                           {
        //                               con_ContractorId = contractor.con_ContractorId,
        //                               con_Name = contractor.con_Name,
        //                               con_Name_GST = contractor.con_Name + " (" + contractor.con_GSTNo + ")",
        //                               con_Type = contractor.con_Type,
        //                               con_PhNo = contractor.con_PhNo,
        //                               con_Email = contractor.con_Email,
        //                               con_Address1 = contractor.con_Address1,
        //                               con_Address2 = contractor.con_Address2,
        //                               con_GSTNo = contractor.con_GSTNo,
        //                               con_SigningAuthority = contractor.con_SigningAuthority,
        //                               con_BankName = contractor.con_BankName,
        //                               con_IFSCCode = contractor.con_IFSCCode,
        //                               con_AccountNo = Convert.ToInt64(contractor.con_AccountNo),
        //                               con_BranchName = contractor.con_BranchName,
        //                               con_SytemCreatedDate = contractor.con_SytemCreatedDate,
        //                               con_LastModifiedDate = contractor.con_LastModifiedDate,
        //                               con_AddedBy = contractor.con_AddedBy,
        //                               con_UpdatedBy = contractor.con_UpdatedBy,
        //                               con_IsActive = contractor.con_IsActive,
        //                               con_PANno = contractor.con_PANno,
        //                               con_TANno = contractor.con_TANno,
        //                               con_ContractorBondDocumentPath = contractor.con_ContractorBondDocumentPath,
        //                               con_BankNameGurantor = contractor.con_BankNameGurantor,
        //                               con_Mobile = contractor.con_Mobile,
        //                               con_AadhaarNo = contractor.con_AadhaarNo,
        //                               con_Address3 = contractor.con_Address3,
        //                               con_City = contractor.con_City,
        //                               con_DINNo = contractor.con_DINNo,
        //                               con_TypeName = contractor.con_Type == "13" ? "Individual" : "Company"
        //                               // con_TypeName= dbContext.MasterDataConfigs.Where(p => p.config_Id == contractor.con_Type).FirstOrDefault().config_MasterDataValue

        //                           }).ToList();

        //        }
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }
        //    return contractors;
        //}

        public DataSourceResult GetPartyData(DataSourceRequest request)
        {
            try
            {
                using (var dbcontext = new NoidaPMSEntities())
                {
                    var PartyMasterVM = (from party in dbcontext.PartyMasters
                                         join config in dbcontext.Configurations on party.PartyTypeId equals config.ConfigurationId
                                         where party.PartyTypeId == 27 || party.PartyTypeId == 71
                                         select new PartyMasterVM
                                         {
                                             PartyName = party.PartyName,
                                             PartyId = party.PartyId,
                                             PartyTypeName = config.ConfigText,
                                             EmailId = party.EmailId,
                                             GSTNo = party.GSTNo,
                                             CorrespondenceAddress = party.CorrespondenceAddress,
                                             MobileNo = party.MobileNo
                                         }).ToList();
                    //var PartyDataVM = MapperService.AutoMapperGenericsHelper<PartyMaster, PartyMasterVM>.ConvertToListViewEntity(PartyMasterData);
                    //PartyMasterData.ForEach(x => x.pro_Tran_Project = null);
                    return PartyMasterVM.ToDataSourceResult(request);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public PartyMasterVM GetPartyDropDown()
        {
            var partyMasterVM = new PartyMasterVM();
            try
            {
                using (var dbcontext = new NoidaPMSEntities())
                {
                    var partyType = dbcontext.Configurations.Where(x => x.ConfigType.ToUpper() == PMSConstant.CONFIG_PARTY_TYPE.ToUpper() && (x.ConfigurationId == 27 || x.ConfigurationId == 71)).ToList();
                    partyMasterVM.PartyTypeList = MapperService.AutoMapperGenericsHelper<Configuration, ConfigurationVM>.ConvertToListViewEntity(partyType);
                    var gender = dbcontext.Configurations.Where(x => x.ConfigType.ToUpper() == PMSConstant.CONFIG_GENDER_TYPE.ToUpper()).ToList();
                    partyMasterVM.GenderList = MapperService.AutoMapperGenericsHelper<Configuration, ConfigurationVM>.ConvertToListViewEntity(gender);
                    var entityType = dbcontext.Configurations.Where(x => x.ConfigType.ToUpper() == PMSConstant.CONFIG_ENTITY_TYPE.ToUpper()).ToList();
                    partyMasterVM.EntityTypeList = MapperService.AutoMapperGenericsHelper<Configuration, ConfigurationVM>.ConvertToListViewEntity(entityType);
                }
                return partyMasterVM;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public List<COACategoryMasterVM> GetAccountCategoryDropDown()
        {
            var AccountCategoryListVM = new List<COACategoryMasterVM>();
            try
            {
                using (var dbcontext = new NoidaPMSEntities())
                {
                    var accountCategory = dbcontext.COACategoryMasters.Where(x => x.AccountCategoryId == PMSConstant.ACCOUNT_TYPE_ASSETS || x.AccountCategoryId == PMSConstant.ACCOUNT_TYPE_LIABILITY).ToList();
                    AccountCategoryListVM = MapperService.AutoMapperGenericsHelper<COACategoryMaster, COACategoryMasterVM>.ConvertToListViewEntity(accountCategory);
                }
                return AccountCategoryListVM;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public List<COALedgerDetailVM> GetAllHeadDropDown(int? accountCategoryId)
        {
            var HeadDropDownListVM = new List<COALedgerDetailVM>();
            try
            {
                using (var dbcontext = new NoidaPMSEntities())
                {
                    var headDropDown = dbcontext.COALedgerDetails.Where(x => x.AccountCategoryId == accountCategoryId && x.AccountHeadId == null).ToList();
                    HeadDropDownListVM = MapperService.AutoMapperGenericsHelper<COALedgerDetail, COALedgerDetailVM>.ConvertToListViewEntity(headDropDown);
                }
                return HeadDropDownListVM;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public List<COALedgerDetailVM> GetPrimaryDropDown(int? accountHeadId)
        {
            var PrimaryDropDownListVM = new List<COALedgerDetailVM>();
            try
            {
                using (var dbcontext = new NoidaPMSEntities())
                {
                    var primaryDropDown = dbcontext.COALedgerDetails.Where(x => x.AccountHeadId == accountHeadId && x.PrimaryAccountId == null).ToList();
                    PrimaryDropDownListVM = MapperService.AutoMapperGenericsHelper<COALedgerDetail, COALedgerDetailVM>.ConvertToListViewEntity(primaryDropDown);
                }
                return PrimaryDropDownListVM;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public PartyMasterVM GetPartyById(int id)
        {
            try
            {
                using (var dbcontext = new NoidaPMSEntities())
                {
                    var PartyMasterVM = (from party in dbcontext.PartyMasters
                                         where party.PartyId == id
                                         select new PartyMasterVM
                                         {
                                             PartyId = party.PartyId,
                                             PartyName = party.PartyName,
                                             IsActive = party.IsActive,
                                             PartyTypeId = party.PartyTypeId,
                                             IFSCode = party.IFSCode,
                                             PartyAcno = party.PartyAcno,
                                             PanNo = party.PanNo,
                                             TinTanNo = party.TinTanNo,
                                             ServiceTaxNo = party.ServiceTaxNo,
                                             PhoneNo = party.PhoneNo,
                                             MobileNo = party.MobileNo,
                                             EmailId = party.EmailId,
                                             GSTNo = party.GSTNo,
                                             BankName = party.BankName,
                                             BranchName = party.BranchName,
                                             LedgerId = party.LedgerId,
                                             EntityTypeId = (int)party.EntityTypeId,
                                             PartyAddress = party.PartyAddress,
                                             CorrespondenceAddress = party.CorrespondenceAddress,
                                             AuthorizedSignatory = party.AuthorizedSignatory,
                                             DateofBirth = party.DateofBirth,
                                             Gender = party.Gender,
                                             FatherName = party.FatherName,
                                             MotherName = party.MotherName,
                                             MaritalStatus = party.MaritalStatus,
                                             AadhaarNumber = party.AadhaarNumber,
                                             CreatedBy = party.CreatedBy,
                                             CreatedOn = party.CreatedOn,
                                             ModifiedBy = party.ModifiedBy,
                                             ModifiedOn = party.ModifiedOn,
                                             IsLedgerId = party.LedgerId == null ? false : true,
                                         }).FirstOrDefault();

                    if (PartyMasterVM.LedgerId != null)
                    {
                        var CoaLedgerDetails = dbcontext.COALedgerDetails.Where(x => x.LedgerId == PartyMasterVM.LedgerId).FirstOrDefault();
                        PartyMasterVM.COALedgerDetail = MapperService.AutoMapperGenericsHelper<COALedgerDetail, COALedgerDetailVM>.ConvertToSingleViewEntity(CoaLedgerDetails);
                    }
                    else
                        PartyMasterVM.COALedgerDetail = new COALedgerDetailVM();

                    return PartyMasterVM;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public PartyMasterVM SaveParty(PartyMasterVM PartyMasterVM)
        {
            var _PartyMasterVM = new PartyMasterVM();
            var partyMaster = new PartyMaster();
            PartyMasterVM.IsActive = true;
            try
            {
                using (var dbcontext = new NoidaPMSEntities())
                {
                    if (PartyMasterVM.PartyId > 0)
                    {
                        var data = dbcontext.PartyMasters.Where(x => x.PartyName == PartyMasterVM.PartyName && x.PartyTypeId == PartyMasterVM.PartyTypeId && x.PartyId != PartyMasterVM.PartyId && x.IsActive == true).FirstOrDefault();
                        if (data == null)
                        {
                            var partyMasterDetailsVal = dbcontext.PartyMasters.Where(x => x.PartyId == PartyMasterVM.PartyId && x.IsActive == true).FirstOrDefault();
                            if (PartyMasterVM.PartyId != 0)
                            {
                                partyMasterDetailsVal = mapVMtoDataParty(partyMasterDetailsVal, PartyMasterVM);
                                partyMasterDetailsVal.ModifiedOn = System.DateTime.Now;
                            }
                            else
                            {
                                var partyMasterDetails = MapperService.AutoMapperGenericsHelper<PartyMasterVM, PartyMaster>.ConvertToSingleViewEntity(PartyMasterVM);
                                PartyMasterVM.CreatedOn = System.DateTime.Now;
                                dbcontext.PartyMasters.Add(partyMasterDetails);
                            }

                        }
                        else // party name already exists
                        {
                            _PartyMasterVM.Status = PMSConstant.STATUS_EXIST_ID;
                            return _PartyMasterVM;
                        }
                    }
                    else
                    {
                        //check party name against party type is already exists or not
                        var data = dbcontext.PartyMasters.Where(x => x.PartyName == PartyMasterVM.PartyName && x.PartyTypeId == PartyMasterVM.PartyTypeId && x.IsActive == true).FirstOrDefault();
                        if (data == null)
                        {
                            if (!string.IsNullOrEmpty(PartyMasterVM.PhoneNo))
                            {
                                data = dbcontext.PartyMasters.Where(x => x.PhoneNo == PartyMasterVM.PhoneNo).FirstOrDefault();
                                if (data != null)
                                {
                                    _PartyMasterVM.Status = PMSConstant.STATUS_EXIST_ID;
                                    _PartyMasterVM.ErrorMsg = ValidationMessages.MobileAlreadyExists;
                                    return _PartyMasterVM;
                                }
                            }
                            if (!string.IsNullOrEmpty(PartyMasterVM.MobileNo))
                            {
                                data = dbcontext.PartyMasters.Where(x => x.MobileNo == PartyMasterVM.MobileNo).FirstOrDefault();
                                if (data != null)
                                {
                                    _PartyMasterVM.Status = PMSConstant.STATUS_EXIST_ID;
                                    _PartyMasterVM.ErrorMsg = ValidationMessages.MobileAlreadyExists;
                                    return _PartyMasterVM;
                                }
                            }
                            if (!string.IsNullOrEmpty(PartyMasterVM.PanNo))
                            {
                                data = dbcontext.PartyMasters.Where(x => x.PanNo == PartyMasterVM.PanNo).FirstOrDefault();
                                if (data != null)
                                {
                                    _PartyMasterVM.Status = PMSConstant.STATUS_EXIST_ID;
                                    _PartyMasterVM.ErrorMsg = ValidationMessages.PanAlreadyExists;
                                    return _PartyMasterVM;
                                }
                            }
                            if (!string.IsNullOrEmpty(PartyMasterVM.TinTanNo))
                            {
                                data = dbcontext.PartyMasters.Where(x => x.TinTanNo == PartyMasterVM.TinTanNo).FirstOrDefault();
                                if (data != null)
                                {
                                    _PartyMasterVM.Status = PMSConstant.STATUS_EXIST_ID;
                                    _PartyMasterVM.ErrorMsg = ValidationMessages.TinTanAlreadyExists;
                                    return _PartyMasterVM;
                                }
                            }
                            if (!string.IsNullOrEmpty(PartyMasterVM.ServiceTaxNo))
                            {
                                data = dbcontext.PartyMasters.Where(x => x.ServiceTaxNo == PartyMasterVM.ServiceTaxNo).FirstOrDefault();
                                if (data != null)
                                {
                                    _PartyMasterVM.Status = PMSConstant.STATUS_EXIST_ID;
                                    _PartyMasterVM.ErrorMsg = ValidationMessages.ServiceTaxAlreadyExists;
                                    return _PartyMasterVM;
                                }
                            }
                            if (!string.IsNullOrEmpty(PartyMasterVM.GSTNo))
                            {
                                data = dbcontext.PartyMasters.Where(x => x.GSTNo == PartyMasterVM.GSTNo).FirstOrDefault();
                                if (data != null)
                                {
                                    _PartyMasterVM.Status = PMSConstant.STATUS_EXIST_ID;
                                    _PartyMasterVM.ErrorMsg = ValidationMessages.GSTAlreadyExists;
                                    return _PartyMasterVM;
                                }
                            }

                            if (data == null)
                            {
                                if (PartyMasterVM.IsLedgerId)
                                {
                                    int accountCategoryId = PartyMasterVM.AccountCategoryId != null ? (int)PartyMasterVM.AccountCategoryId : 0,
                                  AccountHeadId = PartyMasterVM.AccountHeadId != null ? (int)PartyMasterVM.AccountHeadId : 0,
                                  primaryAccountId = PartyMasterVM.PrimaryAccountId != null ? (int)PartyMasterVM.PrimaryAccountId : 0,
                                  intermediateId = PMSConstant.ACCOUNT_INTERMEDIATE_ID,
                                  divisionalAccountId = 0,
                                  OpeningBalance = 0;
                                    string intermediate = PartyMasterVM.LedgerName, description = string.Empty, primaryAccount = string.Empty, divisionalAccount = string.Empty, AccountHead = string.Empty;

                                    var _coaDetails = dbcontext.COALedgerDetails.Where(m => m.AccountTypeId == PMSConstant.ACCOUNT_INTERMEDIATE_ID && m.LedgerName.ToLower() == PartyMasterVM.LedgerName.ToLower());
                                    if (_coaDetails == null)
                                    {
                                        var sp_result = dbcontext.usp_mapLedger(accountCategoryId, AccountHead, AccountHeadId, primaryAccount, primaryAccountId, intermediate, intermediateId, divisionalAccount, divisionalAccountId, OpeningBalance, description).FirstOrDefault();
                                        if (sp_result != null)
                                        {
                                            if (sp_result.IsSuccess == 1)
                                            {
                                                var details = dbcontext.COALedgerDetails.Where(m => m.AccountTypeId == PMSConstant.ACCOUNT_INTERMEDIATE_ID && m.LedgerName.ToLower() == PartyMasterVM.LedgerName.ToLower()).FirstOrDefault();
                                                if (details != null)
                                                {
                                                    PartyMasterVM.LedgerId = details.LedgerId;
                                                }
                                            }
                                        }
                                        else  // party name  already exists
                                        {
                                            _PartyMasterVM.Status = PMSConstant.STATUS_EXIST_ID;
                                            return _PartyMasterVM;
                                        }
                                    }
                                }

                                var partyMasterDetails = dbcontext.PartyMasters.Where(x => x.PartyId == PartyMasterVM.PartyId && x.IsActive == true).FirstOrDefault();
                                //MapperService.AutoMapperGenericsHelper<PartyMasterVM, PartyMaster>.ConvertToSingleViewEntity(PartyMasterVM);
                                PartyMasterVM.COALedgerDetail = null;
                                if (PartyMasterVM.PartyId != 0)
                                {
                                    partyMasterDetails = mapVMtoDataParty(partyMasterDetails, PartyMasterVM);
                                    partyMasterDetails.ModifiedOn = System.DateTime.Now;
                                }
                                else
                                {
                                    var partyMasterDetailsVal = MapperService.AutoMapperGenericsHelper<PartyMasterVM, PartyMaster>.ConvertToSingleViewEntity(PartyMasterVM);
                                    partyMasterDetailsVal.CreatedOn = System.DateTime.Now;
                                    dbcontext.PartyMasters.Add(partyMasterDetailsVal);
                                }
                            }
                        }
                    }
                    dbcontext.SaveChanges();
                }
                return _PartyMasterVM;
            }
            catch (Exception ex)
            {

                throw ex;
            }

        }

        private PartyMaster mapVMtoDataParty(PartyMaster party, PartyMasterVM partyVM)
        {
            party.PartyName = partyVM.PartyName;
            party.EntityTypeId = partyVM.EntityTypeId;
            party.BankName = partyVM.BankName;
            party.BranchName = partyVM.BranchName;
            party.IFSCode = partyVM.IFSCode;
            party.PartyAcno = partyVM.PartyAcno;
            party.PhoneNo = partyVM.PhoneNo;
            party.MobileNo = partyVM.MobileNo;
            party.EmailId = partyVM.EmailId;
            party.PanNo = partyVM.PanNo;
            party.AadhaarNumber = partyVM.AadhaarNumber;
            party.GSTNo = partyVM.GSTNo;
            party.PartyAddress = partyVM.PartyAddress;
            party.CorrespondenceAddress = partyVM.CorrespondenceAddress;
            party.TinTanNo = partyVM.TinTanNo;
            party.ServiceTaxNo = partyVM.ServiceTaxNo;
            party.AuthorizedSignatory = partyVM.AuthorizedSignatory;
            party.LedgerId = partyVM.LedgerId;
            party.DateofBirth = partyVM.DateofBirth;
            party.Gender = partyVM.Gender;
            party.FatherName = partyVM.FatherName;
            party.MotherName = partyVM.MotherName;
            party.MaritalStatus = partyVM.MaritalStatus;

            return party;
        }


        public List<PartyMasterVM> GetAllContractors()
        {
            List<PartyMasterVM> contractors = new List<PartyMasterVM>();
            try
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    var contractorList = dbContext.PartyMasters.Where(i => i.IsActive == true && (i.PartyTypeId == 27 || i.PartyTypeId == 71)).ToList();
                    contractors = (from contractor in contractorList
                                   orderby contractor.PartyName ascending
                                   select new PartyMasterVM
                                   {
                                       PartyId = contractor.PartyId,
                                       PartyName = contractor.PartyName,
                                       PartyNameWithGST = contractor.PartyName + (string.IsNullOrEmpty(contractor.GSTNo) ? "" : " (" + contractor.GSTNo + ")"),
                                       PartyTypeId = contractor.PartyTypeId,
                                       PhoneNo = contractor.PhoneNo,
                                       EmailId = contractor.EmailId,
                                       PartyAddress = contractor.PartyAddress,
                                       CorrespondenceAddress = contractor.CorrespondenceAddress,
                                       GSTNo = contractor.GSTNo,
                                       AuthorizedSignatory = contractor.AuthorizedSignatory,
                                       BankName = contractor.BankName,
                                       IFSCode = contractor.IFSCode,
                                       PartyAcno = contractor.PartyAcno,
                                       BranchName = contractor.BranchName,
                                       CreatedOn = contractor.CreatedOn,
                                       ModifiedOn = contractor.ModifiedOn,
                                       CreatedBy = contractor.CreatedBy,
                                       ModifiedBy = contractor.ModifiedBy,
                                       IsActive = contractor.IsActive,
                                       PanNo = contractor.PanNo,
                                       TinTanNo = contractor.TinTanNo,
                                       //con_ContractorBondDocumentPath = contractor.con_ContractorBondDocumentPath,
                                       //con_BankNameGurantor = contractor.con_BankNameGurantor,
                                       MobileNo = contractor.MobileNo,
                                       AadhaarNumber = contractor.AadhaarNumber,

                                       // con_DINNo = contractor.con_DINNo,
                                       TypeName = contractor.PartyTypeId == 27 ? "Contractor" : "Vendor"
                                       // con_TypeName= dbContext.MasterDataConfigs.Where(p => p.config_Id == contractor.con_Type).FirstOrDefault().config_MasterDataValue

                                   }).ToList();

                }
            }
            catch (Exception)
            {
                throw;
            }
            return contractors;
        }

        public List<PartyMasterVM> GetContractorList()
        {
            List<PartyMasterVM> contractors = new List<PartyMasterVM>();
            try
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    var contractorList = dbContext.PartyMasters.Where(i => i.IsActive == true && (i.PartyTypeId == 27 || i.PartyTypeId == 71)).ToList();
                    contractors = (from contractor in contractorList
                                   where contractor.PartyCode != null
                                   orderby contractor.PartyName ascending
                                   select new PartyMasterVM
                                   {
                                       PartyId = contractor.PartyId,
                                       PartyName = contractor.PartyName,
                                       PartyNameWithGST = contractor.PartyName + (string.IsNullOrEmpty(contractor.GSTNo) ? "" : " (" + contractor.GSTNo + ")"),
                                       PartyNameWithCode=contractor.PartyName+ (string.IsNullOrEmpty(contractor.PartyCode) ? "" : " (" + contractor.PartyCode + ")")
                                   }).ToList();

                }
            }
            catch (Exception)
            {
                throw;
            }
            return contractors;
        }
        public bool UpdateContractor(ContractorVM contractorVM)
        {
            bool isUpdated = false;
            try
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    //var contractor = dbContext.Contractors.Where(i => i.con_ContractorId == contractorVM.con_ContractorId).FirstOrDefault();
                    //if (contractor != null)
                    //{
                    //    contractor.con_Name = contractorVM.con_Name;
                    //    contractor.con_PhNo = contractorVM.con_PhNo;
                    //    contractor.con_Email = contractorVM.con_Email;
                    //    contractor.con_Address1 = contractorVM.con_Address1;
                    //    contractor.con_Address2 = contractorVM.con_Address2;
                    //    contractor.con_Address3 = contractorVM.con_Address3;
                    //    contractor.StateId = contractorVM.StateId;
                    //    contractor.con_City = contractorVM.con_City;
                    //    contractor.PinCode = contractorVM.PinCode;
                    //    contractor.con_Mobile = contractorVM.con_Mobile;
                    //    //contractorVM.con_Mobile = contractorVM.con_Mobile;
                    //    dbContext.SaveChanges();
                    //    isUpdated = true;
                    //}

                }
                return isUpdated;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public bool SaveContractor(ContractorVM contractorVM)
        {
            bool isSaved = false;
            //var contractorExists;

            //if (contractorVM.con_ContractorId == 0)
            //{
            //    using (var dbContext = new NoidaPMSEntities())
            //    {
            //        // new code
            //        if (contractorVM.con_Type == "13") // For Individual
            //        {
            //            var contractorExists = dbContext.Contractors.Where(i => i.con_GSTNo == contractorVM.con_GSTNo || i.con_PANno == contractorVM.con_PANno).ToList();
            //            if (contractorExists.Count() > 0)
            //            {
            //                isSaved = false;
            //            }
            //            else
            //            {
            //                isSaved = true;
            //            }
            //        }


            //        else if (contractorVM.con_Type == "14") // For Company
            //        {
            //            var contractorExists = dbContext.Contractors.Where(i => i.con_GSTNo == contractorVM.con_GSTNo || i.con_TANno == contractorVM.con_TANno).ToList();
            //            if (contractorExists.Count() > 0)
            //            {
            //                isSaved = false;
            //            }
            //            else
            //            { isSaved = true; }
            //        }

            //        // new code

            //        //else
            //        if (isSaved == true)
            //        {

            //            var contractor = MapperService.AutoMapperGenericsHelper<ContractorVM, Contractor>.ConvertToSingleViewEntity(contractorVM);
            //            dbContext.Contractors.Add(contractor);
            //            if (dbContext.SaveChanges() > 0)
            //            {
            //                isSaved = true;
            //            }
            //        }
            //    }
            //}
            //else
            //{
            //    // new code
            //    var dbContext = new NoidaPMSEntities();

            //    if (contractorVM.con_Type == "13") // For Individual
            //    {
            //        var contractorExists = dbContext.Contractors.Where(i => i.con_GSTNo == contractorVM.con_GSTNo && i.con_PANno == contractorVM.con_PANno && i.con_ContractorId != contractorVM.con_ContractorId).ToList();
            //        if (contractorExists.Count() > 0)
            //        {
            //            isSaved = false;

            //        }
            //        else
            //        { isSaved = true; }
            //    }
            //    else if (contractorVM.con_Type == "14") // For Company
            //    {
            //        var contractorExists = dbContext.Contractors.Where(i => i.con_GSTNo == contractorVM.con_GSTNo && i.con_TANno == contractorVM.con_TANno && i.con_ContractorId != contractorVM.con_ContractorId).ToList();
            //        if (contractorExists.Count() > 0)
            //        {
            //            isSaved = false;
            //        }
            //        else
            //        { isSaved = true; }
            //    }

            //    if (isSaved == true)
            //    {
            //        isSaved = UpdateContractor(contractorVM);
            //    }

            //    //contractorExists = dbContext.Contractors.Where(i => i.con_GSTNo == contractorVM.con_GSTNo && i.con_ContractorId != contractorVM.con_ContractorId).ToList();
            //    //if (contractorExists.Count() > 0)
            //    //{
            //    //    isSaved = false;
            //    //}
            //    //// new code
            //    //else
            //    //{
            //    //    isSaved = UpdateContractor(contractorVM);
            //    //}
            //}
            return isSaved;
        }

        public ContractorVM GetContractorById(int con_Id)
        {
            ContractorVM contractorVM = new ContractorVM();
            try
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    var contractor = dbContext.PartyMasters.Where(i => i.PartyId == con_Id).FirstOrDefault();
                    if (contractor != null)
                    {
                        contractorVM = MapperService.AutoMapperGenericsHelper<PartyMaster, ContractorVM>.ConvertToSingleViewEntity(contractor);
                    }
                    return contractorVM;
                }
            }
            catch (Exception)
            {

                throw;
            }
        }

        public bool DeleteContractorById(int con_Id)
        {
            bool isDeleted = false;
            try
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    var contractor = dbContext.PartyMasters.Where(i => i.PartyId == con_Id).FirstOrDefault();

                    var ProContractId = dbContext.ProjectInfoes.Where(i => i.pro_ContractorCode == contractor.PartyId).FirstOrDefault();

                    if (contractor != null && ProContractId == null)
                    {
                        //contractor.IsActive = PMSConstant.STATUS_INACTIVE_ID;
                        if (dbContext.SaveChanges() > 0)
                            isDeleted = true;
                    }
                }
                return isDeleted;
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Dashboard Charts

        public List<DashBoardChartsVM> GetDashboardCharts(DashBoardChartsVM dashBoardChartsData)
        {
            var dashboardCharts = new List<DashBoardChartsVM>();
            try
            {
                using (
                    var dbContext = new NoidaPMSEntities())
                {
                    var dashCharts = dbContext.Sp_DashBoardCharts(dashBoardChartsData.FinancialYear, null).ToList();
                    dashboardCharts = MapperService.AutoMapperGenericsHelper<Sp_DashBoardCharts_Result, DashBoardChartsVM>.ConvertToListViewEntity(dashCharts);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dashboardCharts;
        }

        public List<PIMSUserVM> GetPIMSUsers()
        {
            var pimsUsers = new List<PIMSUserVM>();
            try
            {
                //using (var dbContext = new NoidaMigrationEntities())
                //{
                //    //var _pimsUsers = dbContext.UmUserMasters.ToList();
                //    var _pimsUsers = (from um in dbContext.UmUserMasters
                //                      join rl in dbContext.UmUserMasterRoles on um.UserRefId equals rl.UserRefId
                //                      join m in dbContext.UmRoleAppTrans on rl.RoleId equals m.RoleId
                //                      where m.ApplicationId == ApplicationMaster.ProjectManagementSystem
                //                      select new PIMSUserVM
                //                      {
                //                          UserName = um.UserName,
                //                          UserRefId = um.UserRefId
                //                      }).ToList();

                //    pimsUsers = _pimsUsers;
                //    //pimsUsers = MapperService.AutoMapperGenericsHelper<UmUserMaster, PIMSUserVM>.ConvertToListViewEntity(_pimsUsers);
                //}

                using (var dbContext = new NoidaPMSEntities())
                {
                    var _ApproverList = dbContext.USP_ApproverList(null,null,null,107).ToList();
                    var approverList = MapperService.AutoMapperGenericsHelper<USP_ApproverList_Result, USP_ApproverListVM>.ConvertToListViewEntity(_ApproverList);
                    var _approver = (from usr in _ApproverList
                                     select new PIMSUserVM
                                     {
                                         UserName = usr.UserName,
                                         UserRefId = usr.UserRefId
                                     }).ToList();
                    pimsUsers = _approver;
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return pimsUsers;
        }
        public List<DDList> GetApproversListByApplicationId(int logedInUserId, int applicationId)
        {
            var userList = new List<DDList>();
            //using (var dbContext = new NoidaMigrationEntities())
            //{
            //    userList = (from user in dbContext.UmUserMasters
            //                join role in dbContext.UmUserMasterRoles on user.UserRefId equals role.UserRefId
            //                join rolemaster in dbContext.UmRoleMasters on role.RoleId equals rolemaster.RoleId
            //                join app in dbContext.UmRoleAppTrans on role.RoleId equals app.RoleId
            //                where user.IsActive == true && app.ApplicationId == applicationId
            //                && user.UserRefId != logedInUserId
            //                && rolemaster.RoleType == NST.Noida.ERP.PMS.Common.Constants.Constants.AdminRole
            //                select new DDList
            //                {
            //                    id = user.UserRefId,
            //                    text = user.UserName
            //                }).Distinct().ToList();
            //}
            using (var dbContext = new NoidaPMSEntities())
            {
                var _ApproverList = dbContext.USP_ApproverList(null, null, null, 107).ToList();
                var approverList = MapperService.AutoMapperGenericsHelper<USP_ApproverList_Result, USP_ApproverListVM>.ConvertToListViewEntity(_ApproverList);
                var _approver = (from usr in _ApproverList
                                 select new DDList
                                 {
                                     text = usr.UserName,
                                     id = usr.UserRefId
                                 }).ToList();
                userList = _approver;
            }
            return userList;
        }
        public List<StateMasterVM> GetStateList()
        {
            var stateMasterVM = new List<StateMasterVM>();
            try
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    var StateList = dbContext.StateMasters.ToList();
                    stateMasterVM = MapperService.AutoMapperGenericsHelper<StateMaster, StateMasterVM>.ConvertToListViewEntity(StateList);
                }
            }
            catch (Exception ex)
            {
                throw ex.InnerException;
            }
            return stateMasterVM;
        }

        #endregion

        #region Project Year DD

        public List<SelectList> GetProjectYears()
        {
            var list = new List<SelectList>();
            try
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    var projectList = dbContext.ProjectInfoes.Select(m => m.pro_StartDate != null ? m.pro_StartDate.Value.Year : DateTime.Now.Year).Distinct().ToList();
                    list = (from pro in projectList
                            select new SelectList
                            {
                                SValue = pro.ToString(),
                                Value = pro,
                                Text = pro.ToString(),
                            }).ToList();
                }
            }
            catch (Exception ex)
            {

            }
            return list;
        }

        #endregion

        public List<VillageVM> GetAllVillages()
        {
            var sectorsEnt = new List<VillageVM>();
            try
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    var villages = dbContext.Villages.OrderBy(a => a.VillageName).ToList();
                    sectorsEnt = MapperService.AutoMapperGenericsHelper<Village, VillageVM>.ConvertToListViewEntity(villages);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return sectorsEnt;
        }

        public List<SectorVM> GetAllSectors()
        {
            var sectorsEnt = new List<SectorVM>();
            try
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    var sectors = dbContext.Sectors.OrderBy(a => a.SectorName).ToList();
                    sectorsEnt = MapperService.AutoMapperGenericsHelper<Sector, SectorVM>.ConvertToListViewEntity(sectors);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return sectorsEnt;
        }

        #region Reports
        /// <summary>
        /// Parent chat graph report.
        /// </summary>
        /// <param name="projectReportParameterVM"></param>
        /// <returns></returns>
        public List<ProjectReportDepartmentVM> ProjectReports(ProjectReportParameterVM projectReportParameterVM)
        {
            var projectReportsData = new List<ProjectReportDepartmentVM>();
            try
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    var projectReports = dbContext.usp_ProjectReports(projectReportParameterVM.DepartmentId, projectReportParameterVM.FromDate, projectReportParameterVM.ToDate, projectReportParameterVM.ReportTypeId, projectReportParameterVM.LastInspectionDays).ToList();

                    projectReportsData = MapperService.AutoMapperGenericsHelper<usp_ProjectReports_Result, ProjectReportDepartmentVM>.ConvertToListViewEntity(projectReports);
                }

                foreach (var item in projectReportsData)
                {
                    projectReportParameterVM.CategoryId = item.DepartmentId;
                    item.LstWorkcircleData = ProjectReportsByCategory(projectReportParameterVM);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return projectReportsData;
        }

        public List<ProjectReportLocationVM> ProjectReportsLocations(ProjectReportParameterVM projectReportParameterVM)
        {
            var projectReportsData = new List<ProjectReportLocationVM>();
            try
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    var projectReports = dbContext.usp_ProjectReportsLocations(projectReportParameterVM.ReportTypeId).ToList();

                    projectReportsData = MapperService.AutoMapperGenericsHelper<usp_ProjectReportsLocations_Result, ProjectReportLocationVM>.ConvertToListViewEntity(projectReports);
                }


            }
            catch (Exception ex)
            {
                throw ex;
            }
            return projectReportsData;
        }

        public List<ProjectReportWorkCircleVM> ProjectReportsByCategory(ProjectReportParameterVM projectReportParameterVM)
        {
            var projectReportsDataByCategory = new List<ProjectReportWorkCircleVM>();
            try
            {
                using (
                    var dbContext = new NoidaPMSEntities())
                {
                    var projectReportsbyCategory = dbContext.usp_ProjectReportsByCategory(projectReportParameterVM.CategoryId, (int)projectReportParameterVM.DepartmentId).ToList(); // 1 for category base data

                    projectReportsDataByCategory = MapperService.AutoMapperGenericsHelper<usp_ProjectReportsByCategory_Result, ProjectReportWorkCircleVM>.ConvertToListViewEntity(projectReportsbyCategory);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return projectReportsDataByCategory;
        }
        public List<ProjectDetailsReportVM> ProjectDetailsByWorkCircles(ProjectReportParameterVM projectReportParameterVM)
        {
            var projectReportsDataByWorkCircle = new List<ProjectDetailsReportVM>();
            try
            {
                using (
                    var dbContext = new NoidaPMSEntities())
                {
                    var projectReportsbyworkCircle = dbContext.usp_ProjectReportsByWorkCircle(projectReportParameterVM.WorkCircleId, projectReportParameterVM.LocationId).ToList();

                    projectReportsDataByWorkCircle = MapperService.AutoMapperGenericsHelper<usp_ProjectReportsByWorkCircle_Result, ProjectDetailsReportVM>.ConvertToListViewEntity(projectReportsbyworkCircle);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return projectReportsDataByWorkCircle;
        }

        public PartyMasterVM GetContractorDetailsById(int? con_Id)
        {
            PartyMasterVM contractors = new PartyMasterVM();
            try
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    var contractorList = dbContext.PartyMasters.Where(i => i.IsActive == true && (i.PartyTypeId == 27 || i.PartyTypeId == 71)).ToList();
                    contractors = (from contractor in dbContext.PartyMasters
                                   where contractor.PartyId == con_Id && contractor.IsActive == true
                                   select new PartyMasterVM
                                   {
                                       PartyId = contractor.PartyId,
                                       PartyName = contractor.PartyName,
                                       PartyNameWithGST = contractor.PartyName + (string.IsNullOrEmpty(contractor.GSTNo) ? "" : " (" + contractor.GSTNo + ")"),
                                       PartyTypeId = contractor.PartyTypeId,
                                       PhoneNo = contractor.PhoneNo,
                                       EmailId = contractor.EmailId,
                                       PartyAddress = contractor.PartyAddress,
                                       CorrespondenceAddress = contractor.CorrespondenceAddress,
                                       GSTNo = contractor.GSTNo,
                                       AuthorizedSignatory = contractor.AuthorizedSignatory,
                                       BankName = contractor.BankName,
                                       IFSCode = contractor.IFSCode,
                                       PartyAcno = contractor.PartyAcno,
                                       BranchName = contractor.BranchName,
                                       CreatedOn = contractor.CreatedOn,
                                       ModifiedOn = contractor.ModifiedOn,
                                       CreatedBy = contractor.CreatedBy,
                                       ModifiedBy = contractor.ModifiedBy,
                                       IsActive = contractor.IsActive,
                                       PanNo = contractor.PanNo,
                                       TinTanNo = contractor.TinTanNo,
                                       //con_ContractorBondDocumentPath = contractor.con_ContractorBondDocumentPath,
                                       //con_BankNameGurantor = contractor.con_BankNameGurantor,
                                       MobileNo = contractor.MobileNo,
                                       AadhaarNumber = contractor.AadhaarNumber,
                                       PartyCode=contractor.PartyCode,
                                       // con_DINNo = contractor.con_DINNo,
                                       TypeName = contractor.PartyTypeId == 27 ? "Contractor" : "Vendor"
                                       // con_TypeName= dbContext.MasterDataConfigs.Where(p => p.config_Id == contractor.con_Type).FirstOrDefault().config_MasterDataValue

                                   }).FirstOrDefault();

                }
            }
            catch (Exception)
            {
                throw;
            }
            return contractors;
        }

        public List<WebAppProjectReportVM> GetProjectReportsForWebApplication(ProjectReportParameterVM projectReportParameterVM)
        {
            var projectReportsData = new List<WebAppProjectReportVM>();
            try
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    var projectReports = dbContext.usp_ProjectReports(projectReportParameterVM.DepartmentId, projectReportParameterVM.FromDate, projectReportParameterVM.ToDate, projectReportParameterVM.ReportTypeId, projectReportParameterVM.LastInspectionDays).ToList();

                    projectReportsData = MapperService.AutoMapperGenericsHelper<usp_ProjectReports_Result, WebAppProjectReportVM>.ConvertToListViewEntity(projectReports);
                }

                foreach (var item in projectReportsData)
                {
                    item.ReportTypeId = projectReportParameterVM.ReportTypeId;

                    //projectReportParameterVM.CategoryId = item.DepartmentId;
                    //item.LstWorkcircleData = ProjectReportsByCategory(projectReportParameterVM);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return projectReportsData;
        }

        public List<WebAppProjectReportVM> ProjectReportsByCategoryForWebApplication(ProjectReportParameterVM prvm)
        {
            var projectReportsDataByCategory = new List<WebAppProjectReportVM>();
            try
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    ////var sqlproc = "EXEC epms.usp_ProjectReportsByCategoryNew" + prvm.CategoryId + " " + 0 + " " + prvm.ReportTypeId + " " + 0;
                    ////var sqlproc1 = "EXEC usp_ProjectReportsByCategoryNew";
                    ////var data = dbContext.Database.ExecuteSqlCommand(sqlproc1, prvm.CategoryId, 0, prvm.ReportTypeId, 0);
                    //var id = new SqlParameter("@Id", prvm.CategoryId);
                    ////var lid = new SqlParameter("@locationId", 0);
                    //var rid = new SqlParameter("@reportyType", prvm.ReportTypeId);
                    ////var iid = new SqlParameter("@latestInspectionDays", 0);
                    //var data = dbContext.Database.SqlQuery<WebAppProjectReportVM>("EXEC usp_ProjectReportsByCategoryNew @Id,@reportyType", id,rid).ToList();
                    ////projectReportsDataByCategory = MapperService.AutoMapperGenericsHelper<usp_ProjectReportsByCategory_Result, WebAppProjectReportVM>.ConvertToListViewEntity(data);
                    var projectReportsbyCategory = dbContext.usp_ProjectReportsByCategoryNew(prvm.CategoryId,0, (int)prvm.ReportTypeId,0).ToList(); // 1 for category base data
                    projectReportsDataByCategory = MapperService.AutoMapperGenericsHelper<usp_ProjectReportsByCategoryNew_Result, WebAppProjectReportVM>.ConvertToListViewEntity(projectReportsbyCategory);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return projectReportsDataByCategory;
        }

        #endregion

        #region LMS API Methods

        //public List<SelectList> GetAllSector(string baseUrl)
        //{
        //    var allsectors = new List<SelectList>();

        //    using (var client = new HttpClient())
        //    {
        //        //Passing service base url  
        //        client.BaseAddress = new Uri(baseUrl);

        //        client.DefaultRequestHeaders.Clear();
        //        //Define request data format  
        //        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        //        //Sending request to find web api REST service resource GetAllSectors using HttpClient  
        //        var Res = client.GetAsync(LMS_Api.allsectors).Result;

        //        //Checking the response is successful or not which is sent using HttpClient  
        //        if (Res.IsSuccessStatusCode)
        //        {
        //            //Storing the response details recieved from web api   
        //            var SecResponse = Res.Content.ReadAsStringAsync().Result;

        //            //Deserializing the response recieved from web api and storing into the Sector list  
        //            allsectors = JsonConvert.DeserializeObject<List<SelectList>>(SecResponse);

        //        }
        //        //returning the sector list to view  
        //        return allsectors;
        //    }
        //}

        //public List<SelectList> GetAllVillages(string baseUrl)
        //{
        //    var allvillages= new List<SelectList>();

        //    using (var client = new HttpClient())
        //    {
        //        //Passing service base url  
        //        client.BaseAddress = new Uri(baseUrl);

        //        client.DefaultRequestHeaders.Clear();
        //        //Define request data format  
        //        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        //        //Sending request to find web api REST service resource GetAllVillages using HttpClient  
        //        var Res = client.GetAsync(LMS_Api.allvillages).Result;

        //        //Checking the response is successful or not which is sent using HttpClient  
        //        if (Res.IsSuccessStatusCode)
        //        {
        //            //Storing the response details recieved from web api   
        //            var VillageResponse = Res.Content.ReadAsStringAsync().Result;

        //            //Deserializing the response recieved from web api and storing into the Village list  
        //            allvillages = JsonConvert.DeserializeObject<List<SelectList>>(VillageResponse);

        //        }
        //        //returning the village list to view  
        //        return allvillages;
        //    }
        //}

        #endregion

    }
}
