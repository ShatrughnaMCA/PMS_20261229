using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Kendo.Mvc.UI;
using Kendo.Mvc.Extensions;
using NST.Noida.ERP.PMS.Entities;
using NST.Noida.ERP.PMS.Models;
using NST.Noida.ERP.PMS.Models.Common;
using NST.Noida.ERP.PMS.Models.BusinessModels;
using NST.Noida.ERP.PMS.Common;
using log4net;
using System.Web;
using Newtonsoft.Json;

namespace NST.Noida.ERP.PMS.DataAccess
{
    public class SetupRepository : ISetupRepository
    {
        private SessionUserInfoModel _UserInfo = new SessionUserInfoModel();
        private List<int> DepartmentList = new List<int>();
        private static readonly ILog _log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public SetupRepository()
        {
            if (HttpContext.Current != null)
            {
                if (HttpContext.Current.Session != null)
                {
                    if (HttpContext.Current.Session["CurrentUserDetail"] != null)
                    {
                        _UserInfo = HttpContext.Current.Session["CurrentUserDetail"] as SessionUserInfoModel;
                        using (var dbContext = new NoidaPMSEntities())
                        {
                            if (_UserInfo.UserID == 1613)
                            {
                                DepartmentList = dbContext.DivisionMasters.Select(d => d.DivisionId).ToList();
                            }
                            else
                            {
                                DepartmentList = dbContext.VUUserDepartmentDetails.Where(d => d.UserRefId == _UserInfo.UserID).Select(d => d.DivisionId).ToList();
                            }
                        }
                    }
                }
            }
        }

        public DataSourceResult GetAdminApprovalRightAsDataSource(DataSourceRequest request, AdminApprovalRightVM model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var list = (from aprv in dbContext.AdminApprovalRights
                            let cfg = dbContext.ConfigurationMasters.FirstOrDefault(x => x.ConfigType.ToUpper() == "PROJECTTYPE" && x.ConfigId == aprv.TypeId)
                            where model.FinancialYear == null || aprv.FinancialYear.Trim() == model.FinancialYear.Trim()
                            select new AdminApprovalRightVM
                            {
                                Id = aprv.Id,
                                TypeId = aprv.TypeId,
                                OrderType = aprv.OrderType,
                                Designation = aprv.Designation,
                                MinimumLimit = aprv.MinimumLimit,
                                MaximumLimit = aprv.MaximumLimit,
                                Description = aprv.Description,
                                FinancialYear = aprv.FinancialYear,
                                ReferenceLetterNo = aprv.ReferenceLetterNo,
                                WorkType = cfg != null ? cfg.ConfigValue : ""
                            });
                return list?.ToDataSourceResult(request);
            }
        }

        public AdminApprovalRightVM GetAdminApprovalRightById(AdminApprovalRightVM model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var _info = (from aprv in dbContext.AdminApprovalRights
                             let cfg = dbContext.ConfigurationMasters.FirstOrDefault(x => x.ConfigType.ToUpper() == "PROJECTTYPE" && x.ConfigId == aprv.TypeId)
                             where aprv.Id == model.Id
                             select new AdminApprovalRightVM
                             {
                                 Id = aprv.Id,
                                 TypeId = aprv.TypeId,
                                 OrderType = aprv.OrderType,
                                 Designation = aprv.Designation,
                                 MinimumLimit = aprv.MinimumLimit,
                                 MaximumLimit = aprv.MaximumLimit,
                                 Description = aprv.Description,
                                 FinancialYear = aprv.FinancialYear,
                                 ReferenceLetterNo = aprv.ReferenceLetterNo,
                                 WorkType = cfg != null ? cfg.ConfigValue : ""
                             }).FirstOrDefault();
                return _info;
            }
        }

        public DataSourceResult GetConfigMasterDataAsDataSource(DataSourceRequest request, SearchParameterVM model)
        {
            using (var dbcontext = new NoidaPMSEntities())
            {
                var list = (from config in dbcontext.ConfigurationMasters
                            where model.FilterType == null || config.ConfigType == model.FilterType
                            && (model.Id == null || config.ConfigId == model.Id)
                            select new DropDownViewModel
                            {
                                Id = config.ConfigId,
                                Text = config.ConfigType,
                                Value = config.ConfigId.ToString(),
                                ActionType = config.ConfigRefType,
                                FilterType = config.ConfigType
                            });
                return list?.ToDataSourceResult(request);
            }
        }

        public PartyInfoViewModel GetPartyInfoDetailByPartyId(PartyInfoViewModel model)
        {
            using (var dbcontext = new NoidaPMSEntities())
            {
                var _Info = (from party in dbcontext.PartyInfoMasters
                             let tcfg = dbcontext.FMSConfigurations.FirstOrDefault(x=>x.ConfigId==party.PartyTypeId && x.ConfigType=="PARTY_TYPE")
                             let ecfg = dbcontext.FMSConfigurations.FirstOrDefault(x => x.ConfigId == party.PartyEntityId && x.ConfigType == "ENTITY_TYPE")
                             where party.PartyId == model.PartyId
                             select new PartyInfoViewModel
                             {
                                 PartyId = party.PartyId,
                                 PartyName = party.PartyName,
                                 PartyCode = party.PartyCode,
                                 PartyTypeId = party.PartyTypeId,
                                 PartyType = tcfg != null ? tcfg.ConfigValue : "",
                                 PartyEntityId = party.PartyEntityId,
                                 PartyEntity = ecfg != null ? ecfg.ConfigValue : "",
                                 PhoneNo = party.PhoneNo,
                                 MobileNo = party.MobileNo,
                                 Email = party.Email,
                                 PermanentAddress = party.PermanentAddress,
                                 CorrespondAddress = party.CorrespondAddress,
                                 PAN = party.PAN,
                                 GSTNo = party.GSTNo,
                                 TinTanNo = party.TinTanNo,
                                 ServiceTaxNo = party.ServiceTaxNo,
                                 FaxNumber = party.FaxNumber,
                                 AccountNo = party.AccountNo,
                                 IFSC = party.IFSC,
                                 BankId = party.BankId,
                                 BankName = party.BankName,
                                 BranchId = party.BranchId,
                                 BranchAddress = party.BranchAddress,
                                 LedgerId = party.LedgerId,
                                 AuthorizedSignatory = party.AuthorizedSignatory,
                                 AnnualIncome = party.AnnualIncome,
                                 YearlyTurnover = party.YearlyTurnover,
                                 IsActive = party.IsActive,
                                 StatusId = party.StatusId,
                                 DateOfBirth = party.DateOfBirth,
                                 GenderTypeId = party.GenderTypeId,
                                 FatherName = party.FatherName,
                                 MotherName = party.MotherName,
                                 MaritalStatusId = party.MaritalStatusId,
                                 AadharNo = party.AadharNo,
                                 IsBeneficiary = party.IsBeneficiary,
                                 BeneficiaryName = party.BeneficiaryName,
                                 BeneficiaryMobileNo = party.BeneficiaryMobileNo,
                                 BeneficiaryEmail = party.BeneficiaryEmail,
                                 BeneficiaryAddress = party.BeneficiaryAddress,
                                 BeneficiaryPAN = party.BeneficiaryPAN,
                                 BeneficiaryGSTNo = party.BeneficiaryGSTNo,
                                 BeneficiaryAccountNo = party.BeneficiaryAccountNo,
                                 BeneficiaryIFSC = party.BeneficiaryIFSC,
                                 BeneficiaryBank = party.BeneficiaryBank,
                                 BeneficiaryBankBranch = party.BeneficiaryBankBranch,
                                 CreatedBy = party.CreatedBy,
                                 CreatedOn = party.CreatedOn,
                                 ModifiedBy = party.ModifiedBy,
                                 ModifiedOn = party.ModifiedOn
                             }).FirstOrDefault();
                return _Info;
            }
        }

        public DataSourceResult GetPartyInfoListAsDataSource(DataSourceRequest request, PartyInfoViewModel model)
        {
            using (var dbcontext = new NoidaPMSEntities())
            {
                var _Info = (from party in dbcontext.PartyInfoMasters
                             let tcfg = dbcontext.FMSConfigurations.FirstOrDefault(x => x.ConfigId == party.PartyTypeId && x.ConfigType == "PARTY_TYPE")
                             let ecfg = dbcontext.FMSConfigurations.FirstOrDefault(x => x.ConfigId == party.PartyEntityId && x.ConfigType == "ENTITY_TYPE")
                             where party.PartyId == model.PartyId
                             select new PartyInfoViewModel
                             {
                                 PartyId = party.PartyId,
                                 PartyName = party.PartyName,
                                 PartyCode = party.PartyCode,
                                 PartyTypeId = party.PartyTypeId,
                                 PartyType = tcfg != null ? tcfg.ConfigValue : "",
                                 PartyEntityId = party.PartyEntityId,
                                 PartyEntity = ecfg != null ? ecfg.ConfigValue : "",
                                 PhoneNo = party.PhoneNo,
                                 MobileNo = party.MobileNo,
                                 Email = party.Email,
                                 PermanentAddress = party.PermanentAddress,
                                 CorrespondAddress = party.CorrespondAddress,
                                 PAN = party.PAN,
                                 GSTNo = party.GSTNo,
                                 TinTanNo = party.TinTanNo,
                                 ServiceTaxNo = party.ServiceTaxNo,
                                 FaxNumber = party.FaxNumber,
                                 AccountNo = party.AccountNo,
                                 IFSC = party.IFSC,
                                 BankId = party.BankId,
                                 BankName = party.BankName,
                                 BranchId = party.BranchId,
                                 BranchAddress = party.BranchAddress,
                                 LedgerId = party.LedgerId,
                                 AuthorizedSignatory = party.AuthorizedSignatory,
                                 AnnualIncome = party.AnnualIncome,
                                 YearlyTurnover = party.YearlyTurnover,
                                 IsActive = party.IsActive,
                                 StatusId = party.StatusId,
                                 DateOfBirth = party.DateOfBirth,
                                 GenderTypeId = party.GenderTypeId,
                                 FatherName = party.FatherName,
                                 MotherName = party.MotherName,
                                 MaritalStatusId = party.MaritalStatusId,
                                 AadharNo = party.AadharNo,
                                 IsBeneficiary = party.IsBeneficiary,
                                 BeneficiaryName = party.BeneficiaryName,
                                 BeneficiaryMobileNo = party.BeneficiaryMobileNo,
                                 BeneficiaryEmail = party.BeneficiaryEmail,
                                 BeneficiaryAddress = party.BeneficiaryAddress,
                                 BeneficiaryPAN = party.BeneficiaryPAN,
                                 BeneficiaryGSTNo = party.BeneficiaryGSTNo,
                                 BeneficiaryAccountNo = party.BeneficiaryAccountNo,
                                 BeneficiaryIFSC = party.BeneficiaryIFSC,
                                 BeneficiaryBank = party.BeneficiaryBank,
                                 BeneficiaryBankBranch = party.BeneficiaryBankBranch,
                                 CreatedBy = party.CreatedBy,
                                 CreatedOn = party.CreatedOn,
                                 ModifiedBy = party.ModifiedBy,
                                 ModifiedOn = party.ModifiedOn
                             });
                return _Info.ToDataSourceResult(request);
            }
        }

        public DataSourceResult GetPartyMasterDataAsDataSource(DataSourceRequest request, SearchParameterVM model)
        {
            using (var dbcontext = new NoidaPMSEntities())
            {
                var list = (from party in dbcontext.PartyMasters
                            join config in dbcontext.Configurations on party.PartyTypeId equals config.ConfigurationId
                            where party.PartyTypeId == 27 //|| party.PartyTypeId == 71
                            && (model.PartyCode == null || party.PartyCode == model.PartyCode)
                            && (model.MobileNo == null || party.MobileNo == model.MobileNo)
                            && (model.PAN == null || party.PanNo == model.PAN)
                            && (model.AccountNo == null || party.PartyAcno == model.AccountNo)
                            select new PartyMasterVM
                            {
                                PartyName = party.PartyName,
                                PartyId = party.PartyId,
                                PartyCode = party.PartyCode,
                                AuthorizedSignatory = party.AuthorizedSignatory,
                                PartyTypeName = config.ConfigText,
                                PartyAddress = party.PartyAddress,
                                CorrespondenceAddress = party.CorrespondenceAddress,
                                BankName = party.BankName,
                                BranchName = party.BranchName,
                                PartyAcno = party.PartyAcno,
                                IFSCode = party.IFSCode,
                                MobileNo = party.MobileNo,
                                EmailId = party.EmailId,
                                GSTNo = party.GSTNo,
                                PanNo = party.PanNo
                            });
                return list?.ToDataSourceResult(request);
            }
        }

        public DataSourceResult GetWorkcodeDataAsDataSource(DataSourceRequest request, SearchParameterVM model)
        {
            using (var dbcontext = new NoidaPMSEntities())
            {
                var list = (from wc in dbcontext.WorkCodes
                            join dt in dbcontext.DepartmentMasters on wc.DepartmentId equals dt.DepartmentId
                            join dz in dbcontext.DivisionMasters on wc.WorkDepartmentId equals dz.DivisionId
                            //from cf in dbcontext.Configurations.Where(c => c.ConfigurationId == wc.WorkCodeTypeId).DefaultIfEmpty()
                            from cl in dbcontext.COALedgerDetails.Where(c => c.LedgerId == wc.LedgerId).DefaultIfEmpty()
                            let bt = dbcontext.BudgetTypeMasters.FirstOrDefault(b => b.BudgetTypeId == wc.WorkCodeTypeId)
                            where wc.IsActive == true && wc.WorkType != "DEDUCTION"
                            && (model.WorkCodeId == null || wc.WorkId == model.WorkCodeId)
                            && (model.WorkCode == null || wc.WorkCodeId == model.WorkCode)
                            && (model.DepartmentId == null || wc.DepartmentId == model.DepartmentId)
                            && (model.DivisionId == null || wc.WorkDepartmentId == model.DivisionId)
                            && (model.WorkCodeTypeId == null || wc.WorkCodeTypeId == model.WorkCodeTypeId)
                            select new WorkCodeViewModel
                            {
                                WorkId = wc.WorkId,
                                WorkCodeId = wc.WorkCodeId,
                                WorkCodeDescription = wc.WorkCodeDescription,
                                WorkAccountCode = wc.WorkAccountCode,
                                DepartmentId = wc.DepartmentId,
                                Department = dt.DepartmentName,
                                DivisionId = wc.WorkDepartmentId,
                                Division = dz.DivisionName,
                                LedgerId = wc.LedgerId,
                                LedgerName = cl.LedgerName,
                                LegacyAccountCode = wc.LegacyAccountCode,
                                WorkCodeTypeId = wc.WorkCodeTypeId,
                                WorkCodeType = bt.BudgetTypeName,
                                WorkType = wc.WorkType,
                                IsActive = wc.IsActive
                            });
                return list?.ToDataSourceResult(request);
            }
        }

        public DataSourceResult GetWorkcodeTypeAsDataSource(DataSourceRequest request, SearchParameterVM model)
        {
            using (var dbcontext = new NoidaPMSEntities())
            {
                var list = (from config in dbcontext.ConfigurationMasters
                            where config.ConfigRefType.ToUpper() == "PROJECTTYPE"
                            select new DropDownViewModel
                            {
                                Id = config.ConfigId,
                                Text = config.ConfigValue,
                                Value = config.ConfigId.ToString(),
                                ActionType = config.ConfigRefType,
                                FilterType = config.ConfigRefType
                            });
                return list?.ToDataSourceResult(request);
            }
        }

        public ActionResponseViewModel SaveAdminApprovalRight(List<AdminApprovalRightVM> list)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var _response = new ActionResponseViewModel();
                if (list != null && list.Count > 0)
                {
                    foreach (var model in list)
                    {
                        var _ExAdmin = dbContext.AdminApprovalRights.FirstOrDefault(x => x.Id == model.Id);
                        if (_ExAdmin != null)
                        {
                            _ExAdmin.TypeId = model.TypeId;
                            _ExAdmin.OrderType = model.OrderType;
                            _ExAdmin.Designation = model.Designation;
                            _ExAdmin.MinimumLimit = model.MinimumLimit;
                            _ExAdmin.MaximumLimit = model.MaximumLimit;
                            _ExAdmin.Description = model.Description;
                            _ExAdmin.FinancialYear = model.FinancialYear;
                            _ExAdmin.ReferenceLetterNo = model.ReferenceLetterNo;
                        }
                        else
                        {
                            var _admin = new AdminApprovalRight
                            {
                                TypeId = model.TypeId,
                                OrderType = model.OrderType,
                                Designation = model.Designation,
                                MinimumLimit = model.MinimumLimit,
                                MaximumLimit = model.MaximumLimit,
                                Description = model.Description,
                                FinancialYear = model.FinancialYear,
                                ReferenceLetterNo = model.ReferenceLetterNo
                            };
                            dbContext.AdminApprovalRights.Add(_admin);
                        }
                        dbContext.SaveChanges();
                    }
                    _response.Message = "SUCCESS";
                }
                else
                {
                    _response.Message = "NOTEXIST";
                }
                return _response;
            }
        }

        public PartyInfoViewModel SavePartyInfoDetail(PartyInfoViewModel model)
        {
            using (var dbcontext = new NoidaPMSEntities())
            {
                if(model.PartyId > 0)
                {
                    model = SavePartyMasterDetail(model);
                }
                var _ExParty = dbcontext.PartyInfoMasters.FirstOrDefault(x => x.PartyId == model.PartyId);
                if(_ExParty != null)
                {
                    _ExParty.PartyName = model.PartyName;
                    _ExParty.PartyTypeId = model.PartyTypeId;
                    _ExParty.PartyEntityId = model.PartyEntityId;
                    _ExParty.PhoneNo = model.PhoneNo;
                    _ExParty.MobileNo = model.MobileNo;
                    _ExParty.Email = model.Email;
                    _ExParty.PermanentAddress = model.PermanentAddress;
                    _ExParty.CorrespondAddress = model.CorrespondAddress;
                    _ExParty.PAN = model.PAN;
                    _ExParty.GSTNo = model.GSTNo;
                    _ExParty.TinTanNo = model.TinTanNo;
                    _ExParty.ServiceTaxNo = model.ServiceTaxNo;
                    _ExParty.FaxNumber = model.FaxNumber;
                    _ExParty.AccountNo = model.AccountNo;
                    _ExParty.IFSC = model.IFSC;
                    _ExParty.BankId = model.BankId;
                    _ExParty.BankName = model.BankName;
                    _ExParty.BranchId = model.BranchId;
                    _ExParty.BranchAddress = model.BranchAddress;
                    _ExParty.LedgerId = model.LedgerId;
                    _ExParty.AuthorizedSignatory = model.AuthorizedSignatory;
                    _ExParty.AnnualIncome = model.AnnualIncome;
                    _ExParty.YearlyTurnover = model.YearlyTurnover;
                    //_ExParty.IsActive = model.IsActive;
                    _ExParty.StatusId = model.StatusId;
                    _ExParty.DateOfBirth = model.DateOfBirth;
                    _ExParty.GenderTypeId = model.GenderTypeId;
                    _ExParty.FatherName = model.FatherName;
                    _ExParty.MotherName = model.MotherName;
                    _ExParty.MaritalStatusId = model.MaritalStatusId;
                    _ExParty.AadharNo = model.AadharNo;
                    _ExParty.IsBeneficiary = model.IsBeneficiary;
                    _ExParty.BeneficiaryName = model.BeneficiaryName;
                    _ExParty.BeneficiaryMobileNo = model.BeneficiaryMobileNo;
                    _ExParty.BeneficiaryEmail = model.BeneficiaryEmail;
                    _ExParty.BeneficiaryAddress = model.BeneficiaryAddress;
                    _ExParty.BeneficiaryPAN = model.BeneficiaryPAN;
                    _ExParty.BeneficiaryGSTNo = model.BeneficiaryGSTNo;
                    _ExParty.BeneficiaryAccountNo = model.BeneficiaryAccountNo;
                    _ExParty.BeneficiaryIFSC = model.BeneficiaryIFSC;
                    _ExParty.BeneficiaryBank = model.BeneficiaryBank;
                    _ExParty.BeneficiaryBankBranch = model.BeneficiaryBankBranch;

                    dbcontext.SaveChanges();
                    model.Message = "SUCCESS";
                }
                else
                {
                    model = SavePartyMasterDetail(model);
                    var _party = new PartyInfoMaster
                    {
                        //PartyId = model.PartyId,
                        PartyName = model.PartyName,
                        //PartyCode = model.PartyCode,
                        PartyTypeId = model.PartyTypeId,
                        PartyEntityId = model.PartyEntityId,
                        PhoneNo = model.PhoneNo,
                        MobileNo = model.MobileNo,
                        Email = model.Email,
                        PermanentAddress = model.PermanentAddress,
                        CorrespondAddress = model.CorrespondAddress,
                        PAN = model.PAN,
                        GSTNo = model.GSTNo,
                        TinTanNo = model.TinTanNo,
                        ServiceTaxNo = model.ServiceTaxNo,
                        FaxNumber = model.FaxNumber,
                        AccountNo = model.AccountNo,
                        IFSC = model.IFSC,
                        BankId = model.BankId,
                        BankName = model.BankName,
                        BranchId = model.BranchId,
                        BranchAddress = model.BranchAddress,
                        LedgerId = model.LedgerId,
                        AuthorizedSignatory = model.AuthorizedSignatory,
                        AnnualIncome = model.AnnualIncome,
                        YearlyTurnover = model.YearlyTurnover,
                        IsActive = model.IsActive,
                        StatusId = model.StatusId,
                        DateOfBirth = model.DateOfBirth,
                        GenderTypeId = model.GenderTypeId,
                        FatherName = model.FatherName,
                        MotherName = model.MotherName,
                        MaritalStatusId = model.MaritalStatusId,
                        AadharNo = model.AadharNo,
                        IsBeneficiary = model.IsBeneficiary,
                        BeneficiaryName = model.BeneficiaryName,
                        BeneficiaryMobileNo = model.BeneficiaryMobileNo,
                        BeneficiaryEmail = model.BeneficiaryEmail,
                        BeneficiaryAddress = model.BeneficiaryAddress,
                        BeneficiaryPAN = model.BeneficiaryPAN,
                        BeneficiaryGSTNo = model.BeneficiaryGSTNo,
                        BeneficiaryAccountNo = model.BeneficiaryAccountNo,
                        BeneficiaryIFSC = model.BeneficiaryIFSC,
                        BeneficiaryBank = model.BeneficiaryBank,
                        BeneficiaryBankBranch = model.BeneficiaryBankBranch,
                        //CreatedBy = _userInfo.UserRefId,
                        CreatedOn = DateTime.Now
                    };
                    dbcontext.PartyInfoMasters.Add(_party);
                    dbcontext.SaveChanges();
                    model.PartyId = _party.PartyId;
                    model.PartyCode = dbcontext.PartyInfoMasters.FirstOrDefault(x => x.PartyId == _party.PartyId).PartyCode;
                    model.Message = "SUCCESS";
                }
                
                return model;
            }
        }

        private PartyInfoViewModel SavePartyMasterDetail(PartyInfoViewModel model)
        {
            using (var dbcontext = new NoidaPMSEntities())
            {
                var _ExParty = dbcontext.PartyMasters.FirstOrDefault(x => x.PartyId == model.PartyId);
                if (_ExParty != null)
                {
                    _ExParty.PartyName = model.PartyName;
                    _ExParty.PartyTypeId = model.PartyTypeId;
                    _ExParty.EntityTypeId = model.PartyEntityId;
                    _ExParty.PhoneNo = model.PhoneNo;
                    _ExParty.MobileNo = model.MobileNo;
                    _ExParty.EmailId = model.Email;
                    _ExParty.PartyAddress = model.PermanentAddress;
                    _ExParty.CorrespondenceAddress = model.CorrespondAddress;
                    _ExParty.PanNo = model.PAN;
                    _ExParty.GSTNo = model.GSTNo;
                    _ExParty.TinTanNo = model.TinTanNo;
                    _ExParty.ServiceTaxNo = model.ServiceTaxNo;
                    _ExParty.FaxNumber = model.FaxNumber;
                    _ExParty.BeneficiaryAccountNo = model.AccountNo;
                    _ExParty.IFSCode = model.IFSC;
                    _ExParty.BankId = model.BankId;
                    _ExParty.BankName = model.BankName;
                    _ExParty.BranchId = model.BranchId;
                    _ExParty.BranchName = model.BranchAddress;
                    _ExParty.LedgerId = model.LedgerId;
                    _ExParty.AuthorizedSignatory = model.AuthorizedSignatory;
                    _ExParty.AnnualIncome = model.AnnualIncome;
                    _ExParty.YearlyTurnover = model.YearlyTurnover;
                    //_ExParty.IsActive = model.IsActive;
                    //_ExParty.StatusId = model.StatusId;
                    _ExParty.DateofBirth = model.DateOfBirth;
                    _ExParty.Gender = model.GenderTypeId;
                    _ExParty.FatherName = model.FatherName;
                    _ExParty.MotherName = model.MotherName;
                    _ExParty.MaritalStatus = model.MaritalStatusId;
                    _ExParty.AadhaarNumber = model.AadharNo;
                    _ExParty.IsBeneficiary = model.IsBeneficiary;
                    _ExParty.BeneficiaryName = model.BeneficiaryName;
                    _ExParty.BeneficiaryMobileNo = model.BeneficiaryMobileNo;
                    _ExParty.BeneficiaryEmail = model.BeneficiaryEmail;
                    _ExParty.BeneficiaryAddress = model.BeneficiaryAddress;
                    _ExParty.BeneficiaryPAN = model.BeneficiaryPAN;
                    _ExParty.BeneficiaryGSTNo = model.BeneficiaryGSTNo;
                    _ExParty.BeneficiaryAccountNo = model.BeneficiaryAccountNo;
                    _ExParty.BeneficiaryIFSC = model.BeneficiaryIFSC;
                    _ExParty.BeneficiaryBank = model.BeneficiaryBank;
                    _ExParty.BeneficiaryBankBranch = model.BeneficiaryBankBranch;
                    _ExParty.ModifiedOn = DateTime.Now;
                    dbcontext.SaveChanges();
                    model.Message = "SUCCESS";
                }
                else
                {
                    var _party = new PartyMaster
                    {
                        PartyName = model.PartyName,
                        PartyTypeId = model.PartyTypeId,
                        EntityTypeId = model.PartyEntityId,
                        PhoneNo = model.PhoneNo,
                        MobileNo = model.MobileNo,
                        EmailId = model.Email,
                        PartyAddress = model.PermanentAddress,
                        CorrespondenceAddress = model.CorrespondAddress,
                        PanNo = model.PAN,
                        GSTNo = model.GSTNo,
                        TinTanNo = model.TinTanNo,
                        ServiceTaxNo = model.ServiceTaxNo,
                        FaxNumber = model.FaxNumber,
                        AadhaarNumber = model.AccountNo,
                        IFSCode = model.IFSC,
                        BankId = model.BankId,
                        BankName = model.BankName,
                        BranchId = model.BranchId,
                        BranchName = model.BranchAddress,
                        LedgerId = model.LedgerId,
                        AuthorizedSignatory = model.AuthorizedSignatory,
                        AnnualIncome = model.AnnualIncome,
                        YearlyTurnover = model.YearlyTurnover,
                        IsActive = true,
                        DateofBirth = model.DateOfBirth,
                        Gender = model.GenderTypeId,
                        FatherName = model.FatherName,
                        MotherName = model.MotherName,
                        MaritalStatus = model.MaritalStatusId,
                        //AadharNo = model.AadharNo,
                        IsBeneficiary = model.IsBeneficiary,
                        BeneficiaryName = model.BeneficiaryName,
                        BeneficiaryMobileNo = model.BeneficiaryMobileNo,
                        BeneficiaryEmail = model.BeneficiaryEmail,
                        BeneficiaryAddress = model.BeneficiaryAddress,
                        BeneficiaryPAN = model.BeneficiaryPAN,
                        BeneficiaryGSTNo = model.BeneficiaryGSTNo,
                        BeneficiaryAccountNo = model.BeneficiaryAccountNo,
                        BeneficiaryIFSC = model.BeneficiaryIFSC,
                        BeneficiaryBank = model.BeneficiaryBank,
                        BeneficiaryBankBranch = model.BeneficiaryBankBranch,
                        //CreatedBy = _userInfo.UserRefId,
                        CreatedOn = DateTime.Now
                    };
                    dbcontext.PartyMasters.Add(_party);
                    dbcontext.SaveChanges();
                    model.PartyId = _party.PartyId;
                    model.PartyCode = dbcontext.PartyMasters.FirstOrDefault(x => x.PartyId == _party.PartyId).PartyCode;
                    model.Message = "SUCCESS";
                }

                return model;
            }
        }

        public USP_UserInformationVM SaveUserInfoDetail(USP_UserInformationVM model)
        {
            using (var dbcontext = new NoidaPMSEntities())
            {
                var _encryptedPassword = PMSUtility.ConvertToMD5Hash(model.NewPassward);
                var _user = dbcontext.USP_UserInformation(model.UserRefId, model.UserName, _encryptedPassword, model.MobileNo, model.Email, 1).FirstOrDefault();
                var userInfo = MapperService.AutoMapperGenericsHelper<USP_UserInformation_Result, USP_UserInformationVM>.ConvertToSingleViewEntity(_user);
                //to do
                _log.Info("[" + _UserInfo.UserName + "]" + _UserInfo.FullName + ", PASSWORD INFO: " + JsonConvert.SerializeObject(model));
                return userInfo;
            }
        }
    }
}
