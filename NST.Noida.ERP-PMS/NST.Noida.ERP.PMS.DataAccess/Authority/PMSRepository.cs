using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Kendo.Mvc.UI;
using Kendo.Mvc.Extensions;
using NST.Noida.ERP.PMS.Entities;
using NST.Noida.ERP.PMS.Models.BusinessModels;
using NST.Noida.ERP.PMS.Common.Constants;
using NST.Noida.ERP.PMS.Models.Common;
using NST.Noida.ERP.PMS.Common;
using System.Web;
using NST.Noida.ERP.PMS.Models.AdminModel;
using NST.Noida.ERP.PMS.Models;
using System.Configuration;
using System.IO;
using Newtonsoft.Json;
using log4net;

namespace NST.Noida.ERP.PMS.DataAccess
{
    public class PMSRepository : IPMSRepository
    {
        //private CurrentUserDetail _UserInfo = new CurrentUserDetail();
        private SessionUserInfoModel _UserInfo = new SessionUserInfoModel();
        private List<int> DepartmentList = new List<int>();
        private List<int> DivisionList = new List<int>();
        string _docRefPath = ConfigurationManager.AppSettings["UploadedProjectFilesPath"];
        //Log
        private static readonly ILog _log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public PMSRepository()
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
                                DivisionList = dbContext.DivisionMasters.Select(d => d.DivisionId).ToList();
                                DepartmentList = dbContext.DivisionMasters.Select(d => d.DepartmentId.Value).ToList();
                            }
                            else
                            {
                                DivisionList = dbContext.VUUserDepartmentDetails.Where(d => d.UserRefId == _UserInfo.UserID).Select(d => d.DivisionId).ToList();
                                DepartmentList = dbContext.VUUserDepartmentDetails.Where(d => d.UserRefId == _UserInfo.UserID).Select(d => d.DepartmentId.Value).ToList();
                            }
                        }
                    }
                }
            }
        }

        public void SavePMSActivityInfoData(string actionType, string actionName, string controller, string method, string description, int? refId, string refNo, string jsonContent)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var _activity = new PMSActivityInfo
                {
                    ActionType = actionType,
                    ActionName = actionName,
                    ControllerName = controller,
                    MethodName = method,
                    ActionDate = DateTime.Now,
                    Description = description,
                    ReferenceId = refId,
                    ReferenceNo = refNo,
                    LoginUserId = _UserInfo.UserID,
                    LoginUser = _UserInfo.FirstName + " " + (string.IsNullOrEmpty(_UserInfo.MiddleName) ? _UserInfo.LastName : (_UserInfo.MiddleName + " " + _UserInfo.LastName)),
                    UserName = _UserInfo.UserName,
                    JSONContent = jsonContent,
                };

                dbContext.PMSActivityInfoes.Add(_activity);
                dbContext.SaveChanges();
            }
        }

        public void SavePMSActivityInfo(PMSActivityInfo model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var _activity = new PMSActivityInfo
                {
                    ActionType = model.ActionType,
                    ActionName = model.ActionName,
                    ControllerName = model.ControllerName,
                    MethodName = model.MethodName,
                    ActionDate = DateTime.Now,
                    Description = model.Description,
                    ReferenceId = model.ReferenceId,
                    ReferenceNo = model.ReferenceNo,
                    LoginUserId = _UserInfo.UserID,
                    LoginUser = model.LoginUser,
                    UserName = _UserInfo.UserName,
                    JSONContent = model.JSONContent
                };

                dbContext.PMSActivityInfoes.Add(_activity);
                dbContext.SaveChanges();
            }
        }

        public DocumentNomenclatureVM GetDocumentNomenclatureInfoByModule(string moduleName)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var _FY = dbContext.FinancialYears.FirstOrDefault(x => x.IsCurrentFinancialYear == true);
                var _document = new DocumentNomenclatureVM();
                if (!string.IsNullOrEmpty(moduleName))
                {
                    var data = dbContext.DocumentNomenclatures.FirstOrDefault(d => d.ModuleName == moduleName && d.FinancialYear.Trim() == _FY.FYYearCode.Trim());
                    _document = MapperService.AutoMapperGenericsHelper<DocumentNomenclature, DocumentNomenclatureVM>.ConvertToSingleViewEntity(data);
                    if (_document != null)
                    {
                        if ((_document.CurrentNo) == _document.EndingNo)
                        {
                            _document.Message = "Not Available";
                            return _document;
                        }

                        if (_document != null)
                        {
                            var _documentNo = string.Empty;
                            if (!string.IsNullOrEmpty(data.Prefix))
                            {
                                _documentNo = data.Prefix;
                            }
                            var currentNo = data.CurrentNo.ToString();
                            if (!data.IsNumeric)
                            {
                                if (data.CharacterFill != null)
                                {
                                    currentNo = currentNo.PadLeft(data.BodyLength, Convert.ToChar(data.CharacterFill));
                                }
                            }
                            _documentNo += currentNo;
                            if (!string.IsNullOrEmpty(data.Suffix))
                            {
                                _documentNo += data.Suffix;
                            }
                            _document.DocumentNo = _documentNo;
                            _document.Message = "SUCCESS";

                            data.CurrentNo++;
                            dbContext.SaveChanges();
                        }
                        else
                        {
                            _document.Message = "Not Exist"; // no data found
                        }
                    }
                }
                else
                {
                    _document.DocumentNo = "Invalid Module Name";
                }
                return _document;
            }
        }

        public NomenclatureInfoVM GetNomenclatureInfoByModule(string moduleName)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var _FY = dbContext.FinancialYears.FirstOrDefault(x => x.IsCurrentFinancialYear == true);
                var _document = new NomenclatureInfoVM();
                if (!string.IsNullOrEmpty(moduleName))
                {
                    var data = dbContext.NomenclatureInfoes.FirstOrDefault(d => d.ModuleName.ToUpper() == moduleName.ToUpper() && d.FinancialYear.Trim() == _FY.FYYearCode.Trim());
                    _document = MapperService.AutoMapperGenericsHelper<NomenclatureInfo, NomenclatureInfoVM>.ConvertToSingleViewEntity(data);
                    if (_document != null)
                    {
                        if ((_document.CurrentNo) == _document.EndingNo)
                        {
                            _document.Message = "Not Available";
                            return _document;
                        }

                        if (_document != null)
                        {
                            var _documentNo = string.Empty;
                            if (!string.IsNullOrEmpty(data.Prefix))
                            {
                                _documentNo = data.Prefix;
                            }
                            var currentNo = data.CurrentNo.ToString();
                            if (!data.IsNumeric)
                            {
                                if (data.CharacterFill != null)
                                {
                                    currentNo = currentNo.PadLeft(data.BodyLength, Convert.ToChar(data.CharacterFill));
                                }
                            }
                            _documentNo += currentNo;
                            if (!string.IsNullOrEmpty(data.Suffix))
                            {
                                _documentNo += data.Suffix;
                            }
                            _document.DocumentNo = _documentNo;
                            _document.Message = "SUCCESS";

                            data.CurrentNo++;
                            dbContext.SaveChanges();
                        }
                        else
                        {
                            _document.Message = "Not Exist"; // no data found
                        }
                    }
                }
                else
                {
                    _document.DocumentNo = "Invalid Module Name";
                }
                return _document;
            }
        }

        public void UploadProjectDocument(string folderName, string projectId, string fileName, System.Web.HttpPostedFileBase docfile)
        {
            if (docfile != null && docfile.ContentLength > 0)
            {
                if (!Directory.Exists(System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["UploadedProjectFilesPath"] + "/" + folderName)))
                {
                    Directory.CreateDirectory(System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["UploadedProjectFilesPath"] + "/" + folderName));
                }
                if (!Directory.Exists(System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["UploadedProjectFilesPath"] + "/" + folderName + "/" + projectId)))
                {
                    Directory.CreateDirectory(System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["UploadedProjectFilesPath"] + "/" + folderName + "/" + projectId));
                }
                else
                {
                    var dirpath = System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["UploadedProjectFilesPath"] + "/" + folderName + "/" + projectId);
                    string[] fils = Directory.GetFiles(dirpath);
                    if (fils != null && fils.Count() > 0)
                    {
                        foreach (var fl in fils)
                        {
                            File.Delete(fl);
                        }
                    }
                }

                string extension = Path.GetExtension(docfile.FileName);
                var fileSavePath = System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["UploadedProjectFilesPath"] + "/" + folderName + "/" + projectId + "/" + fileName + extension);
                docfile.SaveAs(fileSavePath);
            }
        }

        public void UploadInvoiceDocument(string bondType, string projectNo, string invoiceNo, string fileName, System.Web.HttpPostedFileBase docfile)
        {
            if (docfile != null && docfile.ContentLength > 0)
            {
                if (!Directory.Exists(System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["UploadedProjectFilesPath"] + "/" + bondType)))
                {
                    Directory.CreateDirectory(System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["UploadedProjectFilesPath"] + "/" + bondType));
                }
                if (!Directory.Exists(System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["UploadedProjectFilesPath"] + "/" + bondType + "/" + projectNo)))
                {
                    Directory.CreateDirectory(System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["UploadedProjectFilesPath"] + "/" + bondType + "/" + projectNo));
                }
                if (!Directory.Exists(System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["UploadedProjectFilesPath"] + "/" + bondType + "/" + projectNo + "/" + invoiceNo)))
                {
                    Directory.CreateDirectory(System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["UploadedProjectFilesPath"] + "/" + bondType + "/" + projectNo + "/" + invoiceNo));
                }
                else
                {
                    var dirpath = System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["UploadedProjectFilesPath"] + "/" + bondType + "/" + projectNo + "/" + invoiceNo);

                    string[] fils = Directory.GetFiles(dirpath);
                    if (fils != null && fils.Count() > 0)
                    {
                        foreach (var fl in fils)
                        {
                            string[] fltype = fl.Split('.');
                            if (fltype[0] == fileName)
                            {
                                File.Delete(fl);
                            }
                        }
                    }
                }

                string extension = Path.GetExtension(docfile.FileName);
                var fileSavePath = System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["UploadedProjectFilesPath"] + "/" + bondType + "/" + projectNo + "/" + invoiceNo + "/" + fileName + extension);
                docfile.SaveAs(fileSavePath);
            }
        }

        public DataSourceResult GetApproverListAsDataSource(DataSourceRequest request, DropDownViewModel model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var _ApproverList = dbContext.USP_ApproverList(_UserInfo.UserID, null, null, 107).ToList();
                //var approverList = MapperService.AutoMapperGenericsHelper<USP_ApproverList_Result, USP_ApproverListVM>.ConvertToListViewEntity(_ApproverList);
                var _approver = (from usr in _ApproverList
                                 select new DropDownViewModel
                                 {
                                     Id = usr.UserRefId,
                                     RefId = model.RefId,
                                     Text = usr.UserName,
                                     Value = usr.UserName,
                                     RefName = usr.EmployeeName,
                                     NameAndCode = usr.EmployeeName
                                 }).ToList();
                return _approver?.ToDataSourceResult(request);
            }
        }

        public DataSourceResult GetContractorListAsDataSource(DataSourceRequest request, VendorViewModel model)
        {
            using (var dbcontext = new NoidaPMSEntities())
            {
                var PartyMasterVM = (from party in dbcontext.PartyMasters
                                     let config = dbcontext.FMSConfigurations.FirstOrDefault(x => x.ConfigId == party.PartyTypeId && x.ConfigType.ToUpper() == "PARTY_TYPE")
                                     where model.PartyTypeId == null || party.PartyTypeId == model.PartyTypeId
                                     && (model.PartyId == null || party.PartyId == model.PartyId)
                                     && (model.PartyCode == null || party.PartyCode == model.PartyCode)
                                     && (model.MobileNo == null || party.MobileNo == model.MobileNo)
                                     && (model.PanNo == null || party.PanNo == model.PanNo)
                                     && (model.PartyAccountNo == null || party.PartyAcno == model.PartyAccountNo)
                                     select new PartyInfoViewModel
                                     {
                                         PartyName = party.PartyName,
                                         PartyId = party.PartyId,
                                         PartyCode = party.PartyCode,
                                         AuthorizedSignatory = party.AuthorizedSignatory,
                                         PartyType = config.ConfigValue,
                                         PermanentAddress = party.PartyAddress,
                                         CorrespondAddress = party.CorrespondenceAddress,
                                         BankName = party.BankName,
                                         BranchAddress = party.BranchName,
                                         AccountNo = party.PartyAcno,
                                         IFSC = party.IFSCode,
                                         MobileNo = party.MobileNo,
                                         Email = party.EmailId,
                                         GSTNo = party.GSTNo,
                                         PAN = party.PanNo,
                                         IsBeneficiary = party.IsBeneficiary,
                                         BeneficiaryName = party.BeneficiaryName,
                                         BeneficiaryMobileNo = party.BeneficiaryMobileNo,
                                         BeneficiaryPAN = party.BeneficiaryPAN,
                                         BeneficiaryBank = party.BeneficiaryBank,
                                         BeneficiaryBankBranch = party.BeneficiaryBankBranch,
                                         BeneficiaryIFSC = party.BeneficiaryIFSC,
                                         BeneficiaryAccountNo = party.BeneficiaryAccountNo,
                                         BeneficiaryAddress = party.BeneficiaryAddress,
                                         BeneficiaryEmail = party.BeneficiaryEmail,
                                         BeneficiaryGSTNo = party.BeneficiaryGSTNo,
                                         CreatedBy = party.CreatedBy,
                                         CreatedOn = party.CreatedOn,
                                         ModifiedBy = party.ModifiedBy,
                                         ModifiedOn = party.ModifiedOn,
                                         UserRefId = _UserInfo.UserID,
                                         PartyNameWithCode = party.PartyName + " [" + party.PartyCode + "]"
                                     });
                return PartyMasterVM.ToDataSourceResult(request);
            }
        }

        public DataSourceResult GetDepartmentListAsDataSource(DataSourceRequest request, DropDownViewModel model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                //var department = dbContext.DepartmentMasters.ToList();
                //var list = MapperService.AutoMapperGenericsHelper<DepartmentMaster, DepartmentMasterVM>.ConvertToListViewEntity(department);
                var list = (from dept in dbContext.DepartmentMasters
                            where dept.IsActive == true && DepartmentList.Contains(dept.DepartmentId)
                            && (model.RefId == null || dept.DepartmentId == model.RefId)
                            select new DropDownViewModel
                            {
                                Id = dept.DepartmentId,
                                RefId = dept.DepartmentId,
                                Text = dept.DepartmentName,
                                Value = dept.DepartmentId.ToString()
                            });
                return list?.ToDataSourceResult(request);
            }
        }

        public DataSourceResult GetDivisionListAsDataSource(DataSourceRequest request, DropDownViewModel model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var List = (from dvzn in dbContext.DivisionMasters
                            where dvzn.IsActive == true && DivisionList.Contains(dvzn.DivisionId)
                             && (model.RefId == null || dvzn.DepartmentId == model.RefId)
                             && (model.Id == null || dvzn.DivisionId == model.Id)
                            select new DropDownViewModel
                            {
                                Id = dvzn.DivisionId,
                                RefId = dvzn.DepartmentId,
                                Text = dvzn.DivisionName,
                                Value = dvzn.DivisionId.ToString(),
                                RefCode = dvzn.DivisionCode,
                                Prefix = dvzn.PrefixCode
                            });
                return List?.ToDataSourceResult(request);
            }
        }

        public DataSourceResult GetMasterDataConfigValueByTypeAsDataSource(DataSourceRequest request, DropDownViewModel model)
        {
            using (var dbcontext = new NoidaPMSEntities())
            {
                var list = (from config in dbcontext.PMSConfigurations
                            where model.FilterType == null || config.ConfigType.Trim().ToUpper() == model.FilterType.Trim().ToUpper()
                            && (model.Id == null || config.ConfigId == model.Id)
                            select new DropDownViewModel
                            {
                                Id = config.ConfigId,
                                Text = config.ConfigValue,
                                Value = config.ConfigId.ToString(),
                                RefId = config.ConfigRefId,
                                RefName = config.ConfigRefType,
                                ActionType = config.ConfigValue,
                                FilterType = config.ConfigType,
                                RefCode = config.ConfigCode
                            });
                return list?.ToDataSourceResult(request);
            }
        }

        public DataSourceResult GetProjectCategoriesAsDataSource(DataSourceRequest request, DropDownViewModel model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var list = (from config in dbContext.PMSConfigurations
                            where config.ConfigType.ToUpper() == "CATEGORY"
                            select new DropDownViewModel
                            {
                                Id = config.ConfigId,
                                Text = config.ConfigValue,
                                Value = config.ConfigId.ToString()
                            });
                return list?.ToDataSourceResult(request);
            }
        }

        public DataSourceResult GetProjectListAsDataSource(DataSourceRequest request, ProjectViewModel model)
        {
            try
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    var allProject = (from pi in dbContext.ProjectInfoes
                                      join wc in dbContext.WorkCodes on pi.WorkCodeId equals wc.WorkId
                                      join dv in dbContext.DivisionMasters on pi.CircleCodeUID equals dv.DivisionId
                                      join dp in dbContext.DepartmentMasters on pi.pro_Category equals dp.DepartmentId
                                      join vwProjSector in dbContext.Sector_deatil_withprojectid on pi.pro_ProjectId equals vwProjSector.pro_projectid
                                      //from cb in dbContext.pro_Tran_Project.Where(p=>p.TranPro_pro_ProjectId==pi.pro_ProjectId).DefaultIfEmpty()
                                      from pt in dbContext.PMSConfigurations.Where(r => r.ConfigId == pi.pro_Type).DefaultIfEmpty()
                                      where (model.DivisionId == null || pi.CircleCodeUID == model.DivisionId)
                                        && (model.WorkCodeId == 0 || pi.WorkCodeId == model.WorkCodeId)
                                        && (model.pro_Type == null || pi.pro_Type == model.pro_Type)
                                        && (model.pro_FinancialYear == null || pi.pro_FinancialYear == model.pro_FinancialYear)
                                      select new ProjectInfoVM
                                      {
                                          pro_ProjectId = pi.pro_ProjectId,
                                          pro_ParentProjectId = pi.pro_ParentProjectId,
                                          pro_Name = pi.pro_Name,
                                          pro_StartDate = pi.pro_StartDate,
                                          pro_EndDate = pi.pro_EndDate,
                                          pro_StackholderName = dbContext.PMSConfigurations.FirstOrDefault(con => con.ConfigId == pi.ProjectDriven).ConfigValue,
                                          pro_ContractorCode = pi.pro_ContractorCode,
                                          pro_ContractorName = (from c in dbContext.PartyMasters join trns in dbContext.pro_Tran_Project on c.PartyId equals trns.TranPro_con_ContractorId where trns.TranPro_pro_ProjectId == pi.pro_ProjectId select c.PartyName).FirstOrDefault(), //dbContext.Contractors.FirstOrDefault(con => con.con_ContractorId == pi.pro_ContractorCode).con_Name,
                                          Is_Draft = pi.Is_Draft,
                                          mileStoneExists = (dbContext.ProjectMileStones.FirstOrDefault(con => con.mil_pro_ProjectId == pi.pro_ProjectId) == null) ? 0 : 1,
                                          pro_status = pi.pro_status,
                                          pro_Status_Name = pi.pro_status == PMSConstant.STATUS_ACTIVE_ID ? PMSConstant.STATUS_ACTIVE : (pi.pro_status == PMSConstant.STATUS_MONITORED_ID ? PMSConstant.STATUS_MONITORED : ((pi.pro_status == PMSConstant.STATUS_CLOSED_ID && pi.ApprovedFlag != null) ? PMSConstant.STATUS_CLOSED : (pi.pro_status == PMSConstant.STATUS_TENDER_PROCESS_ID ? PMSConstant.STATUS_TENDER_PROCESS : PMSConstant.STATUS_ACTIVE))),
                                          pro_IsActive = (dbContext.pro_ApprovedLogHistory.Where(x => x.pro_ProjectId == pi.pro_ProjectId && x.Status == PMSConstant.STATUS_APPROVED_ID).ToList().Count > 0) ? 1 : 0,
                                          is_Draft_Name = pi.Is_Draft == true ? PMSConstant.STATUS_DRAFT : (pi.ApprovedFlag == true ? "Approved" : (pi.ApprovedFlag == false ? "Rejected" : "Waiting for Approval")),
                                          ApprovedFlag = pi.ApprovedFlag,
                                          pro_AddedBy = pi.pro_AddedBy,
                                          ApprovedBy = pi.ApprovedBy,
                                          pro_Department = pi.EngineeringDepartment,
                                          Work_circle_name = vwProjSector.SectorName,
                                          dep_Name = pi.EngineeringDepartment > 0 ? dbContext.PMSConfigurations.Where(x => x.ConfigId == pi.EngineeringDepartment).Select(x => x.ConfigValue).FirstOrDefault() : string.Empty,
                                          IsVillage = pi.pro_Is_Village == true ? "Yes" : "No",
                                          WorkCircleName = dv.DivisionName,
                                          WorkCodeId = pi.WorkCodeId.Value,
                                          WorkCode = wc.WorkCodeId,
                                          pro_Type = pi.pro_Type,
                                          ProjectType = pt.ConfigValue
                                      });
                    //if (Type == 1)
                    //{
                    //    list = allProject.Where(a => (a.pro_Status_Name == StatusType.s_active || a.pro_Status_Name == StatusType.s_monitored) && a.is_Draft_Name != StatusType.Rejected).ToList();
                    //}
                    //else if (Type == 2)
                    //{
                    //    list = allProject.Where(a => a.pro_Status_Name == StatusType.s_closed && a.is_Draft_Name != StatusType.Rejected).ToList();
                    //}
                    //else if (Type == 3)
                    //{
                    //    list = allProject.Where(a => a.is_Draft_Name == StatusType.Rejected).ToList();
                    //}
                    //else
                    //{
                    //    list = allProject;
                    //}
                    //return list.ToDataSourceResult(request);
                    return allProject.ToDataSourceResult(request);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private List<OverviewStatusDetailVM> GetAllProjectOverviewStatusData(int projectId)
        {
            var overviewStatusDetailVM = new List<OverviewStatusDetailVM>();
            try
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    var list = (from osd in dbContext.OverviewStatusDetails
                                join prj in dbContext.ProjectInformations on osd.ProjectId equals prj.ProjectId
                                join mil in dbContext.ProjectMileStones on osd.ProjectId equals mil.mil_pro_ProjectId
                                join tsk in dbContext.ProjectTasks on osd.TaskId equals tsk.tas_Id
                                let cfgos = dbContext.PMSConfigurations.FirstOrDefault(c => c.ConfigId == osd.StatusId && c.ConfigType.ToUpper() == "OVERVIEW_STATUS")
                                where osd.ProjectId == projectId
                                select new OverviewStatusDetailVM
                                {
                                    Id = osd.Id,
                                    ProjectName = prj.ProjectName,
                                    Status = cfgos.ConfigValue,
                                    StatusId = osd.StatusId,
                                    Milestone = mil.mil_Name,
                                    MilestoneId = osd.MilestoneId,
                                    TaskId = osd.TaskId,
                                    TaskName = tsk.tas_Name,
                                    Description = osd.Description,
                                    ProjectId = osd.ProjectId,
                                    CreatedDate = osd.CreatedDate,
                                    ModifiedDate = osd.ModifiedDate,
                                    InspectedBy = osd.InspectedBy,
                                    InspectionDate = osd.InspectionDate,
                                    WorkCompletion = osd.WorkCompletion,
                                    //InspectedByName = insName.config_MasterDataValue,
                                    TotalBondAmount = prj.TotalBondAmount,// proj.BudgetAmount,
                                    DebitBondAmount = 0,
                                    CreditBondAmount = 0,// proj.PaidAmount
                                    ContractBondNo = prj.ContractBondNo
                                }).ToList();
                    overviewStatusDetailVM = list;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return overviewStatusDetailVM.OrderBy(x => x.CreatedDate).ToList();
        }
        public ProjectOverViewsVM GetProjectOverViewDetail(ProjectOverViewsVM model)
        {
            ProjectOverViewsVM projectOverviews = new ProjectOverViewsVM();
            var dataOverview = GetAllProjectOverviewStatusData(model.pro_ProjectId);
            DateTime? maxDate = null;
            int? statusId = 0;
            foreach (var status in dataOverview)
            {
                if (maxDate == null)
                {
                    maxDate = status.CreatedDate;
                    statusId = status.StatusId;
                }
                else
                {
                    if (maxDate < status.CreatedDate)
                    {
                        maxDate = status.CreatedDate;
                        statusId = status.StatusId;
                    }
                }
                if (status.ModifiedDate != null)
                    if (maxDate < status.ModifiedDate)
                    {
                        maxDate = status.ModifiedDate;
                        statusId = status.StatusId;
                    }
            }

            var imageOverviewData = dataOverview.Where(x => x.StatusId == statusId).FirstOrDefault();
            try
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    var masterDataConfig = dbContext.PMSConfigurations.ToList();
                    var departmentmaster = dbContext.DepartmentMasters.ToList();
                    var workCircleMaster = dbContext.DivisionMasters.ToList();
                    //var workCircleMaster = dbContext.WorkCircleMaster_PMS.ToList();
                    //generalAccessor = new GeneralAccessor();
                    //var allVillages = generalAccessor.GetAllVillages();
                    //var allsectors = generalAccessor.GetAllSectors();
                    var allVillages = dbContext.Villages.ToList();
                    var allsectors = dbContext.Sectors.ToList();
                    projectOverviews = (from x in dbContext.ProjectInfoes
                                        where x.pro_ProjectId == model.pro_ProjectId
                                        join y in dbContext.pro_Tran_Project on x.pro_ProjectId equals y.TranPro_pro_ProjectId into yleft
                                        from protran in yleft.DefaultIfEmpty()
                                        join z in dbContext.PartyMasters on protran.TranPro_con_ContractorId equals z.PartyId into zleft
                                        from con in zleft.DefaultIfEmpty()

                                        join master_config_dept in dbContext.PMSConfigurations on x.EngineeringDepartment equals master_config_dept.ConfigId into master_config_dept_project
                                        from master_config_dept_project_value in master_config_dept_project.DefaultIfEmpty()
                                        select new ProjectOverViewsVM
                                        {
                                            pro_ProjectId = x.pro_ProjectId,
                                            pro_Name = x.pro_Name,
                                            pro_StartDate = x.pro_StartDate,
                                            pro_EndDate = x.pro_EndDate,
                                            pro_Is_Village = x.pro_Is_Village,
                                            pro_EstimatedCost = x.pro_EstimatedCost,
                                            pro_Category = x.pro_Category,
                                            pro_Type = x.pro_Type,
                                            pro_Village_Sector_Id = x.pro_Village_Sector_Id,
                                            DepartmentId = x.pro_Department,
                                            WorkCircleId = x.EngineeringDepartment,
                                            WorkCircle = dbContext.DivisionMasters.Where(m => m.DivisionId == x.CircleCodeUID).Select(x => x.DivisionName).FirstOrDefault(),
                                            TranPro_CBNumber = protran.TranPro_CBNumber,
                                            TranPro_ContractorBondAmount = protran.TranPro_ContractorBondAmount,
                                            con_Name = con.PartyName,
                                            DepartmentName = master_config_dept_project_value.ConfigValue,
                                            TranPro_con_ContractorId = protran.TranPro_con_ContractorId,
                                        }).FirstOrDefault();

                    projectOverviews.pro_CategoryName = departmentmaster.Where(i => i.DepartmentId == projectOverviews.pro_Category).Select(i => i.DepartmentName).FirstOrDefault().ToString();

                    // Project Type remove from project details
                    projectOverviews.pro_TypeName = masterDataConfig.Where(i => i.ConfigId == projectOverviews.pro_Type).Select(i => i.ConfigValue).FirstOrDefault().ToString();
                    // Project Type remove from project details
                    if (projectOverviews.pro_Village_Sector_Id != null)
                    {
                        projectOverviews.pro_Village_SectorName = string.Empty;
                        var sectorList = projectOverviews.pro_Village_Sector_Id != null ? (projectOverviews.pro_Village_Sector_Id).Split(',').Select(int.Parse).ToList() : null;
                        if (sectorList != null)
                        {
                            foreach (var item in sectorList)
                            {
                                if (projectOverviews.pro_Is_Village == false)
                                {
                                    var sectorName = allsectors.Where(m => m.SectorId == item).FirstOrDefault().SectorName;

                                    if (string.IsNullOrEmpty(projectOverviews.pro_Village_SectorName)) { projectOverviews.pro_Village_SectorName = sectorName; }
                                    else
                                    {
                                        projectOverviews.pro_Village_SectorName = projectOverviews.pro_Village_SectorName + ", " + sectorName;
                                    }
                                }
                                else
                                {
                                    //var villageName = masterDataConfig.Where(i => i.config_Id == Convert.ToInt32(item)).Select(i => i.config_MasterDataValue).FirstOrDefault().ToString();
                                    var villageName = string.Empty;
                                    var IsExitsVillage = allVillages.Where(i => i.VillageId == Convert.ToInt32(item)).Select(i => i.VillageName).FirstOrDefault();

                                    if (IsExitsVillage != null)
                                    {
                                        villageName = IsExitsVillage;
                                    }
                                    //var villageName = allVillages.Where(i => i.VillageId == Convert.ToInt32(item)).Select(i => i.VillageName).ToList();//.FirstOrDefault().ToString(); 
                                    if (string.IsNullOrEmpty(projectOverviews.pro_Village_SectorName))

                                    {
                                        projectOverviews.pro_Village_SectorName = villageName;
                                    }
                                    else
                                    {
                                        projectOverviews.pro_Village_SectorName = projectOverviews.pro_Village_SectorName + ", " + villageName;
                                    }
                                }
                            }
                        }
                    }

                    if (imageOverviewData != null)
                    {
                        projectOverviews.config_MasterDataValue = "";// imageOverviewData.config_MasterDataValue;
                        projectOverviews.mil_Name = imageOverviewData.Milestone;
                        projectOverviews.ProDescription = imageOverviewData.Description;
                        projectOverviews.CreatedDate = imageOverviewData.CreatedDate;
                        projectOverviews.imageName = imageOverviewData.ImageName;
                        projectOverviews.InspectedDate = imageOverviewData.InspectionDate;
                    }
                    else
                    {
                        projectOverviews.InspectedDate = null;
                        projectOverviews.CreatedDate = null;
                    }

                }
                return projectOverviews;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSourceResult GetProjectStatusIdAsDataSource(DataSourceRequest request, DropDownViewModel model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var list = (from stat in dbContext.PMSConfigurations
                            where stat.ConfigType.ToUpper() == "PROJECT_STATUS"
                            select new DropDownViewModel
                            {
                                Id = stat.ConfigId,
                                Text = stat.ConfigValue,
                                Value = stat.ConfigId.ToString()
                            });
                return list?.ToDataSourceResult(request);
            }
        }

        public DataSourceResult GetProjectTypesAsDataSource(DataSourceRequest request, DropDownViewModel model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var list = (from config in dbContext.PMSConfigurations
                            where config.ConfigType.ToUpper() == "PROJECTTYPE"
                            && (model.Id == null || config.ConfigId == model.Id)
                            select new DropDownViewModel
                            {
                                Id = config.ConfigId,
                                Text = config.ConfigValue,
                                Value = config.ConfigId.ToString()
                            });
                return list?.ToDataSourceResult(request);
            }
        }

        public DataSourceResult GetSectorListAsDataSource(DataSourceRequest request, DropDownViewModel model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var list = (from sect in dbContext.Sectors
                            where sect.IsActive == true
                            select new DropDownViewModel
                            {
                                Id = sect.SectorId,
                                Text = sect.SectorName,
                                Value = sect.SectorId.ToString()
                            });
                return list?.ToDataSourceResult(request);
            }
        }

        public DataSourceResult GetVillageListAsDataSource(DataSourceRequest request, DropDownViewModel model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var list = (from vill in dbContext.Villages
                            where vill.IsActive == true
                            select new DropDownViewModel
                            {
                                Id = vill.VillageId,
                                Text = vill.VillageName,
                                Value = vill.VillageId.ToString()
                            });
                return list?.ToDataSourceResult(request);
            }
        }

        public DataSourceResult GetWorkCodeIdAsDataSource(DataSourceRequest request, DropDownViewModel model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var list = (from wc in dbContext.WorkCodes
                            let bzt = dbContext.VUWorkCodeBudgetBalances.FirstOrDefault(x => x.WorkCodeId == wc.WorkId)
                            where wc.IsActive == true && wc.WorkType != "DEDUCTION"
                            && (model.RefId == null || wc.WorkDepartmentId == model.RefId)
                            && (model.LedgerId == null || wc.LedgerId == model.LedgerId)
                            select new DropDownViewModel
                            {
                                Id = wc.WorkId,
                                Text = wc.WorkCodeId,
                                RefId = wc.WorkDepartmentId,
                                Value = wc.WorkId.ToString(),
                                RefName = wc.WorkCodeDescription,
                                ApprovedBudget = bzt != null ? bzt.ProposedBudget : 0,
                                RevisedBudget = bzt != null ? bzt.RevisedBudget : 0,
                                BudgetAmount = bzt != null ? bzt.RevisedBudget : 0,
                                BalanceAmount = bzt != null ? bzt.BudgetBalance : 0,
                                EstimatedBalance = bzt != null ? bzt.EstimatedBudgetBalance : 0
                            });
                return list?.ToDataSourceResult(request);
            }
        }

        public DataSourceResult GetProjectMilestoneListAsDataSource(DataSourceRequest request, ProjectMileStoneVM model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var list = (from mil in dbContext.ProjectMileStones
                            join prz in dbContext.ProjectInformations on mil.mil_pro_ProjectId equals prz.ProjectId
                            let ap1 = dbContext.VUApplicationUsers.FirstOrDefault(u1 => u1.UserRefId == mil.mil_InspectedBy)
                            let ap2 = dbContext.VUApplicationUsers.FirstOrDefault(u2 => u2.UserRefId == mil.ApprovedBy)
                            where (model.DivisionId == null || prz.DivisionId == model.DivisionId)
                            && (model.mil_pro_ProjectId == null || mil.mil_pro_ProjectId == model.mil_pro_ProjectId)
                            //&& mil.mil_IsActive == 1
                            select new ProjectMileStoneVM
                            {
                                mil_Id = mil.mil_Id,
                                mil_pro_ProjectId = mil.mil_pro_ProjectId,
                                mil_Name = mil.mil_Name,
                                mil_StartDate = mil.mil_StartDate,
                                mil_EndDate = mil.mil_EndDate,
                                mil_TotalWorkPercentage = mil.mil_TotalWorkPercentage,
                                mil_InspectedDate = mil.mil_InspectedDate,
                                mil_InspectedBy = mil.mil_InspectedBy,
                                mil_Remarks = mil.mil_Remarks,
                                mil_IsActive = mil.mil_IsActive,
                                mil_InspectedStatus = mil.mil_InspectedStatus,
                                Status_Id = mil.mil_InspectedStatus == null ? 0 : mil.mil_InspectedStatus.Value,
                                mil_ActualWorkPercentage = mil.mil_ActualWorkPercentage,
                                mil_CompletionPercentage = mil.mil_CompletionPercentage,
                                ApprovedBy = mil.ApprovedBy,
                                ApproveDate = mil.ApproveDate,
                                ApprovedFlag = mil.ApprovedFlag,
                                WorkPercentAfterVariation = mil.WorkPercentAfterVariation,
                                mil_OriginalWorkAmt = mil.mil_OriginalWorkAmt,
                                mil_Project_Name = prz.ProjectName,
                                ContractBondNo = prz.ContractBondNo,
                                ApproverI = ap2.FullName,
                                ApproverII = ap1.FullName
                            });
                return list?.ToDataSourceResult(request);
            }
        }
        public DataSourceResult GetProjectTasksForOverviewByMileStoneId(DataSourceRequest request, ProjectTaskVM model)
        {
            using (var dbcontext = new NoidaPMSEntities())
            {
                var _tasks = (from tsk in dbcontext.ProjectTasks
                              join mil in dbcontext.ProjectMileStones on tsk.tas_mil_id equals mil.mil_Id
                              let apr1 = dbcontext.VUApplicationUsers.FirstOrDefault(u1 => u1.UserRefId == tsk.tas_InspectedBy)
                              where tsk.tas_pro_ProjectId == model.tas_pro_ProjectId
                              && (model.tas_mil_id == null || tsk.tas_mil_id == model.tas_mil_id)
                              select new ProjectTaskVM
                              {
                                  tas_Id = tsk.tas_Id,
                                  tas_pro_ProjectId = tsk.tas_pro_ProjectId,
                                  tas_Name = tsk.tas_Name,
                                  tas_AssignedTo = tsk.tas_AssignedTo,
                                  tas_PlannedStartDate = tsk.tas_PlannedStartDate,
                                  tas_PlannedEndDate = tsk.tas_PlannedEndDate,
                                  tas_ActualStartDate = tsk.tas_ActualStartDate,
                                  tas_ActualEndDate = tsk.tas_ActualEndDate,
                                  tas_SytemCreatedDate = tsk.tas_SytemCreatedDate,
                                  tas_LastModifiedDate = tsk.tas_LastModifiedDate,
                                  tas_AddedBy = tsk.tas_AddedBy,
                                  tas_UpdatedBy = tsk.tas_UpdatedBy,
                                  tas_IsActive = tsk.tas_IsActive,
                                  tas_Status = tsk.tas_Status,
                                  tas_status_name = tsk.tas_Status == 1 ? "ACTIVE" : (tsk.tas_Status == 2 ? "MONITORED" : (tsk.tas_Status == 3 ? "CLOSED" : "PENDING")),
                                  tas_mil_id = tsk.tas_mil_id,
                                  tas_mil_name = mil.mil_Name,
                                  tas_Image = tsk.tas_Image,
                                  tas_InspectedBy = tsk.tas_InspectedBy,
                                  tas_assignedTo_name = apr1.FullName,
                                  tas_InspectionDate = tsk.tas_InspectionDate,
                                  tas_Remarks = tsk.tas_Remarks,
                                  tas_Completion = tsk.tas_Completion
                              }).ToList();
                foreach (var ts in _tasks)
                {
                    if (Directory.Exists(System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["UploadedProjectFilesPath"] + "/" + "PROJECTTASKS")))
                    {
                        if (Directory.Exists(System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["UploadedProjectFilesPath"] + "/PROJECTTASKS/" + ts.tas_pro_ProjectId.ToString())))
                        {
                            if (Directory.Exists(System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["UploadedProjectFilesPath"] + "/PROJECTTASKS/" + ts.tas_pro_ProjectId.ToString() + "/" + ts.tas_mil_id.ToString())))
                            {
                                var _dirpath = System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["UploadedProjectFilesPath"] + "/PROJECTTASKS/" + ts.tas_pro_ProjectId.ToString() + "/" + ts.tas_mil_id.ToString());

                                if (_dirpath != null)
                                {
                                    string _filename = string.Empty;
                                    string _folderPath = "PROJECTTASKS";
                                    string[] fils = Directory.GetFiles(_dirpath);
                                    if (fils != null && fils.Count() > 0)
                                    {
                                        foreach (var fl in fils)
                                        {
                                            var ufile = fl.Split('\\');
                                            _filename = ufile[ufile.Length - 1];

                                            ts.tas_FilePath = _folderPath + "/" + ts.tas_pro_ProjectId.ToString() + "/" + ts.tas_mil_id.ToString() + "/" + _filename;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

                return _tasks?.ToDataSourceResult(request);
            }

            //using (var dbcontext = new NoidaPMSEntities())
            //{
            //    var _TasksList = new List<ProjectTaskVM>();
            //    var _tasks = (from projTask in dbcontext.ProjectTasks
            //                  where projTask.tas_pro_ProjectId == model.tas_pro_ProjectId
            //                  && (model.tas_mil_id == null || projTask.tas_mil_id == model.tas_mil_id)
            //                  select projTask).ToList();

            //    if (_tasks != null)
            //    {
            //        _TasksList = MapperService.AutoMapperGenericsHelper<ProjectTask, ProjectTaskVM>.ConvertToListViewEntity(_tasks);

            //        foreach (var item in _TasksList)
            //        {
            //            var overview = dbcontext.OverviewStatusDetails.Where(x => x.tas_Id == item.tas_Id).FirstOrDefault();
            //            if (overview != null)
            //            {
            //                item.Status_Id = overview.Status_Id;
            //            }
            //        }
            //    }
            //    return _TasksList?.ToDataSourceResult(request);
            //}
        }

        public DataSourceResult GetProjectOverviewStatusAsDataSource(DataSourceRequest request, OverviewStatusDetailVM model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var list = (from osd in dbContext.OverviewStatusDetails
                            join prj in dbContext.ProjectInformations on osd.ProjectId equals prj.ProjectId
                            join mil in dbContext.ProjectMileStones on osd.ProjectId equals mil.mil_pro_ProjectId
                            join tsk in dbContext.ProjectTasks on osd.TaskId equals tsk.tas_Id
                            let cfgos = dbContext.PMSConfigurations.FirstOrDefault(c => c.ConfigId == osd.StatusId && c.ConfigType.ToUpper() == "OVERVIEW_STATUS")
                            where (model.ProjectId == null || osd.ProjectId == model.ProjectId)
                            && (model.MilestoneId == null || osd.MilestoneId == model.MilestoneId)
                            && (model.TaskId == null || osd.TaskId == model.TaskId)
                            && (model.DivisionId == null || prj.DivisionId == model.DivisionId)
                            select new OverviewStatusDetailVM
                            {
                                Id = osd.Id,
                                ProjectName = prj.ProjectName,
                                Status = cfgos.ConfigValue,
                                StatusId = osd.StatusId,
                                Milestone = mil.mil_Name,
                                MilestoneId = osd.MilestoneId,
                                TaskId = osd.TaskId,
                                TaskName = tsk.tas_Name,
                                Description = osd.Description,
                                ProjectId = osd.ProjectId,
                                CreatedDate = osd.CreatedDate,
                                ModifiedDate = osd.ModifiedDate,
                                InspectedBy = osd.InspectedBy,
                                InspectionDate = osd.InspectionDate,
                                WorkCompletion = osd.WorkCompletion,
                                //InspectedByName = insName.config_MasterDataValue,
                                TotalBondAmount = prj.TotalBondAmount,// proj.BudgetAmount,
                                DebitBondAmount = 0,
                                CreditBondAmount = 0,// proj.PaidAmount
                                ContractBondNo = prj.ContractBondNo
                            });

                return list?.ToDataSourceResult(request);
            }
        }

        public OverviewStatusDetailVM SaveProjectOverviewStatus(OverviewStatusDetailVM model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var _ExistOverView = dbContext.OverviewStatusDetails.Where(x => x.TaskId == model.TaskId).FirstOrDefault();
                if (_ExistOverView == null)
                {
                    var _Overview = MapperService.AutoMapperGenericsHelper<OverviewStatusDetailVM, OverviewStatusDetail>.ConvertToSingleViewEntity(model);
                    _Overview.CreatedDate = DateTime.Now;
                    dbContext.OverviewStatusDetails.Add(_Overview);
                    dbContext.SaveChanges();
                    model.StatusId = _Overview.StatusId;
                }
                else
                {
                    model.ModifiedDate = DateTime.Now;
                    var _ExOverview = MapperService.AutoMapperGenericsHelper<OverviewStatusDetailVM, OverviewStatusDetail>.ConvertToSingleViewEntity(model);
                    dbContext.Entry(_ExOverview).State = System.Data.Entity.EntityState.Modified;
                    dbContext.SaveChanges();
                }

                var _ExTask = dbContext.ProjectTasks.Where(t => t.tas_Id == model.TaskId).FirstOrDefault();
                _ExTask.tas_ActualStartDate = model.tas_ActualStartDate;
                _ExTask.tas_ActualEndDate = model.tas_ActualEndDate;
                dbContext.SaveChanges();
            }
            return model;
        }

        public List<OverviewStatusDetailVM> EditProjectOverviewStatus(List<OverviewStatusDetailVM> statuslist)
        {
            try
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    foreach (var overview in statuslist)
                    {
                        if (overview.WorkCompletion != "100" && overview.StatusId == 1)
                        { }
                        else if (overview.WorkCompletion == "100" && overview.StatusId != 1)
                        { }
                        else
                        {
                            var overData = dbContext.OverviewStatusDetails.Where(i => i.StatusId == overview.StatusId).FirstOrDefault();
                            if (overData != null)
                            {
                                overData.StatusId = overview.StatusId;
                                overData.ModifiedDate = DateTime.Now;
                                overData.MilestoneId = overview.MilestoneId;
                                overData.Description = overview.Description;
                                overData.TaskId = overview.TaskId;
                                overData.InspectedBy = overview.InspectedBy;
                                overData.InspectionDate = overview.InspectionDate;
                                overData.WorkCompletion = overview.WorkCompletion;
                            }
                            var imageData = dbContext.ProjectOverViewImages.Where(i => i.proImage_Status_Id == overview.StatusId).FirstOrDefault();
                            if (imageData != null)
                            {
                                imageData.proImage_Name = overview.ImageName;
                            }
                            else
                            {
                                var image = new ProjectOverViewImage();
                                image.proImage_Status_Id = overview.StatusId;
                                image.proImage_Name = overview.ImageName;
                                image.proImage_Type = "OV";
                                image.proImage_IsActive = 0;
                                dbContext.ProjectOverViewImages.Add(image);
                            }
                        }
                        dbContext.SaveChanges();
                    }
                }
                //return GetAllProjectOverviewStatusData((int)statuslist[0].pro_ProjectId);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return statuslist;
        }

        public pro_Tran_ProjectVM SaveProjectContractBond(pro_Tran_ProjectVM model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var _ExBond = dbContext.pro_Tran_Project.Where(x => x.TranPro_pro_ProjectId == model.TranPro_pro_ProjectId).FirstOrDefault();
                if (_ExBond != null)
                {
                    _ExBond.TranPro_con_ContractorId = model.TranPro_con_ContractorId;
                    _ExBond.TranPro_CBNumber = model.TranPro_CBNumber;
                    _ExBond.TranPro_ContractorRate = model.TranPro_ContractorRate;
                    _ExBond.TranPro_Variance = model.TranPro_Variance;
                    _ExBond.TranPro_Negotiation = model.TranPro_Negotiation;
                    _ExBond.TranPro_NegotiationRate = model.TranPro_NegotiationRate;
                    _ExBond.TranPro_NegotiationInitiatedDate = model.TranPro_NegotiationInitiatedDate;
                    _ExBond.TranPro_DocumentReference = model.TranPro_DocumentReference;
                    _ExBond.TranPro_TANNumber = model.TranPro_TANNumber;
                    _ExBond.TranPro_EMD = model.TranPro_EMD;
                    _ExBond.TranPro_TransactionNumber = model.TranPro_TransactionNumber;
                    _ExBond.TranPro_DepositDate = model.TranPro_DepositDate;
                    _ExBond.TranPro_AccountsPartyUniqueID = model.TranPro_AccountsPartyUniqueID;
                    _ExBond.TranPro_ContractorBondAmount = model.TranPro_ContractorBondAmount;
                    _ExBond.Negotiation_InitiationDate = model.Negotiation_InitiationDate;
                    _ExBond.TranPro_LastModifiedDate = DateTime.Now;
                    _ExBond.TranPro_UpdatedBy = _UserInfo.UserID.ToString();
                    _ExBond.ApprovedBy = _UserInfo.UserID;
                    _ExBond.ApproveDate = DateTime.Now;
                    _ExBond.ApprovedFlag = true;
                    _ExBond.Remark = model.Remark;
                    dbContext.SaveChanges();
                }
                else
                {
                    var _Bond = new pro_Tran_Project
                    {
                        TranPro_Id = model.TranPro_Id,
                        TranPro_pro_ProjectId = model.TranPro_pro_ProjectId,
                        TranPro_con_ContractorId = model.TranPro_con_ContractorId,
                        TranPro_CBNumber = model.TranPro_CBNumber,
                        TranPro_ContractorRate = model.TranPro_ContractorRate,
                        TranPro_Variance = model.TranPro_Variance,
                        TranPro_Negotiation = model.TranPro_Negotiation,
                        TranPro_NegotiationRate = model.TranPro_NegotiationRate,
                        TranPro_NegotiationInitiatedDate = model.TranPro_NegotiationInitiatedDate,
                        TranPro_DocumentReference = model.TranPro_DocumentReference,
                        TranPro_TANNumber = model.TranPro_TANNumber,
                        TranPro_EMD = model.TranPro_EMD,
                        TranPro_TransactionNumber = model.TranPro_TransactionNumber,
                        TranPro_DepositDate = model.TranPro_DepositDate,
                        TranPro_AccountsPartyUniqueID = model.TranPro_AccountsPartyUniqueID,
                        TranPro_ContractorBondAmount = model.TranPro_ContractorBondAmount,
                        Negotiation_InitiationDate = model.Negotiation_InitiationDate,
                        TranPro_SytemCreatedDate = DateTime.Now,
                        TranPro_AddedBy = _UserInfo.UserID.ToString(),
                        ApprovedBy = _UserInfo.UserID,
                        ApproveDate = DateTime.Now,
                        ApprovedFlag = true,
                        Remark = model.Remark
                    };
                    dbContext.pro_Tran_Project.Add(_Bond);
                    dbContext.SaveChanges();
                    model.TranPro_pro_ProjectId = _Bond.TranPro_pro_ProjectId;
                }
                return model;
            }
        }

        public ProjectInfoVM SaveProjectInfoDetail(ProjectInfoVM model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                if (model.pro_ProjectId > 0)
                {
                    var _ExProjectInfo = dbContext.ProjectInfoes.FirstOrDefault(x => x.pro_ProjectId == model.pro_ProjectId);
                    if (_ExProjectInfo != null)
                    {
                        _ExProjectInfo.pro_Name = model.pro_Name;
                        _ExProjectInfo.pro_Desc = model.pro_Desc;
                        _ExProjectInfo.pro_Job = model.pro_Job;
                        _ExProjectInfo.pro_Duration = model.pro_Duration;
                        _ExProjectInfo.pro_StartDate = model.pro_StartDate;
                        _ExProjectInfo.pro_EndDate = model.pro_EndDate;
                        _ExProjectInfo.pro_Category = model.pro_Category;
                        _ExProjectInfo.pro_SubCategory = model.pro_SubCategory;
                        _ExProjectInfo.CircleCodeUID = model.CircleCodeUID;
                        _ExProjectInfo.WorkCodeId = model.WorkCodeId;
                        _ExProjectInfo.pro_Type = model.pro_Type;
                        _ExProjectInfo.pro_Work_Awarded_Through = model.pro_Work_Awarded_Through;
                        _ExProjectInfo.pro_Is_Village = model.pro_Is_Village;
                        _ExProjectInfo.pro_Village_Sector_Id = model.pro_Village_Sector_Id;
                        _ExProjectInfo.pro_SpecialProject = model.pro_SpecialProject;
                        _ExProjectInfo.pro_TenderDate = model.pro_TenderDate;
                        _ExProjectInfo.pro_EstimatedCost = model.pro_EstimatedCost;
                        _ExProjectInfo.pro_EstimatedCostNegotiated = model.pro_EstimatedCostNegotiated;
                        _ExProjectInfo.pro_Sanction_Estimation_Date = model.pro_Sanction_Estimation_Date;
                        _ExProjectInfo.pro_Revised_Contractor_Bond_Amount = model.pro_Revised_Contractor_Bond_Amount;
                        _ExProjectInfo.ProjectErName = model.ProjectErName;
                        _ExProjectInfo.ProjectAsstErName = model.ProjectAsstErName;
                        _ExProjectInfo.ProjectJuniorErName = model.ProjectJuniorErName;
                        _ExProjectInfo.EngineeringDepartment = model.EngineeringDepartment;

                        _ExProjectInfo.pro_LastModifiedDate = DateTime.Now;
                        _ExProjectInfo.pro_UpdatedBy = _UserInfo.UserID.ToString();

                        dbContext.SaveChanges();
                    }

                    return model;
                }
                else
                {
                    var FY = dbContext.FinancialYears.FirstOrDefault(x => x.IsCurrentFinancialYear == true);
                    var _projectInfo = new ProjectInfo
                    {
                        pro_Name = model.pro_Name,
                        pro_Desc = model.pro_Desc,
                        pro_Job = model.pro_Job,
                        pro_Duration = model.pro_Duration,
                        pro_StartDate = model.pro_StartDate,
                        pro_EndDate = model.pro_EndDate,
                        pro_Category = model.pro_Category,
                        pro_SubCategory = model.pro_SubCategory,
                        CircleCodeUID = model.CircleCodeUID,
                        WorkCodeId = model.WorkCodeId,
                        pro_Type = model.pro_Type,
                        pro_Work_Awarded_Through = model.pro_Work_Awarded_Through,
                        pro_Is_Village = model.pro_Is_Village,
                        pro_Village_Sector_Id = model.pro_Village_Sector_Id,
                        pro_SpecialProject = model.pro_SpecialProject,
                        pro_TenderDate = model.pro_TenderDate,
                        pro_EstimatedCost = model.pro_EstimatedCost,
                        pro_EstimatedCostNegotiated = model.pro_EstimatedCostNegotiated,
                        pro_Sanction_Estimation_Date = model.pro_Sanction_Estimation_Date,
                        pro_Revised_Contractor_Bond_Amount = model.pro_Revised_Contractor_Bond_Amount,
                        ProjectErName = model.ProjectErName,
                        ProjectAsstErName = model.ProjectAsstErName,
                        ProjectJuniorErName = model.ProjectJuniorErName,
                        EngineeringDepartment = model.EngineeringDepartment,
                        Is_Draft = model.Is_Draft,
                        pro_status = 1,
                        pro_FinancialYear = FY.FYYearCode,
                        Address = model.pro_Name,
                        pro_AddedBy = _UserInfo.UserID.ToString(),
                        pro_SytemCreatedDate = DateTime.Now
                    };
                    dbContext.ProjectInfoes.Add(_projectInfo);
                    dbContext.SaveChanges();
                    model.pro_ProjectId = _projectInfo.pro_ProjectId;
                    return model;
                }
            }
        }

        public ProjectMileStoneVM SaveProjectMilteStone(ProjectMileStoneVM model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                if (model.mil_Id > 0)
                {
                    var _ExMilestone = dbContext.ProjectMileStones.Where(x => x.mil_Id == model.mil_Id).FirstOrDefault();
                    if (_ExMilestone != null)
                    {
                        _ExMilestone.mil_Name = model.mil_Name;
                        _ExMilestone.mil_StartDate = model.mil_StartDate;
                        _ExMilestone.mil_EndDate = model.mil_EndDate;
                        _ExMilestone.mil_TotalWorkPercentage = model.mil_TotalWorkPercentage;
                        _ExMilestone.mil_InspectedDate = model.mil_InspectedDate;
                        _ExMilestone.mil_InspectedBy = model.mil_InspectedBy;
                        _ExMilestone.mil_Remarks = string.IsNullOrEmpty(_ExMilestone.mil_Remarks) ? model.mil_Remarks : _ExMilestone.mil_Remarks + ". " + model.mil_Remarks;
                        _ExMilestone.mil_IsActive = 1;
                        _ExMilestone.mil_InspectedStatus = 1;
                        _ExMilestone.mil_CompletionPercentage = model.mil_CompletionPercentage;
                        _ExMilestone.mil_ActualWorkPercentage = model.mil_ActualWorkPercentage;
                        _ExMilestone.ApprovedBy = _UserInfo.UserID;
                        _ExMilestone.ApproveDate = DateTime.Now;
                        _ExMilestone.ApprovedFlag = true;
                        _ExMilestone.Remark = string.IsNullOrEmpty(_ExMilestone.Remark) ? model.Remark : _ExMilestone.Remark + ". " + model.Remark;

                        dbContext.SaveChanges();

                        model.ReturnType = "UPDATED";
                    }
                    else
                    {
                        model.ReturnType = "NOT EXIST";
                    }
                }
                else
                {
                    var _MST = dbContext.ProjectMileStones.FirstOrDefault(x => x.mil_pro_ProjectId == model.mil_pro_ProjectId && x.mil_Name.Trim() == model.mil_Name.Trim());
                    if (_MST == null)
                    {
                        model.mil_SytemCreatedDate = DateTime.Now;
                        model.mil_AddedBy = _UserInfo.UserID.ToString();
                        model.mil_IsActive = 1;
                        model.mil_InspectedStatus = 1;
                        var _MileStone = MapperService.AutoMapperGenericsHelper<ProjectMileStoneVM, ProjectMileStone>.ConvertToSingleViewEntity(model);
                        dbContext.ProjectMileStones.Add(_MileStone);
                        dbContext.SaveChanges();
                        model.mil_Id = _MileStone.mil_Id;
                        model.ReturnType = "SAVED";
                    }
                    else
                    {
                        model.ReturnType = "EXIST";
                    }
                }

                return model;
            }
        }

        public pro_Tran_NITVM SaveProjectNITData(pro_Tran_NITVM model)
        {
            throw new NotImplementedException();
        }

        public DataSourceResult GetFinancialYearAsDataSource(DataSourceRequest request, DropDownViewModel model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                //List<DropDownViewModel> list = new List<DropDownViewModel>();
                //var _ProjectI = dbContext.ProjectInfoes.OrderBy(x => x.pro_StartDate).FirstOrDefault();
                //var _ProjectII = dbContext.ProjectInfoes.OrderByDescending(x => x.pro_StartDate).FirstOrDefault();
                //int yr = _ProjectI.pro_StartDate.Value.Year;
                //int lyr = _ProjectII.pro_StartDate.Value.Year;
                //for (int i = yr; yr <= lyr; yr++)
                //{
                //    var fy = new DropDownViewModel { Id = yr, Text = yr.ToString(), Value = yr.ToString() };
                //    list.Add(fy);
                //}
                //return list?.ToDataSourceResult(request);

                var data = (from pinfo in dbContext.ProjectInformations
                            select new
                            {
                                FYCode = pinfo.FinancialYearCode
                            }
                           )
                           .GroupBy(g => new { g.FYCode })
                           .Select(f => new DropDownViewModel
                           {
                               Text = f.Key.FYCode,
                               Value = f.Key.FYCode
                           })
                            .OrderByDescending(o => o.Text).ToList();
                //.OrderBy(o => o.Text).ToList();
                return data?.ToDataSourceResult(request);
            }
        }

        public DataSourceResult GetConfigurationDataByTypeAsDataSource(DataSourceRequest request, DropDownViewModel model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                //var list = (from confg in dbContext.Configurations
                //            where confg.ConfigType.ToUpperInvariant() == model.FilterType.ToUpperInvariant()
                //            select new DropDownViewModel
                //            {
                //                Id = confg.ConfigurationId,
                //                Text = confg.ConfigText,
                //                Value = confg.ConfigurationId.ToString(),
                //                FilterType = confg.ConfigType
                //            });
                //return list?.ToDataSourceResult(request);

                var list = (from confg in dbContext.PMSConfigurations
                            where confg.ConfigType.ToUpperInvariant() == model.FilterType.ToUpperInvariant()
                            select new DropDownViewModel
                            {
                                Id = confg.ConfigId,
                                Text = confg.ConfigValue,
                                Value = confg.ConfigId.ToString(),
                                FilterType = confg.ConfigType
                            });
                return list?.ToDataSourceResult(request);
            }
        }

        public VendorViewModel GetContractorDetailById(int id)
        {
            using (var dbcontext = new NoidaPMSEntities())
            {
                var _Party = (from party in dbcontext.PartyMasters
                              where party.PartyId == id
                              select new VendorViewModel
                              {
                                  PartyId = party.PartyId,
                                  PartyName = party.PartyName,
                                  PartyCode = party.PartyCode,
                                  LedgerName = party.LedgerName,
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
                                  GenderId = party.Gender,
                                  FatherName = party.FatherName,
                                  MotherName = party.MotherName,
                                  MaritalStatus = party.MaritalStatus,
                                  AadhaarNumber = party.AadhaarNumber,
                                  CreatedBy = party.CreatedBy,
                                  CreatedOn = party.CreatedOn,
                                  ModifiedBy = party.ModifiedBy,
                                  ModifiedOn = party.ModifiedOn,
                                  IsLedgerId = party.LedgerId == null ? false : true,
                                  IsBeneficiary = party.IsBeneficiary,
                                  BeneficiaryName = party.BeneficiaryName,
                                  BeneficiaryMobileNo = party.BeneficiaryMobileNo,
                                  BeneficiaryPAN = party.BeneficiaryPAN,
                                  BeneficiaryBank = party.BeneficiaryBank,
                                  BeneficiaryBankBranch = party.BeneficiaryBankBranch,
                                  BeneficiaryIFSC = party.BeneficiaryIFSC,
                                  BeneficiaryAccountNo = party.BeneficiaryAccountNo,
                                  BeneficiaryAddress = party.BeneficiaryAddress,
                                  BeneficiaryEmail = party.BeneficiaryEmail,
                                  BeneficiaryGSTNo = party.BeneficiaryGSTNo
                              }).FirstOrDefault();

                return _Party;
            }
        }

        public VendorViewModel SaveContractorDetail(VendorViewModel model)
        {
            using (var dbcontext = new NoidaPMSEntities())
            {
                if (model.PartyId > 0)
                {
                    model.ModifiedOn = DateTime.Now;
                    model.IsActive = true;
                    var _ExParty = MapperService.AutoMapperGenericsHelper<VendorViewModel, PartyMaster>.ConvertToSingleViewEntity(model);
                    dbcontext.Entry(_ExParty).State = System.Data.Entity.EntityState.Modified;
                    dbcontext.SaveChanges();

                    SavePartyInfoData(model);

                    var _activity = new PMSActivityInfo
                    {
                        ActionType = "UPDATE",
                        ActionName = "UPDATE PARTY DETAILS",
                        ControllerName = "PROJECT",
                        MethodName = "SAVE CONTRACTOR DETAIL",
                        ActionDate = DateTime.Now,
                        Description = "UPDATE PARTY INFO DETAIL",
                        ReferenceId = _ExParty.PartyId,
                        ReferenceNo = _ExParty.PartyCode,
                        LoginUserId = _UserInfo.UserID,
                        UserName = _UserInfo.UserName,
                        LoginUser = (_UserInfo.FirstName + " " + (string.IsNullOrEmpty(_UserInfo.MiddleName) ? _UserInfo.LastName : (_UserInfo.MiddleName + " " + _UserInfo.LastName))),
                        JSONContent = JsonConvert.SerializeObject(model)
                    };

                    SavePMSActivityInfo(_activity);
                }
                else
                {
                    if (!string.IsNullOrEmpty(model.MobileNo))
                    {
                        var data = dbcontext.PartyMasters.Where(x => x.MobileNo == model.MobileNo).FirstOrDefault();
                        if (data != null)
                        {
                            model.Status = PMSConstant.STATUS_EXIST_ID;
                            model.ErrorMsg = ValidationMessages.MobileAlreadyExists;
                            return model;
                        }
                    }
                    if (!string.IsNullOrEmpty(model.PanNo))
                    {
                        var data = dbcontext.PartyMasters.Where(x => x.PanNo == model.PanNo).FirstOrDefault();
                        if (data != null)
                        {
                            model.Status = PMSConstant.STATUS_EXIST_ID;
                            model.ErrorMsg = ValidationMessages.PanAlreadyExists;
                            return model;
                        }
                    }

                    if (!string.IsNullOrEmpty(model.GSTNo))
                    {
                        var data = dbcontext.PartyMasters.Where(x => x.GSTNo == model.GSTNo).FirstOrDefault();
                        if (data != null)
                        {
                            model.Status = PMSConstant.STATUS_EXIST_ID;
                            model.ErrorMsg = ValidationMessages.GSTAlreadyExists;
                            return model;
                        }
                    }
                    model.CreatedOn = DateTime.Now;
                    model.IsActive = true;
                    model.CreatedBy = _UserInfo.UserID;
                    var _Party = MapperService.AutoMapperGenericsHelper<VendorViewModel, PartyMaster>.ConvertToSingleViewEntity(model);
                    dbcontext.PartyMasters.Add(_Party);
                    dbcontext.SaveChanges();

                    SavePartyInfoData(model);

                    var _activity = new PMSActivityInfo
                    {
                        ActionType = "PARTY INFO",
                        ActionName = "ADD PARTY DETAILS",
                        ControllerName = "PROJECT",
                        MethodName = "SaveContractorDetail",
                        ActionDate = DateTime.Now,
                        Description = "ADD NEW PARTY INFO DETAIL",
                        ReferenceId = _Party.PartyId,
                        ReferenceNo = _Party.PartyCode,
                        LoginUserId = _UserInfo.UserID,
                        UserName = _UserInfo.UserName,
                        LoginUser = (_UserInfo.FirstName + " " + (string.IsNullOrEmpty(_UserInfo.MiddleName) ? _UserInfo.LastName : (_UserInfo.MiddleName + " " + _UserInfo.LastName))),
                        JSONContent = JsonConvert.SerializeObject(model)
                    };

                    SavePMSActivityInfo(_activity);
                }

            }
            return model;
        }

        private void SavePartyInfoData(VendorViewModel model)
        {
            using (var dbcontext = new NoidaPMSEntities())
            {
                var _ExParty = dbcontext.PartyInfoMasters.FirstOrDefault(x => x.PartyRefId == model.PartyId);
                if (_ExParty != null)
                {
                    _ExParty.PartyName = model.PartyName;
                    _ExParty.PartyTypeId = model.PartyTypeId;
                    _ExParty.PartyEntityId = model.EntityTypeId;
                    _ExParty.PhoneNo = model.PhoneNo;
                    _ExParty.MobileNo = model.MobileNo;
                    _ExParty.Email = model.EmailId;
                    _ExParty.PermanentAddress = model.PartyAddress;
                    _ExParty.CorrespondAddress = model.CorrespondAddress;
                    _ExParty.PAN = model.PanNo;
                    _ExParty.GSTNo = model.GSTNo;
                    _ExParty.TinTanNo = model.TinTanNo;
                    _ExParty.ServiceTaxNo = model.ServiceTaxNo;
                    //_ExParty.FaxNumber = model.FaxNumber;
                    _ExParty.AccountNo = model.PartyAccountNo;
                    _ExParty.IFSC = model.IFSCode;
                    _ExParty.BankId = model.BankId;
                    _ExParty.BankName = model.BankName;
                    _ExParty.BranchId = model.BranchId;
                    _ExParty.BranchAddress = model.BranchName;
                    _ExParty.LedgerId = model.LedgerId;
                    _ExParty.AuthorizedSignatory = model.AuthorizedSignatory;
                    //_ExParty.AnnualIncome = model.AnnualIncome;
                    //_ExParty.YearlyTurnover = model.YearlyTurnover;
                    //_ExParty.IsActive = model.IsActive;
                    _ExParty.StatusId = model.Status;
                    _ExParty.DateOfBirth = model.DateofBirth;
                    _ExParty.GenderTypeId = model.GenderId;
                    _ExParty.FatherName = model.FatherName;
                    _ExParty.MotherName = model.MotherName;
                    _ExParty.MaritalStatusId = model.MaritalStatus;
                    _ExParty.AadharNo = model.AadhaarNumber;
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
                }
                else
                {
                    var _party = new PartyInfoMaster
                    {
                        PartyName = model.PartyName,
                        //PartyCode = model.PartyCode,
                        PartyTypeId = model.PartyTypeId,
                        PartyEntityId = model.EntityTypeId,
                        PhoneNo = model.PhoneNo,
                        MobileNo = model.MobileNo,
                        Email = model.EmailId,
                        PermanentAddress = model.PartyAddress,
                        CorrespondAddress = model.CorrespondAddress,
                        PAN = model.PanNo,
                        GSTNo = model.GSTNo,
                        TinTanNo = model.TinTanNo,
                        ServiceTaxNo = model.ServiceTaxNo,
                        //FaxNumber = model.FaxNumber,
                        AccountNo = model.PartyAccountNo,
                        IFSC = model.IFSCode,
                        BankId = model.BankId,
                        BankName = model.BankName,
                        BranchId = model.BranchId,
                        BranchAddress = model.BranchName,
                        LedgerId = model.LedgerId,
                        AuthorizedSignatory = model.AuthorizedSignatory,
                        //AnnualIncome = model.AnnualIncome,
                        //YearlyTurnover = model.YearlyTurnover,
                        IsActive = model.IsActive,
                        StatusId = model.Status,
                        DateOfBirth = model.DateofBirth,
                        GenderTypeId = model.GenderId,
                        FatherName = model.FatherName,
                        MotherName = model.MotherName,
                        MaritalStatusId = model.MaritalStatus,
                        AadharNo = model.AadhaarNumber,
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
                        CreatedBy = _UserInfo.UserID,
                        CreatedOn = DateTime.Now
                    };
                    dbcontext.PartyInfoMasters.Add(_party);
                    dbcontext.SaveChanges();
                }
            }
        }

        public ProjectInfoVM SaveProjectInfoStatusDetail(ProjectInfoVM model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                if (model.pro_ProjectId > 0)
                {
                    var _pro_ApprovedLogHistory = new pro_ApprovedLogHistory();
                    var _ProjectInfo = dbContext.ProjectInfoes.Where(r => r.pro_ProjectId == model.pro_ProjectId).FirstOrDefault();

                    _ProjectInfo.Remark = model.Remark;
                    _ProjectInfo.ApprovedFlag = model.ApprovedFlag;
                    _ProjectInfo.ApproveDate = DateTime.Now;

                    _pro_ApprovedLogHistory.pro_ProjectId = model.pro_ProjectId;
                    _pro_ApprovedLogHistory.TabMenuId = model.TabMenuId;
                    _pro_ApprovedLogHistory.Remark = model.Remark;

                    if (model.ApprovedFlag == true)
                    {
                        _pro_ApprovedLogHistory.Status = PMSConstant.STATUS_APPROVED_ID;
                    }
                    else if (model.ApprovedFlag == false)
                    {
                        _pro_ApprovedLogHistory.Status = PMSConstant.STATUS_REJECTED_ID;
                    }

                    _pro_ApprovedLogHistory.ApproveDate = DateTime.Now;
                    _pro_ApprovedLogHistory.CreatedDate = DateTime.Now;

                    dbContext.pro_ApprovedLogHistory.Add(_pro_ApprovedLogHistory);

                    dbContext.SaveChanges();
                    model.ReturnType = "SUCCESS";
                }
                else
                {
                    model.ReturnType = "FAILED";
                }
            }
            return model;
        }

        public ProjectInfoVM GetProjectInfoDetailById(ProjectInfoVM model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var projectId = model.pro_ProjectId;

                //ProjectInfoVM vm = new ProjectInfoVM();

                //var historyVariation = dbContext.pro_ApprovedLogHistory.Where(x => x.pro_ProjectId == projectId && x.TabMenuId == Common.Constants.MenuMaster.TentativeVariation).OrderByDescending(x => x.ApproveLog_Id).FirstOrDefault();
                //var historyClosure = dbContext.pro_ApprovedLogHistory.Where(x => x.pro_ProjectId == projectId && x.TabMenuId == Common.Constants.MenuMaster.ProjectClosure).OrderByDescending(x => x.ApproveLog_Id).FirstOrDefault();

                var _projectInfo = (from x in dbContext.ProjectInfoes
                                        //join y in dbContext.Departments_PMS on x.pro_Department equals y.dep_Id
                                    join d in dbContext.DivisionMasters on x.CircleCodeUID equals d.DivisionId
                                    join w in dbContext.WorkCodes on x.WorkCodeId equals w.WorkId
                                    from m in dbContext.PMSConfigurations.Where(c => c.ConfigId == x.ProjectDriven).DefaultIfEmpty()
                                    join t in dbContext.PMSConfigurations on x.pro_Type equals t.ConfigId
                                    //from e in engm.DefaultIfEmpty()
                                    where x.pro_ProjectId == projectId
                                    select new ProjectInfoVM()
                                    {
                                        WorkCodeId = (int)x.WorkCodeId,
                                        WorkCode = w.WorkCodeId,
                                        WorkcodeDescription = w.WorkCodeDescription,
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

                                        ProjectAsstErName = x.ProjectAsstErName,
                                        ProjectJuniorErName = x.ProjectJuniorErName,
                                        ProjectErName = x.ProjectErName,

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
                                        //dep_Name = y.dep_Name,
                                        ProjectDriven_Name = m.ConfigValue,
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

                                        NITApproveCommitteeFirstMember = x.NITApproveCommitteeFirstMember,
                                        NITApproveCommitteeSecondMember = x.NITApproveCommitteeSecondMember,
                                        NITApproveCommitteeThirdMember = x.NITApproveCommitteeThirdMember,
                                        NITApproveCommitteeFourthMember = x.NITApproveCommitteeFourthMember,
                                        NITApproveCommitteeFifthMember = x.NITApproveCommitteeFifthMember,

                                        ApprovedBy = (int)x.ApprovedBy,
                                        ApproveDate = x.ApproveDate,
                                        ApprovedFlag = (bool)x.ApprovedFlag,
                                        Remark = x.Remark,
                                        CircleCodeUID = x.CircleCodeUID,
                                        WorkCircleName = d.DivisionName,
                                        pro_EstimatedCostNegotiated = x.pro_EstimatedCostNegotiated,
                                        pro_Work_Awarded_Through = x.pro_Work_Awarded_Through,
                                        ProjectType = t.ConfigValue,
                                        pro_Status_Name = x.Is_Draft == true ? "DRAFT" : (x.pro_status == 3 ? "CLOSED" : "OPEN")
                                    }).FirstOrDefault();


                //pro_Tran_Project Tran_Project = dbContext.pro_Tran_Project.FirstOrDefault(p => p.TranPro_pro_ProjectId == projectId);
                //if (Tran_Project != null)
                //    ProjectMaster.pro_Tran_Project = MapperService.AutoMapperGenericsHelper<pro_Tran_Project, pro_Tran_ProjectVM>.ConvertToSingleViewEntity(Tran_Project);

                return _projectInfo;
            }
        }

        public ProjectInfoVM GetUserInfoForProjectAction(ProjectInfoVM model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var _Info = (from x in dbContext.ProjectInfoes
                             where x.pro_ProjectId == model.pro_ProjectId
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
                return model;
            }
        }

        public DataSourceResult GetProjectCommentsByTypeIdAsDataSource(DataSourceRequest request, ApprovedRejectCommentVM model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var list = (from cmnt in dbContext.pro_ApprovedLogHistory
                            where cmnt.Remark != null && cmnt.pro_ProjectId == model.pro_ProjectId
                            //&& (cmnt.Status == ApproveStatusHistory.Approved || cmnt.Status == ApproveStatusHistory.Rejected)
                            select new ApprovedRejectCommentVM
                            {
                                ApproveLog_Id = cmnt.ApproveLog_Id,
                                pro_ProjectId = cmnt.pro_ProjectId,
                                ApprovedBy = cmnt.ApprovedBy,
                                ApproveDate = cmnt.ApproveDate,
                                ApprovedFlag = cmnt.Status,
                                Remark = cmnt.Remark,
                                TabMenuId = cmnt.TabMenuId
                            });
                return list?.ToDataSourceResult(request);
            }
        }

        public NegotiationRateVM SaveProjectContractBondNegotiationRate(NegotiationRateVM model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                if (model.TranPro_pro_ProjectId > 0)
                {
                    var _ExProjectCB = dbContext.pro_Tran_Project.Where(r => r.TranPro_pro_ProjectId == model.TranPro_pro_ProjectId).FirstOrDefault();
                    if (_ExProjectCB != null)
                    {
                        _ExProjectCB.TranPro_Negotiation = model.TranPro_Negotiation;
                        _ExProjectCB.TranPro_NegotiationRate = model.TranPro_NegotiationRate;
                        _ExProjectCB.TranPro_NegotiationInitiatedDate = model.TranPro_NegotiationInitiatedDate;
                        _ExProjectCB.ApprovedBy = _UserInfo.UserID;
                        _ExProjectCB.ApprovedFlag = true;
                        _ExProjectCB.TranPro_LastModifiedDate = DateTime.Now;
                        _ExProjectCB.TranPro_UpdatedBy = _UserInfo.UserID.ToString();
                        _ExProjectCB.Remark = string.IsNullOrEmpty(_ExProjectCB.Remark) ? model.Remark : _ExProjectCB.Remark + ". " + model.Remark;
                    }

                    #region log History
                    var dbProjectInfoMain = new ProjectInfo();
                    var _ExProjectInfo = dbContext.ProjectInfoes.Where(r => r.pro_ProjectId == model.TranPro_pro_ProjectId).FirstOrDefault();
                    if (_ExProjectInfo != null)
                    {
                        _ExProjectInfo.ApprovedBy = model.ApprovedBy;
                        //_ExProjectInfo.Is_Draft = model.Is_Draft;
                        _ExProjectInfo.ApprovedFlag = model.ApprovedFlag;
                        _ExProjectInfo.pro_ApprovalDate = DateTime.Now;
                    }

                    var _LogHistory = new pro_ApprovedLogHistory();

                    if (model.Is_Draft == true && model.ApprovedFlag == null)
                    {
                        _LogHistory.Status = PMSConstant.STATUS_DRAFT_ID;
                    }
                    else if (model.Is_Draft == false && model.ApprovedFlag == null)
                    {
                        _LogHistory.Status = PMSConstant.STATUS_SUBMIT_ID;
                    }
                    else if (model.Is_Draft == false && model.ApprovedFlag != null)
                    {
                        _LogHistory.Status = PMSConstant.STATUS_APPROVED_ID;
                    }
                    _LogHistory.ApprovedBy = model.ApprovedBy;
                    _LogHistory.CreatedDate = DateTime.Now;
                    _LogHistory.pro_ProjectId = model.TranPro_pro_ProjectId;
                    _LogHistory.TabMenuId = model.TabMenuId;

                    dbContext.pro_ApprovedLogHistory.Add(_LogHistory);
                    #endregion

                    dbContext.SaveChanges();
                    model.ReturnType = "SUCCESS";
                }
                else
                {
                    model.ReturnType = "FAILED";
                }
                return model;
            }
        }

        public ProjectInfoVM GetProjectClosureDetailById(ProjectInfoVM model)
        {
            using (var dbcontext = new NoidaPMSEntities())
            {
                var _projectInfo = (from info in dbcontext.ProjectInfoes
                                    where info.pro_ProjectId == model.pro_ProjectId
                                    select new ProjectInfoVM
                                    {
                                        pro_ProjectId = info.pro_ProjectId,
                                        pro_status = info.pro_status,
                                        pro_ClosureAmount = info.pro_ClosureAmount,
                                        pro_ClosureDate = info.pro_ClosureDate,
                                        Bond_ClosureDate = info.Bond_ClosureDate,
                                        pro_CBAmount = info.pro_CBAmount,
                                        pro_VariationAmount = info.pro_VariationAmount,
                                        pro_Remarks = info.pro_Remarks,
                                        pro_StartDate = info.pro_StartDate,
                                        pro_EndDate = info.pro_EndDate,
                                        pro_Extended_Date_Completion = info.pro_Extended_Date_Completion,
                                        pro_Closure_ActualCompletionDate = info.pro_Closure_ActualCompletionDate,
                                        pro_Closure_PanaltyTimeExtention = info.pro_Closure_PanaltyTimeExtention,
                                        pro_Closure_DefaultMemo = info.pro_Closure_DefaultMemo,
                                        pro_Closure_AnyOtherRecovery = info.pro_Closure_AnyOtherRecovery,
                                        pro_Closure_JuniorManager = info.pro_Closure_JuniorManager,
                                        pro_Closure_Manager = info.pro_Closure_Manager,
                                        pro_Closure_SeniorManager = info.pro_Closure_SeniorManager,
                                        pro_Closure_SecurityWithHeldAmount = info.pro_Closure_SecurityWithHeldAmount
                                    }).FirstOrDefault();
                return _projectInfo;
            }
        }

        public ProjectInfoVM SaveProjectClosureDetail(ProjectInfoVM model)
        {
            using (var dbcontext = new NoidaPMSEntities())
            {
                var _ExProjectInfo = dbcontext.ProjectInfoes.Where(x => x.pro_ProjectId == model.pro_ProjectId).FirstOrDefault();
                if (_ExProjectInfo != null)
                {
                    _ExProjectInfo.pro_status = model.pro_status;
                    _ExProjectInfo.pro_ClosureAmount = model.pro_ClosureAmount;
                    _ExProjectInfo.pro_ClosureDate = model.pro_ClosureDate;
                    _ExProjectInfo.Bond_ClosureDate = model.Bond_ClosureDate;
                    _ExProjectInfo.pro_CBAmount = model.pro_CBAmount;
                    _ExProjectInfo.pro_VariationAmount = model.pro_VariationAmount;
                    _ExProjectInfo.pro_Remarks = model.pro_Remarks;

                    _ExProjectInfo.pro_Closure_ActualCompletionDate = model.pro_Closure_ActualCompletionDate;
                    _ExProjectInfo.pro_Closure_PanaltyTimeExtention = model.pro_Closure_PanaltyTimeExtention;
                    _ExProjectInfo.pro_Closure_DefaultMemo = model.pro_Closure_DefaultMemo;
                    _ExProjectInfo.pro_Closure_AnyOtherRecovery = model.pro_Closure_AnyOtherRecovery;
                    _ExProjectInfo.pro_Closure_JuniorManager = model.pro_Closure_JuniorManager;
                    _ExProjectInfo.pro_Closure_Manager = model.pro_Closure_Manager;
                    _ExProjectInfo.pro_Closure_SeniorManager = model.pro_Closure_SeniorManager;
                    _ExProjectInfo.pro_Closure_SecurityWithHeldAmount = model.pro_Closure_SecurityWithHeldAmount;

                    _ExProjectInfo.Is_Draft = false;
                    _ExProjectInfo.ApprovedBy = _UserInfo.UserID;
                    _ExProjectInfo.ApprovedFlag = true;

                    var _LogHistory = new pro_ApprovedLogHistory
                    {
                        Status = PMSConstant.STATUS_APPROVED_ID,
                        ApprovedBy = _UserInfo.UserID,
                        CreatedDate = DateTime.Now,
                        pro_ProjectId = model.pro_ProjectId,
                        TabMenuId = model.TabMenuId
                    };
                    dbcontext.pro_ApprovedLogHistory.Add(_LogHistory);

                    dbcontext.SaveChanges();
                }

                return model;
            }
        }

        public ProjectInfoVM GetProjectTentativeVariationById(ProjectInfoVM infomodel)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var _ExProjectInfo = new ProjectInfoVM();
                var model = dbContext.ProjectInfoes.Where(r => r.pro_ProjectId == infomodel.pro_ProjectId).FirstOrDefault();

                _ExProjectInfo.pro_VariationAmount = model.pro_VariationAmount;
                _ExProjectInfo.pro_Variation_Approved_By = model.pro_Variation_Approved_By;
                _ExProjectInfo.pro_Variation_Approval_Date = model.pro_Variation_Approval_Date;
                _ExProjectInfo.pro_Extended_Date_Completion = model.pro_Extended_Date_Completion;
                _ExProjectInfo.pro_Variation_Initiation_Date = model.pro_Variation_Initiation_Date;
                _ExProjectInfo.ApprovedBy = model.ApprovedBy;
                _ExProjectInfo.Is_Draft = model.Is_Draft;
                _ExProjectInfo.ApprovedBy = model.ApprovedBy;
                _ExProjectInfo.ApprovedFlag = model.ApprovedFlag;
                _ExProjectInfo.ApproveDate = model.ApproveDate;
                _ExProjectInfo.Remark = model.Remark;
                return _ExProjectInfo;
            }
        }

        public ProjectInfoVM SaveProjectTentativeVariation(ProjectInfoVM model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                if (model.pro_ProjectId > 0)
                {
                    var _ExProjectInfo = dbContext.ProjectInfoes.Where(r => r.pro_ProjectId == model.pro_ProjectId).FirstOrDefault();

                    _ExProjectInfo.pro_VariationAmount = model.pro_VariationAmount;
                    _ExProjectInfo.pro_Variation_Approved_By = model.pro_Variation_Approved_By;
                    _ExProjectInfo.pro_Variation_Approval_Date = model.pro_Variation_Approval_Date;
                    _ExProjectInfo.pro_Extended_Date_Completion = model.pro_Extended_Date_Completion;
                    _ExProjectInfo.pro_Variation_Initiation_Date = model.pro_Variation_Initiation_Date;
                    _ExProjectInfo.Remark = string.IsNullOrEmpty(_ExProjectInfo.Remark) ? _ExProjectInfo.Remark : (_ExProjectInfo.Remark + ". " + model.Remark);

                    var HistoryLog = new pro_ApprovedLogHistory();

                    if (model.Is_Draft == true && model.ApprovedFlag == false)
                    {
                        HistoryLog.Status = PMSConstant.STATUS_DRAFT_ID;
                    }
                    else if (model.Is_Draft == false && model.ApprovedFlag == false)
                    {
                        HistoryLog.Status = PMSConstant.STATUS_SUBMIT_ID;
                    }
                    else if (model.Is_Draft == false && model.ApprovedFlag == true)
                    {
                        HistoryLog.Status = PMSConstant.STATUS_APPROVED_ID;
                    }
                    else if (model.Is_Draft == false && model.ApprovedFlag == false)
                    {
                        HistoryLog.Status = PMSConstant.STATUS_REJECTED_ID;
                    }

                    HistoryLog.ApprovedBy = model.ApprovedBy;
                    HistoryLog.CreatedDate = DateTime.Now;
                    HistoryLog.pro_ProjectId = model.pro_ProjectId;
                    HistoryLog.TabMenuId = model.TabMenuId;

                    dbContext.pro_ApprovedLogHistory.Add(HistoryLog);

                    dbContext.SaveChanges();
                }

                return model;
            }
        }

        public pro_Tran_ProjectVM GetContractBondDetailByProjectId(pro_Tran_ProjectVM model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var _Bond = (from cb in dbContext.pro_Tran_Project
                             join pi in dbContext.ProjectInfoes on cb.TranPro_pro_ProjectId equals pi.pro_ProjectId
                             where cb.TranPro_pro_ProjectId == model.TranPro_pro_ProjectId
                             select new pro_Tran_ProjectVM
                             {
                                 TranPro_Id = cb.TranPro_Id,
                                 TranPro_pro_ProjectId = cb.TranPro_pro_ProjectId,
                                 TranPro_con_ContractorId = cb.TranPro_con_ContractorId,
                                 TranPro_CBNumber = cb.TranPro_CBNumber,
                                 TranPro_ContractorRate = cb.TranPro_ContractorRate,
                                 TranPro_Variance = cb.TranPro_Variance,
                                 TranPro_Negotiation = cb.TranPro_Negotiation,
                                 TranPro_NegotiationRate = cb.TranPro_NegotiationRate,
                                 TranPro_NegotiationInitiatedDate = cb.TranPro_NegotiationInitiatedDate,
                                 TranPro_DocumentReference = cb.TranPro_DocumentReference,
                                 TranPro_TANNumber = cb.TranPro_TANNumber,
                                 TranPro_EMD = cb.TranPro_EMD,
                                 TranPro_TransactionNumber = cb.TranPro_TransactionNumber,
                                 TranPro_DepositDate = cb.TranPro_DepositDate,
                                 TranPro_AccountsPartyUniqueID = cb.TranPro_AccountsPartyUniqueID,
                                 TranPro_ContractorBondAmount = cb.TranPro_ContractorBondAmount,
                                 ApprovedBy = cb.ApprovedBy,
                                 ApproveDate = cb.ApproveDate,
                                 ApprovedFlag = cb.ApprovedFlag,
                                 Remark = cb.Remark,
                                 Negotiation_InitiationDate = cb.Negotiation_InitiationDate,
                                 NITApproveCommitteeFirstMember = pi.NITApproveCommitteeFirstMember,
                                 NITApproveCommitteeSecondMember = pi.NITApproveCommitteeSecondMember,
                                 NITApproveCommitteeThirdMember = pi.NITApproveCommitteeThirdMember,
                                 NITApproveCommitteeFourthMember = pi.NITApproveCommitteeFourthMember,
                                 NITApproveCommitteeFifthMember = pi.NITApproveCommitteeFifthMember,
                                 TenderAmount = pi.pro_EstimatedCost,
                                 BOQAmount = pi.BOQAmount,
                                 CessRate = pi.CessRate,
                                 pro_Nit_Amount = pi.pro_Nit_Amount,
                                 pro_Nit_BelowAbove = pi.pro_Tender_Below_Nit_Amount,
                                 pro_Nit_Approval_Date = pi.pro_Nit_Approval_Date
                             }).FirstOrDefault();
                return _Bond;
            }
        }

        public ProjectTaskVM SaveProjectMilestonesTasks(ProjectTaskVM model, HttpPostedFileBase statusFile)
        {
            if (model.ActionType == "SAVETASK")
            {
                model = SaveProjectMilestoneTaskDetail(model, statusFile);
            }
            if (model.ActionType == "SAVETASKSTATUS")
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    var _ExTask = dbContext.ProjectTasks.FirstOrDefault(t => t.tas_Id == model.tas_Id);
                    if (_ExTask != null)
                    {
                        _ExTask.tas_Completion = model.tas_Completion;
                        _ExTask.tas_Status = model.tas_Status;
                        _ExTask.tas_ActualStartDate = model.tas_ActualStartDate;
                        _ExTask.tas_ActualEndDate = model.tas_ActualEndDate;
                        _ExTask.tas_InspectedBy = model.tas_InspectedBy;
                        _ExTask.tas_InspectionDate = model.tas_InspectionDate;
                        _ExTask.tas_Remarks = model.tas_Remarks;
                        _ExTask.tas_LastModifiedDate = DateTime.Now;
                        _ExTask.tas_UpdatedBy = _UserInfo.UserID.ToString();

                        var _ExMil = dbContext.ProjectMileStones.FirstOrDefault(m => m.mil_Id == model.tas_mil_id);
                        _ExMil.mil_ActualWorkPercentage = model.tas_Completion;
                        _ExMil.mil_InspectedBy = model.tas_InspectedBy;
                        _ExMil.mil_InspectedDate = model.tas_InspectionDate;
                        _ExMil.mil_InspectedStatus = 1;

                        var _overviewstatus = new OverviewStatusDetail
                        {
                            ProjectId = model.tas_pro_ProjectId,
                            StatusId = model.Status_Id,
                            MilestoneId = model.tas_mil_id,
                            TaskId = model.tas_Id,
                            InspectionDate = model.tas_InspectionDate,
                            InspectedBy = model.tas_InspectedBy,
                            WorkCompletion = model.tas_Completion.ToString(),
                            CreatedDate = DateTime.Now,
                            Description = model.tas_Remarks
                        };
                        dbContext.OverviewStatusDetails.Add(_overviewstatus);

                        dbContext.SaveChanges();

                        if (statusFile != null && statusFile.ContentLength > 0)
                        {
                            UploadInvoiceDocument("PROJECTTASKS", model.tas_pro_ProjectId.ToString(), model.tas_mil_id.ToString(), "ProjectTask", statusFile);
                        }
                        model.ReturnType = "SUCCESS";
                    }
                    else
                    {
                        model.ReturnType = "FAILED";
                    }
                }
            }

            return model;
        }

        private ProjectTaskVM SaveProjectMilestoneTaskDetail(ProjectTaskVM model, HttpPostedFileBase statusFile)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var _ExTask = dbContext.ProjectTasks.FirstOrDefault(t => t.tas_Id == model.tas_Id);
                if (_ExTask != null)
                {
                    _ExTask.tas_pro_ProjectId = model.tas_pro_ProjectId;
                    _ExTask.tas_mil_id = model.tas_mil_id;
                    _ExTask.tas_Name = model.tas_Name;
                    _ExTask.tas_AssignedTo = model.tas_AssignedTo;
                    _ExTask.tas_PlannedStartDate = model.tas_PlannedStartDate;
                    _ExTask.tas_PlannedEndDate = model.tas_PlannedEndDate;
                    _ExTask.tas_LastModifiedDate = DateTime.Now;
                    _ExTask.tas_UpdatedBy = _UserInfo.UserID.ToString();
                    dbContext.SaveChanges();
                }
                else
                {
                    var _Task = new ProjectTask
                    {
                        tas_pro_ProjectId = model.tas_pro_ProjectId,
                        tas_mil_id = model.tas_mil_id,
                        tas_Name = model.tas_Name,
                        tas_AssignedTo = model.tas_AssignedTo,
                        tas_PlannedStartDate = model.tas_PlannedStartDate,
                        tas_PlannedEndDate = model.tas_PlannedEndDate,
                        tas_SytemCreatedDate = DateTime.Now,
                        tas_AddedBy = _UserInfo.UserID.ToString(),
                        tas_IsActive = 1,
                        tas_Status = 1
                    };
                    dbContext.ProjectTasks.Add(_Task);
                    dbContext.SaveChanges();
                    model.tas_Id = _Task.tas_Id;
                }

                if (statusFile != null && statusFile.ContentLength > 0)
                {
                    UploadInvoiceDocument("PROJECTTASKS", model.tas_pro_ProjectId.ToString(), model.tas_mil_id.ToString(), "ProjectTask", statusFile);
                }

                return model;
            }
        }

        public DataSourceResult GetContractBondDropDownAsDataSource(DataSourceRequest request, DropDownViewModel model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                //var List = (from cb in dbContext.pro_Tran_Project
                //            join pr in dbContext.ProjectInfoes on cb.TranPro_pro_ProjectId equals pr.pro_ProjectId
                //            select new DropDownViewModel
                //            {
                //                Id = cb.TranPro_Id,
                //                RefId = pr.CircleCodeUID,
                //                Text = cb.TranPro_CBNumber,
                //                Value = cb.TranPro_Id.ToString(),
                //                RefName = pr.pro_Name
                //            });
                var List = (from cb in dbContext.ProjectInformations
                            where cb.ProjectStatusId == 1 && (model.RefId == null || cb.DivisionId == model.RefId)
                            select new DropDownViewModel
                            {
                                Id = cb.ProjectId,
                                RefId = cb.DivisionId,
                                Text = cb.ContractBondNo,
                                Value = cb.ProjectId.ToString(),
                                RefName = cb.ProjectName,
                                StartDate = cb.StartDate,
                                EndDate = cb.EndDate
                            });
                return List?.ToDataSourceResult(request);
            }
        }

        public DataSourceResult GetFinancialYearDropDownAsDataSource(DataSourceRequest request, DropDownViewModel model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                List<DropDownViewModel> FYList = new List<DropDownViewModel>();
                int _firstYear = 2012;
                int i = 13;
                int count = 1;
                var _lastYear = DateTime.Now.Year;
                while (_firstYear <= _lastYear)
                {
                    string _fy = _firstYear + "-" + i;
                    var _FY = new DropDownViewModel { Text = _fy, Value = _fy, RefId = count, IsActive = false };
                    FYList.Add(_FY);
                    _firstYear++;
                    i++;
                    count++;
                }

                var _CFY = dbContext.FinancialYears.FirstOrDefault(x => x.IsCurrentFinancialYear == true);
                FYList.FirstOrDefault(x => x.Text.Trim() == _CFY.FYYearCode.Trim()).IsActive = true;

                var data = FYList.OrderByDescending(x => x.RefId);

                return data.ToDataSourceResult(request);
            }
        }

        public DataSourceResult GetProjectInformationAsDataSource(DataSourceRequest request, ProjectInformationViewModel model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var list = (from pi in dbContext.ProjectInformations
                                //join wc in dbContext.WorkCodes on pi.WorkCodeId equals wc.WorkId
                            join dv in dbContext.DivisionMasters on pi.DivisionId equals dv.DivisionId
                            join dp in dbContext.DepartmentMasters on pi.DepartmentId equals dp.DepartmentId
                            from pt in dbContext.PMSConfigurations.Where(r => r.ConfigId == pi.ProjectTypeId && r.ConfigType == "ProjectType").DefaultIfEmpty()
                            let cfg = dbContext.PMSConfigurations.Where(r => r.ConfigId == pi.ProjectAwardTypeId && r.ConfigType == "Work_Award_Through").FirstOrDefault()
                            let cfgps = dbContext.PMSConfigurations.Where(r => r.ConfigId == pi.ProjectStatusId && r.ConfigType == "Project_Status").FirstOrDefault()
                            let cfgas = dbContext.PMSConfigurations.Where(r => r.ConfigId == pi.ApproverStatusId && r.ConfigType.ToUpper() == "APPROVER_STATUS").FirstOrDefault()
                            let wc = dbContext.WorkCodes.FirstOrDefault(x => x.WorkId == pi.WorkCodeId)
                            let pat = dbContext.PartyMasters.FirstOrDefault(p => p.PartyId == pi.PartyId)
                            let usr = dbContext.VUApplicationUsers.FirstOrDefault(u => u.UserRefId == pi.ProjectApproverId)
                            let bzt = dbContext.VUWorkCodeBudgetBalances.FirstOrDefault(z => z.WorkCodeId == pi.WorkCodeId)
                            where DivisionList.Contains(pi.DivisionId.Value)
                              && (model.DivisionId == null || pi.DivisionId == model.DivisionId)
                              && (model.WorkCodeId == null || pi.WorkCodeId == model.WorkCodeId)
                              && (model.ProjectTypeId == null || pi.ProjectTypeId == model.ProjectTypeId)
                              && (model.ProjectStatusId == null || pi.ProjectStatusId == model.ProjectStatusId)
                              && (model.FinancialYearCode == null || pi.FinancialYearCode == model.FinancialYearCode)
                            select new ProjectInformationViewModel
                            {
                                Id = pi.Id,
                                ProjectId = pi.ProjectId,
                                DepartmentId = pi.DepartmentId,
                                Department = dp.DepartmentName,
                                DivisionId = pi.DivisionId,
                                Division = dv.DivisionName,
                                WorkCodeId = pi.WorkCodeId,
                                WorkCode = wc != null ? wc.WorkCodeId : "",
                                WorkCodeDescription = wc != null ? wc.WorkCodeDescription : "",
                                ProjectName = pi.ProjectName,
                                ProjectTypeId = pi.ProjectTypeId,
                                ProjectType = pt.ConfigValue,
                                JobNo = pi.JobNo,
                                ContractBondNo = pi.ContractBondNo,
                                CBReferenceCode = pi.CBReferenceCode,
                                ProjectLocation = pi.ProjectLocation,
                                Description = pi.Description,
                                Duration = pi.Duration,
                                StartDate = pi.StartDate,
                                EndDate = pi.EndDate,
                                PartyId = pi.PartyId,
                                PartyCode = pat != null ? pat.PartyCode : "",
                                PartyName = pat != null ? pat.PartyName : "",
                                JrEngineer = pi.JrEngineer,
                                AsstEngineer = pi.AsstEngineer,
                                SrEngineer = pi.SrEngineer,
                                TenderDate = pi.TenderDate,
                                TenderSanctionDate = pi.TenderSanctionDate,
                                TenderAmount = pi.TenderAmount,
                                EstimatedCost = pi.EstimatedCost,
                                BondAmount = pi.BondAmount,
                                GSTAmount = pi.GSTAmount,
                                TotalBondAmount = pi.TotalBondAmount,
                                RevisedBondAmount = pi.RevisedBondAmount,
                                EMD_Amount = pi.EMD_Amount,
                                EMD_DepositDate = pi.EMD_DepositDate,
                                EMD_TransactionNo = pi.EMD_TransactionNo,
                                IsVillageProject = pi.IsVillageProject,
                                IsSpecialProject = pi.IsSpecialProject,
                                CompletionExtDate = pi.CompletionExtDate,
                                CompletionDate = pi.CompletionDate,
                                BOQAmount = pi.BOQAmount,
                                CessRate = pi.CessRate,
                                NIT_Tender_Variance = pi.NIT_Tender_Variance,
                                NIT_Amount = pi.NIT_Amount,
                                NIT_SanctionDate = pi.NIT_SanctionDate,
                                NIT_ApprovalDate = pi.NIT_ApprovalDate,
                                NIT_MemberI = pi.NIT_MemberI,
                                NIT_MemberII = pi.NIT_MemberII,
                                NIT_MemberIII = pi.NIT_MemberIII,
                                NIT_MemberIV = pi.NIT_MemberIV,
                                NIT_MemberV = pi.NIT_MemberV,
                                Closure_Date = pi.Closure_Date,
                                Closure_Amount = pi.Closure_Amount,
                                Closure_DefaultMemo = pi.Closure_DefaultMemo,
                                Closure_SecurityAmount = pi.Closure_SecurityAmount,
                                Closure_TimeExtPenalty = pi.Closure_TimeExtPenalty,
                                Closure_WithheldAmount = pi.Closure_WithheldAmount,
                                Closure_OtherRecovery = pi.Closure_OtherRecovery,
                                Closure_PojectCompletionDate = pi.Closure_PojectCompletionDate,
                                Closure_JrManager = pi.Closure_JrManager,
                                Closure_Manager = pi.Closure_Manager,
                                Closure_SrManager = pi.Closure_SrManager,
                                Closure_IsApproved = pi.Closure_IsApproved,
                                Closure_ApprovalDate = pi.Closure_ApprovalDate,
                                Closure_ApproverId = pi.Closure_ApproverId,
                                Closure_ApproverRemark = pi.Closure_ApproverRemark,
                                ProjectStatusId = pi.ProjectStatusId,
                                ProjectStatus = cfgps != null ? cfgps.ConfigValue : "",
                                IsActive = pi.IsActive,
                                ProjectApproverId = pi.ProjectApproverId,
                                ProjectApprover = usr.FullName,
                                ProjectApprovalDate = pi.ProjectApprovalDate,
                                ProjectAwardTypeId = pi.ProjectAwardTypeId,
                                ProjectAwardType = cfg.ConfigValue,
                                ProjectRemarks = pi.ProjectRemarks,
                                ApproverStatusId = pi.ApproverStatusId,
                                ApproverStatus = cfgas != null ? cfgas.ConfigValue : "",
                                ApproverRemarks = pi.ApproverRemarks,
                                FinancialYearCode = pi.FinancialYearCode,
                                CreatedDate = pi.CreatedDate,
                                CreatedBy = pi.CreatedBy,
                                UserRefId = _UserInfo.UserID,
                                BankName = pat != null ? pat.BankName : "",
                                BranchAddress = pat != null ? pat.BranchName : "",
                                IFSC = pat != null ? pat.IFSCode : "",
                                AccountNo = pat != null ? pat.PartyAcno : "",
                                WCProposedBudget = bzt != null ? bzt.ProposedBudget : 0,
                                WCRevisedBudget = bzt != null ? bzt.RevisedBudget : 0,
                                WCBudgetAmount = bzt != null ? bzt.RevisedBudget : 0,
                                WCBudgetBalance = bzt != null ? bzt.BudgetBalance : 0,
                                WCEstimatedBudgetBalance = bzt != null ? bzt.EstimatedBudgetBalance : 0
                            });
                return list?.ToDataSourceResult(request);
            }
        }

        public ProjectInformationViewModel GetProjectInformationDetailById(ProjectInformationViewModel model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var list = (from pi in dbContext.ProjectInformations
                                //join wc in dbContext.WorkCodes on pi.WorkCodeId equals wc.WorkId
                            join dv in dbContext.DivisionMasters on pi.DivisionId equals dv.DivisionId
                            join dp in dbContext.DepartmentMasters on pi.DepartmentId equals dp.DepartmentId
                            from pt in dbContext.PMSConfigurations.Where(r => r.ConfigId == pi.ProjectTypeId && r.ConfigType.ToUpper() == "PROJECTTYPE").DefaultIfEmpty()
                            let cfg = dbContext.PMSConfigurations.Where(r => r.ConfigId == pi.ProjectAwardTypeId && r.ConfigType.ToUpper() == "WORK_AWARD_THROUGH").FirstOrDefault()
                            let cfgps = dbContext.PMSConfigurations.Where(r => r.ConfigId == pi.ProjectStatusId && r.ConfigType.ToUpper() == "PROJECT_STATUS").FirstOrDefault()
                            let cfgap = dbContext.PMSConfigurations.Where(r => r.ConfigId == pi.ApproverStatusId && r.ConfigType.ToUpper() == "APPROVER_STATUS").FirstOrDefault()
                            let wc = dbContext.WorkCodes.FirstOrDefault(x => x.WorkId == pi.WorkCodeId)
                            let pat = dbContext.PartyMasters.FirstOrDefault(p => p.PartyId == pi.PartyId)
                            let usr = dbContext.VUApplicationUsers.FirstOrDefault(u => u.UserRefId == pi.ProjectApproverId)
                            where pi.ProjectId == model.ProjectId
                            select new ProjectInformationViewModel
                            {
                                Id = pi.Id,
                                ProjectId = pi.ProjectId,
                                DepartmentId = pi.DepartmentId,
                                Department = dp.DepartmentName,
                                DivisionId = pi.DivisionId,
                                Division = dv.DivisionName,
                                DivisionCode = dv.DivisionCode,
                                WorkCodeId = pi.WorkCodeId,
                                WorkCode = wc != null ? wc.WorkCodeId : "",
                                WorkCodeDescription = wc != null ? wc.WorkCodeDescription : "",
                                ProjectName = pi.ProjectName,
                                ProjectTypeId = pi.ProjectTypeId,
                                ProjectType = pt.ConfigValue,
                                ProjectTypeCode = pt.ConfigCode,
                                JobNo = pi.JobNo,
                                ContractBondNo = pi.ContractBondNo,
                                ProjectLocation = pi.ProjectLocation,
                                Description = pi.Description,
                                Duration = pi.Duration,
                                StartDate = pi.StartDate,
                                EndDate = pi.EndDate,
                                PartyId = pi.PartyId,
                                PartyCode = pat != null ? pat.PartyCode : "",
                                PartyName = pat != null ? pat.PartyName : "",
                                PartyAddress = pat != null ? pat.PartyAddress : "",
                                MobileNo = pat != null ? pat.MobileNo : "",
                                Email = pat != null ? pat.EmailId : "",
                                PAN = pat != null ? pat.PanNo : "",
                                GSTNo = pat != null ? pat.GSTNo : "",
                                BankName = pat != null ? pat.BankName : "",
                                BranchAddress = pat != null ? pat.BranchName : "",
                                IFSC = pat != null ? pat.IFSCode : "",
                                AccountNo = pat != null ? pat.PartyAcno : "",
                                JrEngineer = pi.JrEngineer,
                                AsstEngineer = pi.AsstEngineer,
                                SrEngineer = pi.SrEngineer,
                                TenderDate = pi.TenderDate,
                                TenderSanctionDate = pi.TenderSanctionDate,
                                TenderAmount = pi.TenderAmount,
                                EstimatedCost = pi.EstimatedCost,
                                BondAmount = pi.BondAmount,
                                GSTAmount = pi.GSTAmount,
                                TotalBondAmount = pi.TotalBondAmount,
                                VariationAmount = 0,
                                RevisedBondAmount = pi.RevisedBondAmount,
                                EMD_Amount = pi.EMD_Amount,
                                EMD_DepositDate = pi.EMD_DepositDate,
                                EMD_TransactionNo = pi.EMD_TransactionNo,
                                IsVillageProject = pi.IsVillageProject,
                                IsSpecialProject = pi.IsSpecialProject,
                                CompletionExtDate = pi.CompletionExtDate,
                                CompletionDate = pi.CompletionDate,
                                BOQAmount = pi.BOQAmount,
                                CessRate = pi.CessRate,
                                NIT_Tender_Variance = pi.NIT_Tender_Variance,
                                NIT_Amount = pi.NIT_Amount,
                                NIT_SanctionDate = pi.NIT_SanctionDate,
                                NIT_ApprovalDate = pi.NIT_ApprovalDate,
                                NIT_MemberI = pi.NIT_MemberI,
                                NIT_MemberII = pi.NIT_MemberII,
                                NIT_MemberIII = pi.NIT_MemberIII,
                                NIT_MemberIV = pi.NIT_MemberIV,
                                NIT_MemberV = pi.NIT_MemberV,
                                Closure_Date = pi.Closure_Date,
                                Closure_Amount = pi.Closure_Amount,
                                Closure_DefaultMemo = pi.Closure_DefaultMemo,
                                Closure_SecurityAmount = pi.Closure_SecurityAmount,
                                Closure_TimeExtPenalty = pi.Closure_TimeExtPenalty,
                                Closure_WithheldAmount = pi.Closure_WithheldAmount,
                                Closure_OtherRecovery = pi.Closure_OtherRecovery,
                                Closure_PojectCompletionDate = pi.Closure_PojectCompletionDate,
                                Closure_JrManager = pi.Closure_JrManager,
                                Closure_Manager = pi.Closure_Manager,
                                Closure_SrManager = pi.Closure_SrManager,
                                Closure_IsApproved = pi.Closure_IsApproved,
                                Closure_ApprovalDate = pi.Closure_ApprovalDate,
                                Closure_ApproverId = pi.Closure_ApproverId,
                                Closure_ApproverRemark = pi.Closure_ApproverRemark,
                                ApproverStatusId = pi.ApproverStatusId,
                                ApproverStatus = cfgap.ConfigValue,
                                ApproverRemarks = pi.ApproverRemarks,
                                ProjectStatusId = pi.ProjectStatusId,
                                ProjectStatus = cfgps.ConfigValue,
                                //ProjectStatus = pi.ProjectStatusId == 0 ? "DRAFT" : (pi.ProjectStatusId == 1 ? "ACTIVE" : (pi.ProjectStatusId == 2 ? "WAITING FOR APPROVAL" : (pi.ProjectStatusId == 3 ? "COSED" : "CANCELLED"))),
                                IsActive = pi.IsActive,
                                ProjectApproverId = pi.ProjectApproverId,
                                ProjectApprover = usr.FullName,
                                ProjectApprovalDate = pi.ProjectApprovalDate,
                                ProjectAwardTypeId = pi.ProjectAwardTypeId,
                                ProjectAwardType = cfg.ConfigValue,
                                BondTypeId = pi.ProjectAwardTypeId,
                                BondType = cfg.ConfigValue,
                                BondTypeCode = cfg.ConfigCode,
                                ProjectRemarks = pi.ProjectRemarks,
                                FinancialYearCode = pi.FinancialYearCode,
                                IsFinalBillPaid = pi.IsFinalBillPaid,
                                IsSecurityRefunded = pi.IsSecurityRefunded,
                                IsWithheldRefunded = pi.IsWithheldRefunded,
                                CBRefNo = pi.CBRefNo,
                                CBReferenceCode = pi.CBReferenceCode,
                                SanctionBy = pi.SanctionBy,
                                SanctionOfficer = pi.SanctionOfficer,
                                GISRefCode = pi.GISRefCode,
                                GISRefId = pi.GISRefId,
                                GISurl = pi.GISurl,
                                CreatedDate = pi.CreatedDate,
                                CreatedBy = pi.CreatedBy,
                                GemsPortalCode = pi.GemsPortalCode,
                                GemsContractDate = pi.GemsContractDate,
                                GemsContractNo = pi.GemsContractNo,
                                UserRefId = _UserInfo.UserID
                            }).FirstOrDefault();

                if (list != null)
                {
                    var _ExVariance = dbContext.ProjectVariations.Where(c => c.ProjectId == list.ProjectId).ToList();
                    if (_ExVariance != null && _ExVariance.Count > 0)
                    {
                        var _variance = _ExVariance.Sum(s => s.VariationAmount);
                        list.VariationAmount = _variance;
                    }

                    var data = dbContext.USP_ProjectPaidInvoiceSummaryReport(list.ProjectId, list.DivisionId, list.PartyId, null).ToList();
                    var _reports = MapperService.AutoMapperGenericsHelper<USP_ProjectPaidInvoiceSummaryReport_Result, USP_ProjectPaidInvoiceSummaryReportVM>.ConvertToListViewEntity(data);
                    if (_reports != null && _reports.Count > 0)
                    {
                        var _paidAmount = _reports.Sum(x => x.GrossAmount);
                        list.TotalPaidAmount = _paidAmount;
                    }

                    if (list.CompletionDate != null)
                    {
                        if (list.CompletionDate >= list.EndDate)
                        {
                            if (list.CompletionDate >= DateTime.Now)
                            {
                                list.IsInvoiceActive = true;
                            }
                            else
                            {
                                list.IsInvoiceActive = false;
                            }
                        }
                        else
                        {
                            if (list.EndDate >= DateTime.Now)
                            {
                                list.IsInvoiceActive = true;
                            }
                            else
                            {
                                list.IsInvoiceActive = false;
                            }
                        }
                    }
                    else
                    {
                        if (list.EndDate >= DateTime.Now)
                        {
                            list.IsInvoiceActive = true;
                        }
                        else
                        {
                            list.IsInvoiceActive = false;
                        }
                    }
                }
                return list;
            }
        }

        public DataSourceResult GetProjectInvoiceAsDataSource(DataSourceRequest request, ProjectInvoiceViewModel model)
        {
            using (var _dbContext = new NoidaPMSEntities())
            {
                var list = (from pi in _dbContext.ProjectInvoiceInfoes
                            join pr in _dbContext.ProjectInformations on pi.ProjectId equals pr.ProjectId
                            join dp in _dbContext.DepartmentMasters on pi.DepartmentId equals dp.DepartmentId
                            join dv in _dbContext.DivisionMasters on pi.DivisionId equals dv.DivisionId
                            join wc in _dbContext.WorkCodes on pi.WorkCodeId equals wc.WorkId
                            join pt in _dbContext.PartyMasters on pi.PartyId equals pt.PartyId
                            let apr = _dbContext.VUApplicationUsers.FirstOrDefault(c => c.UserRefId == pi.ApproverId)
                            where DivisionList.Contains(pi.DivisionId.Value)
                            && (model.ProjectId == null || pi.ProjectId == model.ProjectId)
                            && (model.DivisionId == null || pi.DivisionId == model.DivisionId)
                            && (model.WorkCodeId == null || pi.WorkCodeId == model.WorkCodeId)
                            && (model.RefundTypeId == null || pi.RefundTypeId == model.RefundTypeId)
                            && (model.StatusId == null || pi.StatusId == model.StatusId)
                            && (model.FinancialYearCode == null || pi.FinancialYearCode.Trim() == model.FinancialYearCode.Trim())
                            select new ProjectInvoiceViewModel
                            {
                                Id = pi.Id,
                                ProjectId = pi.ProjectId,
                                ContractBondNo = pi.ContractBondNo,
                                ProjectName = pr.ProjectName,
                                DepartmentId = pi.DepartmentId,
                                Department = dp.DepartmentName,
                                DivisionId = pi.DivisionId,
                                Division = dv.DivisionName,
                                WorkCodeId = pi.WorkCodeId,
                                WorkCode = wc.WorkCodeId,
                                WorkCodeDescription = wc.WorkCodeDescription,
                                PartyId = pi.PartyId,
                                PartyCode = pt.PartyCode,
                                PartyName = pt.PartyName,
                                MobileNo = pt.MobileNo,
                                Email = pt.EmailId,
                                PAN = pt.PanNo,
                                GSTNo = pt.GSTNo,
                                BankName = pi.BankName,
                                BranchAddress = pi.BranchAddress,
                                IFSC = pi.IFSC,
                                AccountNo = pi.AccountNo,
                                InvoiceNo = pi.InvoiceNo,
                                InvoiceDate = pi.InvoiceDate,
                                TotalUptodateAmount = pi.TotalUptodateAmount,
                                LastPaidAmount = pi.LastPaidAmount,
                                PayableAmount = pi.PayableAmount,
                                TaxableAmount = pi.TaxableAmount,
                                GSTAmount = pi.GSTAmount,
                                GrossAmount = pi.GrossAmount,
                                PermanentDeduction = pi.PermanentDeduction,
                                PermanentDeductionReason = pi.PermanentDeductionReason,
                                WithheldAmount = pi.WithheldAmount,
                                WithheldReason = pi.WithheldReason,
                                StatusId = pi.StatusId,
                                Status = pi.StatusId == 1 ? "INITIATED" : (pi.StatusId == 2 ? "APPROVED" : (pi.StatusId == 3 ? "REJECTED" : "INITIATED")),
                                IsActive = pi.IsActive,
                                IsFinalBill = pi.IsFinalBill,
                                BillNo = pi.BillNo,
                                Description = pi.Description,
                                EntryDate = pi.EntryDate,
                                OriginatorId = pi.OriginatorId,
                                ApproverId = pi.ApproverId,
                                Approver = apr.FullName,
                                ApprovalDate = pi.ApprovalDate,
                                ApproverRemarks = pi.ApproverRemarks,
                                BondTypeId = pi.BondTypeId,
                                BondType = "CONTRACT BOND",
                                EMD = pi.EMD,
                                SecurityAmount = pi.SecurityAmount,
                                WithheldRefund = pi.WithheldRefund,
                                InvoiceTypeId = pi.RefundTypeId != null ? 2 : 1,
                                InvoiceType = pi.RefundTypeId == null ? (pi.IsFinalBill == 1 ? "FINAL" : "RUNNING") : (pi.RefundTypeId == 1 ? "WITHHELD" : (pi.RefundTypeId == 2 ? "EMD/SECURITY" : "WITHHELD/EMD/SECURITY")),
                                FinancialYearCode = pi.FinancialYearCode,
                                RefundTypeId = pi.RefundTypeId,
                                RefundType = pi.RefundTypeId == 1 ? "EMD" : (pi.RefundTypeId == 2 ? "SECURITY" : "OTHER"),
                                UserRefId = _UserInfo.UserID,
                                InvoiceCode = pi.InvoiceCode
                            });
                return list?.ToDataSourceResult(request);
            }
        }

        public ProjectInvoiceViewModel GetProjectInvoiceDetailById(ProjectInvoiceViewModel model)
        {
            using (var _dbContext = new NoidaPMSEntities())
            {
                var list = (from pi in _dbContext.ProjectInvoiceInfoes
                            join pr in _dbContext.ProjectInformations on pi.ProjectId equals pr.ProjectId
                            join dp in _dbContext.DepartmentMasters on pi.DepartmentId equals dp.DepartmentId
                            join dv in _dbContext.DivisionMasters on pi.DivisionId equals dv.DivisionId
                            join wc in _dbContext.WorkCodes on pi.WorkCodeId equals wc.WorkId
                            join pt in _dbContext.PartyMasters on pi.PartyId equals pt.PartyId
                            let apr = _dbContext.VUApplicationUsers.FirstOrDefault(c => c.UserRefId == pi.ApproverId)
                            let bb = _dbContext.VUWorkCodeBudgetBalances.FirstOrDefault(b => b.WorkCodeId == pr.WorkCodeId)
                            where pi.Id == model.Id
                            select new ProjectInvoiceViewModel
                            {
                                Id = pi.Id,
                                ProjectId = pi.ProjectId,
                                ContractBondNo = pi.ContractBondNo,
                                ProjectName = pr.ProjectName,
                                DepartmentId = pi.DepartmentId,
                                Department = dp.DepartmentName,
                                DivisionId = pi.DivisionId,
                                Division = dv.DivisionName,
                                WorkCodeId = pi.WorkCodeId,
                                WorkCode = wc.WorkCodeId,
                                WorkCodeDescription = wc.WorkCodeDescription,
                                PartyId = pi.PartyId,
                                PartyCode = pt.PartyCode,
                                PartyName = pt.PartyName,
                                MobileNo = pt.MobileNo,
                                Email = pt.EmailId,
                                PAN = pt.PanNo,
                                GSTNo = pt.GSTNo,
                                BankName = pi.BankName,
                                BranchAddress = pi.BranchAddress,
                                IFSC = pi.IFSC,
                                AccountNo = pi.AccountNo,
                                InvoiceNo = pi.InvoiceNo,
                                InvoiceDate = pi.InvoiceDate,
                                TotalUptodateAmount = pi.TotalUptodateAmount,
                                LastPaidAmount = pi.LastPaidAmount,
                                PayableAmount = pi.PayableAmount,
                                TaxableAmount = pi.TaxableAmount,
                                GSTAmount = pi.GSTAmount,
                                GrossAmount = pi.GrossAmount,
                                PermanentDeduction = pi.PermanentDeduction,
                                PermanentDeductionReason = pi.PermanentDeductionReason,
                                WithheldAmount = pi.WithheldAmount,
                                WithheldReason = pi.WithheldReason,
                                StatusId = pi.StatusId,
                                Status = pi.StatusId == 1 ? "APPROVED" : (pi.StatusId == 2 ? "WAITING FOR APPROVAL" : (pi.StatusId == 3 ? "REJECTED" : "INITIATED")),
                                IsActive = pi.IsActive,
                                IsFinalBill = pi.IsFinalBill,
                                BillNo = pi.BillNo,
                                Description = pi.Description,
                                EntryDate = pi.EntryDate,
                                OriginatorId = pi.OriginatorId,
                                ApproverId = pi.ApproverId,
                                Approver = apr.FullName,
                                ApprovalDate = pi.ApprovalDate,
                                ApproverRemarks = pi.ApproverRemarks,
                                BondTypeId = pi.BondTypeId,
                                BondType = "CONTRACT BOND",
                                FinancialYearCode = pi.FinancialYearCode,
                                RefundTypeId = pi.RefundTypeId,
                                RefundType = pi.RefundTypeId == 1 ? "WITHHELD" : (pi.RefundTypeId == 2 ? "EMD/SECURITY" : "WITHHELD/EMD/SECURITY"),//1-WITHHELD
                                UserRefId = _UserInfo.UserID,
                                ProjectStatusId = pr.ProjectStatusId,
                                ApproverStatusId = pr.ApproverStatusId,
                                WithheldRefund = pr.Closure_WithheldAmount,
                                EMD = pr.EMD_Amount,
                                SecurityAmount = pr.Closure_SecurityAmount,
                                InvoiceTypeId = pi.InvoiceTypeId,
                                InvoiceType = pi.InvoiceTypeId == 1 ? "RUNNING" : (pi.InvoiceTypeId == 2 ? "FINAL" : (pi.InvoiceTypeId == 3 ? "REFUND" : "GENERAL")),
                                InvoiceCode = pi.InvoiceCode,
                                BondAmount = pr.BondAmount,
                                BondGSTAmount = pr.GSTAmount,
                                TotalBondAmount = pr.TotalBondAmount,
                                TotalRefundAmount = (pr.EMD_Amount != null ? pr.EMD_Amount : 0) + (pr.Closure_SecurityAmount != null ? pr.Closure_SecurityAmount : 0) + (pr.Closure_WithheldAmount != null ? pr.Closure_WithheldAmount : 0),
                                BudgetAmount = bb.RevisedBudget,
                                BudgetBalance = bb.EstimatedBudgetBalance
                            }).FirstOrDefault();
                if (list != null)
                {
                    var data = _dbContext.USP_ProjectPaidInvoiceSummaryReport(list.ProjectId, list.DivisionId, list.PartyId, null).ToList();
                    var _reports = MapperService.AutoMapperGenericsHelper<USP_ProjectPaidInvoiceSummaryReport_Result, USP_ProjectPaidInvoiceSummaryReportVM>.ConvertToListViewEntity(data);
                    if (_reports != null && _reports.Count > 0)
                    {
                        var total = _reports.Sum(x => x.GrossAmount);
                        list.TotalPaidAmount = total;
                    }
                }

                if (list != null)
                {
                    string _ordertype = "CONTRACTBOND";
                    string _projectd = list.ProjectId.ToString();
                    string _invoiceNo = list.InvoiceNo;
                    if (Directory.Exists(System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["UploadedProjectFilesPath"] + "/" + _ordertype)))
                    {
                        if (Directory.Exists(System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["UploadedProjectFilesPath"] + "/" + _ordertype + "/" + _projectd)))
                        {
                            if (Directory.Exists(System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["UploadedProjectFilesPath"] + "/" + _ordertype + "/" + _projectd + "/" + _invoiceNo)))
                            {
                                var _dirpath = System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["UploadedProjectFilesPath"] + "/" + _ordertype + "/" + _projectd + "/" + _invoiceNo);

                                if (_dirpath != null)
                                {
                                    string _filename = string.Empty;
                                    string _folderPath = _ordertype;
                                    string[] fils = Directory.GetFiles(_dirpath);
                                    if (fils != null && fils.Count() > 0)
                                    {
                                        foreach (var fl in fils)
                                        {
                                            var ufile = fl.Split('\\');
                                            _filename = ufile[ufile.Length - 1];

                                            list.InvoiceDocPath = _folderPath + "/" + _projectd + "/" + _invoiceNo + "/" + _filename;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                return list;
            }
        }

        public DataSourceResult GetWorkSupplyOrderAsDataSource(DataSourceRequest request, WorkSupplyOrderViewModel model)
        {
            using (var _dbContext = new NoidaPMSEntities())
            {
                var list = (from wso in _dbContext.WorkAndSupplyOrderInfoes
                            join dpt in _dbContext.DepartmentMasters on wso.DepartmentId equals dpt.DepartmentId
                            join dvz in _dbContext.DivisionMasters on wso.DivisionId equals dvz.DivisionId
                            let wcd = _dbContext.WorkCodes.FirstOrDefault(w => w.WorkId == wso.WorkCodeId)
                            let pat = _dbContext.PartyMasters.FirstOrDefault(u => u.PartyId == wso.PartyId)
                            let apr = _dbContext.VUApplicationUsers.FirstOrDefault(u => u.UserRefId == wso.ApproverId)
                            let cfg = _dbContext.PMSConfigurations.FirstOrDefault(c => c.ConfigType.ToUpper() == "ORDER_TYPE" && c.ConfigId == wso.OrderTypeId)
                            where DivisionList.Contains(wso.DivisionId.Value)
                            && (model.DivisionId == null || wso.DivisionId == model.DivisionId)
                            && (model.OrderTypeId == null || wso.OrderTypeId == model.OrderTypeId)
                            && (model.WorkCodeId == null || wso.WorkCodeId == model.WorkCodeId)
                            && (model.PartyId == null || wso.PartyId == model.PartyId)
                            && (model.FinancialYearCode == null || wso.FinancialYearCode == model.FinancialYearCode)
                            select new WorkSupplyOrderViewModel
                            {
                                OrderId = wso.OrderId,
                                DepartmentId = wso.DepartmentId,
                                Department = dpt.DepartmentName,
                                DivisionId = wso.DivisionId,
                                Division = dvz.DivisionName,
                                WorkCodeId = wso.WorkCodeId,
                                WorkCode = wcd.WorkCodeId,
                                WorkCodeDescription = wcd.WorkCodeDescription,
                                OrderTypeId = wso.OrderTypeId,
                                OrderType = cfg != null ? cfg.ConfigValue : "OTHER",
                                //OrderType = wso.OrderTypeId == 2 ? "WORK ORDER" : (wso.OrderTypeId == 3 ? "SUPPLY ORDER" : (wso.OrderTypeId == 7 ? "LABOUR PAYMENT" : (wso.OrderTypeId == 8 ? "PERSONAL IMPREST" : (wso.OrderTypeId == 9 ? "ELECTRICITY BILL" : (wso.OrderTypeId == 10 ? "PETROLEUM EXPENSE" : (wso.OrderTypeId == 11 ? "CONSULTANCY" : "OTHER")))))),
                                OrderDate = wso.OrderDate,
                                JobNo = wso.JobNo,
                                SupplyOrderName = wso.SupplyOrderName,
                                Description = wso.Description,
                                StartDate = wso.StartDate,
                                EndDate = wso.EndDate,
                                CompletionDate = wso.CompletionDate,
                                EstimatedAmount = wso.EstimatedAmount,
                                VariationAmount = wso.VariationAmount,
                                OrderAmount = wso.OrderAmount,
                                EMDAmount = wso.EMDAmount,
                                EPFAmount = wso.EPFAmount,
                                ESIAmount = wso.ESIAmount,
                                TaxableAmount = wso.TaxableAmount,
                                GSTAmount = wso.GSTAmount,
                                GrossAmount = wso.GrossAmount,
                                PartyId = wso.PartyId,
                                PartyCode = pat.PartyCode,
                                PartyName = pat.PartyName,
                                PartyAddress = pat.PartyAddress,
                                MobileNo = pat.MobileNo,
                                Email = pat.MobileNo,
                                PAN = pat.PanNo,
                                GSTNo = pat.GSTNo,
                                BankName = pat.BankName,
                                BranchAddress = pat.BranchName,
                                IFSC = pat.IFSCode,
                                AccountNo = pat.PartyAcno,
                                ApproverI = wso.ApproverI,
                                ApproverII = wso.ApproverII,
                                ApproverIII = wso.ApproverIII,
                                IsActive = wso.IsActive,
                                StatusId = wso.StatusId,
                                Status = wso.StatusId == 1 ? "INITIATED" : (wso.StatusId == 2 ? "APPROVED" : (wso.StatusId == 3 ? "REJECTED" : "PENDING")),
                                ApproverId = wso.ApproverId,
                                Approver = apr != null ? apr.FullName : "",
                                ApprovalDate = wso.ApprovalDate,
                                Remarks = wso.Remarks,
                                FinancialYearCode = wso.FinancialYearCode,
                                UserRefId = _UserInfo.UserID,
                                InvoiceCode = wso.InvoiceCode,
                                SanctionBy = wso.SanctionBy,
                                SanctionOfficer = wso.SanctionOfficer,
                                SanctionDate = wso.SanctionDate,
                                OrderCode = wso.OrderCode,
                                OrderNo = wso.OrderNo,
                                OrderFYCode = wso.OrderFYCode,
                                GISurl = wso.GISurl,
                                CommisionRate = wso.CommisionRate,
                                EmployerCommission = wso.EmployerCommission,
                                Compensation = wso.Compensation,
                                Allowance = wso.Allowance
                            });
                return list?.ToDataSourceResult(request);
            }
        }

        public WorkSupplyOrderViewModel GetWorkSupplyOrderDetailById(WorkSupplyOrderViewModel model)
        {
            using (var _dbContext = new NoidaPMSEntities())
            {
                var list = (from wso in _dbContext.WorkAndSupplyOrderInfoes
                            join dpt in _dbContext.DepartmentMasters on wso.DepartmentId equals dpt.DepartmentId
                            join dvz in _dbContext.DivisionMasters on wso.DivisionId equals dvz.DivisionId
                            let wcd = _dbContext.WorkCodes.FirstOrDefault(w => w.WorkId == wso.WorkCodeId)
                            let pat = _dbContext.PartyMasters.FirstOrDefault(u => u.PartyId == wso.PartyId)
                            let apr = _dbContext.VUApplicationUsers.FirstOrDefault(u => u.UserRefId == wso.ApproverId)
                            let bgt = _dbContext.VUWorkCodeBudgetBalances.FirstOrDefault(w => w.WorkCodeId == wso.WorkCodeId)
                            let cfg = _dbContext.PMSConfigurations.FirstOrDefault(c => c.ConfigType.ToUpper() == "ORDER_TYPE" && c.ConfigId == wso.OrderTypeId)
                            where wso.OrderId == model.OrderId
                            select new WorkSupplyOrderViewModel
                            {
                                OrderId = wso.OrderId,
                                DepartmentId = wso.DepartmentId,
                                Department = dpt.DepartmentName,
                                DivisionId = wso.DivisionId,
                                Division = dvz.DivisionName,
                                DivisionCode = dvz.DivisionCode,
                                WorkCodeId = wso.WorkCodeId,
                                WorkCode = wcd.WorkCodeId,
                                WorkCodeDescription = wcd.WorkCodeDescription,
                                OrderTypeId = wso.OrderTypeId,
                                OrderType = cfg != null ? cfg.ConfigValue : "OTHER",
                                //OrderType = wso.OrderTypeId == 2 ? "WORK ORDER" : (wso.OrderTypeId == 3 ? "SUPPLY ORDER" : (wso.OrderTypeId == 7 ? "LABOUR PAYMENT" : (wso.OrderTypeId == 8 ? "PERSONAL IMPREST" : (wso.OrderTypeId == 9 ? "ELECTRICITY BILL" : (wso.OrderTypeId == 10 ? "PETROLEUM EXPENSE" : (wso.OrderTypeId == 11 ? "CONSULTANCY" : "OTHER")))))),
                                OrderDate = wso.OrderDate,
                                JobNo = wso.JobNo,
                                SupplyOrderName = wso.SupplyOrderName,
                                Description = wso.Description,
                                StartDate = wso.StartDate,
                                EndDate = wso.EndDate,
                                CompletionDate = wso.CompletionDate,
                                EstimatedAmount = wso.EstimatedAmount,
                                VariationAmount = wso.VariationAmount,
                                OrderAmount = wso.OrderAmount,
                                EMDAmount = wso.EMDAmount,
                                EPFAmount = wso.EPFAmount,
                                ESIAmount = wso.ESIAmount,
                                PartyId = wso.PartyId,
                                PartyCode = pat.PartyCode,
                                PartyName = pat.PartyName,
                                PartyAddress = pat.PartyAddress,
                                MobileNo = pat.MobileNo,
                                Email = pat.MobileNo,
                                PAN = pat.PanNo,
                                GSTNo = pat.GSTNo,
                                BankName = pat.BankName,
                                BranchAddress = pat.BranchName,
                                IFSC = pat.IFSCode,
                                AccountNo = pat.PartyAcno,
                                ApproverI = wso.ApproverI,
                                ApproverII = wso.ApproverII,
                                ApproverIII = wso.ApproverIII,
                                IsActive = wso.IsActive,
                                StatusId = wso.StatusId,
                                Status = wso.StatusId == 1 ? "INITIATED" : (wso.StatusId == 2 ? "APPROVED" : (wso.StatusId == 3 ? "REJECTED" : "PENDING")),
                                ApproverId = wso.ApproverId,
                                Approver = apr != null ? apr.FullName : "",
                                ApprovalDate = wso.ApprovalDate,
                                Remarks = wso.Remarks,
                                FinancialYearCode = wso.FinancialYearCode,
                                UserRefId = _UserInfo.UserID,
                                ApprovedBudget = bgt.ProposedBudget,
                                RevisedBudget = bgt.RevisedBudget,
                                BudgetAmount = bgt.RevisedBudget,
                                BalanceAmount = bgt.BudgetBalance,
                                EstimatedBalance = bgt.EstimatedBudgetBalance,
                                InvoiceCode = wso.InvoiceCode,
                                SanctionBy = wso.SanctionBy,
                                SanctionOfficer = wso.SanctionOfficer,
                                OrderCode = wso.OrderCode,
                                SanctionDate = wso.SanctionDate,
                                OrderNo = wso.OrderNo,
                                GISurl = wso.GISurl,
                                TaxableAmount = wso.TaxableAmount,
                                GSTAmount = wso.GSTAmount,
                                GrossAmount = wso.GrossAmount,
                                OrderFYCode = wso.OrderFYCode,
                                CommisionRate = wso.CommisionRate,
                                EmployerCommission = wso.EmployerCommission,
                                Compensation = wso.Compensation,
                                Allowance = wso.Allowance,
                                DebitAdjustment = wso.DebitAdjustment,
                                CreditAdjustment = wso.CreditAdjustment,
                                AdjustmentRemark = wso.AdjustmentRemark
                            }).FirstOrDefault();

                if (list != null)
                {
                    string _ordertype = list.OrderTypeId == 2 ? "WORKORDER" : (list.OrderTypeId == 3 ? "SUPPLYORDER" : "OTHER");
                    string _orderid = list.OrderId.ToString();
                    if (Directory.Exists(System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["UploadedProjectFilesPath"] + "/" + _ordertype)))
                    {
                        if (Directory.Exists(System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["UploadedProjectFilesPath"] + "/" + _ordertype + "/" + _orderid)))
                        {
                            if (Directory.Exists(System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["UploadedProjectFilesPath"] + "/" + _ordertype + "/" + _orderid + "/" + _orderid)))
                            {
                                var _dirpath = System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["UploadedProjectFilesPath"] + "/" + _ordertype + "/" + _orderid + "/" + _orderid);

                                if (_dirpath != null)
                                {
                                    string _filename = string.Empty;
                                    string _folderPath = _ordertype;
                                    string[] fils = Directory.GetFiles(_dirpath);
                                    if (fils != null && fils.Count() > 0)
                                    {
                                        foreach (var fl in fils)
                                        {
                                            var ufile = fl.Split('\\');
                                            _filename = ufile[ufile.Length - 1];

                                            string[] fltype = _filename.Split('.');
                                            if (fltype[0] == "ETender") list.TenderDocPath = _folderPath + "/" + _orderid + "/" + _orderid + "/" + _filename;
                                            if (fltype[0] == "BOQ") list.BOQDocPath = _folderPath + "/" + _orderid + "/" + _orderid + "/" + _filename;
                                            if (fltype[0] == "Order") list.OrderDocPath = _folderPath + "/" + _orderid + "/" + _orderid + "/" + _filename;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

                return list;
            }
        }

        public ProjectInformationViewModel SaveProjectDocuments(ProjectInformationViewModel model, HttpPostedFileBase projectDocument, HttpPostedFileBase bOQDocument, HttpPostedFileBase tenderDocument, HttpPostedFileBase extensionDocument, HttpPostedFileBase bondDocument, HttpPostedFileBase nITDocument)
        {
            if (projectDocument != null && projectDocument.ContentLength > 0)
            {
                UploadProjectDocument("Project", model.ProjectId.ToString(), "ProjectDetail", projectDocument);
            }
            if (bOQDocument != null && bOQDocument.ContentLength > 0)
            {
                UploadProjectDocument("BOQ", model.ProjectId.ToString(), "BOQ", bOQDocument);
            }
            if (tenderDocument != null && tenderDocument.ContentLength > 0)
            {
                UploadProjectDocument("Tender", model.ProjectId.ToString(), "ETender", tenderDocument);
            }
            if (extensionDocument != null && extensionDocument.ContentLength > 0)
            {
                UploadProjectDocument("Extension", model.ProjectId.ToString(), "TimeExtension", extensionDocument);
            }
            if (bondDocument != null && bondDocument.ContentLength > 0)
            {
                UploadProjectDocument("Contractor", model.ProjectId.ToString(), "ContractBond", bondDocument);
            }
            if (nITDocument != null && nITDocument.ContentLength > 0)
            {
                UploadProjectDocument("NIT", model.ProjectId.ToString(), "NIT", nITDocument);
            }
            return model;
        }

        public ProjectInvoiceViewModel SaveProjectInvoice(ProjectInvoiceViewModel model, HttpPostedFileBase invoiceDocument)
        {
            if (model.ActionType == "SAVEINVOICE")
            {
                model = SaveProjectInvoiceDetail(model, invoiceDocument);
            }
            if (model.ActionType == "SAVESTATUS")
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    var _ExInvoice = dbContext.ProjectInvoiceInfoes.FirstOrDefault(c => c.Id == model.Id);
                    _ExInvoice.ApprovalDate = DateTime.Now;
                    _ExInvoice.ApproverRemarks = model.ApproverRemarks;
                    _ExInvoice.StatusId = model.StatusId;

                    var _ExVoucherInv = dbContext.VoucherInvoiceMasters.FirstOrDefault(x => x.InvoiceCode == _ExInvoice.InvoiceCode);
                    if (_ExVoucherInv != null)
                    {
                        _ExVoucherInv.StatusId = model.StatusId == 2 ? 1 : 3;
                        _ExVoucherInv.ModifiedBy = _UserInfo.UserID;
                        _ExVoucherInv.ModifiedDate = DateTime.Now;
                        dbContext.SaveChanges();
                    }

                    var _ExBond = dbContext.ContractBondDetails.FirstOrDefault(x => x.InvoiceCode.Trim() == _ExInvoice.InvoiceCode.Trim());
                    if (_ExBond != null)
                    {
                        _ExBond.StatusId = model.StatusId == 2 ? 1 : 3;
                        _ExBond.IsActive = model.StatusId == 2 ? true : false;
                        dbContext.SaveChanges();
                    }
                    else
                    {
                        if (model.StatusId == 2)
                        {
                            var _project = dbContext.ProjectInformations.FirstOrDefault(x => x.ProjectId == _ExInvoice.ProjectId);
                            var _party = dbContext.PartyMasters.FirstOrDefault(p => p.PartyId == _ExInvoice.PartyId);
                            var _contractBond = new ContractBondDetail
                            {
                                ProjectId = _ExInvoice.ProjectId,
                                PMS_ProjectId = _ExInvoice.ProjectId,
                                DivisionId = _ExInvoice.DivisionId,
                                PartyId = _ExInvoice.PartyId,
                                PartyCode = _party.PartyCode,
                                PartyJobNo = _project.JobNo,
                                ContractBondNo = _ExInvoice.ContractBondNo,
                                WorkName = _project.ProjectName,
                                WorkCodeId = _ExInvoice.WorkCodeId,
                                EstimatedAmount = _project.EstimatedCost,
                                ContractBondAmount = _project.TotalBondAmount,
                                RevisedBondAmount = _project.RevisedBondAmount,
                                StartDate = _project.StartDate,
                                CompletionDate = _project.EndDate,
                                ActualCompletionDate = _project.CompletionDate,
                                TimeExtension = _project.CompletionExtDate,
                                StatusId = model.StatusId,
                                IsActive = true,
                                CreatedBy = _UserInfo.UserID,
                                CreatedDate = DateTime.Now,
                                Narration = _ExInvoice.Description,
                                VariationAmount = null,
                                BondTypeId = _ExInvoice.BondTypeId,
                                FinancialYearCode = _ExInvoice.FinancialYearCode,
                                InvoiceCode = _ExInvoice.InvoiceCode,
                                TaxableAmount = _ExInvoice.TaxableAmount,
                                GSTAmount = _ExInvoice.GSTAmount,
                                GrossAmount = _ExInvoice.GrossAmount
                            };
                            dbContext.ContractBondDetails.Add(_contractBond);
                            dbContext.SaveChanges();

                            SaveProjectVoucherInvoiceMaster(_ExInvoice);
                        }
                    }

                    dbContext.SaveChanges();
                    model.ReturnType = "SUCCESS";

                    ////sms
                    //string message = string.Format(NAMessages.SDServiceReqStatusChange, model.ServiceModel.RequestId, reqName);
                    //if (!string.IsNullOrEmpty(ServiceRequest.MobileNumber)) { ApplicationHelper.SendSMS(ServiceRequest.MobileNumber, message); }
                    //var _Party = dbContext.PartyMasters.FirstOrDefault(x => x.PartyId == _ExInvoice.PartyId);
                    //string message = string.Format(PMSMessage.BOND_INVOICE,_Party.PartyName,)
                    //to do
                    var _activity = new PMSActivityInfo
                    {
                        ActionType = "UPDATE",
                        ActionName = "UPDATE PROJECT INVOICE",
                        ControllerName = "PROJECT",
                        MethodName = "SAVE PROJECT INVOICE",
                        ActionDate = DateTime.Now,
                        Description = "SAVE PROJECT INVOICE DETAIL",
                        ReferenceId = model.PartyId,
                        ReferenceNo = model.PartyCode,
                        LoginUserId = _UserInfo.UserID,
                        UserName = _UserInfo.UserName,
                        LoginUser = (_UserInfo.FirstName + " " + (string.IsNullOrEmpty(_UserInfo.MiddleName) ? _UserInfo.LastName : (_UserInfo.MiddleName + " " + _UserInfo.LastName))),
                        JSONContent = JsonConvert.SerializeObject(model)
                    };

                    SavePMSActivityInfo(_activity);

                    //to do
                    _log.Info("[" + _UserInfo.UserName + "]" + _UserInfo.FullName + ", SAVE PROJECT INVOICE STATUS: " + JsonConvert.SerializeObject(model));

                    return model;
                }
            }

            return model;
        }

        private void SaveProjectVoucherInvoiceMaster(ProjectInvoiceInfo model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var _ExInvoice = dbContext.VoucherInvoiceMasters.FirstOrDefault(x => x.InvoiceCode.Trim() == model.InvoiceCode.Trim());
                var _Project = dbContext.ProjectInformations.FirstOrDefault(x => x.ProjectId == model.ProjectId);
                var _Party = dbContext.PartyMasters.FirstOrDefault(x => x.PartyId == model.PartyId);
                var _ExpInvoice = dbContext.ProjectInvoiceInfoes.FirstOrDefault(c => c.Id == model.Id);
                if (_ExInvoice == null)
                {
                    var _invoice = new VoucherInvoiceMaster
                    {
                        InvoiceRefId = model.ProjectId,
                        ProjectId = model.ProjectId,
                        InvoiceCode = model.InvoiceCode,
                        DivisionId = model.DivisionId,
                        BondTypeId = model.BondTypeId,
                        PartyId = model.PartyId,
                        PartyCode = _Party.PartyCode,
                        JobNo = _Project.JobNo,
                        WorkRefCode = _Project.CBReferenceCode,
                        BondReferenceNo = model.ContractBondNo,
                        WorkDescription = model.Description,
                        WorkCodeId = model.WorkCodeId,
                        EstimatedAmount = _Project.EstimatedCost,
                        BondAmount = _Project.TotalBondAmount,
                        //VariationAmount = model.VariationAmount,
                        RevisedAmount = _Project.RevisedBondAmount,
                        TaxableAmount = model.TaxableAmount,
                        GSTAmount = model.GSTAmount,
                        GrossAmount = model.GrossAmount,
                        StartDate = _Project.StartDate,
                        EndDate = _Project.EndDate,
                        CompletionDate = _Project.CompletionDate,
                        ExtensionDate = _Project.CompletionExtDate,
                        //InvoiceNo = model.InvoiceNo,
                        BillNo = model.BillNo,
                        OrderNo = model.BillNo,
                        StatusId = 1,
                        IsActive = true,
                        FinancialYearCode = model.FinancialYearCode,
                        SanctionOfficer = _Project.SanctionBy,
                        OfficerName = _Project.SanctionOfficer,
                        Narration = model.Description,
                        ApproverId = model.ApproverId,
                        InvoiceDate = model.ApprovalDate,
                        OrderDate = model.ApprovalDate,
                        BudgetAmount = _ExpInvoice.BudgetAmount,
                        BudgetBalance = _ExpInvoice.BudgetBalance,
                        EstimatedBalance = _ExpInvoice.BudgetBalance,
                        CreatedBy = _UserInfo.UserID,
                        CreatedDate = DateTime.Now
                    };
                    dbContext.VoucherInvoiceMasters.Add(_invoice);
                    dbContext.SaveChanges();

                    var _ExParty = dbContext.PartyMasters.FirstOrDefault(x => x.PartyId == _invoice.PartyId);
                    var _invParty = new VoucherInvoicePartyDetail
                    {
                        InvoiceRefId = _invoice.Id,
                        InvoiceCode = _invoice.InvoiceCode,
                        PartyId = _invoice.PartyId,
                        PartyCode = _invoice.PartyCode,
                        PartyAddress = _ExParty.PartyAddress,
                        PartyName = _ExParty.PartyName,
                        BankName = _ExParty.BankName,
                        BranchAddress = _ExParty.BranchName,
                        IFSC = _ExParty.IFSCode,
                        AccountNo = _ExParty.PartyAcno,
                        MobileNo = _ExParty.MobileNo,
                        Email = _ExParty.EmailId,
                        PAN = _ExParty.PanNo,
                        GSTNo = _ExParty.GSTNo,
                        PayAmount = _invoice.GrossAmount,
                        Description = _invoice.WorkDescription,
                        Remarks = "APPROVED",
                        IsActive = true,
                        CreatedBy = _UserInfo.UserID,
                        CreatedOn = DateTime.Now
                    };
                    dbContext.VoucherInvoicePartyDetails.Add(_invParty);
                    dbContext.SaveChanges();
                }
            }
        }

        private ProjectInvoiceViewModel SaveProjectInvoiceDetail(ProjectInvoiceViewModel model, HttpPostedFileBase invoiceDocument)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var _ExInvoice = dbContext.ProjectInvoiceInfoes.FirstOrDefault(i => i.Id == model.Id);
                if (_ExInvoice != null)
                {
                    _ExInvoice.ContractBondNo = model.ContractBondNo;
                    _ExInvoice.DepartmentId = model.DepartmentId;
                    //_ExInvoice.DivisionId = model.DivisionId;
                    _ExInvoice.WorkCodeId = model.WorkCodeId;
                    _ExInvoice.PartyId = model.PartyId;
                    _ExInvoice.BankName = model.BankName;
                    _ExInvoice.BranchAddress = model.BranchAddress;
                    _ExInvoice.IFSC = model.IFSC;
                    _ExInvoice.AccountNo = model.AccountNo;
                    _ExInvoice.InvoiceNo = model.InvoiceNo;
                    _ExInvoice.InvoiceDate = model.InvoiceDate;
                    _ExInvoice.TotalUptodateAmount = model.TotalUptodateAmount;
                    _ExInvoice.LastPaidAmount = model.LastPaidAmount;
                    _ExInvoice.PayableAmount = model.PayableAmount;
                    _ExInvoice.TaxableAmount = model.TaxableAmount;
                    _ExInvoice.GSTAmount = model.GSTAmount;
                    _ExInvoice.GrossAmount = model.GrossAmount;
                    _ExInvoice.PermanentDeduction = model.PermanentDeduction;
                    _ExInvoice.PermanentDeductionReason = model.PermanentDeductionReason;
                    _ExInvoice.WithheldAmount = model.WithheldAmount;
                    _ExInvoice.WithheldReason = model.WithheldReason;
                    _ExInvoice.StatusId = 1;
                    _ExInvoice.IsActive = 1;
                    _ExInvoice.IsFinalBill = model.IsFinalBill;
                    _ExInvoice.BillNo = model.BillNo;
                    _ExInvoice.Description = model.Description;
                    _ExInvoice.ApproverId = model.ApproverId == null ? _ExInvoice.ApproverId : model.ApproverId;
                    _ExInvoice.ModifiedBy = _UserInfo.UserID.ToString();
                    _ExInvoice.ModifiedDate = DateTime.Now;
                    _ExInvoice.BondTypeId = model.BondTypeId;
                    _ExInvoice.FinancialYearCode = model.FinancialYearCode;
                    _ExInvoice.BudgetAmount = model.BudgetAmount;
                    _ExInvoice.BudgetBalance = model.BudgetBalance;
                    _ExInvoice.BondAmount = model.BondAmount;
                    _ExInvoice.BondBalance = model.BondBalance;

                    if (model.InvoiceTypeId == 3)
                    {
                        _ExInvoice.RefundTypeId = model.RefundTypeId;
                        _ExInvoice.EMD = model.EMD;
                        _ExInvoice.SecurityAmount = model.SecurityAmount;
                        _ExInvoice.WithheldRefund = model.WithheldRefund;
                    }

                    dbContext.SaveChanges();
                    model.ReturnType = "SUCCESS";
                    model.Message = "SUCCESS";

                    //to do
                    var _activity = new PMSActivityInfo
                    {
                        ActionType = "UPDATE",
                        ActionName = "UPDATE PROJECT INVOICE",
                        ControllerName = "PROJECT",
                        MethodName = "SAVE PROJECT INVOICE",
                        ActionDate = DateTime.Now,
                        Description = "SAVE PROJECT INVOICE DETAIL",
                        ReferenceId = model.PartyId,
                        ReferenceNo = model.PartyCode,
                        LoginUserId = _UserInfo.UserID,
                        UserName = _UserInfo.UserName,
                        LoginUser = (_UserInfo.FirstName + " " + (string.IsNullOrEmpty(_UserInfo.MiddleName) ? _UserInfo.LastName : (_UserInfo.MiddleName + " " + _UserInfo.LastName))),
                        JSONContent = JsonConvert.SerializeObject(model)
                    };

                    SavePMSActivityInfo(_activity);
                    //to do
                    _log.Info("[" + _UserInfo.UserName + "]" + _UserInfo.FullName + ", UPDATE PROJECT INVOICE: " + JsonConvert.SerializeObject(model));
                }
                else
                {
                    //var _dupInvoice = dbContext.ProjectInvoiceInfoes.FirstOrDefault(i => i.ProjectId == model.ProjectId && i.InvoiceNo.Trim() == model.InvoiceNo.Trim() && i.BillNo == model.BillNo);
                    var _dupInvoice1 = dbContext.ProjectInvoiceInfoes.FirstOrDefault(i => i.ProjectId == model.ProjectId && i.InvoiceNo.Trim() == model.InvoiceNo.Trim() && i.FinancialYearCode.Trim() == model.FinancialYearCode.Trim());
                    var _dupInvoice2 = dbContext.ProjectInvoiceInfoes.FirstOrDefault(i => i.ProjectId == model.ProjectId && i.BillNo == model.BillNo && i.FinancialYearCode.Trim() == model.FinancialYearCode.Trim());
                    if (_dupInvoice1 == null && _dupInvoice2 == null)
                    {
                        //var _document = GetDocumentNomenclatureInfoByModule(PMSDocument.PROJECT_INVOICE);
                        var _document = GetNomenclatureInfoByModule(PMSDocument.PROJECT_INVOICE);
                        var _Invoice = new ProjectInvoiceInfo
                        {
                            ProjectId = model.ProjectId,
                            ContractBondNo = model.ContractBondNo,
                            InvoiceCode = _document.DocumentNo,
                            DepartmentId = model.DepartmentId,
                            DivisionId = model.DivisionId,
                            WorkCodeId = model.WorkCodeId,
                            PartyId = model.PartyId,
                            BankName = model.BankName,
                            BranchAddress = model.BranchAddress,
                            IFSC = model.IFSC,
                            AccountNo = model.AccountNo,
                            InvoiceNo = model.InvoiceNo,
                            InvoiceDate = model.InvoiceDate,
                            TotalUptodateAmount = model.TotalUptodateAmount,
                            LastPaidAmount = model.LastPaidAmount,
                            PayableAmount = model.PayableAmount,
                            TaxableAmount = model.TaxableAmount,
                            GSTAmount = model.GSTAmount,
                            GrossAmount = model.GrossAmount,
                            PermanentDeduction = model.PermanentDeduction,
                            PermanentDeductionReason = model.PermanentDeductionReason,
                            WithheldAmount = model.WithheldAmount,
                            WithheldReason = model.WithheldReason,
                            StatusId = 1,
                            IsActive = 1,
                            IsFinalBill = model.IsFinalBill,
                            BillNo = model.BillNo,
                            Description = model.Description,
                            EntryDate = DateTime.Now,
                            OriginatorId = _UserInfo.UserID,
                            ApproverId = model.ApproverId,
                            CreatedBy = _UserInfo.UserID.ToString(),
                            CreatedDate = DateTime.Now,
                            BondTypeId = model.BondTypeId,
                            FinancialYearCode = model.FinancialYearCode,
                            InvoiceTypeId = model.InvoiceTypeId,
                            BudgetAmount = model.BudgetAmount,
                            BudgetBalance = model.BudgetBalance,
                            BondAmount = model.BondAmount,
                            BondBalance = model.BondBalance
                        };

                        var _ExProject = dbContext.ProjectInformations.FirstOrDefault(x => x.ProjectId == model.ProjectId);
                        _ExProject.TotalPaidAmount = model.TotalPaidAmount;
                        _ExProject.BalanceAmount = model.BondBalance;
                        if (model.InvoiceTypeId == 2)
                        {
                            _ExProject.IsFinalBillPaid = true;
                        }

                        if (model.InvoiceTypeId == 3 || model.InvoiceTypeId == 4)
                        {
                            _Invoice.RefundTypeId = model.RefundTypeId;
                            _Invoice.EMD = model.EMD;
                            _Invoice.SecurityAmount = model.SecurityAmount;
                            _Invoice.WithheldRefund = model.WithheldRefund;

                            if (model.RefundTypeId == 1)
                            {
                                _ExProject.IsWithheldRefunded = true;
                            }
                            if (model.RefundTypeId == 2 || model.RefundTypeId == 3)
                            {
                                _ExProject.IsSecurityRefunded = true;
                            }
                        }

                        dbContext.ProjectInvoiceInfoes.Add(_Invoice);
                        dbContext.SaveChanges();
                        model.InvoiceCode = _Invoice.InvoiceCode;
                        model.ReturnType = "SUCCESS";
                        model.Message = "SUCCESS";

                        if (invoiceDocument != null && invoiceDocument.ContentLength > 0)
                        {
                            UploadInvoiceDocument("CONTRACTBOND", model.ProjectId.ToString(), model.InvoiceNo, "Invoice", invoiceDocument);
                        }
                        //to do
                        var _activity = new PMSActivityInfo
                        {
                            ActionType = "ADD",
                            ActionName = "ADD PROJECT INVOICE",
                            ControllerName = "PROJECT",
                            MethodName = "SAVE PROJECT INVOICE",
                            ActionDate = DateTime.Now,
                            Description = "SAVE PROJECT INVOICE DETAIL",
                            ReferenceId = model.PartyId,
                            ReferenceNo = model.PartyCode,
                            LoginUserId = _UserInfo.UserID,
                            UserName = _UserInfo.UserName,
                            LoginUser = (_UserInfo.FirstName + " " + (string.IsNullOrEmpty(_UserInfo.MiddleName) ? _UserInfo.LastName : (_UserInfo.MiddleName + " " + _UserInfo.LastName))),
                            JSONContent = JsonConvert.SerializeObject(model)
                        };

                        SavePMSActivityInfo(_activity);
                    }
                    else
                    {
                        model.ReturnType = "DUPLICATE INVOICE/BILL NO.";
                        model.Message = "DUPLICATE INVOICE/BILL NO.";
                    }

                    //to do
                    _log.Info("[" + _UserInfo.UserName + "]" + _UserInfo.FullName + ", SAVE PROJECT INVOICE: " + JsonConvert.SerializeObject(model));
                }

                return model;
            }
        }

        public WorkSupplyOrderViewModel SaveWorkSupplyOrder(WorkSupplyOrderViewModel model, HttpPostedFileBase tenderDocument, HttpPostedFileBase bOQDocument, HttpPostedFileBase orderDocument)
        {
            if (model.ActionType == "SAVEORDER")
            {
                model = SaveWorkSupplyOrderDetail(model, tenderDocument, bOQDocument, orderDocument);
            }
            if (model.ActionType == "SAVESTATUS")
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    var _ExOrder = dbContext.WorkAndSupplyOrderInfoes.FirstOrDefault(c => c.OrderId == model.OrderId);
                    _ExOrder.ApprovalDate = DateTime.Now;
                    _ExOrder.Remarks = model.Remarks;
                    _ExOrder.StatusId = model.StatusId;
                    //dbContext.SaveChanges();
                    //model.ReturnType = "SUCCESS";

                    var _ExVoucherInv = dbContext.VoucherInvoiceMasters.FirstOrDefault(x => x.InvoiceCode == _ExOrder.InvoiceCode);
                    if (_ExVoucherInv != null)
                    {
                        _ExVoucherInv.StatusId = model.StatusId == 2 ? 1 : 3;
                        _ExVoucherInv.ModifiedBy = _UserInfo.UserID;
                        _ExVoucherInv.ModifiedDate = DateTime.Now;
                        dbContext.SaveChanges();
                    }

                    var _ExBond = dbContext.ContractBondDetails.FirstOrDefault(x => x.InvoiceCode.Trim() == _ExOrder.InvoiceCode.Trim());
                    if (_ExBond != null)
                    {
                        _ExBond.StatusId = model.StatusId == 2 ? 1 : 3;
                        _ExBond.IsActive = model.StatusId == 2 ? true : false;
                    }
                    else
                    {
                        if (model.StatusId == 2)
                        {
                            var _party = dbContext.PartyMasters.FirstOrDefault(p => p.PartyId == _ExOrder.PartyId);
                            var _contractBond = new ContractBondDetail
                            {
                                ProjectId = _ExOrder.OrderId,
                                PMS_OrderId = _ExOrder.OrderId,
                                DivisionId = _ExOrder.DivisionId,
                                PartyId = _ExOrder.PartyId,
                                PartyCode = _party.PartyCode,
                                PartyJobNo = _ExOrder.JobNo,
                                ContractBondNo = _ExOrder.SupplyOrderName,
                                WorkName = _ExOrder.SupplyOrderName,
                                WorkCodeId = _ExOrder.WorkCodeId,
                                EstimatedAmount = _ExOrder.EstimatedAmount,
                                ContractBondAmount = _ExOrder.OrderAmount,
                                StartDate = _ExOrder.StartDate,
                                CompletionDate = _ExOrder.EndDate,
                                ActualCompletionDate = _ExOrder.CompletionDate,
                                TimeExtension = _ExOrder.CompletionDate,
                                StatusId = _ExOrder.StatusId,
                                IsActive = true,
                                CreatedBy = _UserInfo.UserID,
                                CreatedDate = DateTime.Now,
                                Narration = _ExOrder.Description,
                                VariationAmount = _ExOrder.VariationAmount,
                                BondTypeId = _ExOrder.OrderTypeId,
                                FinancialYearCode = _ExOrder.FinancialYearCode,
                                InvoiceCode = _ExOrder.InvoiceCode,
                                TaxableAmount = _ExOrder.TaxableAmount,
                                GSTAmount = _ExOrder.GSTAmount,
                                GrossAmount = _ExOrder.GrossAmount
                            };
                            dbContext.ContractBondDetails.Add(_contractBond);
                            dbContext.SaveChanges();

                            SaveWSOinVoucherInvoiceMaster(model);

                            //to do
                            _log.Info("[" + _UserInfo.UserName + "]" + _UserInfo.FullName + ", SAVE WORK/SUPPLY ORDER STATUS: " + JsonConvert.SerializeObject(model));
                        }
                    }

                    dbContext.SaveChanges();
                    model.ReturnType = "SUCCESS";

                    //TO DO
                    var _activity = new PMSActivityInfo
                    {
                        ActionType = "UPDATE",
                        ActionName = "UPDATE WORK/SUPPLY ORDER STATUS",
                        ControllerName = "PROJECT",
                        MethodName = "SAVE WORK SUPPLY ORDER",
                        ActionDate = DateTime.Now,
                        Description = "SAVE WORK AND SUPPLY ORDER STATUS",
                        ReferenceId = model.PartyId,
                        ReferenceNo = model.PartyCode,
                        LoginUserId = _UserInfo.UserID,
                        UserName = _UserInfo.UserName,
                        LoginUser = (_UserInfo.FirstName + " " + (string.IsNullOrEmpty(_UserInfo.MiddleName) ? _UserInfo.LastName : (_UserInfo.MiddleName + " " + _UserInfo.LastName))),
                        JSONContent = JsonConvert.SerializeObject(model)
                    };

                    SavePMSActivityInfo(_activity);

                    if (model.StatusId == 2)
                    {
                        //to do
                        //string msg = PMSMessage.QUOTATION_INVOICE
                    }

                    return model;
                }
            }
            return model;
        }

        private void SaveWSOinVoucherInvoiceMaster(WorkSupplyOrderViewModel model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var _ExInvoice = dbContext.VoucherInvoiceMasters.FirstOrDefault(x => x.InvoiceCode.Trim() == model.InvoiceCode.Trim());
                if (_ExInvoice == null)
                {
                    var _invoice = new VoucherInvoiceMaster
                    {
                        InvoiceRefId = model.OrderId,
                        OrderId = model.OrderId,
                        InvoiceCode = model.InvoiceCode,
                        DivisionId = model.DivisionId,
                        BondTypeId = model.OrderTypeId,
                        PartyId = model.PartyId,
                        PartyCode = model.PartyCode,
                        JobNo = model.JobNo,
                        WorkRefCode = model.SupplyOrderName,
                        BondReferenceNo = model.SupplyOrderName,
                        WorkDescription = model.Description,
                        WorkCodeId = model.WorkCodeId,
                        EstimatedAmount = model.EstimatedAmount,
                        BondAmount = model.OrderAmount,
                        VariationAmount = model.VariationAmount,
                        //RevisedAmount = null,
                        TaxableAmount = model.TaxableAmount,
                        GSTAmount = model.GSTAmount,
                        EMD = model.EMDAmount,
                        EPF = model.EPFAmount,
                        ESI = model.ESIAmount,
                        CommissionRate = model.CommisionRate,
                        EmployerCommision = model.CommisionRate,
                        GrossAmount = model.GrossAmount,
                        StartDate = model.StartDate,
                        EndDate = model.EndDate,
                        CompletionDate = model.CompletionDate,
                        InvoiceNo = model.OrderNo,
                        BillNo = model.OrderNo,
                        OrderNo = model.OrderNo,
                        OrderDate = model.OrderDate,
                        InvoiceDate = DateTime.Now,
                        StatusId = 1,
                        IsActive = true,
                        FinancialYearCode = model.FinancialYearCode,
                        SanctionOfficer = model.SanctionBy,
                        OfficerName = model.SanctionOfficer,
                        ApproverId = model.ApproverId,
                        BudgetAmount = model.RevisedBudget,
                        BudgetBalance = model.BalanceAmount,
                        EstimatedBalance = model.EstimatedBalance,
                        CreatedBy = _UserInfo.UserID,
                        CreatedDate = DateTime.Now
                    };
                    dbContext.VoucherInvoiceMasters.Add(_invoice);
                    dbContext.SaveChanges();

                    var _ExParty = dbContext.PartyMasters.FirstOrDefault(x => x.PartyId == _invoice.PartyId);
                    var _invParty = new VoucherInvoicePartyDetail
                    {
                        InvoiceRefId = _invoice.Id,
                        InvoiceCode = _invoice.InvoiceCode,
                        PartyId = _invoice.PartyId,
                        PartyCode = _invoice.PartyCode,
                        PartyAddress = _ExParty.PartyAddress,
                        PartyName = _ExParty.PartyName,
                        BankName = _ExParty.BankName,
                        BranchAddress = _ExParty.BranchName,
                        IFSC = _ExParty.IFSCode,
                        AccountNo = _ExParty.PartyAcno,
                        MobileNo = _ExParty.MobileNo,
                        Email = _ExParty.EmailId,
                        PAN = _ExParty.PanNo,
                        GSTNo = _ExParty.GSTNo,
                        PayAmount = _invoice.GrossAmount,
                        Description = _invoice.WorkDescription,
                        Remarks = "APPROVED",
                        IsActive = true,
                        CreatedBy = _UserInfo.UserID,
                        CreatedOn = DateTime.Now
                    };
                    dbContext.VoucherInvoicePartyDetails.Add(_invParty);
                    dbContext.SaveChanges();
                }
            }
        }

        private WorkSupplyOrderViewModel SaveWorkSupplyOrderDetail(WorkSupplyOrderViewModel model, HttpPostedFileBase tenderDocument, HttpPostedFileBase bOQDocument, HttpPostedFileBase orderDocument)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var _ExOrder = dbContext.WorkAndSupplyOrderInfoes.FirstOrDefault(c => c.OrderId == model.OrderId);
                if (_ExOrder != null)
                {
                    //_ExOrder.DepartmentId = model.DepartmentId;
                    //_ExOrder.DivisionId = model.DivisionId;
                    //_ExOrder.WorkCodeId = model.WorkCodeId;
                    _ExOrder.OrderTypeId = model.OrderTypeId;
                    _ExOrder.JobNo = model.JobNo;
                    _ExOrder.SupplyOrderName = model.SupplyOrderName;
                    _ExOrder.Description = model.Description;
                    _ExOrder.OrderDate = model.OrderDate;
                    _ExOrder.StartDate = model.StartDate;
                    _ExOrder.EndDate = model.EndDate;
                    _ExOrder.CompletionDate = model.CompletionDate;
                    _ExOrder.EstimatedAmount = model.EstimatedAmount;
                    _ExOrder.VariationAmount = model.VariationAmount;
                    _ExOrder.OrderAmount = model.OrderAmount;
                    _ExOrder.EMDAmount = model.EMDAmount;
                    _ExOrder.EPFAmount = model.EPFAmount;
                    _ExOrder.ESIAmount = model.ESIAmount;
                    _ExOrder.PartyId = model.PartyId;
                    _ExOrder.ApproverI = model.ApproverI;
                    _ExOrder.ApproverII = model.ApproverII;
                    _ExOrder.ApproverIII = model.ApproverIII;
                    _ExOrder.ApproverId = model.ApproverId == null ? _ExOrder.ApproverId : model.ApproverId;
                    _ExOrder.IsActive = 1;
                    _ExOrder.StatusId = 1;
                    _ExOrder.FinancialYearCode = model.FinancialYearCode;
                    _ExOrder.ModifiedBy = _UserInfo.UserID.ToString();
                    _ExOrder.ModifiedDate = DateTime.Now;
                    _ExOrder.SanctionBy = model.SanctionBy;
                    _ExOrder.SanctionOfficer = model.SanctionOfficer;
                    _ExOrder.OrderNo = model.OrderNo;
                    _ExOrder.SanctionDate = model.SanctionDate;
                    _ExOrder.GISurl = model.GISurl;
                    _ExOrder.BudgetAmount = model.BudgetAmount;
                    _ExOrder.BudgetBalance = model.BudgetBalance;
                    _ExOrder.TaxableAmount = model.TaxableAmount;
                    _ExOrder.GSTAmount = model.GSTAmount;
                    _ExOrder.GrossAmount = model.GrossAmount;
                    _ExOrder.OrderFYCode = model.OrderFYCode;
                    _ExOrder.CommisionRate = model.CommisionRate;
                    _ExOrder.EmployerCommission = model.EmployerCommission;
                    _ExOrder.Compensation = model.Compensation;
                    _ExOrder.Allowance = model.Allowance;
                    _ExOrder.DebitAdjustment = model.DebitAdjustment;
                    _ExOrder.CreditAdjustment = model.CreditAdjustment;
                    _ExOrder.AdjustmentRemark = model.AdjustmentRemark;

                    dbContext.SaveChanges();
                    model.ReturnType = "SUCCESS";

                    //TO DO
                    var _activity = new PMSActivityInfo
                    {
                        ActionType = "UPDATE",
                        ActionName = "UPDATE WORK/SUPPLY ORDER",
                        ControllerName = "PROJECT",
                        MethodName = "SAVE WORK SUPPLY ORDER",
                        ActionDate = DateTime.Now,
                        Description = "SAVE WORK AND SUPPLY ORDER",
                        ReferenceId = model.PartyId,
                        ReferenceNo = model.PartyCode,
                        LoginUserId = _UserInfo.UserID,
                        UserName = _UserInfo.UserName,
                        LoginUser = (_UserInfo.FirstName + " " + (string.IsNullOrEmpty(_UserInfo.MiddleName) ? _UserInfo.LastName : (_UserInfo.MiddleName + " " + _UserInfo.LastName))),
                        JSONContent = JsonConvert.SerializeObject(model)
                    };

                    SavePMSActivityInfo(_activity);

                    //to do
                    _log.Info("[" + _UserInfo.UserName + "]" + _UserInfo.FullName + ", UPDATE WORK/SUPPLY ORDER: " + JsonConvert.SerializeObject(model));
                }
                else
                {
                    var _ExWSO = dbContext.WorkAndSupplyOrderInfoes.FirstOrDefault(x => x.OrderNo == model.OrderNo && x.DivisionId == model.DivisionId && x.OrderTypeId == model.OrderTypeId && x.FinancialYearCode.Trim() == model.FinancialYearCode.Trim());
                    if (_ExWSO == null)
                    {
                        //var _document = GetDocumentNomenclatureInfoByModule(PMSDocument.ORDER_INVOICE);
                        var _document = GetNomenclatureInfoByModule(PMSDocument.ORDER_INVOICE);
                        var _order = new WorkAndSupplyOrderInfo
                        {
                            DepartmentId = model.DepartmentId,
                            DivisionId = model.DivisionId,
                            WorkCodeId = model.WorkCodeId,
                            OrderTypeId = model.OrderTypeId,
                            InvoiceCode = _document.DocumentNo,
                            JobNo = model.JobNo,
                            SupplyOrderName = model.SupplyOrderName,
                            Description = model.Description,
                            OrderDate = model.OrderDate,
                            StartDate = model.StartDate,
                            EndDate = model.EndDate,
                            CompletionDate = model.CompletionDate,
                            EstimatedAmount = model.EstimatedAmount,
                            VariationAmount = model.VariationAmount,
                            OrderAmount = model.OrderAmount,
                            EMDAmount = model.EMDAmount,
                            EPFAmount = model.EPFAmount,
                            ESIAmount = model.ESIAmount,
                            PartyId = model.PartyId,
                            ApproverI = model.ApproverI,
                            ApproverII = model.ApproverII,
                            ApproverIII = model.ApproverIII,
                            ApproverId = model.ApproverId,
                            IsActive = 1,
                            StatusId = 1,
                            FinancialYearCode = model.FinancialYearCode,
                            CreatedBy = _UserInfo.UserID.ToString(),
                            CreatedDate = DateTime.Now,
                            SanctionBy = model.SanctionBy,
                            SanctionOfficer = model.SanctionOfficer,
                            OrderCode = model.OrderCode,
                            OrderNo = model.OrderNo,
                            SanctionDate = model.SanctionDate,
                            GISurl = model.GISurl,
                            BudgetAmount = model.RevisedBudget,
                            BudgetBalance = model.BalanceAmount,
                            TaxableAmount = model.TaxableAmount,
                            GSTAmount = model.GSTAmount,
                            GrossAmount = model.GrossAmount,
                            OrderFYCode = model.OrderFYCode,
                            EstimatedBalance = model.EstimatedBalance,
                            CommisionRate = model.CommisionRate,
                            EmployerCommission = model.EmployerCommission,
                            Compensation = model.Compensation,
                            Allowance = model.Allowance,
                            DebitAdjustment = model.DebitAdjustment,
                            CreditAdjustment = model.CreditAdjustment,
                            AdjustmentRemark = model.AdjustmentRemark
                        };
                        dbContext.WorkAndSupplyOrderInfoes.Add(_order);
                        dbContext.SaveChanges();
                        model.OrderId = _order.OrderId;
                        model.InvoiceCode = _order.InvoiceCode;
                        model.ReturnType = "SUCCESS";

                        //TO DO
                        var _activity = new PMSActivityInfo
                        {
                            ActionType = "ADD",
                            ActionName = "ADD WORK/SUPPLY ORDER",
                            ControllerName = "PROJECT",
                            MethodName = "SAVE WORK SUPPLY ORDER",
                            ActionDate = DateTime.Now,
                            Description = "SAVE WORK AND SUPPLY ORDER",
                            ReferenceId = model.PartyId,
                            ReferenceNo = model.PartyCode,
                            LoginUserId = _UserInfo.UserID,
                            UserName = _UserInfo.UserName,
                            LoginUser = (_UserInfo.FirstName + " " + (string.IsNullOrEmpty(_UserInfo.MiddleName) ? _UserInfo.LastName : (_UserInfo.MiddleName + " " + _UserInfo.LastName))),
                            JSONContent = JsonConvert.SerializeObject(model)
                        };

                        SavePMSActivityInfo(_activity);
                    }
                    else
                    {
                        model.RefundType = "EXIST";
                    }
                    //to do
                    _log.Info("[" + _UserInfo.UserName + "]" + _UserInfo.FullName + ", SAVE WORK/SUPPLY ORDER: " + JsonConvert.SerializeObject(model));
                }

                string bondType = model.OrderTypeId == 2 ? "WORKORDER" : (model.OrderTypeId == 3 ? "SUPPLYORDER" : "OTHER");
                if (tenderDocument != null && tenderDocument.ContentLength > 0)
                {
                    UploadInvoiceDocument(bondType, model.OrderId.ToString(), model.OrderId.ToString(), "ETender", tenderDocument);
                }
                if (bOQDocument != null && bOQDocument.ContentLength > 0)
                {
                    UploadInvoiceDocument(bondType, model.OrderId.ToString(), model.OrderId.ToString(), "BOQ", bOQDocument);
                }
                if (orderDocument != null && orderDocument.ContentLength > 0)
                {
                    UploadInvoiceDocument(bondType, model.OrderId.ToString(), model.OrderId.ToString(), "Order", orderDocument);
                }

                return model;
            }
        }

        public ProjectInformationViewModel SaveProjectInformation(ProjectInformationViewModel model)
        {
            if (model.ActionType == "PROJECTINFORMATION")
            {
                model = SaveProjectBasicInformation(model);
            }
            if (model.ActionType == "CONTRACTBOND")
            {
                model = SaveContractBondDetail(model);
            }
            if (model.ActionType == "PROJECTCLOSURE")
            {
                model = SaveProjectClosure(model);
            }
            if (model.ActionType == "SUBMIT")
            {
                model = SaveProjectSubmission(model);
            }
            if (model.ActionType == "PROJECTSTATUS")
            {
                model = SaveProjectStatus(model);
            }
            if (model.ActionType == "TIMEEXTENSION")
            {
                model = SaveProjectTimeExtension(model);
            }
            if (model.ActionType == "BOND_INFO")
            {
                model = SaveProjectBondInfo(model);
            }

            return model;
        }

        private ProjectInformationViewModel SaveProjectBondInfo(ProjectInformationViewModel model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var _ExBasicInfo = dbContext.ProjectInformations.FirstOrDefault(c => c.Id == model.Id);
                if (_ExBasicInfo != null)
                {
                    _ExBasicInfo.ProjectName = model.ProjectName;
                    _ExBasicInfo.DivisionId = model.DivisionId;
                    _ExBasicInfo.DepartmentId = model.DepartmentId;
                    _ExBasicInfo.ProjectTypeId = model.ProjectTypeId;
                    _ExBasicInfo.ProjectAwardTypeId = model.ProjectAwardTypeId;
                    _ExBasicInfo.IsSpecialProject = model.IsSpecialProject;
                    _ExBasicInfo.WorkCodeId = model.WorkCodeId;
                    _ExBasicInfo.StartDate = model.StartDate;
                    _ExBasicInfo.EndDate = model.EndDate;
                    _ExBasicInfo.ProjectLocation = model.ProjectLocation;
                    _ExBasicInfo.JobNo = model.JobNo;
                    _ExBasicInfo.CompletionDate = model.CompletionDate;
                    _ExBasicInfo.CompletionExtDate = model.CompletionExtDate;
                    _ExBasicInfo.Closure_PojectCompletionDate = model.CompletionDate;
                    _ExBasicInfo.FinancialYearCode = model.FinancialYearCode;
                    _ExBasicInfo.CBReferenceCode = model.CBReferenceCode;
                    _ExBasicInfo.CBRefNo = model.CBRefNo;
                    _ExBasicInfo.ContractBondNo = model.ContractBondNo;
                    _ExBasicInfo.PartyId = model.PartyId;
                    _ExBasicInfo.SanctionBy = model.SanctionBy;

                    dbContext.SaveChanges();
                    model.ReturnType = "SUCCESS";

                    //to do
                    var _activity = new PMSActivityInfo
                    {
                        ActionType = "UPDATE",
                        ActionName = "PROJECT BOND INFO",
                        ControllerName = "PROJECT",
                        MethodName = "SAVE PROJECT INFORMATION",
                        ActionDate = DateTime.Now,
                        Description = "UPDATE PROJECT INFORMATION",
                        ReferenceId = model.PartyId,
                        ReferenceNo = model.PartyCode,
                        LoginUserId = _UserInfo.UserID,
                        UserName = _UserInfo.UserName,
                        LoginUser = (_UserInfo.FirstName + " " + (string.IsNullOrEmpty(_UserInfo.MiddleName) ? _UserInfo.LastName : (_UserInfo.MiddleName + " " + _UserInfo.LastName))),
                        JSONContent = JsonConvert.SerializeObject(model)
                    };

                    SavePMSActivityInfo(_activity);
                    //to do
                    _log.Info("[" + _UserInfo.UserName + "]" + _UserInfo.FullName + ", SAVE BOND INFO: " + JsonConvert.SerializeObject(model));
                }
                else
                {
                    model.ReturnType = "FAILED";
                }

                return model;
            }
        }

        private ProjectInformationViewModel SaveProjectTimeExtension(ProjectInformationViewModel model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var _ExProject = dbContext.ProjectInformations.FirstOrDefault(c => c.ProjectId == model.ProjectId);
                if (_ExProject != null && _ExProject.ProjectStatusId != 3 && _ExProject.ProjectStatusId != 5)
                {
                    _ExProject.CompletionExtDate = model.CompletionExtDate;
                    _ExProject.CompletionDate = model.CompletionExtDate;
                    _ExProject.Closure_TimeExtPenalty = model.Closure_TimeExtPenalty;
                    _ExProject.Closure_PojectCompletionDate = model.CompletionExtDate;
                    _ExProject.ApproverStatusId = 2;
                    _ExProject.ProjectRemarks = string.IsNullOrWhiteSpace(_ExProject.ProjectRemarks) ? model.ProjectRemarks : (_ExProject.ProjectRemarks + ", " + model.ProjectRemarks);

                    dbContext.SaveChanges();
                    model.ReturnType = "SUCCESS";

                    //to do
                    var _activity = new PMSActivityInfo
                    {
                        ActionType = "UPDATE",
                        ActionName = "PROJECT TIME EXTENSION",
                        ControllerName = "PROJECT",
                        MethodName = "SAVE PROJECT INFORMATION",
                        ActionDate = DateTime.Now,
                        Description = "UPDATE PROJECT INFORMATION",
                        ReferenceId = model.PartyId,
                        ReferenceNo = model.PartyCode,
                        LoginUserId = _UserInfo.UserID,
                        UserName = _UserInfo.UserName,
                        LoginUser = (_UserInfo.FirstName + " " + (string.IsNullOrEmpty(_UserInfo.MiddleName) ? _UserInfo.LastName : (_UserInfo.MiddleName + " " + _UserInfo.LastName))),
                        JSONContent = JsonConvert.SerializeObject(model)
                    };

                    SavePMSActivityInfo(_activity);

                    //to do
                    _log.Info("[" + _UserInfo.UserName + "]" + _UserInfo.FullName + ", SAVE PROJECT TIME EXT.: " + JsonConvert.SerializeObject(model));
                }
                else
                {
                    model.ReturnType = "PROJECT IS CLOSED/COMPLETED, SORRY TO UPDATE!";
                }
                return model;
            }
        }

        private ProjectInformationViewModel SaveProjectBasicInformation(ProjectInformationViewModel model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var _ExBasicInfo = dbContext.ProjectInformations.FirstOrDefault(c => c.Id == model.Id);
                if (_ExBasicInfo != null)
                {
                    _ExBasicInfo.ProjectName = model.ProjectName;
                    _ExBasicInfo.DivisionId = model.DivisionId;
                    _ExBasicInfo.DepartmentId = model.DepartmentId;
                    _ExBasicInfo.ProjectTypeId = model.ProjectTypeId;
                    _ExBasicInfo.ProjectAwardTypeId = model.ProjectAwardTypeId;
                    _ExBasicInfo.IsSpecialProject = model.IsSpecialProject;
                    _ExBasicInfo.WorkCodeId = model.WorkCodeId;
                    _ExBasicInfo.StartDate = model.StartDate;
                    _ExBasicInfo.EndDate = model.EndDate;
                    _ExBasicInfo.ProjectLocation = model.ProjectLocation;
                    _ExBasicInfo.JobNo = model.JobNo;
                    //_ExBasicInfo.TenderDate = model.TenderDate;
                    //_ExBasicInfo.TenderAmount = model.TenderAmount;
                    //_ExBasicInfo.EstimatedCost = model.EstimatedCost;
                    //_ExBasicInfo.TenderSanctionDate = model.TenderSanctionDate;
                    //_ExBasicInfo.JrEngineer = model.JrEngineer;
                    //_ExBasicInfo.AsstEngineer = model.AsstEngineer;
                    //_ExBasicInfo.SrEngineer = model.SrEngineer;
                    _ExBasicInfo.FinancialYearCode = model.FinancialYearCode;
                    _ExBasicInfo.CBReferenceCode = model.CBReferenceCode;
                    _ExBasicInfo.CBRefNo = model.CBRefNo;
                    _ExBasicInfo.ContractBondNo = model.ContractBondNo;
                    _ExBasicInfo.PartyId = model.PartyId;
                    _ExBasicInfo.SanctionBy = model.SanctionBy;
                    _ExBasicInfo.ApproverStatusId = 2;
                    _ExBasicInfo.GemsPortalCode = model.GemsPortalCode;
                    _ExBasicInfo.GemsContractDate = model.GemsContractDate;
                    _ExBasicInfo.GemsContractNo = model.GemsContractNo;
                    _ExBasicInfo.ModifiedBy = _UserInfo.UserID;
                    _ExBasicInfo.ModifiedDate = DateTime.Now;

                    var _ExProParty = dbContext.ProjectPartyDetails.FirstOrDefault(r => r.ProjectId == model.ProjectId && r.PartyId == model.PartyId);
                    if (_ExProParty == null)
                    {
                        var _ExParty = dbContext.PartyMasters.FirstOrDefault(p => p.PartyId == model.PartyId);
                        if (_ExParty != null)
                        {
                            var _ProjectParty = new ProjectPartyDetail
                            {
                                ProjectId = model.ProjectId,
                                ProjectTypeId = model.ProjectTypeId,
                                PartyId = model.PartyId,
                                PartyCode = _ExParty.PartyCode,
                                PartyName = _ExParty.PartyName,
                                PartyAddress = _ExParty.PartyAddress,
                                MobileNo = _ExParty.MobileNo,
                                Email = _ExParty.EmailId,
                                BankName = _ExParty.BankName,
                                BranchAddress = _ExParty.BranchName,
                                IFSC = _ExParty.IFSCode,
                                AccountNo = _ExParty.PartyAcno,
                                IsActive = true,
                                CreatedBy = _UserInfo.UserID,
                                CreatedDate = DateTime.Now
                            };
                            dbContext.ProjectPartyDetails.Add(_ProjectParty);
                        }
                    }

                    dbContext.SaveChanges();
                    model.ReturnType = "SUCCESS";

                    //to do
                    var _activity = new PMSActivityInfo
                    {
                        ActionType = "UPDATE",
                        ActionName = "PROJECT INFO",
                        ControllerName = "PROJECT",
                        MethodName = "SAVE PROJECT INFORMATION",
                        ActionDate = DateTime.Now,
                        Description = "ADD NEW PROJECT INFORMATION",
                        ReferenceId = model.PartyId,
                        ReferenceNo = model.PartyCode,
                        LoginUserId = _UserInfo.UserID,
                        UserName = _UserInfo.UserName,
                        LoginUser = (_UserInfo.FirstName + " " + (string.IsNullOrEmpty(_UserInfo.MiddleName) ? _UserInfo.LastName : (_UserInfo.MiddleName + " " + _UserInfo.LastName))),
                        JSONContent = JsonConvert.SerializeObject(model)
                    };

                    SavePMSActivityInfo(_activity);
                    //to do
                    _log.Info("[" + _UserInfo.UserName + "]" + _UserInfo.FullName + ", UPDATE PROJECT INFO: " + JsonConvert.SerializeObject(model));
                }
                else
                {
                    var _ExProject = dbContext.ProjectInformations.FirstOrDefault(c => c.CBReferenceCode.Trim() == model.CBReferenceCode.Trim());
                    if (_ExProject == null)
                    {
                        var _BasicInfo = new ProjectInformation
                        {
                            ProjectName = model.ProjectName,
                            DivisionId = model.DivisionId,
                            DepartmentId = model.DepartmentId,
                            ProjectTypeId = model.ProjectTypeId,
                            ProjectAwardTypeId = model.ProjectAwardTypeId,
                            IsSpecialProject = model.IsSpecialProject,
                            WorkCodeId = model.WorkCodeId,
                            StartDate = model.StartDate,
                            EndDate = model.EndDate,
                            CompletionDate = model.EndDate,
                            Closure_PojectCompletionDate = model.EndDate,
                            ProjectLocation = model.ProjectLocation,
                            JobNo = model.JobNo,
                            //TenderDate = model.TenderDate,
                            //TenderAmount = model.TenderAmount,
                            //EstimatedCost = model.EstimatedCost,
                            //TenderSanctionDate = model.TenderSanctionDate,
                            //JrEngineer = model.JrEngineer,
                            //AsstEngineer = model.AsstEngineer,
                            //SrEngineer = model.SrEngineer,
                            IsActive = 1,
                            ProjectStatusId = 0,
                            FinancialYearCode = model.FinancialYearCode,
                            CBReferenceCode = model.CBReferenceCode,
                            CBRefNo = model.CBRefNo,
                            ContractBondNo = model.ContractBondNo,//new changes based on estimation
                            PartyId = model.PartyId,
                            SanctionBy = model.SanctionBy,
                            GemsPortalCode = model.GemsPortalCode,//new changes
                            GemsContractDate = model.GemsContractDate,//new changes
                            GemsContractNo = model.GemsContractNo,//new changes
                            CreatedDate = DateTime.Now,
                            CreatedBy = _UserInfo.UserID
                        };

                        if (model.PartyId != null)
                        {
                            var _ExParty = dbContext.PartyMasters.FirstOrDefault(p => p.PartyId == model.PartyId);
                            if (_ExParty != null)
                            {
                                var _ProjectParty = new ProjectPartyDetail
                                {
                                    ProjectId = model.ProjectId,
                                    ProjectTypeId = model.ProjectTypeId,
                                    PartyId = model.PartyId,
                                    PartyCode = _ExParty.PartyCode,
                                    PartyName = _ExParty.PartyName,
                                    PartyAddress = _ExParty.PartyAddress,
                                    MobileNo = _ExParty.MobileNo,
                                    Email = _ExParty.EmailId,
                                    BankName = _ExParty.BankName,
                                    BranchAddress = _ExParty.BranchName,
                                    IFSC = _ExParty.IFSCode,
                                    AccountNo = _ExParty.PartyAcno,
                                    IsActive = true,
                                    CreatedBy = _UserInfo.UserID,
                                    CreatedDate = DateTime.Now
                                };
                                dbContext.ProjectPartyDetails.Add(_ProjectParty);
                            }
                        }

                        dbContext.ProjectInformations.Add(_BasicInfo);
                        dbContext.SaveChanges();
                        model.Id = _BasicInfo.Id;
                        model.ProjectId = (_BasicInfo.Id + 2199);
                        model.ReturnType = "SUCCESS";

                        var _ExJob = dbContext.ProjectEstimations.Where(x => x.Id == model.JobId).FirstOrDefault();
                        if (_ExJob != null && _ExJob.ProjectId == null)
                        {
                            _ExJob.ProjectId = model.ProjectId;
                            dbContext.SaveChanges();
                        }

                        //to do
                        var _activity = new PMSActivityInfo
                        {
                            ActionType = "ADD",
                            ActionName = "PROJECT INFO",
                            ControllerName = "PROJECT",
                            MethodName = "SAVE PROJECT INFORMATION",
                            ActionDate = DateTime.Now,
                            Description = "ADD NEW PROJECT INFORMATION",
                            ReferenceId = model.PartyId,
                            ReferenceNo = model.PartyCode,
                            LoginUserId = _UserInfo.UserID,
                            UserName = _UserInfo.UserName,
                            LoginUser = (_UserInfo.FirstName + " " + (string.IsNullOrEmpty(_UserInfo.MiddleName) ? _UserInfo.LastName : (_UserInfo.MiddleName + " " + _UserInfo.LastName))),
                            JSONContent = JsonConvert.SerializeObject(model)
                        };

                        SavePMSActivityInfo(_activity);
                    }
                    else
                    {
                        model.ReturnType = "EXIST";
                    }

                    //to do
                    _log.Info("[" + _UserInfo.UserName + "]" + _UserInfo.FullName + ", SAVE PROJECT INFO: " + JsonConvert.SerializeObject(model));
                }

                return model;
            }
        }

        private ProjectInformationViewModel SaveContractBondDetail(ProjectInformationViewModel model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var _ExProject = dbContext.ProjectInformations.FirstOrDefault(c => c.ProjectId == model.ProjectId);
                if (_ExProject != null)
                {
                    _ExProject.TenderDate = model.TenderDate;
                    _ExProject.TenderAmount = model.TenderAmount;
                    _ExProject.EstimatedCost = model.EstimatedCost;
                    _ExProject.TenderSanctionDate = model.TenderSanctionDate;
                    _ExProject.BOQAmount = model.BOQAmount;
                    _ExProject.CessRate = model.CessRate;
                    _ExProject.NIT_Amount = model.NIT_Amount;
                    _ExProject.NIT_Tender_Variance = model.NIT_Tender_Variance;
                    _ExProject.NIT_ApprovalDate = model.NIT_ApprovalDate;
                    //_ExProject.ContractBondNo = model.ContractBondNo;
                    _ExProject.BondAmount = model.BondAmount;
                    _ExProject.GSTAmount = model.GSTAmount;
                    _ExProject.TotalBondAmount = model.TotalBondAmount;
                    _ExProject.RevisedBondAmount = model.RevisedBondAmount == null ? model.TotalBondAmount : model.RevisedBondAmount;
                    //_ExProject.WorkCodeId = model.WorkCodeId;
                    //_ExProject.PartyId = model.PartyId;
                    _ExProject.EMD_Amount = model.EMD_Amount;
                    _ExProject.EMD_TransactionNo = model.EMD_TransactionNo;
                    _ExProject.EMD_DepositDate = model.EMD_DepositDate;
                    _ExProject.NIT_MemberI = model.NIT_MemberI;
                    _ExProject.NIT_MemberII = model.NIT_MemberII;
                    _ExProject.NIT_MemberIII = model.NIT_MemberIII;
                    _ExProject.NIT_MemberIV = model.NIT_MemberIV;
                    _ExProject.NIT_MemberV = model.NIT_MemberV;
                    _ExProject.JrEngineer = model.JrEngineer;
                    _ExProject.AsstEngineer = model.AsstEngineer;
                    _ExProject.SrEngineer = model.SrEngineer;
                    _ExProject.ModifiedDate = DateTime.Now;
                    _ExProject.ModifiedBy = _UserInfo.UserID;
                    _ExProject.ApproverStatusId = 2;

                    dbContext.SaveChanges();
                    model.ReturnType = "SUCCESS";

                    //to do
                    var _activity = new PMSActivityInfo
                    {
                        ActionType = "UPDATE",
                        ActionName = "PROJECT BOND INFO",
                        ControllerName = "PROJECT",
                        MethodName = "SAVE PROJECT INFORMATION",
                        ActionDate = DateTime.Now,
                        Description = "UPDATE PROJECT INFORMATION",
                        ReferenceId = model.PartyId,
                        ReferenceNo = model.PartyCode,
                        LoginUserId = _UserInfo.UserID,
                        UserName = _UserInfo.UserName,
                        LoginUser = (_UserInfo.FirstName + " " + (string.IsNullOrEmpty(_UserInfo.MiddleName) ? _UserInfo.LastName : (_UserInfo.MiddleName + " " + _UserInfo.LastName))),
                        JSONContent = JsonConvert.SerializeObject(model)
                    };

                    SavePMSActivityInfo(_activity);

                    //to do
                    _log.Info("[" + _UserInfo.UserName + "]" + _UserInfo.FullName + ", SAVE CONTRACT BOND INFO: " + JsonConvert.SerializeObject(model));
                }

                return model;
            }
        }

        private ProjectInformationViewModel SaveProjectClosure(ProjectInformationViewModel model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var _ExProject = dbContext.ProjectInformations.FirstOrDefault(c => c.ProjectId == model.ProjectId);
                if (_ExProject != null)
                {
                    _ExProject.Closure_Date = model.Closure_Date;
                    _ExProject.Closure_PojectCompletionDate = model.Closure_PojectCompletionDate;
                    //_ExProject.CompletionDate = model.CompletionDate;
                    _ExProject.Closure_Amount = model.Closure_Amount;
                    //_ExProject.Closure_TimeExtPenalty = model.Closure_TimeExtPenalty;
                    _ExProject.Closure_DefaultMemo = model.Closure_DefaultMemo;
                    _ExProject.Closure_OtherRecovery = model.Closure_OtherRecovery;
                    _ExProject.Closure_WithheldAmount = model.Closure_WithheldAmount;
                    _ExProject.Closure_SecurityAmount = model.Closure_SecurityAmount;
                    _ExProject.Closure_JrManager = model.Closure_JrManager;
                    _ExProject.Closure_Manager = model.Closure_Manager;
                    _ExProject.Closure_SrManager = model.Closure_SrManager;
                    _ExProject.Closure_ApproverRemark = model.Closure_ApproverRemark;
                    _ExProject.ModifiedBy = _UserInfo.UserID;
                    _ExProject.ModifiedDate = DateTime.Now;
                    _ExProject.ApproverStatusId = 2;

                    dbContext.SaveChanges();
                    model.ReturnType = "SUCCESS";

                    //to do
                    var _activity = new PMSActivityInfo
                    {
                        ActionType = "UPDATE",
                        ActionName = "PROJECT CLOSURE INFO",
                        ControllerName = "PROJECT",
                        MethodName = "SAVE PROJECT INFORMATION",
                        ActionDate = DateTime.Now,
                        Description = "UPDATE PROJECT INFORMATION",
                        ReferenceId = model.PartyId,
                        ReferenceNo = model.PartyCode,
                        LoginUserId = _UserInfo.UserID,
                        UserName = _UserInfo.UserName,
                        LoginUser = (_UserInfo.FirstName + " " + (string.IsNullOrEmpty(_UserInfo.MiddleName) ? _UserInfo.LastName : (_UserInfo.MiddleName + " " + _UserInfo.LastName))),
                        JSONContent = JsonConvert.SerializeObject(model)
                    };

                    SavePMSActivityInfo(_activity);

                    //to do
                    _log.Info("[" + _UserInfo.UserName + "]" + _UserInfo.FullName + ", SAVE PROJECT CLOSURE: " + JsonConvert.SerializeObject(model));
                }

                return model;
            }
        }

        private ProjectInformationViewModel SaveProjectStatus(ProjectInformationViewModel model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var _ExProject = dbContext.ProjectInformations.FirstOrDefault(c => c.ProjectId == model.ProjectId);
                if (_ExProject != null)
                {
                    //_ExProject.ProjectStatusId = model.ProjectStatusId;
                    _ExProject.ApproverStatusId = model.ApproverStatusId;
                    _ExProject.ApproverRemarks = model.ApproverRemarks;
                    _ExProject.ProjectRemarks = string.IsNullOrEmpty(_ExProject.ProjectRemarks) ? model.ProjectRemarks : (_ExProject.ProjectRemarks + model.ProjectRemarks);
                    _ExProject.ProjectApprovalDate = DateTime.Now;
                    _ExProject.ModifiedBy = _UserInfo.UserID;
                    _ExProject.ModifiedDate = DateTime.Now;
                    _ExProject.ProjectStatusId = model.ApproverStatusId == 4 ? model.ApproverStatusId : _ExProject.ProjectStatusId;
                    dbContext.SaveChanges();
                    model.ReturnType = "SUCCESS";
                }

                //to do
                var _activity = new PMSActivityInfo
                {
                    ActionType = "UPDATE",
                    ActionName = "PROJECT PROJECT STATUS",
                    ControllerName = "PROJECT",
                    MethodName = "SAVE PROJECT INFORMATION",
                    ActionDate = DateTime.Now,
                    Description = "UPDATE PROJECT INFORMATION",
                    ReferenceId = model.PartyId,
                    ReferenceNo = model.PartyCode,
                    LoginUserId = _UserInfo.UserID,
                    UserName = _UserInfo.UserName,
                    LoginUser = (_UserInfo.FirstName + " " + (string.IsNullOrEmpty(_UserInfo.MiddleName) ? _UserInfo.LastName : (_UserInfo.MiddleName + " " + _UserInfo.LastName))),
                    JSONContent = JsonConvert.SerializeObject(model)
                };

                SavePMSActivityInfo(_activity);

                //to do
                _log.Info("[" + _UserInfo.UserName + "]" + _UserInfo.FullName + ", SAVE PROJECT STATUS: " + JsonConvert.SerializeObject(model));

                return model;
            }
        }

        private ProjectInformationViewModel SaveProjectSubmission(ProjectInformationViewModel model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var _ExProject = dbContext.ProjectInformations.FirstOrDefault(c => c.ProjectId == model.ProjectId);
                if (_ExProject != null)
                {
                    _ExProject.ProjectStatusId = model.ProjectStatusId == null ? 0 : model.ProjectStatusId;
                    _ExProject.ApproverStatusId = 2;
                    _ExProject.ProjectApproverId = model.ProjectApproverId;
                    _ExProject.Description = model.Description;
                    _ExProject.ProjectRemarks = model.Description;
                    _ExProject.IsActive = 1;

                    _ExProject.ModifiedBy = _UserInfo.UserID;
                    _ExProject.ModifiedDate = DateTime.Now;

                    dbContext.SaveChanges();
                    model.ReturnType = "SUCCESS";

                    //to do
                    var _activity = new PMSActivityInfo
                    {
                        ActionType = "UPDATE",
                        ActionName = "PROJECT SUBMIT INFO",
                        ControllerName = "PROJECT",
                        MethodName = "SAVE PROJECT INFORMATION",
                        ActionDate = DateTime.Now,
                        Description = "UPDATE PROJECT INFORMATION",
                        ReferenceId = model.PartyId,
                        ReferenceNo = model.PartyCode,
                        LoginUserId = _UserInfo.UserID,
                        UserName = _UserInfo.UserName,
                        LoginUser = (_UserInfo.FirstName + " " + (string.IsNullOrEmpty(_UserInfo.MiddleName) ? _UserInfo.LastName : (_UserInfo.MiddleName + " " + _UserInfo.LastName))),
                        JSONContent = JsonConvert.SerializeObject(model)
                    };

                    SavePMSActivityInfo(_activity);

                    //to do
                    _log.Info("[" + _UserInfo.UserName + "]" + _UserInfo.FullName + ", SAVE PROJECT SUBMISSION: " + JsonConvert.SerializeObject(model));
                }

                return model;
            }
        }

        public DataSourceResult GetProjectVariationAsDataSource(DataSourceRequest request, ProjectVariationViewModel model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var list = (from vrn in dbContext.ProjectVariations
                            join prj in dbContext.ProjectInformations on vrn.ProjectId equals prj.ProjectId
                            let usr = dbContext.VUApplicationUsers.FirstOrDefault(u => u.UserRefId == vrn.ApproverId)
                            where vrn.IsActive == true
                            && (model.ProjectId == null || vrn.ProjectId == model.ProjectId)
                            && (model.VariationId == 0 || vrn.VariationId == model.VariationId)
                            select new ProjectVariationViewModel
                            {
                                VariationId = vrn.VariationId,
                                ProjectId = vrn.ProjectId,
                                ProjectName = prj.ProjectName,
                                ContractBond = prj.ContractBondNo,
                                VariationTypeId = vrn.VariationTypeId,
                                VariationType = vrn.VariationTypeId == 2 ? "FINAL VARIATION" : "TENTATIVE VARIATION",
                                Description = vrn.Description,
                                StartDate = vrn.StartDate,
                                EndDate = vrn.EndDate,
                                VariationAmount = vrn.VariationAmount,
                                InitiationDate = vrn.InitiationDate,
                                VariationDate = vrn.VariationDate,
                                ApproverId = vrn.ApproverId,
                                Approver = usr != null ? usr.FullName : "",
                                ApprovalDate = vrn.ApprovalDate,
                                IsActive = vrn.IsActive,
                                IsApproved = vrn.IsApproved,
                                ApproverI = vrn.ApproverI,
                                ApproverII = vrn.ApproverII,
                                ApproverIII = vrn.ApproverIII,
                                ApproverIV = vrn.ApproverIV,
                                ApproverV = vrn.ApproverV,
                                StatusId = vrn.StatusId,
                                Remarks = vrn.Remarks,
                                UDF1 = vrn.UDF1,
                                UDF2 = vrn.UDF2,
                                UDF3 = vrn.UDF3,
                                UDF4 = vrn.UDF4,
                                UDF5 = vrn.UDF5,
                                CreatedBy = vrn.CreatedBy,
                                CreatedDate = vrn.CreatedDate
                            });
                return list?.ToDataSourceResult(request);
            }
        }

        public ProjectVariationViewModel SaveProjectVariation(ProjectVariationViewModel model, HttpPostedFileBase variationDocument)
        {
            if (model.ActionType == "SAVEVARIATION")
            {
                model = SaveProjectVariationData(model, variationDocument);
            }
            if (model.ActionType == "SAVESTATUS")
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    var _ExVariation = dbContext.ProjectVariations.Where(v => v.VariationId == model.VariationId).FirstOrDefault();
                    _ExVariation.ApprovalDate = DateTime.Now;
                    _ExVariation.StatusId = model.StatusId;
                    _ExVariation.Remarks = model.Remarks;
                    _ExVariation.ModifiedBy = _UserInfo.UserID;
                    _ExVariation.ModifiedDate = DateTime.Now;
                    dbContext.SaveChanges();
                    model.ReturnType = "SUCCESS";
                }
            }
            return model;
        }

        private ProjectVariationViewModel SaveProjectVariationData(ProjectVariationViewModel model, HttpPostedFileBase variationDocument)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var _ExVariation = dbContext.ProjectVariations.Where(v => v.VariationId == model.VariationId).FirstOrDefault();
                if (_ExVariation != null)
                {
                    _ExVariation.ProjectId = model.ProjectId;
                    _ExVariation.VariationTypeId = model.VariationTypeId;
                    _ExVariation.Description = model.Description;
                    _ExVariation.StartDate = model.StartDate;
                    _ExVariation.EndDate = model.EndDate;
                    _ExVariation.VariationAmount = model.VariationAmount;
                    _ExVariation.InitiationDate = model.InitiationDate;
                    _ExVariation.VariationDate = model.VariationDate;
                    _ExVariation.ApproverId = model.ApproverId;
                    _ExVariation.ApprovalDate = model.ApprovalDate;
                    _ExVariation.ApproverI = model.ApproverI;
                    _ExVariation.ApproverII = model.ApproverII;
                    _ExVariation.ApproverIII = model.ApproverIII;
                    _ExVariation.ApproverIV = model.ApproverIV;
                    _ExVariation.ApproverV = model.ApproverV;
                    _ExVariation.StatusId = model.StatusId;
                    _ExVariation.IsActive = true;
                    _ExVariation.UDF1 = model.UDF1;
                    _ExVariation.UDF2 = model.UDF2;
                    _ExVariation.UDF3 = model.UDF3;
                    _ExVariation.UDF4 = model.UDF4;
                    _ExVariation.UDF5 = model.UDF5;
                    _ExVariation.ModifiedDate = DateTime.Now;
                    _ExVariation.ModifiedBy = _UserInfo.UserID;

                    var _Project = dbContext.ProjectInformations.FirstOrDefault(x => x.ProjectId == model.ProjectId);
                    decimal? _rvamount = _Project.RevisedBondAmount == null ? _Project.TotalBondAmount : _Project.RevisedBondAmount;
                    _Project.RevisedBondAmount = decimal.Add((decimal)_rvamount, (decimal)model.VariationAmount);

                    dbContext.SaveChanges();
                }
                else
                {
                    var _variation = new ProjectVariation
                    {
                        ProjectId = model.ProjectId,
                        VariationTypeId = model.VariationTypeId,
                        Description = model.Description,
                        StartDate = model.StartDate,
                        EndDate = model.EndDate,
                        VariationAmount = model.VariationAmount,
                        InitiationDate = model.InitiationDate,
                        VariationDate = model.VariationDate,
                        ApproverId = model.ApproverId,
                        ApprovalDate = model.ApprovalDate,
                        ApproverI = model.ApproverI,
                        ApproverII = model.ApproverII,
                        ApproverIII = model.ApproverIII,
                        ApproverIV = model.ApproverIV,
                        ApproverV = model.ApproverV,
                        StatusId = model.StatusId,
                        IsActive = true,
                        UDF1 = model.UDF1,
                        UDF2 = model.UDF2,
                        UDF3 = model.UDF3,
                        UDF4 = model.UDF4,
                        UDF5 = model.UDF5,
                        CreatedBy = _UserInfo.UserID,
                        CreatedDate = DateTime.Now
                    };
                    dbContext.ProjectVariations.Add(_variation);

                    var _Project = dbContext.ProjectInformations.FirstOrDefault(x => x.ProjectId == model.ProjectId);
                    decimal? _rvamount = _Project.RevisedBondAmount == null ? _Project.TotalBondAmount : _Project.RevisedBondAmount;
                    _Project.RevisedBondAmount = decimal.Add((decimal)_rvamount, (decimal)model.VariationAmount);

                    dbContext.SaveChanges();
                    model.ReturnType = "SUCCESS";
                }

                if (variationDocument != null && variationDocument.ContentLength > 0)
                {
                    string filename = model.VariationTypeId == 2 ? "FinalVariation" : "TentativeVariation";
                    UploadProjectDocument("VARIATIONS", model.ProjectId.ToString(), filename, variationDocument);
                }

                //to do
                _log.Info("[" + _UserInfo.UserName + "]" + _UserInfo.FullName + ", SAVE PROJECT VARIATION: " + JsonConvert.SerializeObject(model));

                return model;
            }
        }

        public DataSourceResult GetProjectDocumentListAsDataSource(DataSourceRequest request, ProjectDocumentViewModel model)
        {
            var doclist = new List<ProjectDocumentViewModel>();

            var _pathList = new List<string> { "Project", "BOQ", "Tender", "Extension", "Contractor", "NIT" };
            foreach (var pl in _pathList)
            {
                if (Directory.Exists(System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["UploadedProjectFilesPath"] + "/" + pl)))
                {
                    if (Directory.Exists(System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["UploadedProjectFilesPath"] + "/" + pl + "/" + model.ProjectId.ToString())))
                    {
                        var _dirpath = System.Web.HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["UploadedProjectFilesPath"] + "/" + pl + "/" + model.ProjectId.ToString());

                        if (_dirpath != null)
                        {
                            string _filename = string.Empty;
                            string _folderPath = pl == "Project" ? "Project" : (pl == "BOQ" ? "BOQ" : (pl == "Tender" ? "Tender" : (pl == "Extension" ? "Extension" : (pl == "Contractor" ? "Contractor" : (pl == "NIT" ? "NIT" : "OTHER")))));
                            string[] fils = Directory.GetFiles(_dirpath);
                            if (fils != null && fils.Count() > 0)
                            {
                                foreach (var fl in fils)
                                {
                                    var ufile = fl.Split('\\');
                                    _filename = ufile[ufile.Length - 1];
                                }
                                var _projectDoc = new ProjectDocumentViewModel
                                {
                                    Id = 1,
                                    SNo = 1,
                                    FileId = 1,
                                    FileTypeId = 1,
                                    ProjectId = model.ProjectId,
                                    FileType = _folderPath,
                                    FileName = _filename,
                                    FilePath = _folderPath + "/" + model.ProjectId.ToString() + "/" + _filename
                                };
                                doclist.Add(_projectDoc);
                            }
                        }
                    }
                }
            }
            return doclist.ToDataSourceResult(request);
        }

        public ProjectInvoiceViewModel ValidateProjectInvoice(ProjectInvoiceViewModel model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                if (model.ActionType.ToUpper() == "MILESTONE")
                {
                    var _ExMilestoneList = dbContext.ProjectMileStones.Where(m => m.mil_pro_ProjectId == model.ProjectId).ToList();
                    if (_ExMilestoneList != null)
                    {
                        var flag = false;
                        var _Milestone = _ExMilestoneList.OrderByDescending(m => m.mil_Id).FirstOrDefault();
                        foreach (var mile in _ExMilestoneList)
                        {
                            var _Task = dbContext.ProjectTasks.FirstOrDefault(t => t.tas_mil_id == mile.mil_Id);
                            if (_Task != null)
                            {
                                flag = true;
                            }
                        }
                        if (flag == false)
                        {
                            model.StatusId = 0;
                            model.Message = "Please Add Milestone's Task and update task to process invoice.";
                        }
                    }
                    else
                    {
                        model.StatusId = 0;
                        model.Message = "Please Add Milestone and Task to process invoice.";
                    }
                }

                if (model.ActionType.ToUpper() == "PAIDINVOICE")
                {
                    var _ExProject = dbContext.ProjectInformations.FirstOrDefault(x => x.ProjectId == model.ProjectId);
                    if (model.InvoiceTypeId == 2)
                    {
                        model.StatusId = _ExProject.IsFinalBillPaid == true ? 1 : 0;
                        model.Message = _ExProject.IsFinalBillPaid == true ? "Final Bill already paid." : "";
                    }
                    if (model.InvoiceTypeId == 3)
                    {
                        model.StatusId = _ExProject.IsSecurityRefunded == true ? 1 : 0;
                        model.Message = _ExProject.IsSecurityRefunded == true ? "EMD/Security already refunded." : "";
                    }
                    if (model.InvoiceTypeId == 4)
                    {
                        model.StatusId = _ExProject.IsWithheldRefunded == true ? 1 : 0;
                        model.Message = _ExProject.IsWithheldRefunded == true ? "Withheld amount already refunded." : "";
                    }
                }

                return model;
            }
        }

        public List<USP_ProjectPaidInvoiceSummaryReportVM> GetPaidInvoiceVoucherListByProjectId(USP_ProjectPaidInvoiceSummaryReportVM model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var data = dbContext.USP_ProjectPaidInvoiceSummaryReport(model.ProjectId, model.DivisionId, model.PartyId, null).ToList();
                var _paymentList = MapperService.AutoMapperGenericsHelper<USP_ProjectPaidInvoiceSummaryReport_Result, USP_ProjectPaidInvoiceSummaryReportVM>.ConvertToListViewEntity(data);
                return _paymentList;
            }
        }

        public DataSourceResult GetProjectDSRListAsDataSource(DataSourceRequest request, ProjectWorkDSRViewModel model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var list = (from dsr in dbContext.ProjectWorkDSRs
                            select new ProjectWorkDSRViewModel
                            {
                                Id = dsr.Id,
                                DSRCode = dsr.DSRCode,
                                DSRType = dsr.DSRType,
                                DSRRate = dsr.DSRRate,
                                FinancialYear = dsr.FinancialYear,
                                Description = dsr.Description,
                                WorkType = dsr.WorkType,
                                Unit = dsr.Unit,
                                Remarks = dsr.Remarks,
                                UDF01 = dsr.UDF01,
                                UDF02 = dsr.UDF02,
                                UDF03 = dsr.UDF03,
                                UDF04 = dsr.UDF04,
                                UDF05 = dsr.UDF05,
                                IsActive = dsr.IsActive,
                                StatusId = dsr.StatusId
                            });
                return list?.ToDataSourceResult(request);
            }
        }

        public ProjectWorkDSRViewModel SaveProjectDSR(ProjectWorkDSRViewModel model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var _ExDSR = dbContext.ProjectWorkDSRs.FirstOrDefault(x => x.DSRCode == model.DSRCode && x.FinancialYear == model.FinancialYear);
                if (_ExDSR != null)
                {
                    _ExDSR.DSRCode = model.DSRCode;
                    _ExDSR.DSRType = model.DSRType;
                    _ExDSR.DSRRate = model.DSRRate;
                    _ExDSR.Description = model.Description;
                    _ExDSR.Unit = model.Unit;
                    _ExDSR.UDF01 = model.UDF01;
                    _ExDSR.UDF02 = model.UDF02;
                    _ExDSR.UDF03 = model.UDF03;
                    _ExDSR.UDF04 = model.UDF04;
                    _ExDSR.UDF05 = model.UDF05;
                    _ExDSR.ModifiedBy = _UserInfo.UserID;
                    _ExDSR.ModifiedDate = DateTime.Now;
                    dbContext.SaveChanges();
                    return model;
                }
                else
                {
                    var _DSR = new ProjectWorkDSR
                    {
                        DSRCode = model.DSRCode,
                        DSRType = model.DSRType,
                        FinancialYear = model.FinancialYear,
                        Description = model.Description,
                        WorkType = model.WorkType,
                        DSRRate = model.DSRRate,
                        Unit = model.Unit,
                        Remarks = model.Remarks,
                        UDF01 = model.UDF01,
                        UDF02 = model.UDF02,
                        UDF03 = model.UDF03,
                        UDF04 = model.UDF04,
                        UDF05 = model.UDF05,
                        IsActive = true,
                        StatusId = 1,
                        CreatedBy = _UserInfo.UserID,
                        CreatedDate = DateTime.Now
                    };
                    dbContext.ProjectWorkDSRs.Add(_DSR);
                    dbContext.SaveChanges();
                    model.Id = _DSR.Id;
                    return model;
                }
            }
        }

        public DataSourceResult GetProjectWorkInfoListAsDataSource(DataSourceRequest request, ProjectWorkInfoViewModel model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var list = (from info in dbContext.ProjectWorkInfoes
                            let cfgt = dbContext.PMSConfigurations.FirstOrDefault(c => c.ConfigType == "ProjectType" && c.ConfigId == info.TypeRefId)
                            let cfgs = dbContext.PMSConfigurations.FirstOrDefault(c => c.ConfigType == "Work_Status" && c.ConfigId == info.StatusId)
                            let dvzn = dbContext.DivisionMasters.FirstOrDefault(d => d.DivisionId == info.DivisionId)
                            where (model.FinancialYear == null || info.FinancialYear == model.FinancialYear)
                            && (model.DivisionId == null || info.DivisionId == model.DivisionId)
                            && (model.StatusId == null || info.StatusId == model.StatusId)
                            && (model.TypeRefId == null || info.TypeRefId == model.TypeRefId)
                            select new ProjectWorkInfoViewModel
                            {
                                Id = info.Id,
                                FinancialYear = info.FinancialYear,
                                DivisionId = info.DivisionId,
                                Division = dvzn != null ? dvzn.DivisionName : null,
                                WorkId = info.WorkId,
                                WorkType = info.WorkType,
                                WorkName = info.WorkName,
                                Description = info.Description,
                                ProjectWorkCode = info.ProjectWorkCode,
                                WorkArea = info.WorkArea,
                                Location = info.Location,
                                UDF01 = info.UDF01,
                                UDF02 = info.UDF02,
                                UDF03 = info.UDF03,
                                UDF04 = info.UDF04,
                                UDF05 = info.UDF05,
                                IsActive = info.IsActive,
                                StatusId = info.StatusId,
                                Status = cfgs != null ? cfgs.ConfigValue : null,
                                ProjectType = cfgt != null ? cfgt.ConfigValue : null,
                                UserRefId = _UserInfo.UserID
                            });
                return list?.ToDataSourceResult(request);
            }
        }

        public DataSourceResult GetProjectWorkSpecificationAsDataSource(DataSourceRequest request, ProjectWorkSpecificationVM model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var list = (from spc in dbContext.ProjectWorkSpecifications
                            join wrk in dbContext.ProjectWorkInfoes on spc.WorkRefId equals wrk.Id
                            join dzn in dbContext.DivisionMasters on wrk.DivisionId equals dzn.DivisionId
                            join dsr in dbContext.ProjectWorkDSRs on spc.DSRCode.Trim() equals dsr.DSRCode.Trim()
                            select new ProjectWorkSpecificationVM
                            {
                                Id = spc.Id,
                                WorkRefId = spc.WorkRefId,
                                WorkName = wrk.WorkName,
                                WorkRefCode = spc.WorkRefCode,
                                DivisionId = wrk.DivisionId,
                                Division = dzn.DivisionName,
                                DSRCode = spc.DSRCode,
                                WorkItem = spc.WorkItem,
                                Description = spc.Description,
                                TotalItem = spc.TotalItem,
                                Length = spc.Length,
                                Width = spc.Width,
                                Height = spc.Height,
                                Quantity = spc.Quantity,
                                Unit = spc.Unit,
                                UDF01 = spc.UDF01,
                                UDF02 = spc.UDF02,
                                UDF03 = spc.UDF03,
                                UDF04 = spc.UDF04,
                                UDF05 = spc.UDF05,
                                IsActive = true,
                                StatusId = 1,
                                ApproverLevelId = spc.ApproverLevelId,
                                ApproverId = spc.ApproverId,
                                CreatedDate = DateTime.Now,
                                CreatedBy = _UserInfo.UserID
                            });
                return list?.ToDataSourceResult(request);
            }
        }

        public ProjectWorkInfoViewModel SaveProjectWorkInfo(ProjectWorkInfoViewModel model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var _ExWorkInfo = dbContext.ProjectWorkInfoes.FirstOrDefault(x => x.DivisionId == model.DivisionId && x.WorkName == model.WorkName);
                if (_ExWorkInfo != null)
                {
                    _ExWorkInfo.WorkType = model.WorkType;
                    _ExWorkInfo.Location = model.Location;
                    _ExWorkInfo.ProjectWorkCode = model.ProjectWorkCode;
                    _ExWorkInfo.ModifiedBy = _UserInfo.UserID;
                    _ExWorkInfo.ModifiedDate = DateTime.Now;
                    dbContext.SaveChanges();
                    return model;
                }
                else
                {
                    var _WorkInfo = new ProjectWorkInfo
                    {
                        FinancialYear = model.FinancialYear,
                        WorkType = model.WorkType,
                        WorkName = model.WorkName,
                        Description = model.Description,
                        ProjectWorkCode = model.ProjectWorkCode,
                        WorkArea = model.WorkArea,
                        Location = model.Location,
                        UDF01 = model.UDF01,
                        UDF02 = model.UDF02,
                        UDF03 = model.UDF03,
                        UDF04 = model.UDF04,
                        UDF05 = model.UDF05,
                        IsActive = true,
                        StatusId = 1,
                        CreatedBy = _UserInfo.UserID,
                        CreatedDate = DateTime.Now
                    };
                    dbContext.ProjectWorkInfoes.Add(_WorkInfo);
                    dbContext.SaveChanges();
                    model.Id = _WorkInfo.Id;
                    return model;
                }
            }
        }

        public ActionResponseViewModel SaveProjectWorkSpecification(List<ProjectWorkSpecificationVM> list)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                if (list != null && list.Count > 0)
                {
                    var spclist = new List<ProjectWorkSpecification>();
                    foreach (var item in list)
                    {
                        var _ExItem = dbContext.ProjectWorkSpecifications.FirstOrDefault(s => s.Id == item.Id);
                        if (_ExItem != null)
                        {
                            _ExItem.WorkRefId = item.WorkRefId;
                            _ExItem.WorkRefCode = item.WorkRefCode;
                            _ExItem.DSRCode = item.DSRCode;
                            _ExItem.WorkItem = item.WorkItem;
                            _ExItem.Description = item.Description;
                            _ExItem.TotalItem = item.TotalItem;
                            _ExItem.Length = item.Length;
                            _ExItem.Width = item.Width;
                            _ExItem.Height = item.Height;
                            _ExItem.Quantity = item.Quantity;
                            _ExItem.Unit = item.Unit;
                            _ExItem.UDF01 = item.UDF01;
                            _ExItem.UDF02 = item.UDF02;
                            _ExItem.UDF03 = item.UDF03;
                            _ExItem.UDF04 = item.UDF04;
                            _ExItem.UDF05 = item.UDF05;
                            _ExItem.IsActive = true;
                            _ExItem.StatusId = 1;
                            _ExItem.ApproverLevelId = item.ApproverLevelId;
                            _ExItem.ApproverId = item.ApproverId;
                            _ExItem.ModifiedDate = DateTime.Now;
                            _ExItem.ModifiedBy = _UserInfo.UserID;
                            dbContext.SaveChanges();
                        }
                        else
                        {
                            var specification = new ProjectWorkSpecification
                            {
                                WorkRefId = item.WorkRefId,
                                WorkRefCode = item.WorkRefCode,
                                DSRCode = item.DSRCode,
                                WorkItem = item.WorkItem,
                                Description = item.Description,
                                TotalItem = item.TotalItem,
                                Length = item.Length,
                                Width = item.Width,
                                Height = item.Height,
                                Quantity = item.Quantity,
                                Unit = item.Unit,
                                UDF01 = item.UDF01,
                                UDF02 = item.UDF02,
                                UDF03 = item.UDF03,
                                UDF04 = item.UDF04,
                                UDF05 = item.UDF05,
                                IsActive = true,
                                StatusId = 1,
                                ApproverLevelId = item.ApproverLevelId,
                                ApproverId = item.ApproverId,
                                CreatedDate = DateTime.Now,
                                CreatedBy = _UserInfo.UserID
                            };
                            spclist.Add(specification);
                        }
                    }
                    if (spclist.Count > 0)
                    {
                        dbContext.ProjectWorkSpecifications.AddRange(spclist);
                        dbContext.SaveChanges();
                    }
                }
                return new ActionResponseViewModel { Message = "SUCCESS" };
            }
        }

        public ProjectInvoiceViewModel GetProjectInformationForBillInvoice(ProjectInvoiceViewModel model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var _project = (from pi in dbContext.ProjectInformations
                                join wc in dbContext.WorkCodes on pi.WorkCodeId equals wc.WorkId
                                join dv in dbContext.DivisionMasters on pi.DivisionId equals dv.DivisionId
                                join dp in dbContext.DepartmentMasters on pi.DepartmentId equals dp.DepartmentId
                                let pat = dbContext.PartyMasters.FirstOrDefault(p => p.PartyId == pi.PartyId)
                                let usr = dbContext.VUApplicationUsers.FirstOrDefault(u => u.UserRefId == pi.ProjectApproverId)
                                let bb = dbContext.VUWorkCodeBudgetBalances.FirstOrDefault(v => v.WorkCodeId == wc.WorkId)
                                where pi.ProjectId == model.ProjectId
                                select new ProjectInvoiceViewModel
                                {
                                    Id = 0, //pi.Id,
                                    ProjectId = pi.ProjectId,
                                    DepartmentId = pi.DepartmentId,
                                    Department = dp.DepartmentName,
                                    DivisionId = pi.DivisionId,
                                    Division = dv.DivisionName,
                                    WorkCodeId = pi.WorkCodeId,
                                    WorkCode = wc.WorkCodeId,
                                    WorkCodeDescription = wc.WorkCodeDescription,
                                    ProjectName = pi.ProjectName,
                                    ContractBondNo = pi.ContractBondNo,
                                    Description = pi.Description,
                                    StartDate = pi.StartDate,
                                    EndDate = pi.EndDate,
                                    CompletionDate = pi.CompletionDate,
                                    PartyId = pi.PartyId,
                                    PartyCode = pat != null ? pat.PartyCode : "",
                                    PartyName = pat != null ? pat.PartyName : "",
                                    //PartyAddress = pat != null ? pat.PartyAddress : "",
                                    MobileNo = pat != null ? pat.MobileNo : "",
                                    Email = pat != null ? pat.EmailId : "",
                                    PAN = pat != null ? pat.PanNo : "",
                                    GSTNo = pat != null ? pat.GSTNo : "",
                                    BankName = pat != null ? pat.BankName : "",
                                    BranchAddress = pat != null ? pat.BranchName : "",
                                    IFSC = pat != null ? pat.IFSCode : "",
                                    AccountNo = pat != null ? pat.PartyAcno : "",

                                    WithheldAmount = pi.Closure_WithheldAmount,
                                    WithheldRefund = pi.Closure_WithheldAmount,
                                    EMD = pi.EMD_Amount,
                                    SecurityAmount = pi.Closure_SecurityAmount,

                                    BondAmount = pi.BondAmount,
                                    BondGSTAmount = pi.GSTAmount,
                                    TotalBondAmount = pi.TotalBondAmount,
                                    TotalRefundAmount = (pi.EMD_Amount != null ? pi.EMD_Amount : 0) + (pi.Closure_SecurityAmount != null ? pi.Closure_SecurityAmount : 0) + (pi.Closure_WithheldAmount != null ? pi.Closure_WithheldAmount : 0),
                                    BudgetAmount = bb.RevisedBudget,
                                    BudgetBalance = bb.EstimatedBudgetBalance,

                                    ApproverStatusId = pi.ApproverStatusId,
                                    ProjectStatusId = pi.ProjectStatusId,
                                    ProjectStatus = pi.ProjectStatusId == 0 ? "DRAFT" : (pi.ProjectStatusId == 1 ? "ACTIVE" : (pi.ProjectStatusId == 2 ? "WAITING FOR APPROVAL" : (pi.ProjectStatusId == 3 ? "CLOSED" : "CANCELLED"))),
                                    IsActive = pi.IsActive,

                                    FinancialYearCode = dbContext.FinancialYears.FirstOrDefault(f => f.IsCurrentFinancialYear == true).FYYearCode,
                                    CreatedDate = pi.CreatedDate,
                                    UserRefId = _UserInfo.UserID
                                }).FirstOrDefault();

                if (_project != null)
                {
                    var data = dbContext.USP_ProjectPaidInvoiceSummaryReport(_project.ProjectId, _project.DivisionId, _project.PartyId, null).ToList();
                    var _reports = MapperService.AutoMapperGenericsHelper<USP_ProjectPaidInvoiceSummaryReport_Result, USP_ProjectPaidInvoiceSummaryReportVM>.ConvertToListViewEntity(data);
                    if (_reports != null && _reports.Count > 0)
                    {
                        var total = _reports.Sum(x => x.GrossAmount);
                        _project.TotalPaidAmount = total;
                    }

                    //if(_project.CompletionDate != null)
                    //{
                    //    if(_project.CompletionDate >= _project.EndDate)
                    //    {
                    //        if (_project.CompletionDate >= DateTime.Now)
                    //        {
                    //            _project.InvoiceTypeId = 1;
                    //        }
                    //        else
                    //        {
                    //            _project.InvoiceTypeId = _project.ProjectStatusId == 1 ? 0 : 1;
                    //        }
                    //    }
                    //    else
                    //    {
                    //        if(_project.EndDate >= DateTime.Now)
                    //        {
                    //            _project.InvoiceTypeId = 1;
                    //        }
                    //        else
                    //        {
                    //            _project.InvoiceTypeId = _project.ProjectStatusId == 1 ? 0 : 1;
                    //        }
                    //    }
                    //}
                    //else
                    //{
                    //    if (_project.EndDate >= DateTime.Now)
                    //    {
                    //        _project.InvoiceTypeId = 1;
                    //    }
                    //    else
                    //    {
                    //        _project.InvoiceTypeId = _project.ProjectStatusId == 1 ? 0 : 1;
                    //    }
                    //}
                }

                return _project;
            }
        }

        public DataSourceResult GetProjectListForInvoiceAsDataSource(DataSourceRequest request, ProjectInformationViewModel model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var list = (from pi in dbContext.ProjectInformations
                            join wc in dbContext.WorkCodes on pi.WorkCodeId equals wc.WorkId
                            join dv in dbContext.DivisionMasters on pi.DivisionId equals dv.DivisionId
                            join dp in dbContext.DepartmentMasters on pi.DepartmentId equals dp.DepartmentId
                            from pt in dbContext.PMSConfigurations.Where(r => r.ConfigId == pi.ProjectTypeId && r.ConfigType == "ProjectType").DefaultIfEmpty()
                            let cfg = dbContext.PMSConfigurations.Where(r => r.ConfigId == pi.ProjectAwardTypeId && r.ConfigType == "Work_Award_Through").FirstOrDefault()
                            let cfgps = dbContext.PMSConfigurations.Where(r => r.ConfigId == pi.ProjectStatusId && r.ConfigType == "Project_Status").FirstOrDefault()
                            let cfgas = dbContext.PMSConfigurations.Where(r => r.ConfigId == pi.ApproverStatusId && r.ConfigType.ToUpper() == "APPROVER_STATUS").FirstOrDefault()
                            let pat = dbContext.PartyMasters.FirstOrDefault(p => p.PartyId == pi.PartyId)
                            let usr = dbContext.VUApplicationUsers.FirstOrDefault(u => u.UserRefId == pi.ProjectApproverId)
                            let bzt = dbContext.VUWorkCodeBudgetBalances.FirstOrDefault(z => z.WorkCodeId == pi.WorkCodeId)
                            where pi.ApproverStatusId == 1
                              && (pi.ProjectStatusId == 1 || pi.ProjectStatusId == 3 || pi.ProjectStatusId == 5)
                              && (model.DivisionId == null || pi.DivisionId == model.DivisionId)
                              && (model.WorkCodeId == null || pi.WorkCodeId == model.WorkCodeId)
                              && (model.ProjectTypeId == null || pi.ProjectTypeId == model.ProjectTypeId)
                              && (model.FinancialYearCode == null || pi.FinancialYearCode == model.FinancialYearCode)
                            select new ProjectInformationViewModel
                            {
                                Id = pi.Id,
                                ProjectId = pi.ProjectId,
                                DepartmentId = pi.DepartmentId,
                                Department = dp.DepartmentName,
                                DivisionId = pi.DivisionId,
                                Division = dv.DivisionName,
                                WorkCodeId = pi.WorkCodeId,
                                WorkCode = wc.WorkCodeId,
                                WorkCodeDescription = wc.WorkCodeDescription,
                                ProjectName = pi.ProjectName,
                                ProjectTypeId = pi.ProjectTypeId,
                                ProjectType = pt.ConfigValue,
                                JobNo = pi.JobNo,
                                ContractBondNo = pi.ContractBondNo,
                                ProjectLocation = pi.ProjectLocation,
                                Description = pi.Description,
                                Duration = pi.Duration,
                                StartDate = pi.StartDate,
                                EndDate = pi.EndDate,
                                PartyId = pi.PartyId,
                                PartyCode = pat != null ? pat.PartyCode : "",
                                PartyName = pat != null ? pat.PartyName : "",
                                JrEngineer = pi.JrEngineer,
                                AsstEngineer = pi.AsstEngineer,
                                SrEngineer = pi.SrEngineer,
                                TenderDate = pi.TenderDate,
                                TenderSanctionDate = pi.TenderSanctionDate,
                                TenderAmount = pi.TenderAmount,
                                EstimatedCost = pi.EstimatedCost,
                                BondAmount = pi.BondAmount,
                                GSTAmount = pi.GSTAmount,
                                TotalBondAmount = pi.TotalBondAmount,
                                RevisedBondAmount = pi.RevisedBondAmount,
                                EMD_Amount = pi.EMD_Amount,
                                EMD_DepositDate = pi.EMD_DepositDate,
                                EMD_TransactionNo = pi.EMD_TransactionNo,
                                IsVillageProject = pi.IsVillageProject,
                                IsSpecialProject = pi.IsSpecialProject,
                                CompletionExtDate = pi.CompletionExtDate,
                                CompletionDate = pi.CompletionDate,
                                BOQAmount = pi.BOQAmount,
                                CessRate = pi.CessRate,
                                NIT_Tender_Variance = pi.NIT_Tender_Variance,
                                NIT_Amount = pi.NIT_Amount,
                                NIT_SanctionDate = pi.NIT_SanctionDate,
                                NIT_ApprovalDate = pi.NIT_ApprovalDate,
                                NIT_MemberI = pi.NIT_MemberI,
                                NIT_MemberII = pi.NIT_MemberII,
                                NIT_MemberIII = pi.NIT_MemberIII,
                                NIT_MemberIV = pi.NIT_MemberIV,
                                NIT_MemberV = pi.NIT_MemberV,
                                Closure_Date = pi.Closure_Date,
                                Closure_Amount = pi.Closure_Amount,
                                Closure_DefaultMemo = pi.Closure_DefaultMemo,
                                Closure_SecurityAmount = pi.Closure_SecurityAmount,
                                Closure_TimeExtPenalty = pi.Closure_TimeExtPenalty,
                                Closure_WithheldAmount = pi.Closure_WithheldAmount,
                                Closure_OtherRecovery = pi.Closure_OtherRecovery,
                                Closure_PojectCompletionDate = pi.Closure_PojectCompletionDate,
                                Closure_JrManager = pi.Closure_JrManager,
                                Closure_Manager = pi.Closure_Manager,
                                Closure_SrManager = pi.Closure_SrManager,
                                Closure_IsApproved = pi.Closure_IsApproved,
                                Closure_ApprovalDate = pi.Closure_ApprovalDate,
                                Closure_ApproverId = pi.Closure_ApproverId,
                                Closure_ApproverRemark = pi.Closure_ApproverRemark,
                                ProjectStatusId = pi.ProjectStatusId,
                                ProjectStatus = cfgps != null ? cfgps.ConfigValue : "",
                                IsActive = pi.IsActive,
                                ProjectApproverId = pi.ProjectApproverId,
                                ProjectApprover = usr.FullName,
                                ProjectApprovalDate = pi.ProjectApprovalDate,
                                ProjectAwardTypeId = pi.ProjectAwardTypeId,
                                ProjectAwardType = cfg.ConfigValue,
                                ProjectRemarks = pi.ProjectRemarks,
                                ApproverStatusId = pi.ApproverStatusId,
                                ApproverStatus = cfgas != null ? cfgas.ConfigValue : "",
                                ApproverRemarks = pi.ApproverRemarks,
                                FinancialYearCode = pi.FinancialYearCode,
                                CreatedDate = pi.CreatedDate,
                                CreatedBy = pi.CreatedBy,
                                UserRefId = _UserInfo.UserID,
                                BankName = pat != null ? pat.BankName : "",
                                BranchAddress = pat != null ? pat.BranchName : "",
                                IFSC = pat != null ? pat.IFSCode : "",
                                AccountNo = pat != null ? pat.PartyAcno : "",
                                WCProposedBudget = bzt != null ? bzt.ProposedBudget : 0,
                                WCRevisedBudget = bzt != null ? bzt.RevisedBudget : 0,
                                WCBudgetAmount = bzt != null ? bzt.RevisedBudget : 0,
                                WCBudgetBalance = bzt != null ? bzt.BudgetBalance : 0,
                                WCEstimatedBudgetBalance = bzt != null ? bzt.EstimatedBudgetBalance : 0,
                                FilterType = pi.ProjectStatusId == 1 ? "RUNNING" : (pi.ProjectStatusId == 5 ? "FINAL" : (pi.ProjectStatusId == 3 ? "SECURITY" : "GENERAL"))
                            });
                return list?.ToDataSourceResult(request);
            }
        }

        public WorkSupplyOrderViewModel ValidateWorkSupplyOrder(WorkSupplyOrderViewModel model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var _ExWorkOrder = dbContext.WorkAndSupplyOrderInfoes.Where(x => x.OrderNo == model.OrderNo && x.DivisionId == model.DivisionId && x.OrderFYCode.Trim() == model.OrderFYCode.Trim() && x.OrderTypeId == model.OrderTypeId && x.StatusId != 3).FirstOrDefault();
                //var _ExWorkOrder = dbContext.WorkAndSupplyOrderInfoes.Where(x => x.OrderNo == model.OrderNo && x.DivisionId == model.DivisionId && x.OrderFYCode.Trim() == model.OrderFYCode.Trim() && x.StatusId != 3).FirstOrDefault();
                if (_ExWorkOrder == null)
                {
                    model.StatusId = 0;
                    model.Message = "OK";
                }
                else
                {
                    model.StatusId = 1;
                    model.Message = "This Order No is already exists.";
                }

                return model;
            }
        }

        public ProjectGISLocationVM SaveProjectGISDetail(ProjectGISLocationVM model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var _ExProjectGIS = dbContext.ProjectLocations.Where(v => v.ProjectId == model.ProjectId).FirstOrDefault();
                if (_ExProjectGIS != null)
                {
                    //_ExProjectGIS.ProjectId = model.ProjectId;
                    _ExProjectGIS.GISKey = model.GISKey;
                    _ExProjectGIS.GISPassword = model.GISPassword;
                    _ExProjectGIS.EntryDate = DateTime.Now;
                    _ExProjectGIS.Description = model.Description;
                    _ExProjectGIS.Longitude = model.Longitude;
                    _ExProjectGIS.Latitude = model.Latitude;
                    _ExProjectGIS.Altitude = model.Altitude;
                    _ExProjectGIS.StartingPoint = model.StartingPoint;
                    _ExProjectGIS.EndingPoint = model.EndingPoint;
                    _ExProjectGIS.GISUrl = model.GISUrl;
                    _ExProjectGIS.RefUrl = model.RefUrl;
                    _ExProjectGIS.StatusId = model.StatusId;
                    _ExProjectGIS.IsActive = true;
                    _ExProjectGIS.ApprovedBy = model.ApprovedBy;
                    _ExProjectGIS.ApprovalDate = model.ApprovalDate;
                    _ExProjectGIS.ApproverRemark = model.ApproverRemark;
                    _ExProjectGIS.IsApproved = true;
                    _ExProjectGIS.UDF01 = model.UDF01;
                    _ExProjectGIS.UDF02 = model.UDF02;
                    _ExProjectGIS.UDF03 = model.UDF03;
                    _ExProjectGIS.UDF04 = model.UDF04;
                    _ExProjectGIS.UDF05 = model.UDF05;
                    _ExProjectGIS.UDF06 = model.UDF06;
                    _ExProjectGIS.UDF07 = model.UDF07;
                    _ExProjectGIS.UDF08 = model.UDF08;
                    _ExProjectGIS.UDF09 = model.UDF09;
                    _ExProjectGIS.UDF10 = model.UDF10;
                    _ExProjectGIS.ModifiedDate = DateTime.Now;
                    _ExProjectGIS.ModifiedBy = _UserInfo.UserID;

                    model.ReturnType = "SUCCESS";
                    model.Message = "GIS saved successfully.";

                    dbContext.SaveChanges();
                }
                else
                {
                    var _variation = new ProjectLocation
                    {
                        ProjectId = model.ProjectId,
                        GISKey = model.GISKey,
                        GISPassword = model.GISPassword,
                        EntryDate = DateTime.Now,
                        Description = model.Description,
                        Longitude = model.Longitude,
                        Latitude = model.Latitude,
                        Altitude = model.Altitude,
                        StartingPoint = model.StartingPoint,
                        EndingPoint = model.EndingPoint,
                        GISUrl = model.GISUrl,
                        RefUrl = model.RefUrl,
                        StatusId = model.StatusId,
                        IsActive = true,
                        ApprovedBy = model.ApprovedBy,
                        ApprovalDate = model.ApprovalDate,
                        ApproverRemark = model.ApproverRemark,
                        IsApproved = true,
                        UDF01 = model.UDF01,
                        UDF02 = model.UDF02,
                        UDF03 = model.UDF03,
                        UDF04 = model.UDF04,
                        UDF05 = model.UDF05,
                        UDF06 = model.UDF06,
                        UDF07 = model.UDF07,
                        UDF08 = model.UDF08,
                        UDF09 = model.UDF09,
                        UDF10 = model.UDF10,
                        CreatedDate = DateTime.Now,
                        CreatedBy = _UserInfo.UserID,
                    };
                    dbContext.ProjectLocations.Add(_variation);

                    dbContext.SaveChanges();
                    model.ReturnType = "SUCCESS";
                    model.Message = "GIS saved successfully.";
                }

                return model;
            }
        }

        public ProjectGISLocationVM GetProjectGISDetailById(ProjectGISLocationVM model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var _ExProjectGIS = dbContext.ProjectLocations.Where(v => v.ProjectId == model.ProjectId).FirstOrDefault();
                if (_ExProjectGIS != null)
                {
                    model.ProjectId = _ExProjectGIS.ProjectId;
                    model.GISKey = _ExProjectGIS.GISKey;
                    model.GISPassword = _ExProjectGIS.GISPassword;
                    model.EntryDate = DateTime.Now;
                    model.Description = _ExProjectGIS.Description;
                    model.Longitude = _ExProjectGIS.Longitude;
                    model.Latitude = _ExProjectGIS.Latitude;
                    model.Altitude = _ExProjectGIS.Altitude;
                    model.StartingPoint = _ExProjectGIS.StartingPoint;
                    model.EndingPoint = _ExProjectGIS.EndingPoint;
                    model.GISUrl = _ExProjectGIS.GISUrl;
                    model.RefUrl = _ExProjectGIS.RefUrl;
                    model.StatusId = _ExProjectGIS.StatusId;
                    model.IsActive = _ExProjectGIS.IsActive;
                    model.ApprovedBy = _ExProjectGIS.ApprovedBy;
                    model.ApprovalDate = _ExProjectGIS.ApprovalDate;
                    model.ApproverRemark = _ExProjectGIS.ApproverRemark;
                    model.IsApproved = _ExProjectGIS.IsApproved;
                    model.UDF01 = _ExProjectGIS.UDF01;
                    model.UDF02 = _ExProjectGIS.UDF02;
                    model.UDF03 = _ExProjectGIS.UDF03;
                    model.UDF04 = _ExProjectGIS.UDF04;
                    model.UDF05 = _ExProjectGIS.UDF05;
                    model.UDF06 = _ExProjectGIS.UDF06;
                    model.UDF07 = _ExProjectGIS.UDF07;
                    model.UDF08 = _ExProjectGIS.UDF08;
                    model.UDF09 = _ExProjectGIS.UDF09;
                    model.UDF10 = _ExProjectGIS.UDF10;
                    model.CreatedBy = _ExProjectGIS.CreatedBy;
                    model.CreatedDate = _ExProjectGIS.CreatedDate;
                    model.ModifiedDate = DateTime.Now;
                    model.ModifiedBy = _UserInfo.UserID;
                }

                return model;
            }
        }

        public DataSourceResult GetFMSFinancialYearListAsDataSource(DataSourceRequest request, DropDownViewModel model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var list = (from fy in dbContext.FinancialYears
                            select new DropDownViewModel
                            {
                                Id = fy.Id,
                                Text = fy.FYYearCode,
                                Value = fy.FYYearCode,
                                RefCode = fy.FYYearCode,
                                StartDate = fy.FYStartDate,
                                EndDate = fy.FYEndDate,
                                IsActive = fy.IsCurrentFinancialYear
                            });
                return list?.ToDataSourceResult(request);
            }
        }

        public AdminApprovalRightVM GetAdminApprovalRightByDesignation(AdminApprovalRightVM model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var _info = (from aprv in dbContext.AdminApprovalRights
                             let cfg = dbContext.PMSConfigurations.FirstOrDefault(x => x.ConfigType.ToUpper() == "PROJECTTYPE" && x.ConfigId == aprv.TypeId)
                             where aprv.Designation.Trim() == model.Designation.Trim()
                             select new AdminApprovalRightVM
                             {
                                 Id = aprv.Id,
                                 TypeId = aprv.TypeId,
                                 OrderType = aprv.OrderType,
                                 Designation = aprv.Designation,
                                 MinimumLimit = aprv.MinimumLimit,
                                 MaximumLimit = aprv.MaximumLimit,
                                 AnnualLimit = aprv.AnnualLimit,
                                 Description = aprv.Description,
                                 FinancialYear = aprv.FinancialYear,
                                 ReferenceLetterNo = aprv.ReferenceLetterNo,
                                 WorkType = cfg != null ? cfg.ConfigValue : ""
                             }).FirstOrDefault();
                var _ExOrder = dbContext.WorkAndSupplyOrderInfoes.Where(x => x.DivisionId == model.DivisionId && x.OrderTypeId == model.OrderTypeId && x.SanctionBy.Trim() == model.Designation.Trim() && x.StatusId == 2).ToList();
                if (_info != null && _ExOrder != null)
                {
                    decimal? _TotalAmount = _ExOrder.Sum(x => x.GrossAmount);
                    _info.AnnualExpense = _TotalAmount;
                    var gflag = _TotalAmount > _info.AnnualLimit ? true : false;
                    if (gflag)
                    {
                        _info.IsExceedingAnnual = gflag;
                        _info.Status = "TRUE";
                        _info.Message = "Sanction Officer exceeding annual approval limit: " + _info.AnnualLimit + ", Please contact administration.";
                    }
                }
                return _info;
            }
        }

        public DataSourceResult GetConfigurationMasterListAsDataSource(DataSourceRequest request, DropDownViewModel model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var list = (from cfg in dbContext.PMSConfigurations
                            where cfg.ConfigType.ToUpper() == model.FilterType.ToUpper()
                            select new DropDownViewModel
                            {
                                Id = cfg.ConfigId,
                                Text = cfg.ConfigValue,
                                Value = cfg.ConfigId.Value.ToString(),
                                RefCode = cfg.ConfigCode,
                                FilterType = cfg.ConfigType
                            });
                return list?.ToDataSourceResult(request);
            }
        }

        public AdminApprovalRightVM ValidateWorkAndSupplyOrdeApprovalByDesignation(AdminApprovalRightVM model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                model.Status = "FALSE";
                model.Message = "OK";
                string msg = string.Empty;
                if (model.OrderTypeId == 2 || model.OrderTypeId == 3)
                {
                    List<string> _OfficerList = new List<string> { "SM", "DGM", "GM", "SPO" };

                    if (_OfficerList.Contains(model.Designation.ToUpper()))
                    {
                        var _FY = dbContext.FinancialYears.FirstOrDefault(x => x.IsCurrentFinancialYear == true);
                        var _ExOrder = dbContext.WorkAndSupplyOrderInfoes.Where(x => x.DivisionId == model.DivisionId && x.OrderTypeId == model.OrderTypeId && x.SanctionBy.Trim() == model.Designation.Trim() && x.StatusId == 2 && x.FinancialYearCode.Trim() == _FY.FYYearCode.Trim()).ToList();
                        if (_ExOrder != null && _ExOrder.Count > 0)
                        {
                            var _Officer = dbContext.AdminApprovalRights.FirstOrDefault(x => x.Designation.Trim() == model.Designation.Trim());
                            if (_Officer != null)
                            {
                                var flag = model.MaximumLimit > _Officer.MaximumLimit ? true : false;
                                if (flag)
                                {
                                    model.Status = "TRUE";
                                    model.Message = "Sanction Officer exceeding per order approval limit: " + _Officer.MaximumLimit;
                                }
                                else
                                {
                                    decimal? _TotalAmount = _ExOrder.Sum(x => x.GrossAmount);
                                    var gflag = _TotalAmount > _Officer.AnnualLimit ? true : false;
                                    if (gflag)
                                    {
                                        model.Status = "TRUE";
                                        model.Message = "Sanction Officer exceeding annual approval limit: " + _Officer.AnnualLimit + ", Please contact administration.";
                                    }
                                }
                            }
                        }
                    }
                }
                return model;
            }
        }

        public DataSourceResult GetProjectEstimationDetailAsDataSource(DataSourceRequest request, ProjectEstimationVM model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var list = (from pi in dbContext.ProjectEstimations
                            join dv in dbContext.DivisionMasters on pi.DivisionId equals dv.DivisionId
                            from pt in dbContext.PMSConfigurations.Where(r => r.ConfigId == pi.WorkTypeId && r.ConfigType == "ProjectType").DefaultIfEmpty()
                            let cfg = dbContext.PMSConfigurations.Where(r => r.ConfigId == pi.BondTypeId && r.ConfigType == "Work_Award_Through").FirstOrDefault()
                            let cfgps = dbContext.PMSConfigurations.Where(r => r.ConfigId == pi.StatusId && r.ConfigType == "Project_Status").FirstOrDefault()
                            let cfgas = dbContext.PMSConfigurations.Where(r => r.ConfigId == pi.ApproverStatusId && r.ConfigType.ToUpper() == "APPROVER_STATUS").FirstOrDefault()
                            let cfgot = dbContext.PMSConfigurations.Where(r => r.ConfigId == pi.BondTypeId && r.ConfigType.ToUpper() == "ORDER_TYPE").FirstOrDefault()
                            let wc = dbContext.WorkCodes.FirstOrDefault(p => p.WorkId == pi.WorkCodeId)
                            let usr = dbContext.VUApplicationUsers.FirstOrDefault(u => u.UserRefId == pi.ApproverId)
                            let bzt = dbContext.VUWorkCodeBudgetBalances.FirstOrDefault(z => z.WorkCodeId == pi.WorkCodeId)
                            where pi.IsActive == true && DivisionList.Contains(pi.DivisionId.Value)
                              //&& (pi.StatusId == 1 || pi.StatusId == 3 || pi.StatusId == 5)
                              && (model.DivisionId == null || pi.DivisionId == model.DivisionId)
                              && (model.WorkCodeId == null || pi.WorkCodeId == model.WorkCodeId)
                              && (model.WorkTypeId == null || pi.WorkTypeId == model.WorkTypeId)
                              && (model.FinancialYear == null || pi.FinancialYear == model.FinancialYear)
                            select new ProjectEstimationVM
                            {
                                Id = pi.Id,
                                FinancialYear = pi.FinancialYear,
                                ProjectId = pi.ProjectId,
                                DivisionId = pi.DivisionId,
                                Division = dv.DivisionName,
                                WorkCodeId = pi.WorkCodeId,
                                WorkCode = wc.WorkCodeId,
                                WorkCodeDescription = wc.WorkCodeDescription,
                                WorkName = pi.WorkName,
                                WorkTypeId = pi.WorkTypeId,
                                WorkType = pt.ConfigValue,
                                BondTypeId = pi.BondTypeId,
                                BondType = pi.BondTypeId == 1 ? "CONTRACT BOND" : (cfgot != null ? cfgot.ConfigValue : "OTHER"),
                                JobNo = pi.JobNo,
                                Location = pi.Location,
                                Description = pi.Description,
                                WorkArea = pi.WorkArea,
                                WorkStartDate = pi.WorkStartDate,
                                WorkEndDate = pi.WorkEndDate,
                                PR_Amount = pi.PR_Amount,
                                PR_Approval_Date = pi.PR_Approval_Date,
                                PR_ApprovedBy = pi.PR_ApprovedBy,
                                PR_Approver_Name = pi.PR_Approver_Name,
                                EST_Amount = pi.EST_Amount,
                                EST_Approval_Date = pi.EST_Approval_Date,
                                EST_Approver_01 = pi.EST_Approver_01,
                                EST_Approver_02 = pi.EST_Approver_02,
                                EST_Approver_03 = pi.EST_Approver_03,
                                EST_Approver_04 = pi.EST_Approver_04,
                                EST_Approver_05 = pi.EST_Approver_05,
                                EST_Remarks = pi.EST_Remarks,
                                NIT_Amount = pi.NIT_Amount,
                                NIT_Approval_Date = pi.NIT_Approval_Date,
                                NIT_ApprovedBy = pi.NIT_ApprovedBy,
                                NIT_Approver_Name = pi.NIT_Approver_Name,
                                NIT_BOQ_Amount = pi.NIT_BOQ_Amount,
                                NIT_CessRate = pi.NIT_CessRate,
                                NIT_Variance = pi.NIT_Variance,
                                Is_ET_Invitation = pi.Is_ET_Invitation,
                                ET_Amount = pi.ET_Amount,
                                ET_Approval_Date = pi.ET_Approval_Date,
                                ET_Approver_01 = pi.ET_Approver_01,
                                ET_Approver_02 = pi.ET_Approver_02,
                                ET_Approver_03 = pi.ET_Approver_03,
                                ET_Approver_04 = pi.ET_Approver_04,
                                ET_Approver_05 = pi.ET_Approver_05,
                                ET_Remarks = pi.ET_Remarks,
                                ET_StatusId = pi.ET_StatusId,
                                ET_Status = pi.ET_StatusId == 1 ? "CLEARED" : (pi.ET_StatusId == 2 ? "WAITING" : (pi.ET_StatusId == 3 ? "PUBLISHED" : "NOT REQUIRED")),
                                ApproverId = pi.ApproverId,
                                ApprovalDate = pi.ApprovalDate,
                                ApproverStatusId = pi.ApproverStatusId,
                                ApproverStatus = cfgas != null ? cfgas.ConfigValue : "",
                                ApproverRemarks = pi.ApproverRemarks,
                                ProjectApprover = usr != null ? usr.FullName : "",
                                StatusId = pi.StatusId,
                                IsActive = pi.IsActive,
                                RegisterSerialNo = pi.RegisterSerialNo,
                                CreatedDate = pi.CreatedDate,
                                CreatedBy = pi.CreatedBy,
                                UserRefId = _UserInfo.UserID,
                                JobReferenceCode = pi.JobReferenceCode,
                                Status = cfgps != null ? cfgps.ConfigValue : ""
                            });
                return list?.ToDataSourceResult(request);
            }
        }

        public ProjectEstimationVM GetProjectEstimationDetailById(ProjectEstimationVM model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var list = (from pi in dbContext.ProjectEstimations
                            join dv in dbContext.DivisionMasters on pi.DivisionId equals dv.DivisionId
                            from pt in dbContext.PMSConfigurations.Where(r => r.ConfigId == pi.WorkTypeId && r.ConfigType == "ProjectType").DefaultIfEmpty()
                            let cfg = dbContext.PMSConfigurations.Where(r => r.ConfigId == pi.BondTypeId && r.ConfigType == "Work_Award_Through").FirstOrDefault()
                            let cfgps = dbContext.PMSConfigurations.Where(r => r.ConfigId == pi.StatusId && r.ConfigType == "Project_Status").FirstOrDefault()
                            let cfgas = dbContext.PMSConfigurations.Where(r => r.ConfigId == pi.ApproverStatusId && r.ConfigType.ToUpper() == "APPROVER_STATUS").FirstOrDefault()
                            let wc = dbContext.WorkCodes.FirstOrDefault(p => p.WorkId == pi.WorkCodeId)
                            let usr = dbContext.VUApplicationUsers.FirstOrDefault(u => u.UserRefId == pi.ApproverId)
                            let bzt = dbContext.VUWorkCodeBudgetBalances.FirstOrDefault(z => z.WorkCodeId == pi.WorkCodeId)
                            where pi.Id == model.Id
                            select new ProjectEstimationVM
                            {
                                Id = pi.Id,
                                FinancialYear = pi.FinancialYear,
                                ProjectId = pi.ProjectId,
                                DivisionId = pi.DivisionId,
                                Division = dv.DivisionName,
                                DivisionCode = dv.DivisionCode,
                                WorkCodeId = pi.WorkCodeId,
                                WorkCode = wc.WorkCodeId,
                                WorkCodeDescription = wc.WorkCodeDescription,
                                WorkName = pi.WorkName,
                                WorkTypeId = pi.WorkTypeId,
                                WorkType = pt.ConfigValue,
                                BondTypeId = pi.BondTypeId,
                                BondType = pi.BondTypeId == 1 ? "CONTRACT BOND" : (pi.BondTypeId == 2 ? "WORK ORDER" : (pi.BondTypeId == 3 ? "SUPPLY ORDER" : (pi.BondTypeId == 4 ? "EOI" : (pi.BondTypeId == 5 ? "MOU" : (pi.BondTypeId == 34 ? "AMC" : "OTHER"))))),
                                BondTypeCode = pi.BondTypeId == 1 ? "CB" : (pi.BondTypeId == 2 ? "WO" : (pi.BondTypeId == 3 ? "SO" : (pi.BondTypeId == 4 ? "EOI" : (pi.BondTypeId == 5 ? "MOU" : (pi.BondTypeId == 34 ? "AMC" : "OT"))))),
                                JobNo = pi.JobNo,
                                JobReferenceCode = pi.JobReferenceCode,
                                Location = pi.Location,
                                Description = pi.Description,
                                WorkArea = pi.WorkArea,
                                WorkStartDate = pi.WorkStartDate,
                                WorkEndDate = pi.WorkEndDate,
                                PR_Amount = pi.PR_Amount,
                                PR_Approval_Date = pi.PR_Approval_Date,
                                PR_ApprovedBy = pi.PR_ApprovedBy,
                                PR_Approver_Name = pi.PR_Approver_Name,
                                EST_Amount = pi.EST_Amount,
                                EST_Approval_Date = pi.EST_Approval_Date,
                                EST_Approver_01 = pi.EST_Approver_01,
                                EST_Approver_02 = pi.EST_Approver_02,
                                EST_Approver_03 = pi.EST_Approver_03,
                                EST_Approver_04 = pi.EST_Approver_04,
                                EST_Approver_05 = pi.EST_Approver_05,
                                EST_Remarks = pi.EST_Remarks,
                                NIT_Amount = pi.NIT_Amount,
                                NIT_Approval_Date = pi.NIT_Approval_Date,
                                NIT_ApprovedBy = pi.NIT_ApprovedBy,
                                NIT_Approver_Name = pi.NIT_Approver_Name,
                                NIT_BOQ_Amount = pi.NIT_BOQ_Amount,
                                NIT_CessRate = pi.NIT_CessRate,
                                NIT_Variance = pi.NIT_Variance,
                                ET_Amount = pi.ET_Amount,
                                Is_ET_Invitation = pi.Is_ET_Invitation,
                                ET_Approval_Date = pi.ET_Approval_Date,
                                ET_Approver_01 = pi.ET_Approver_01,
                                ET_Approver_02 = pi.ET_Approver_02,
                                ET_Approver_03 = pi.ET_Approver_03,
                                ET_Approver_04 = pi.ET_Approver_04,
                                ET_Approver_05 = pi.ET_Approver_05,
                                ET_Remarks = pi.ET_Remarks,
                                ET_StatusId = pi.ET_StatusId,
                                ET_Status = pi.ET_StatusId == 1 ? "CLEARED" : (pi.ET_StatusId == 2 ? "WAITING" : (pi.ET_StatusId == 3 ? "PUBLISHED" : "NOT REQUIRED")),
                                ApproverId = pi.ApproverId,
                                ProjectApprover = usr != null ? usr.FullName : "",
                                ApprovalDate = pi.ApprovalDate,
                                ApproverStatusId = pi.ApproverStatusId,
                                ApproverStatus = cfgas != null ? cfgas.ConfigValue : "",
                                ApproverRemarks = pi.ApproverRemarks,
                                StatusId = pi.StatusId,
                                IsActive = pi.IsActive,
                                RegisterSerialNo = pi.RegisterSerialNo,
                                CreatedDate = pi.CreatedDate,
                                CreatedBy = pi.CreatedBy,
                                UserRefId = _UserInfo.UserID,
                                Status = pi.StatusId == 1 ? "ACTIVE" : (pi.StatusId == 2 ? "APPROVAL AWAITING" : (pi.StatusId == 3 ? "CLOSED" : (pi.StatusId == 4 ? "RJECTED" : "DRAFT")))
                            }).FirstOrDefault();
                return list;
            }
        }

        public ProjectEstimationVM ValidateProjectEstimationDetail(ProjectEstimationVM model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                if (model.ActionType == "SERIAL_NO")
                {
                    var _ExWork = dbContext.ProjectEstimations.Where(x => x.FinancialYear.Trim() == model.FinancialYear.Trim() && x.DivisionId == model.DivisionId && x.RegisterSerialNo == model.RegisterSerialNo).FirstOrDefault();
                    model.Message = _ExWork == null ? "NOT_EXIST" : "EXIST";
                }
                if (model.ActionType == "JOB_NO")
                {
                    var _ExWork = dbContext.ProjectEstimations.Where(x => x.JobNo.Trim() == model.JobNo.Trim() && x.Id != model.Id).FirstOrDefault();
                    model.Message = _ExWork == null ? "NOT_EXIST" : "EXIST";
                }
                return model;
            }
        }

        public ProjectEstimationVM SaveProjectEstimationInfo(ProjectEstimationVM model)
        {
            if (model.ActionType == "SAVE_PRINCIPLE")
            {
                model = SaveProjectPrincipleAcceptance(model);
            }
            if (model.ActionType == "SAVE_ESTIMATION")
            {
                model = SaveProjectEstimationDetail(model);
            }
            if (model.ActionType == "SAVE_JOBNO")
            {
                model = GenerateProjectJobNo(model);
            }
            if (model.ActionType == "SAVE_E_TENDER")
            {
                model = SaveProjectETenderInfo(model);
            }
            if (model.ActionType == "SUBMIT_PROJECT")
            {
                model = SubmitProjectEstimation(model);
            }
            if (model.ActionType == "SAVE_STATUS")
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    var _ExInfo = dbContext.ProjectEstimations.FirstOrDefault(x => x.Id == model.Id);
                    _ExInfo.ApproverStatusId = model.ApproverStatusId;
                    _ExInfo.ApprovalDate = DateTime.Now;
                    _ExInfo.ApproverRemarks = model.ApproverRemarks;
                    _ExInfo.ModifiedBy = _UserInfo.UserID;
                    _ExInfo.ModifiedDate = DateTime.Now;
                    dbContext.SaveChanges();

                    //to do
                    _log.Info("[" + _UserInfo.UserName + "]" + _UserInfo.FullName + ", SAVE PROJECT ESTIMATION STATUS: " + JsonConvert.SerializeObject(model));
                }
            }
            return model;
        }

        private ProjectEstimationVM SubmitProjectEstimation(ProjectEstimationVM model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var _ExInfo = dbContext.ProjectEstimations.FirstOrDefault(x => x.Id == model.Id);
                if (_ExInfo != null)
                {
                    _ExInfo.ApproverId = model.ApproverId;
                    _ExInfo.ApproverRemarks = model.ApproverRemarks;
                    _ExInfo.StatusId = model.StatusId;
                    _ExInfo.ApproverStatusId = 2;
                    _ExInfo.ModifiedBy = _UserInfo.UserID;
                    _ExInfo.ModifiedDate = DateTime.Now;

                    dbContext.SaveChanges();
                    //to do
                    _log.Info("[" + _UserInfo.UserName + "]" + _UserInfo.FullName + ", SUBMIT ESTIMATION INFO: " + JsonConvert.SerializeObject(model));
                }
            }
            return model;
        }

        private ProjectEstimationVM GenerateProjectJobNo(ProjectEstimationVM model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var _ExInfo = dbContext.ProjectEstimations.FirstOrDefault(x => x.Id == model.Id);
            }
            return model;
        }

        private ProjectEstimationVM SaveProjectETenderInfo(ProjectEstimationVM model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                if (model.Id > 0)
                {
                    var _Duplicate = dbContext.ProjectEstimations.FirstOrDefault(x => x.JobNo.Trim() == model.JobNo.Trim() && x.Id != model.Id);
                    if (_Duplicate == null)
                    {
                        var _ExInfo = dbContext.ProjectEstimations.FirstOrDefault(x => x.Id == model.Id);
                        if (_ExInfo != null)
                        {
                            _ExInfo.NIT_Amount = model.NIT_Amount;
                            _ExInfo.NIT_Approval_Date = model.NIT_Approval_Date;
                            _ExInfo.NIT_ApprovedBy = model.NIT_ApprovedBy;
                            _ExInfo.NIT_Approver_Name = model.NIT_Approver_Name;
                            _ExInfo.Is_ET_Invitation = model.Is_ET_Invitation;
                            _ExInfo.ET_Amount = model.ET_Amount;
                            _ExInfo.ET_Approval_Date = model.ET_Approval_Date;
                            _ExInfo.RegisterSerialNo = model.RegisterSerialNo;
                            _ExInfo.JobNo = model.JobNo;
                            _ExInfo.JobReferenceCode = model.JobReferenceCode;
                            _ExInfo.WorkCodeId = model.WorkCodeId;

                            _ExInfo.ET_Approver_01 = model.ET_Approver_01;
                            _ExInfo.ET_Approver_02 = model.ET_Approver_02;
                            _ExInfo.ET_Approver_03 = model.ET_Approver_03;
                            _ExInfo.ET_Approver_04 = model.ET_Approver_04;
                            _ExInfo.ET_Approver_05 = model.ET_Approver_05;
                            _ExInfo.ET_Remarks = model.ET_Remarks;
                            _ExInfo.ET_StatusId = model.ET_StatusId;
                            _ExInfo.WorkStartDate = model.WorkStartDate;
                            _ExInfo.WorkEndDate = model.WorkEndDate;
                            //_ExInfo.NIT_CessRate = model.NIT_CessRate;
                            //_ExInfo.NIT_BOQ_Amount = model.NIT_BOQ_Amount;
                            //_ExInfo.NIT_Variance = model.NIT_Variance;
                            _ExInfo.ModifiedBy = _UserInfo.UserID;
                            _ExInfo.ModifiedDate = DateTime.Now;

                            dbContext.SaveChanges();
                            model.Message = "SUCCESS";

                            //to do
                            _log.Info("[" + _UserInfo.UserName + "]" + _UserInfo.FullName + ", SAVE E-TENDER INFO: " + JsonConvert.SerializeObject(model));
                        }
                        else
                        {
                            model.Message = "FAILED";
                        }
                    }
                    else
                    {
                        model.Message = "EXIST";
                    }
                }
                return model;
            }
        }

        private ProjectEstimationVM SaveProjectEstimationDetail(ProjectEstimationVM model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                if (model.Id > 0)
                {
                    var _ExInfo = dbContext.ProjectEstimations.FirstOrDefault(x => x.Id == model.Id);
                    if (_ExInfo != null)
                    {
                        _ExInfo.EST_Amount = model.EST_Amount;
                        _ExInfo.EST_Approval_Date = model.EST_Approval_Date;
                        _ExInfo.EST_Approver_01 = model.EST_Approver_01;
                        _ExInfo.EST_Approver_02 = model.EST_Approver_02;
                        _ExInfo.EST_Approver_03 = model.EST_Approver_03;
                        _ExInfo.EST_Approver_04 = model.EST_Approver_04;
                        _ExInfo.EST_Approver_05 = model.EST_Approver_05;
                        _ExInfo.EST_Remarks = model.EST_Remarks;
                        _ExInfo.ET_StatusId = model.ET_StatusId;
                        _ExInfo.NIT_CessRate = model.NIT_CessRate;
                        _ExInfo.NIT_BOQ_Amount = model.NIT_BOQ_Amount;
                        _ExInfo.NIT_Variance = model.NIT_Variance;
                        _ExInfo.ModifiedBy = _UserInfo.UserID;
                        _ExInfo.ModifiedDate = DateTime.Now;

                        dbContext.SaveChanges();
                        model.Message = "SUCCESS";
                        //to do
                        _log.Info("[" + _UserInfo.UserName + "]" + _UserInfo.FullName + ", SAVE PROJECT ESTIMATION: " + JsonConvert.SerializeObject(model));
                    }
                    else
                    {
                        model.Message = "FAILED";
                    }
                }
                return model;
            }
        }

        private ProjectEstimationVM SaveProjectPrincipleAcceptance(ProjectEstimationVM model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var _ExInfo = dbContext.ProjectEstimations.FirstOrDefault(x => x.Id == model.Id);
                if (_ExInfo != null)
                {
                    _ExInfo.DivisionId = model.DivisionId;
                    _ExInfo.WorkName = model.WorkName;
                    _ExInfo.Location = model.Location;
                    _ExInfo.WorkArea = model.WorkArea;
                    _ExInfo.Description = model.Description;
                    _ExInfo.BondTypeId = model.BondTypeId;
                    _ExInfo.WorkTypeId = model.WorkTypeId;
                    _ExInfo.PR_Amount = model.PR_Amount;
                    _ExInfo.PR_Approval_Date = model.PR_Approval_Date;
                    _ExInfo.PR_ApprovedBy = model.PR_ApprovedBy;
                    _ExInfo.PR_Approver_Name = model.PR_Approver_Name;
                    _ExInfo.ModifiedBy = _UserInfo.UserID;
                    _ExInfo.ModifiedDate = DateTime.Now;

                    dbContext.SaveChanges();
                    //to do
                    _log.Info("[" + _UserInfo.UserName + "]" + _UserInfo.FullName + ", UPDATE PRINCIPLE ACCEPTANCE: " + JsonConvert.SerializeObject(model));
                }
                else
                {
                    var _info = new ProjectEstimation
                    {
                        FinancialYear = model.FinancialYear,
                        DivisionId = model.DivisionId,
                        BondTypeId = model.BondTypeId,
                        WorkTypeId = model.WorkTypeId,
                        WorkName = model.WorkName,
                        Location = model.Location,
                        WorkArea = model.WorkArea,
                        Description = model.Description,
                        PR_Amount = model.PR_Amount,
                        PR_Approval_Date = model.PR_Approval_Date,
                        PR_ApprovedBy = model.PR_ApprovedBy,
                        PR_Approver_Name = model.PR_Approver_Name,
                        StatusId = 0,
                        IsActive = true,
                        CreatedBy = _UserInfo.UserID,
                        CreatedDate = DateTime.Now
                    };
                    dbContext.ProjectEstimations.Add(_info);
                    dbContext.SaveChanges();

                    model.Id = _info.Id;
                }

                model.Message = "SUCCESS";

                //to do
                _log.Info("[" + _UserInfo.UserName + "]" + _UserInfo.FullName + ", SAVE PRINCIPLE ACCEPTANCE: " + JsonConvert.SerializeObject(model));
                return model;
            }
        }

        public DataSourceResult GetJobNoDropDownListAsDataSource(DataSourceRequest request, DropDownViewModel model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var list = (from pi in dbContext.ProjectEstimations
                            join dv in dbContext.DivisionMasters on pi.DivisionId equals dv.DivisionId
                            where pi.IsActive == true && pi.StatusId == 1 && pi.ProjectId == null
                              && (model.DivisionId == null || pi.DivisionId == model.DivisionId)
                              && (model.RefId == null || pi.BondTypeId == model.RefId)
                            select new DropDownViewModel
                            {
                                Id = pi.Id,
                                DivisionId = pi.DivisionId,
                                Division = dv.DivisionName,
                                JobNo = pi.JobNo,
                                Text = pi.JobNo,
                                Value = pi.JobNo,
                                RefId = pi.BondTypeId
                            });
                return list?.ToDataSourceResult(request);
            }
        }

        public ProjectInformationViewModel GetProjectEstimationForContractBondByJobNo(ProjectInformationViewModel model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var list = (from pi in dbContext.ProjectEstimations
                            join dv in dbContext.DivisionMasters on pi.DivisionId equals dv.DivisionId
                            from dp in dbContext.DepartmentMasters.Where(d => d.DepartmentId == dv.DepartmentId).DefaultIfEmpty()
                            from pt in dbContext.PMSConfigurations.Where(r => r.ConfigId == pi.WorkTypeId && r.ConfigType == "ProjectType").DefaultIfEmpty()
                            let cfg = dbContext.PMSConfigurations.Where(r => r.ConfigId == pi.BondTypeId && r.ConfigType == "Work_Award_Through").FirstOrDefault()
                            let cfgps = dbContext.PMSConfigurations.Where(r => r.ConfigId == pi.StatusId && r.ConfigType == "Project_Status").FirstOrDefault()
                            let cfgas = dbContext.PMSConfigurations.Where(r => r.ConfigId == pi.ApproverStatusId && r.ConfigType.ToUpper() == "APPROVER_STATUS").FirstOrDefault()
                            let wc = dbContext.WorkCodes.FirstOrDefault(p => p.WorkId == pi.WorkCodeId)
                            let usr = dbContext.VUApplicationUsers.FirstOrDefault(u => u.UserRefId == pi.ApproverId)
                            let bzt = dbContext.VUWorkCodeBudgetBalances.FirstOrDefault(z => z.WorkCodeId == pi.WorkCodeId)
                            where pi.IsActive == true && pi.Id == model.JobId && pi.JobNo != null && pi.StatusId == 1
                            //&& _BondTypeList.Contains(pi.BondTypeId) //pi.BondTypeId==1
                            select new ProjectInformationViewModel
                            {
                                JobId = pi.Id,
                                FinancialYearCode = pi.FinancialYear,
                                DepartmentId = dv.DepartmentId,
                                Department = dp.DepartmentName,
                                ProjectId = pi.ProjectId,
                                DivisionId = pi.DivisionId,
                                Division = dv.DivisionName,
                                DivisionCode = dv.DivisionCode,
                                WorkCodeId = pi.WorkCodeId,
                                WorkCode = wc.WorkCodeId,
                                WorkCodeDescription = wc.WorkCodeDescription,
                                ProjectName = pi.WorkName,
                                ProjectTypeId = pi.WorkTypeId,
                                ProjectType = pt.ConfigValue,
                                ProjectTypeCode = pt.ConfigCode,
                                ProjectAwardTypeId = pi.BondTypeId,
                                ProjectAwardType = pi.BondTypeId == 1 ? "CONTRACT BOND" : (pi.BondTypeId == 2 ? "WORK ORDER" : (pi.BondTypeId == 3 ? "SUPPLY ORDER" : (pi.BondTypeId == 4 ? "EOI" : (pi.BondTypeId == 5 ? "MOU" : (pi.BondTypeId == 34 ? "AMC" : "OTHER"))))),
                                ProjectAwardTypeCode = pi.BondTypeId == 1 ? "CB" : (pi.BondTypeId == 2 ? "WO" : (pi.BondTypeId == 3 ? "SO" : (pi.BondTypeId == 4 ? "EOI" : (pi.BondTypeId == 5 ? "MOU" : (pi.BondTypeId == 34 ? "AMC" : "OT"))))),
                                BondTypeId = pi.BondTypeId,
                                BondType = pi.BondTypeId == 1 ? "CONTRACT BOND" : (pi.BondTypeId == 2 ? "WORK ORDER" : (pi.BondTypeId == 3 ? "SUPPLY ORDER" : (pi.BondTypeId == 4 ? "EOI" : (pi.BondTypeId == 5 ? "MOU" : (pi.BondTypeId == 34 ? "AMC" : "OTHER"))))),
                                BondTypeCode = pi.BondTypeId == 1 ? "CB" : (pi.BondTypeId == 2 ? "WO" : (pi.BondTypeId == 3 ? "SO" : (pi.BondTypeId == 4 ? "EOI" : (pi.BondTypeId == 5 ? "MOU" : (pi.BondTypeId == 34 ? "AMC" : "OT"))))),
                                JobNo = pi.JobNo,
                                ProjectLocation = pi.Location,
                                Description = pi.Description,
                                StartDate = pi.WorkStartDate,
                                EndDate = pi.WorkEndDate,
                                CompletionDate = pi.WorkEndDate,
                                EstimatedCost = pi.EST_Amount,
                                NIT_Amount = pi.NIT_Amount,
                                NIT_SanctionDate = pi.NIT_Approval_Date,
                                NIT_ApprovalDate = pi.NIT_Approval_Date,
                                SanctionBy = pi.NIT_ApprovedBy,
                                SanctionOfficer = pi.NIT_Approver_Name,
                                BOQAmount = pi.NIT_BOQ_Amount,
                                CessRate = pi.NIT_CessRate,
                                NIT_Tender_Variance = pi.NIT_Variance,
                                TenderAmount = pi.ET_Amount,
                                TenderDate = pi.ET_Approval_Date,
                                NIT_MemberI = pi.ET_Approver_01,
                                NIT_MemberII = pi.ET_Approver_02,
                                NIT_MemberIII = pi.ET_Approver_03,
                                NIT_MemberIV = pi.ET_Approver_04,
                                NIT_MemberV = pi.ET_Approver_05,
                                ProjectRemarks = pi.ET_Remarks,
                                ProjectApproverId = pi.ApproverId,
                                ProjectApprover = usr != null ? usr.FullName : "",
                                ApproverStatusId = pi.ApproverStatusId,
                                ApproverStatus = cfgas != null ? cfgas.ConfigValue : "",
                                ApproverRemarks = pi.ApproverRemarks,
                                ProjectStatusId = 1,
                                IsActive = 1,
                                IsSpecialProject = false,
                                UserRefId = _UserInfo.UserID,
                                ProjectStatus = pi.StatusId == 1 ? "ACTIVE" : (pi.StatusId == 2 ? "APPROVAL AWAITING" : (pi.StatusId == 3 ? "CLOSED" : (pi.StatusId == 4 ? "RJECTED" : "DRAFT")))
                            }).FirstOrDefault();
                return list;
            }
        }

        public WorkSupplyOrderViewModel GetProjectEstimationForWorkOrderByJobNo(WorkSupplyOrderViewModel model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                List<int?> OrderTypeList = new List<int?> { 2, 3, 4, 5, 34 };
                var list = (from pi in dbContext.ProjectEstimations
                            join dv in dbContext.DivisionMasters on pi.DivisionId equals dv.DivisionId
                            from dp in dbContext.DepartmentMasters.Where(d => d.DepartmentId == dv.DepartmentId).DefaultIfEmpty()
                            from pt in dbContext.PMSConfigurations.Where(r => r.ConfigId == pi.WorkTypeId && r.ConfigType == "ProjectType").DefaultIfEmpty()
                            let cfg = dbContext.PMSConfigurations.Where(r => r.ConfigId == pi.BondTypeId && r.ConfigType == "Work_Award_Through").FirstOrDefault()
                            let cfgps = dbContext.PMSConfigurations.Where(r => r.ConfigId == pi.StatusId && r.ConfigType == "Project_Status").FirstOrDefault()
                            let cfgas = dbContext.PMSConfigurations.Where(r => r.ConfigId == pi.ApproverStatusId && r.ConfigType.ToUpper() == "APPROVER_STATUS").FirstOrDefault()
                            let wc = dbContext.WorkCodes.FirstOrDefault(p => p.WorkId == pi.WorkCodeId)
                            let usr = dbContext.VUApplicationUsers.FirstOrDefault(u => u.UserRefId == pi.ApproverId)
                            let bzt = dbContext.VUWorkCodeBudgetBalances.FirstOrDefault(z => z.WorkCodeId == pi.WorkCodeId)
                            where pi.IsActive == true && pi.Id == model.JobId && pi.JobNo != null && pi.StatusId == 1 && pi.BondTypeId != 1
                            && (model.OrderTypeId == null || pi.BondTypeId == model.OrderTypeId)
                            select new WorkSupplyOrderViewModel
                            {
                                JobId = pi.Id,
                                FinancialYearCode = pi.FinancialYear,
                                OrderFYCode = pi.FinancialYear,
                                ProjectId = pi.ProjectId,
                                DepartmentId = dv.DepartmentId,
                                Department = dp.DepartmentName,
                                DivisionId = pi.DivisionId,
                                Division = dv.DivisionName,
                                DivisionCode = dv.DivisionCode,
                                WorkCodeId = pi.WorkCodeId,
                                WorkCode = wc.WorkCodeId,
                                WorkCodeDescription = wc.WorkCodeDescription,
                                Description = pi.WorkName,
                                OrderTypeId = pi.WorkTypeId,
                                OrderType = pt.ConfigValue,
                                OrderTypeCode = pi.BondTypeId == 1 ? "CB" : (pi.BondTypeId == 2 ? "WO" : (pi.BondTypeId == 3 ? "SO" : (pi.BondTypeId == 4 ? "EOI" : (pi.BondTypeId == 5 ? "MOU" : (pi.BondTypeId == 34 ? "AMC" : "OT"))))),
                                BondTypeId = pi.BondTypeId,
                                BondType = pi.BondTypeId == 1 ? "CONTRACT BOND" : (pi.BondTypeId == 2 ? "WORK ORDER" : (pi.BondTypeId == 3 ? "SUPPLY ORDER" : (pi.BondTypeId == 4 ? "EOI" : (pi.BondTypeId == 5 ? "MOU" : (pi.BondTypeId == 34 ? "AMC" : "OTHER"))))),
                                BondTypeCode = pi.BondTypeId == 1 ? "CB" : (pi.BondTypeId == 2 ? "WO" : (pi.BondTypeId == 3 ? "SO" : (pi.BondTypeId == 4 ? "EOI" : (pi.BondTypeId == 5 ? "MOU" : (pi.BondTypeId == 34 ? "AMC" : "OT"))))),
                                JobNo = pi.JobNo,
                                StartDate = pi.WorkStartDate,
                                EndDate = pi.WorkEndDate,
                                CompletionDate = pi.WorkEndDate,
                                EstimatedAmount = pi.EST_Amount,
                                OrderAmount = pi.NIT_Amount,
                                OrderDate = pi.NIT_Approval_Date,
                                SanctionBy = pi.NIT_ApprovedBy,
                                SanctionOfficer = pi.NIT_Approver_Name,
                                StatusId = 1,
                                IsActive = 1,
                                UserRefId = _UserInfo.UserID,
                                Status = "ACTIVE"
                            }).FirstOrDefault();
                return list;
            }
        }

        public DataSourceResult GetFMSConfigurationDataByTypeAsDataSource(DataSourceRequest request, DropDownViewModel model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var list = (from confg in dbContext.FMSConfigurations
                            where confg.ConfigType.ToUpper() == model.FilterType.ToUpper()
                            select new DropDownViewModel
                            {
                                Id = confg.ConfigId,
                                Text = confg.ConfigValue,
                                Value = confg.ConfigId.ToString(),
                                FilterType = confg.ConfigType
                            });
                return list?.ToDataSourceResult(request);
            }
        }

        public DataSourceResult GetPMSConfigurationDataByTypeAsDataSource(DataSourceRequest request, DropDownViewModel model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var list = (from confg in dbContext.PMSConfigurations
                            where (model.FilterType == null || confg.ConfigType.ToUpper() == model.FilterType.ToUpper())
                            select new DropDownViewModel
                            {
                                Id = confg.ConfigId,
                                Text = confg.ConfigValue,
                                Value = confg.ConfigId.ToString(),
                                FilterType = confg.ConfigType,
                                RefCode = confg.ConfigCode
                            });
                return list?.ToDataSourceResult(request);
            }
        }

        public DataSourceResult GetPartyInfoListAsDataSource(DataSourceRequest request, PartyInfoViewModel model)
        {
            using (var dbcontext = new NoidaPMSEntities())
            {
                var _PartyInfoList = (from party in dbcontext.PartyInfoMasters
                                      let config = dbcontext.FMSConfigurations.FirstOrDefault(x => x.ConfigId == party.PartyTypeId && x.ConfigType.ToUpper() == "PARTY_TYPE")
                                      where model.PartyTypeId == null || party.PartyTypeId == model.PartyTypeId
                                      && (model.PartyId == 0 || party.PartyId == model.PartyId)
                                      && (model.PartyCode == null || party.PartyCode == model.PartyCode)
                                      && (model.MobileNo == null || party.MobileNo == model.MobileNo)
                                      && (model.PAN == null || party.PAN == model.PAN)
                                      && (model.AccountNo == null || party.AccountNo == model.AccountNo)
                                      select new PartyInfoViewModel
                                      {
                                          PartyId = party.PartyId,
                                          PartyName = party.PartyName,
                                          PartyCode = party.PartyCode,
                                          AuthorizedSignatory = party.AuthorizedSignatory,
                                          PartyTypeId = party.PartyTypeId,
                                          PartyType = config.ConfigValue,
                                          PartyEntityId = party.PartyEntityId,
                                          PartyEntity = "",
                                          PermanentAddress = party.PermanentAddress,
                                          CorrespondAddress = party.CorrespondAddress,
                                          BankName = party.BankName,
                                          BranchAddress = party.BranchAddress,
                                          AccountNo = party.AccountNo,
                                          IFSC = party.IFSC,
                                          MobileNo = party.MobileNo,
                                          Email = party.Email,
                                          GSTNo = party.GSTNo,
                                          PAN = party.PAN,
                                          IsBeneficiary = party.IsBeneficiary,
                                          BeneficiaryName = party.BeneficiaryName,
                                          BeneficiaryMobileNo = party.BeneficiaryMobileNo,
                                          BeneficiaryPAN = party.BeneficiaryPAN,
                                          BeneficiaryBank = party.BeneficiaryBank,
                                          BeneficiaryBankBranch = party.BeneficiaryBankBranch,
                                          BeneficiaryIFSC = party.BeneficiaryIFSC,
                                          BeneficiaryAccountNo = party.BeneficiaryAccountNo,
                                          BeneficiaryAddress = party.BeneficiaryAddress,
                                          BeneficiaryEmail = party.BeneficiaryEmail,
                                          BeneficiaryGSTNo = party.BeneficiaryGSTNo,
                                          UserRefId = _UserInfo.UserID
                                      });
                return _PartyInfoList.ToDataSourceResult(request);
            }
        }

        public PartyInfoViewModel GetPartyInfoDetailById(int id)
        {
            using (var dbcontext = new NoidaPMSEntities())
            {
                var _Party = (from party in dbcontext.PartyMasters
                              where party.PartyId == id
                              select new PartyInfoViewModel
                              {
                                  PartyId = party.PartyId,
                                  PartyName = party.PartyName,
                                  PartyCode = party.PartyCode,
                                  IsActive = party.IsActive,
                                  PartyTypeId = party.PartyTypeId,
                                  IFSC = party.IFSCode,
                                  AccountNo = party.PartyAcno,
                                  PAN = party.PanNo,
                                  TinTanNo = party.TinTanNo,
                                  ServiceTaxNo = party.ServiceTaxNo,
                                  PhoneNo = party.PhoneNo,
                                  MobileNo = party.MobileNo,
                                  Email = party.EmailId,
                                  GSTNo = party.GSTNo,
                                  BankName = party.BankName,
                                  BranchAddress = party.BranchName,
                                  LedgerId = party.LedgerId,
                                  PartyEntityId = party.EntityTypeId,
                                  PermanentAddress = party.PartyAddress,
                                  CorrespondAddress = party.CorrespondenceAddress,
                                  AuthorizedSignatory = party.AuthorizedSignatory,
                                  DateOfBirth = party.DateofBirth,
                                  GenderTypeId = party.Gender,
                                  FatherName = party.FatherName,
                                  MotherName = party.MotherName,
                                  MaritalStatusId = party.MaritalStatus,
                                  AadharNo = party.AadhaarNumber,
                                  IsBeneficiary = party.IsBeneficiary,
                                  BeneficiaryName = party.BeneficiaryName,
                                  BeneficiaryMobileNo = party.BeneficiaryMobileNo,
                                  BeneficiaryPAN = party.BeneficiaryPAN,
                                  BeneficiaryBank = party.BeneficiaryBank,
                                  BeneficiaryBankBranch = party.BeneficiaryBankBranch,
                                  BeneficiaryIFSC = party.BeneficiaryIFSC,
                                  BeneficiaryAccountNo = party.BeneficiaryAccountNo,
                                  BeneficiaryAddress = party.BeneficiaryAddress,
                                  BeneficiaryEmail = party.BeneficiaryEmail,
                                  BeneficiaryGSTNo = party.BeneficiaryGSTNo,
                                  CreatedBy = party.CreatedBy,
                                  CreatedOn = party.CreatedOn,
                                  ModifiedBy = party.ModifiedBy,
                                  ModifiedOn = party.ModifiedOn,
                                  UserRefId = _UserInfo.UserID
                              }).FirstOrDefault();

                return _Party;
            }
        }

        public PartyInfoViewModel SavePartyInfoDetail(PartyInfoViewModel model)
        {
            using (var dbcontext = new NoidaPMSEntities())
            {
                if (model.PartyId > 0)
                {
                    model.ModifiedOn = DateTime.Now;
                    model.IsActive = true;
                    var _ExParty = MapperService.AutoMapperGenericsHelper<PartyInfoViewModel, PartyInfoMaster>.ConvertToSingleViewEntity(model);
                    dbcontext.Entry(_ExParty).State = System.Data.Entity.EntityState.Modified;
                    dbcontext.SaveChanges();

                    var _activity = new PMSActivityInfo
                    {
                        ActionType = "PARTY INFO",
                        ActionName = "UPDATE PARTY DETAILS",
                        ControllerName = "PROJECT",
                        MethodName = "SaveContractorDetail",
                        ActionDate = DateTime.Now,
                        Description = "ADD NEW PARTY INFO DETAIL",
                        ReferenceId = _ExParty.PartyId,
                        ReferenceNo = _ExParty.PartyCode,
                        LoginUserId = _UserInfo.UserID,
                        UserName = _UserInfo.UserName,
                        LoginUser = _UserInfo.FirstName + (string.IsNullOrEmpty(_UserInfo.MiddleName) ? "" : (" " + _UserInfo.MiddleName)) + " " + _UserInfo.LastName,
                        JSONContent = JsonConvert.SerializeObject(model)
                    };

                    SavePMSActivityInfo(_activity);
                }
                else
                {
                    if (!string.IsNullOrEmpty(model.MobileNo))
                    {
                        var data = dbcontext.PartyInfoMasters.Where(x => x.MobileNo == model.MobileNo).FirstOrDefault();
                        if (data != null)
                        {
                            model.StatusId = PMSConstant.STATUS_EXIST_ID;
                            model.Message = ValidationMessages.MobileAlreadyExists;
                            return model;
                        }
                    }
                    if (!string.IsNullOrEmpty(model.PAN))
                    {
                        var data = dbcontext.PartyInfoMasters.Where(x => x.PAN == model.PAN).FirstOrDefault();
                        if (data != null)
                        {
                            model.StatusId = PMSConstant.STATUS_EXIST_ID;
                            model.Message = ValidationMessages.PanAlreadyExists;
                            return model;
                        }
                    }

                    if (!string.IsNullOrEmpty(model.GSTNo))
                    {
                        var data = dbcontext.PartyInfoMasters.Where(x => x.GSTNo == model.GSTNo).FirstOrDefault();
                        if (data != null)
                        {
                            model.StatusId = PMSConstant.STATUS_EXIST_ID;
                            model.Message = ValidationMessages.GSTAlreadyExists;
                            return model;
                        }
                    }
                    model.CreatedOn = DateTime.Now;
                    model.IsActive = true;
                    model.CreatedBy = _UserInfo.UserID;
                    var _Party = MapperService.AutoMapperGenericsHelper<PartyInfoViewModel, PartyInfoMaster>.ConvertToSingleViewEntity(model);
                    dbcontext.PartyInfoMasters.Add(_Party);
                    dbcontext.SaveChanges();

                    model = SavePartyMasterDetail(model);

                    var _activity = new PMSActivityInfo
                    {
                        ActionType = "PARTY INFO",
                        ActionName = "ADD PARTY DETAILS",
                        ControllerName = "PROJECT",
                        MethodName = "SaveContractorDetail",
                        ActionDate = DateTime.Now,
                        Description = "ADD NEW PARTY INFO DETAIL",
                        ReferenceId = _Party.PartyId,
                        ReferenceNo = _Party.PartyCode,
                        LoginUserId = _UserInfo.UserID,
                        UserName = _UserInfo.UserName,
                        LoginUser = _UserInfo.FirstName + (string.IsNullOrEmpty(_UserInfo.MiddleName) ? "" : (" " + _UserInfo.MiddleName)) + " " + _UserInfo.LastName,
                        JSONContent = JsonConvert.SerializeObject(model)
                    };

                    SavePMSActivityInfo(_activity);
                }

            }
            return model;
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

        public ProjectsInspectionInfoVM GetProjectInspectionDetailById(ProjectsInspectionInfoVM model)
        {
            using (var dbcontext = new NoidaPMSEntities())
            {
                var _Info = (from insp in dbcontext.ProjectsInspectionInfoes
                             where insp.Id == model.Id
                             select new ProjectsInspectionInfoVM
                             {
                                 Id = insp.Id,
                                 ProjectId = insp.ProjectId,
                                 ContractBondNo = insp.ContractBondNo,
                                 MilestoneId = insp.MilestoneId,
                                 TaskName = insp.TaskName,
                                 StartDate = insp.StartDate,
                                 EndDate = insp.EndDate,
                                 AssignedTo = insp.AssignedTo,
                                 Description = insp.Description,
                                 CompletionDate = insp.CompletionDate,
                                 IsActive = insp.IsActive,
                                 StatusId = insp.StatusId,
                                 IsInspected = insp.IsInspected,
                                 InspectedBy = insp.InspectedBy,
                                 InspectionDate = insp.InspectionDate,
                                 CompletedWork = insp.CompletedWork,
                                 Remarks = insp.Remarks,
                                 CreatedBy = insp.CreatedBy,
                                 CreatedDate = insp.CreatedDate,
                                 ModifiedBy = insp.ModifiedBy,
                                 ModifiedDate = insp.ModifiedDate,
                                 UserRefId = _UserInfo.UserID
                             }).FirstOrDefault();
                return _Info;
            }
        }

        public DataSourceResult GetProjectsInspectionInfoAsDataSource(DataSourceRequest request, ProjectsInspectionInfoVM model)
        {
            using (var dbcontext = new NoidaPMSEntities())
            {
                var _InfoList = (from insp in dbcontext.ProjectsInspectionInfoes
                                 join proj in dbcontext.ProjectInformations on insp.ProjectId equals proj.ProjectId
                                 join mlst in dbcontext.ProjectsMilestones on insp.MilestoneId equals mlst.Id
                                 join dvsn in dbcontext.DivisionMasters on proj.DivisionId equals dvsn.DivisionId
                                 where (model.DivisionId == null || proj.DivisionId == model.DivisionId)
                                 && (model.ProjectId == null || insp.ProjectId == model.ProjectId)
                                 select new ProjectsInspectionInfoVM
                                 {
                                     Id = insp.Id,
                                     ProjectId = insp.ProjectId,
                                     ContractBondNo = insp.ContractBondNo,
                                     MilestoneId = insp.MilestoneId,
                                     TaskName = insp.TaskName,
                                     StartDate = insp.StartDate,
                                     EndDate = insp.EndDate,
                                     AssignedTo = insp.AssignedTo,
                                     Description = insp.Description,
                                     CompletionDate = insp.CompletionDate,
                                     IsActive = insp.IsActive,
                                     StatusId = insp.StatusId,
                                     IsInspected = insp.IsInspected,
                                     InspectedBy = insp.InspectedBy,
                                     InspectionDate = insp.InspectionDate,
                                     CompletedWork = insp.CompletedWork,
                                     Remarks = insp.Remarks,
                                     CreatedBy = insp.CreatedBy,
                                     CreatedDate = insp.CreatedDate,
                                     ModifiedBy = insp.ModifiedBy,
                                     ModifiedDate = insp.ModifiedDate,
                                     UserRefId = _UserInfo.UserID,
                                     ProjectName = proj.ProjectName,
                                     Milestone = mlst.Milestone,
                                     DivisionId = proj.DivisionId,
                                     Division = dvsn.DivisionName
                                 });
                return _InfoList.ToDataSourceResult(request);
            }
        }

        public void UpdateInspectionByMilestone()
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var _ProjectList = dbContext.ProjectsMilestones.Where(m => m.ModifiedDate == null).GroupBy(g => g.ProjectId).Select(s => new ProjectsMilestoneVM { ProjectId = s.Key, TotalCount = s.Count() }).ToList();
                foreach (var _pro in _ProjectList)
                {
                    var _MilestoneList = dbContext.ProjectsMilestones.Where(c => c.ProjectId == _pro.ProjectId).ToList();
                    var _InspectionLists = dbContext.ProjectsInspectionInfoes.Where(x => x.ProjectId == _pro.ProjectId).ToList();
                    for (int i = 1; i <= _MilestoneList.Count; i++)
                    {
                        if (_InspectionLists != null && _InspectionLists.Count > 0 && i <= _InspectionLists.Count)
                        {
                            var _survey = _InspectionLists[i - 1];
                            if (_survey != null)
                            {
                                _survey.MilestoneId = _MilestoneList[i - 1].Id;
                                _survey.ModifiedDate = DateTime.Now;
                                dbContext.SaveChanges();
                            }
                        }
                    }
                }
            }
        }

        public ProjectsInspectionInfoVM SaveProjectInspectionInfo(ProjectsInspectionInfoVM model, HttpPostedFileBase imgfile)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var _ExInsp = dbContext.ProjectsInspectionInfoes.FirstOrDefault(t => t.Id == model.Id);
                if (_ExInsp != null)
                {
                    _ExInsp.ProjectId = model.ProjectId;
                    _ExInsp.ContractBondNo = model.ContractBondNo;
                    _ExInsp.MilestoneId = model.MilestoneId;
                    _ExInsp.TaskName = model.TaskName;
                    _ExInsp.AssignedTo = model.AssignedTo;
                    _ExInsp.StartDate = model.StartDate;
                    _ExInsp.EndDate = model.EndDate;
                    _ExInsp.CompletedWork = model.CompletedWork;
                    _ExInsp.IsInspected = model.IsInspected;
                    _ExInsp.InspectionDate = model.InspectionDate;
                    _ExInsp.InspectedBy = model.InspectedBy;
                    _ExInsp.StatusId = model.StatusId;
                    _ExInsp.ModifiedDate = DateTime.Now;
                    _ExInsp.ModifiedBy = _UserInfo.UserID;
                    dbContext.SaveChanges();
                }
                else
                {
                    var _Survey = new ProjectsInspectionInfo
                    {
                        ProjectId = model.ProjectId,
                        ContractBondNo = model.ContractBondNo,
                        MilestoneId = model.MilestoneId,
                        TaskName = model.TaskName,
                        AssignedTo = model.AssignedTo,
                        StartDate = model.StartDate,
                        EndDate = model.EndDate,
                        Description = model.Description,
                        CompletionDate = model.CompletionDate,
                        IsActive = true,
                        StatusId = 1,
                        IsInspected = model.IsInspected,
                        InspectedBy = model.InspectedBy,
                        InspectionDate = model.InspectionDate,
                        CompletedWork = model.CompletedWork,
                        Remarks = model.Remarks,
                        CreatedDate = DateTime.Now,
                        CreatedBy = _UserInfo.UserID
                    };
                    dbContext.ProjectsInspectionInfoes.Add(_Survey);
                    dbContext.SaveChanges();
                    model.Id = _Survey.Id;
                }

                if (imgfile != null && imgfile.ContentLength > 0)
                {
                    UploadInvoiceDocument("PROJECTTASKS", model.ProjectId.ToString(), model.MilestoneId.ToString(), "ProjectTask", imgfile);

                    //UploadInvoiceDocument("PROJECTTASKS", model.tas_pro_ProjectId.ToString(), model.tas_mil_id.ToString(), "ProjectTask", statusFile); 
                }

                return model;
            }
        }

        public DataSourceResult GetProjectsMilestoneAsDataSource(DataSourceRequest request, ProjectsMilestoneVM model)
        {
            using (var dbcontext = new NoidaPMSEntities())
            {
                var _InfoList = (from insp in dbcontext.ProjectsMilestones
                                 join proj in dbcontext.ProjectInformations on insp.ProjectId equals proj.ProjectId
                                 join dvsn in dbcontext.DivisionMasters on proj.DivisionId equals dvsn.DivisionId
                                 where (model.DivisionId == null || proj.DivisionId == model.DivisionId)
                                 && (model.ProjectId == null || insp.ProjectId == model.ProjectId)
                                 select new ProjectsMilestoneVM
                                 {
                                     Id = insp.Id,
                                     ProjectId = insp.ProjectId,
                                     ContractBondNo = insp.ContractBondNo,
                                     Milestone = insp.Milestone,
                                     StartDate = insp.StartDate,
                                     EndDate = insp.EndDate,
                                     WorkPercentage = insp.WorkPercentage,
                                     Description = insp.Description,
                                     IsActive = insp.IsActive,
                                     StatusId = insp.StatusId,
                                     InspectedBy = insp.InspectedBy,
                                     InspectedDate = insp.InspectedDate,
                                     CompletedWork = insp.CompletedWork,
                                     Remarks = insp.Remarks,
                                     IsApproved = insp.IsApproved,
                                     ApprovedBy = insp.ApprovedBy,
                                     ApprovalDate = insp.ApprovalDate,
                                     CreatedBy = insp.CreatedBy,
                                     CreatedDate = insp.CreatedDate,
                                     ModifiedBy = insp.ModifiedBy,
                                     ModifiedDate = insp.ModifiedDate,
                                     UserRefId = _UserInfo.UserID,
                                     ProjectName = proj.ProjectName,
                                     DivisionId = proj.DivisionId,
                                     Division = dvsn.DivisionName
                                 });
                return _InfoList.ToDataSourceResult(request);
            }
        }
    }
}
