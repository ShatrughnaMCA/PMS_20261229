using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Kendo.Mvc.UI;
using Kendo.Mvc.Extensions;
using NST.Noida.ERP.PMS.Entities;
using NST.Noida.ERP.PMS.Models.Common;
using NST.Noida.ERP.PMS.Models.BusinessModels;
using NST.Noida.ERP.PMS.Models;
using System.Data.Entity;
using NST.Noida.ERP.PMS.Models.AdminModel;
using System.Web;
using NST.Noida.ERP.PMS.Common;

namespace NST.Noida.ERP.PMS.DataAccess
{
    public class ReportRepository : IReportRepository
    {
        //private CurrentUserDetail _UserInfo = new CurrentUserDetail();
        private SessionUserInfoModel _UserInfo = new SessionUserInfoModel();
        //private List<int?> DepartmentList = new List<int?>();
        public ReportRepository()
        {
            if (HttpContext.Current != null)
            {
                if (HttpContext.Current.Session != null)
                {
                    if (HttpContext.Current.Session["CurrentUserDetail"] != null)
                    {
                        _UserInfo = HttpContext.Current.Session["CurrentUserDetail"] as SessionUserInfoModel;
                        //using (var dbContext = new NoidaMigrationEntities())
                        //{
                        //    DepartmentList = dbContext.UmUserDepartmentTrans.Where(d => d.UserRefId == _UserInfo.UserID && d.Status == true).Select(d => d.DepartmentId).ToList();
                        //}
                    }
                }
            }
        }

        public DataSourceResult GetBudgetTypeListAsDataSource(DataSourceRequest request, SearchParameterVM model)
        {
            using (var dbcontext = new NoidaPMSEntities())
            {
                var list = (from config in dbcontext.BudgetTypeMasters
                            where (model.WorkCodeTypeId == null || config.BudgetTypeId == model.WorkCodeTypeId)
                            select new DropDownViewModel
                            {
                                Id = config.BudgetTypeId,
                                Text = config.BudgetTypeName,
                                Value = config.BudgetTypeId.ToString()
                            });
                return list?.ToDataSourceResult(request);
            }
        }

        public List<DashBoardChartsVM> GetDashboardChartsResult(string fy)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                //var dashCharts = dbContext.Sp_DashBoardCharts(2021, null).ToList();
                //var _result = MapperService.AutoMapperGenericsHelper<Sp_DashBoardCharts_Result, DashBoardChartsVM>.ConvertToListViewEntity(dashCharts);
                var _data = dbContext.USP_PMSDashboardCharts(fy, null).ToList();
                var _result = MapperService.AutoMapperGenericsHelper<USP_PMSDashboardCharts_Result, DashBoardChartsVM>.ConvertToListViewEntity(_data);
                return _result;
            }
        }

        public DataSourceResult GetMasterDataConfigValueByTypeAsDataSource(DataSourceRequest request, SearchParameterVM model)
        {
            using (var dbcontext = new NoidaPMSEntities())
            {
                var list = (from config in dbcontext.PMSConfigurations
                            where model.FilterType == null || config.ConfigType.ToUpper() == model.FilterType.ToUpper()
                            && (model.Id == null || config.ConfigId == model.Id)
                            select new DropDownViewModel
                            {
                                Id = config.ConfigId,
                                Text = config.ConfigValue,
                                Value = config.ConfigId.ToString(),
                                ActionType = config.ConfigType,
                                FilterType = config.ConfigType
                            });
                return list?.ToDataSourceResult(request);
            }
        }

        public DataSourceResult GetMilestonesAsDataSource(DataSourceRequest request, ProjectMileStoneVM model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var list = (from mil in dbContext.ProjectMileStones
                            join pinfo in dbContext.ProjectInformations on mil.mil_pro_ProjectId equals pinfo.ProjectId
                            join dept in dbContext.DepartmentMasters on pinfo.DepartmentId equals dept.DepartmentId
                            join dvzn in dbContext.DivisionMasters on pinfo.DivisionId equals dvzn.DivisionId
                            let cfgpt = dbContext.ConfigurationMasters.FirstOrDefault(x=>x.ConfigId==pinfo.ProjectTypeId && x.ConfigType.ToUpper() == "PROJECTTYPE")
                            where mil.mil_IsActive==1
                            && (model.mil_Id == 0 || mil.mil_Id == model.mil_Id)
                            && (model.DivisionId == null || pinfo.DivisionId == model.DivisionId)
                            && (model.mil_pro_ProjectId == null || mil.mil_pro_ProjectId == model.mil_pro_ProjectId)
                            && (model.StartDate == null || DbFunctions.TruncateTime(mil.mil_SytemCreatedDate) >= DbFunctions.TruncateTime(model.StartDate))
                            && (model.EndDate == null || DbFunctions.TruncateTime(mil.mil_SytemCreatedDate) <= DbFunctions.TruncateTime(model.EndDate))
                            select new ProjectMileStoneVM
                            {
                                mil_Id = mil.mil_Id,
                                mil_pro_ProjectId = mil.mil_pro_ProjectId,
                                mil_Name = mil.mil_Name,
                                mil_StartDate = mil.mil_StartDate,
                                mil_EndDate = mil.mil_EndDate,
                                mil_SytemCreatedDate = mil.mil_SytemCreatedDate,
                                mil_TotalWorkPercentage = mil.mil_TotalWorkPercentage,
                                mil_InspectedDate = mil.mil_InspectedDate,
                                mil_InspectedBy = mil.mil_InspectedBy,
                                mil_Remarks = mil.mil_Remarks,
                                mil_IsActive = mil.mil_IsActive,
                                mil_ActualWorkPercentage = mil.mil_ActualWorkPercentage,
                                mil_CompletionPercentage = mil.mil_CompletionPercentage,
                                mil_Project_Name = pinfo.ProjectName,
                                ContractBondNo = pinfo.ContractBondNo,
                                DivisionId = pinfo.DivisionId,
                                Division = dvzn.DivisionName,
                                DepartmentId = pinfo.DepartmentId,
                                Department = dept.DepartmentName,
                                ProjectTypeId = pinfo.ProjectTypeId,
                                ProjectType = cfgpt.ConfigValue,
                                pro_StartDate = pinfo.StartDate,
                                pro_EndDate = pinfo.EndDate
                            });
                return list?.ToDataSourceResult(request);
            }
        }

        public OverviewStatusDetailVM GetOverviewStatusDetailById(OverviewStatusDetailVM model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var list = (from pr in dbContext.OverviewStatusDetails
                            join prj in dbContext.ProjectInformations on pr.ProjectId equals prj.ProjectId
                            join dvz in dbContext.DivisionMasters on prj.DivisionId equals dvz.DivisionId
                            join mil in dbContext.ProjectMileStones on pr.ProjectId equals mil.mil_pro_ProjectId
                            from tas in dbContext.ProjectTasks.Where(x => x.tas_Id == pr.TaskId).DefaultIfEmpty()
                            let cfg = dbContext.ConfigurationMasters.FirstOrDefault(c=>c.ConfigId==pr.StatusId && c.ConfigType.ToUpper() == "OVERVIEW_STATUS")
                            where pr.StatusId == model.StatusId
                            select new OverviewStatusDetailVM
                            {
                                Id = pr.Id,
                                ProjectName = prj.ProjectName,
                                Status = cfg.ConfigValue,
                                StatusId = pr.StatusId,
                                Milestone = mil.mil_Name,
                                MilestoneId = pr.MilestoneId,
                                TaskId = pr.TaskId,
                                TaskName = tas.tas_Name,
                                Description = pr.Description,
                                ProjectId = pr.ProjectId,
                                CreatedDate = pr.CreatedDate,
                                ModifiedDate = pr.ModifiedDate,
                                InspectedBy = pr.InspectedBy,
                                InspectionDate = pr.InspectionDate,
                                WorkCompletion = pr.WorkCompletion,
                                tas_PlannedStartDate = tas.tas_PlannedStartDate,
                                tas_PlannedEndDate = tas.tas_PlannedEndDate,
                                tas_ActualStartDate = tas.tas_ActualStartDate,
                                tas_ActualEndDate = tas.tas_ActualEndDate,
                                ContractBondNo = prj.ContractBondNo,
                                DivisionId = prj.DivisionId,
                                Division = dvz.DivisionName
                            }).FirstOrDefault();

                return list;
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

        public DataSourceResult GetPaymentReportAsDataSource(DataSourceRequest request, PaymentReportVM model)
        {
            using (var dbcontext = new NoidaPMSEntities())
            {
                model.ProjectId = 4389;
                //model.StartDate = new DateTime(2023,2,9);
                //model.EndDate = new DateTime(2023, 2, 10);
                List<int?> PMTDeductionList = new List<int?> { 134, 136, 145, 138, 144, 145, 172 };
                var fy = dbcontext.FinancialYears.FirstOrDefault(f => f.IsCurrentFinancialYear == true);
                model.FinancialYearCode = model.FinancialYearCode ?? fy.FYYearCode;
                var list = (from exv in dbcontext.ExpenseVoucherMasters
                            join exd in dbcontext.ExpenseVoucherDetails on exv.VoucherCode equals exd.VoucherCode
                            join lzr in dbcontext.COALedgerDetails on exd.AccountHeadCode equals lzr.LedgerId
                            from pvd in dbcontext.PaymentVoucherVendorDetails.Where(p => p.ExpenseVoucherCode == exv.VoucherCode).DefaultIfEmpty()
                            let edn = dbcontext.ExpenseDeductions.Where(d => d.ExpenseVoucherId == exv.VoucherCode).FirstOrDefault()
                            let ewc = dbcontext.ExpenseVoucherWorkDetailsRelations.Where(w => w.VoucherCode == exv.VoucherCode).FirstOrDefault()
                            let cbd = dbcontext.ExpenseVoucherOrderDetails.Where(o => o.VoucherCode == exv.VoucherCode).FirstOrDefault()
                            let pvc = dbcontext.PaymentVoucherVendorDetails.Where(p => p.ExpenseVoucherCode == exv.VoucherCode).ToList().Count
                            where exv.IsActive == true && pvd != null && pvd.PaymentVoucherVendorMaster.IsActive == true 
                            && cbd.ProjectId == model.ProjectId //&& pvd.PartyId == model.PartyId
                            //&& (model.DivisionId == null || exv.SubDepartmentId == model.DivisionId)
                            //&& DbFunctions.TruncateTime(pvd.PaymentVoucherVendorMaster.VoucherDate) >= DbFunctions.TruncateTime(model.StartDate)
                            //&& DbFunctions.TruncateTime(pvd.PaymentVoucherVendorMaster.VoucherDate) <= DbFunctions.TruncateTime(model.EndDate)
                            select new PaymentReportVM
                            {
                                ExVoucherCode = exv.VoucherCode,
                                ExVoucherNo = exv.VoucherNumber,
                                ExVoucherDate = exv.VoucherDate,
                                PyVoucherNo = pvd != null ? pvd.PaymentVoucherVendorMaster.VoucherNumber : string.Empty,
                                PyVoucherDate = pvd != null ? pvd.PaymentVoucherVendorMaster.VoucherDate : null,
                                DepartmentId = exv.DepartmentId,
                                Department = string.Empty,
                                DivisionId = exv.SubDepartmentId,
                                Division = exv.SubDepartmentId != null ? dbcontext.DivisionMasters.FirstOrDefault(d => d.DivisionId == exv.SubDepartmentId).DivisionName : null,

                                GrossAmount = pvc > 1 ? pvd.Amount : exd.GrossAmount,
                                TaxableAmount = pvc > 1 ? pvd.Amount : exd.Amount,
                                NetPayable = pvc > 1 ? pvd.Amount : exd.PayableAmount,
                                PaidAmount = exv.ExpenseVoucherDetails.Count > 1 ? exd.PayableAmount : pvd.AmountPaid,
                                TDSAmount = exd.TDS,
                                CGSTAmount = exd.CGST,
                                SGSTAmount = exd.SGST,
                                IGSTAmount = exd.IGST,
                                BankBranchCode = pvd.PaymentVoucherVendorMaster.BranchMaster.Bank_BranchCode,
                                Workcode = (ewc == null || ewc.WorkCode == 0) ? lzr.LedgerName : dbcontext.WorkCodes.FirstOrDefault(wc => wc.WorkId == ewc.WorkCode).WorkCodeId,
                                WorkcodeDescription = (ewc == null || ewc.WorkCode == 0) ? lzr.LedgerName : dbcontext.WorkCodes.FirstOrDefault(wc => wc.WorkId == ewc.WorkCode).WorkCodeDescription,
                                PartyId = pvd.PaymentVoucherVendorMaster.VendorCode,
                                PartyCode = pvd.PaymentVoucherVendorMaster.PartyMaster.PartyCode,
                                PartyName = pvd.PaymentVoucherVendorMaster.PartyMaster.PartyName,
                                PAN = pvd.PaymentVoucherVendorMaster.PartyMaster.PanNo,
                                GSTNo = pvd.PaymentVoucherVendorMaster.PartyMaster.GSTNo,
                                TaxTypeId = edn != null ? edn.DeductionId : 0,
                                DeductionAmount = edn != null ? dbcontext.ExpenseDeductions.Where(d => d.ExpenseVoucherId == exv.VoucherCode).Sum(s => s.DeductionAmount) : 0,
                                //PermanentDeduction = edn != null ? dbcontext.ExpenseDeductions.Where(d => d.ExpenseVoucherId == exv.VoucherCode && (d.DeductionMasterId == 134)).Sum(s => s.DeductionAmount) : 0,
                                PermanentDeduction = edn != null ? dbcontext.ExpenseDeductions.Where(d => d.ExpenseVoucherId == exv.VoucherCode && PMTDeductionList.Contains(d.DeductionMasterId)).Sum(s => s.DeductionAmount) : 0,
                                WithheldAmount = edn != null ? dbcontext.ExpenseDeductions.Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 133).Sum(s => s.DeductionAmount) : 0,
                                OtherDeduction = edn != null ? dbcontext.ExpenseDeductions.Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 138).Sum(s => s.DeductionAmount) : 0,
                                MescellaneousDeduction = edn != null ? dbcontext.ExpenseDeductions.Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 138).Sum(s => s.DeductionAmount) : 0,
                                CGSTTDS = edn != null ? dbcontext.ExpenseDeductions.Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 139).Sum(s => s.DeductionAmount) : 0,
                                SGSTTDS = edn != null ? dbcontext.ExpenseDeductions.Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 140).Sum(s => s.DeductionAmount) : 0,
                                IGSTTDS = edn != null ? dbcontext.ExpenseDeductions.Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 141).Sum(s => s.DeductionAmount) : 0,
                                LabourCess = edn != null ? dbcontext.ExpenseDeductions.Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 142).Sum(s => s.DeductionAmount) : 0,
                                SecurityAmount = edn != null ? dbcontext.ExpenseDeductions.Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 143).Sum(s => s.DeductionAmount) : 0,
                                PenaltyAmount = edn != null ? dbcontext.ExpenseDeductions.Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 144).Sum(s => s.DeductionAmount) : 0,
                                TEReportDeduction = edn != null ? dbcontext.ExpenseDeductions.Where(d => d.ExpenseVoucherId == exv.VoucherCode && d.DeductionMasterId == 145).Sum(s => s.DeductionAmount) : 0,
                                ContractBondNo = cbd != null ? cbd.BondNo : string.Empty,
                                ContractWorkName = cbd != null ? cbd.Description : string.Empty,
                            });
                return list?.ToDataSourceResult(request);
            }
        }

        public ProjectMileStoneVM GetProjectMilestoneDetailById(ProjectMileStoneVM model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var list = (from mil in dbContext.ProjectMileStones
                            join prz in dbContext.ProjectInfoes on mil.mil_pro_ProjectId equals prz.pro_ProjectId
                            join cbn in dbContext.pro_Tran_Project on prz.pro_ProjectId equals cbn.TranPro_pro_ProjectId
                            where mil.mil_Id == model.mil_Id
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
                                mil_ActualWorkPercentage = mil.mil_ActualWorkPercentage,
                                mil_CompletionPercentage = mil.mil_CompletionPercentage,
                                mil_Project_Name = prz.pro_Name,
                                ContractBondNo = cbn.TranPro_CBNumber
                            }).FirstOrDefault();
                return list;
            }
        }

        public List<ProjectMilestoneTaskReportModel> GetProjectMilestoneTaskReportById(ProjectMilestoneTaskReportModel model)
        {
            using (var dbcontext = new NoidaPMSEntities())
            {
                var _tasks = (from mil in dbcontext.ProjectMileStones 
                              from tsk in dbcontext.ProjectTasks.Where(t=>t.tas_mil_id==mil.mil_Id)
                              let apr1 = dbcontext.VUApplicationUsers.FirstOrDefault(u1 => u1.UserRefId == tsk.tas_InspectedBy)
                              where mil.mil_pro_ProjectId == model.ProjectId
                              select new ProjectMilestoneTaskReportModel
                              {
                                  ProjectId = mil.mil_pro_ProjectId,
                                  Milestone_Id = mil.mil_Id,
                                  Milestone_Name = mil.mil_Name,
                                  Milestone_StartDate = mil.mil_StartDate,
                                  Milestone_EndDate = mil.mil_EndDate,
                                  Milestone_TotalWork = mil.mil_TotalWorkPercentage,
                                  Milestone_ActualWork = mil.mil_ActualWorkPercentage,

                                  Task_Id = tsk.tas_Id,
                                  Task_Name = tsk.tas_Name,
                                  Task_AssignedTo = tsk.tas_AssignedTo,
                                  Task_PlannedStartDate = tsk.tas_PlannedStartDate,
                                  Task_PlannedEndDate = tsk.tas_PlannedEndDate,
                                  Task_ActualStartDate = tsk.tas_ActualStartDate,
                                  Task_ActualEndDate = tsk.tas_ActualEndDate,
                                  Task_UpdatedBy = tsk.tas_UpdatedBy,
                                  Task_IsActive = tsk.tas_IsActive,
                                  Task_StatusId = tsk.tas_Status,
                                  Task_Status = tsk.tas_Status == 1 ? "ACTIVE" : (tsk.tas_Status == 2 ? "MONITORED" : (tsk.tas_Status == 3 ? "CLOSED" : "PENDING")),
                                  Task_InspectedBy = tsk.tas_InspectedBy,
                                  Task_Inspector = apr1.FullName,
                                  Task_InspectionDate = tsk.tas_InspectionDate,
                                  Task_Remarks = tsk.tas_Remarks,
                                  Task_Completion = tsk.tas_Completion
                              }).ToList();
                return _tasks;
            }
        }

        public DataSourceResult GetProjectOerviewsAsDataSource(DataSourceRequest request, OverviewStatusDetailVM model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var list = (from osd in dbContext.OverviewStatusDetails
                            join prj in dbContext.ProjectInformations on osd.ProjectId equals prj.ProjectId
                            join mil in dbContext.ProjectMileStones on osd.ProjectId equals mil.mil_pro_ProjectId
                            join tsk in dbContext.ProjectTasks on osd.TaskId equals tsk.tas_Id
                            let cfgos = dbContext.ConfigurationMasters.FirstOrDefault(c=>c.ConfigId == osd.StatusId && c.ConfigType.ToUpper() == "OVERVIEW_STATUS")
                            where (model.ProjectId == null || osd.ProjectId == model.ProjectId)
                            && (model.MilestoneId == null || osd.MilestoneId == model.MilestoneId)
                            && (model.TaskId == null || osd.TaskId == model.TaskId)
                            && (model.DivisionId == null || prj.DivisionId == model.DivisionId)
                            select new OverviewStatusDetailVM
                            {
                                Id =osd.Id,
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

        public List<USP_ProjectPaidInvoiceSummaryReportVM> GetProjectPaidBillInvoiceReport(USP_ProjectPaidInvoiceSummaryReportVM usp_model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var data = dbContext.USP_ProjectPaidInvoiceSummaryReport(usp_model.ProjectId, usp_model.DivisionId, usp_model.PartyId, null).ToList();
                var _reports = MapperService.AutoMapperGenericsHelper<USP_ProjectPaidInvoiceSummaryReport_Result, USP_ProjectPaidInvoiceSummaryReportVM>.ConvertToListViewEntity(data);
                return _reports;
            }
        }

        public List<USP_ContractBondTransactionVM> GetProjectPaymentTransactionList(SearchParameterVM model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var data = dbContext.USP_ContractBondTransaction(model.ProjectId, model.BondTypeId, model.StartDate, model.EndDate).ToList();
                var _reports = MapperService.AutoMapperGenericsHelper<USP_ContractBondTransaction_Result, USP_ContractBondTransactionVM>.ConvertToListViewEntity(data);
                return _reports;
            }
        }

        public ProjectTaskVM GetProjectTaskDetailById(ProjectTaskVM model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var list = (from task in dbContext.ProjectTasks
                            join pinfo in dbContext.ProjectInformations on task.tas_pro_ProjectId equals pinfo.ProjectId
                            join dept in dbContext.DepartmentMasters on pinfo.DepartmentId equals dept.DepartmentId
                            join dvzn in dbContext.DivisionMasters on pinfo.DivisionId equals dvzn.DivisionId
                            let cfgpt = dbContext.ConfigurationMasters.FirstOrDefault(c => c.ConfigId == pinfo.ProjectTypeId && c.ConfigType.ToUpper() == "PROJECTTYPE")
                            from mils in dbContext.ProjectMileStones.Where(x => x.mil_Id == task.tas_mil_id).DefaultIfEmpty()
                            where task.tas_Id == model.tas_Id
                            select new ProjectTaskVM
                            {
                                tas_Id = task.tas_Id,
                                tas_mil_id = task.tas_mil_id,
                                tas_pro_ProjectId = task.tas_pro_ProjectId,
                                tas_Name = task.tas_Name,
                                tas_AssignedTo = task.tas_AssignedTo,
                                tas_PlannedStartDate = task.tas_PlannedStartDate,
                                tas_PlannedEndDate = task.tas_PlannedEndDate,
                                tas_ActualStartDate = task.tas_ActualStartDate,
                                tas_ActualEndDate = task.tas_ActualEndDate,
                                tas_Status = task.tas_Status,
                                tas_IsActive = task.tas_IsActive,
                                tas_mil_name = mils.mil_Name,
                                tas_Project_Name = pinfo.ProjectName,
                                ContractBondNo = pinfo.ContractBondNo,
                                tas_pro_StartDate = pinfo.StartDate,
                                tas_pro_EndDate = pinfo.EndDate,
                                ProjectTypeId = pinfo.ProjectTypeId,
                                ProjectType = cfgpt.ConfigValue,
                                DepartmentId = pinfo.DepartmentId,
                                Department = dept.DepartmentName,
                                DivisionId = pinfo.DivisionId,
                                Division = dvzn.DivisionName
                            }).FirstOrDefault();
                return list;
            }
        }

        public DataSourceResult GetProjectTasksAsDataSource(DataSourceRequest request, ProjectTaskVM model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var list = (from task in dbContext.ProjectTasks
                            join pinfo in dbContext.ProjectInformations on task.tas_pro_ProjectId equals pinfo.ProjectId
                            join dept in dbContext.DepartmentMasters on pinfo.DepartmentId equals dept.DepartmentId
                            join dvzn in dbContext.DivisionMasters on pinfo.DivisionId equals dvzn.DivisionId
                            let cfgpt = dbContext.ConfigurationMasters.FirstOrDefault(c=>c.ConfigId==pinfo.ProjectTypeId && c.ConfigType.ToUpper() == "PROJECTTYPE")
                            from mils in dbContext.ProjectMileStones.Where(x=>x.mil_Id==task.tas_mil_id).DefaultIfEmpty()
                            where task.tas_IsActive == 1 
                            && (model.tas_Id == 0 || task.tas_Id == model.tas_Id)
                            && (model.tas_mil_id == null || task.tas_mil_id == model.tas_mil_id)
                            && (model.DivisionId == null || pinfo.DivisionId == model.DivisionId)
                            && (model.tas_pro_ProjectId == null || task.tas_pro_ProjectId == model.tas_pro_ProjectId)
                            && (model.StartDate == null || DbFunctions.TruncateTime(task.tas_PlannedStartDate) >= DbFunctions.TruncateTime(model.StartDate))
                            && (model.EndDate == null || DbFunctions.TruncateTime(task.tas_PlannedStartDate) >= DbFunctions.TruncateTime(model.EndDate))
                            select new ProjectTaskVM
                            {
                                tas_Id = task.tas_Id,
                                tas_mil_id = task.tas_mil_id,
                                tas_pro_ProjectId = task.tas_pro_ProjectId,
                                tas_Name = task.tas_Name,
                                tas_AssignedTo = task.tas_AssignedTo,
                                tas_PlannedStartDate = task.tas_PlannedStartDate,
                                tas_PlannedEndDate = task.tas_PlannedEndDate,
                                tas_ActualStartDate = task.tas_ActualStartDate,
                                tas_ActualEndDate = task.tas_ActualEndDate,
                                tas_Status = task.tas_Status,
                                tas_IsActive = task.tas_IsActive,
                                tas_mil_name = mils.mil_Name,
                                tas_Project_Name = pinfo.ProjectName,
                                ContractBondNo = pinfo.ContractBondNo,
                                tas_pro_StartDate = pinfo.StartDate,
                                tas_pro_EndDate = pinfo.EndDate,
                                ProjectTypeId = pinfo.ProjectTypeId,
                                ProjectType = cfgpt.ConfigValue,
                                DepartmentId = pinfo.DepartmentId,
                                Department = dept.DepartmentName,
                                DivisionId = pinfo.DivisionId,
                                Division = dvzn.DivisionName
                            });
                return list?.ToDataSourceResult(request);
            }
        }

        public List<USP_DivisionalProjectReportVM> GetUSPDivisionalProjectReport(SearchParameterVM model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var data = dbContext.USP_DivisionalProjectReport(model.StartDate, model.EndDate, model.ProjectTypeId, model.DivisionId, model.DepartmentId, model.StatusId, model.FinancialYearCode).ToList();
                var _reports = MapperService.AutoMapperGenericsHelper<USP_DivisionalProjectReport_Result, USP_DivisionalProjectReportVM>.ConvertToListViewEntity(data);
                return _reports;
            }
        }

        public DataSourceResult GetUSPDivisionalProjectSummaryReportAsDataSource(DataSourceRequest request, SearchParameterVM model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                if(model.FilterTypeId == 1)
                {
                    var _result = dbContext.USP_StatusSummaryReportByEntryDate(model.FinancialYearCode, model.DepartmentId, model.DivisionId, model.ProjectTypeId, model.StartDate, model.EndDate, model.ProjectStatusId, model.ReportTypeId).ToList();
                    var reports = MapperService.AutoMapperGenericsHelper<USP_StatusSummaryReportByEntryDate_Result, USP_DivisionalProjectSummaryReportVM>.ConvertToListViewEntity(_result);
                    return reports.ToDataSourceResult(request);
                }
                if (model.FilterTypeId == 2)
                {
                    var _result = dbContext.USP_StatusSummaryReportByStartDate(model.FinancialYearCode, model.DepartmentId, model.DivisionId, model.ProjectTypeId, model.StartDate, model.EndDate, model.ProjectStatusId, model.ReportTypeId).ToList();
                    var reports = MapperService.AutoMapperGenericsHelper<USP_StatusSummaryReportByStartDate_Result, USP_DivisionalProjectSummaryReportVM>.ConvertToListViewEntity(_result);
                    return reports.ToDataSourceResult(request);
                }
                if (model.FilterTypeId == 3)
                {
                    var _result = dbContext.USP_StatusSummaryReportByEndDate(model.FinancialYearCode, model.DepartmentId, model.DivisionId, model.ProjectTypeId, model.StartDate, model.EndDate, model.ProjectStatusId, model.ReportTypeId).ToList();
                    var reports = MapperService.AutoMapperGenericsHelper<USP_StatusSummaryReportByEndDate_Result, USP_DivisionalProjectSummaryReportVM>.ConvertToListViewEntity(_result);
                    return reports.ToDataSourceResult(request);
                }
                else
                {
                    var _result = dbContext.USP_DivisionalProjectSummaryReport(model.FinancialYearCode, model.DepartmentId, model.DivisionId, model.ProjectTypeId, model.StartDate, model.EndDate, model.ProjectStatusId, model.ReportTypeId).ToList();
                    var reports = MapperService.AutoMapperGenericsHelper<USP_DivisionalProjectSummaryReport_Result, USP_DivisionalProjectSummaryReportVM>.ConvertToListViewEntity(_result);
                    return reports.ToDataSourceResult(request);
                }
            }
        }

        public DataSourceResult GetUSPProjectOverviewReportAsDataSource(DataSourceRequest request, SearchParameterVM model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var data = dbContext.USP_ProjectOverviewSummaryReport(model.FinancialYearCode,model.DivisionId, model.ProjectTypeId, model.WorkCodeId, model.StatusId, model.StatusId, model.StartDate, model.EndDate).ToList();
                var _reports = MapperService.AutoMapperGenericsHelper<USP_ProjectOverviewSummaryReport_Result, USPProjectOverviewSummaryReportVM>.ConvertToListViewEntity(data);
                return _reports.ToDataSourceResult(request);
            }
        }

        public DataSourceResult GetUSPProjectPaymentSummaryReportAsDataSource(DataSourceRequest request, SearchParameterVM model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var data = dbContext.USP_ProjectPaymentSummaryReport(model.DivisionId, model.PartyId, model.WorkCodeId).ToList();
                var _reports = MapperService.AutoMapperGenericsHelper<USP_ProjectPaymentSummaryReport_Result, USPProjectPaymentSummaryReportVM>.ConvertToListViewEntity(data);
                return _reports.ToDataSourceResult(request);
            }
        }

        public DataSourceResult GetUSPProjectsStatusReportAsDataSource(DataSourceRequest request, SearchParameterVM model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                if(model.ReportTypeId == 1)
                {
                    var _result = dbContext.USP_ProjectStatusReportByEntryDate(model.FinancialYearCode, model.DepartmentId, model.DivisionId, model.ProjectTypeId, model.StartDate, model.EndDate, model.ProjectStatusId).ToList();
                    var reports = MapperService.AutoMapperGenericsHelper<USP_ProjectStatusReportByEntryDate_Result, USP_ProjectStatusReportVM>.ConvertToListViewEntity(_result);
                    return reports.ToDataSourceResult(request);
                }
                if (model.ReportTypeId == 2)
                {
                    var _result = dbContext.USP_ProjectStatusReportByStartDate(model.FinancialYearCode, model.DepartmentId, model.DivisionId, model.ProjectTypeId, model.StartDate, model.EndDate, model.ProjectStatusId).ToList();
                    var reports = MapperService.AutoMapperGenericsHelper<USP_ProjectStatusReportByStartDate_Result, USP_ProjectStatusReportVM>.ConvertToListViewEntity(_result);
                    return reports.ToDataSourceResult(request);
                }
                if (model.ReportTypeId == 3)
                {
                    var _result = dbContext.USP_ProjectStatusReportByEndDate(model.FinancialYearCode, model.DepartmentId, model.DivisionId, model.ProjectTypeId, model.StartDate, model.EndDate, model.ProjectStatusId).ToList();
                    var reports = MapperService.AutoMapperGenericsHelper<USP_ProjectStatusReportByEndDate_Result, USP_ProjectStatusReportVM>.ConvertToListViewEntity(_result);
                    return reports.ToDataSourceResult(request);
                }
                else
                {
                    var _result = dbContext.USP_ProjectStatusReport(model.FinancialYearCode, model.DepartmentId, model.DivisionId, model.ProjectTypeId, model.StartDate, model.EndDate, model.ProjectStatusId).ToList();
                    var reports = MapperService.AutoMapperGenericsHelper<USP_ProjectStatusReport_Result, USP_ProjectStatusReportVM>.ConvertToListViewEntity(_result);
                    return reports.ToDataSourceResult(request);
                }
            }
        }

        public List<USPProjectSummaryReportVM> GetUSPProjectSummaryReport(SearchParameterVM model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var data = dbContext.USP_ProjectSummaryReport(model.StartDate, model.EndDate, model.ProjectTypeId, model.DivisionId, model.DepartmentId, model.StatusId,model.FinancialYearCode).ToList();
                var _reports = MapperService.AutoMapperGenericsHelper<USP_ProjectSummaryReport_Result, USPProjectSummaryReportVM>.ConvertToListViewEntity(data);
                return _reports;
            }
        }

        public List<USPWorkSupplyOrderReportVM> GetUSPWorkSupplyOrderReportDetail(SearchParameterVM model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                model.ProjectTypeId = model.FilterType == "WORKORDER" ? 2 : (model.FilterType == "SUPPLYORDER" ? 3 : model.ProjectTypeId);
                var data = dbContext.USP_WorkSupplyOrderReport(model.StartDate, model.EndDate, model.ProjectTypeId, model.DivisionId, model.DepartmentId, model.StatusId,model.WorkCodeId,model.PartyId,model.FinancialYearCode).ToList();
                var _reports = MapperService.AutoMapperGenericsHelper<USP_WorkSupplyOrderReport_Result, USPWorkSupplyOrderReportVM>.ConvertToListViewEntity(data);
                return _reports;
            }
        }

        public List<USPWorkSupplyOrderSummaryReportVM> GetUSPWorkSupplyOrderSummaryReportDetail(SearchParameterVM model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                model.ProjectTypeId = model.FilterType == "WORKORDER" ? 2 : (model.FilterType == "SUPPLYORDER" ? 3 : model.ProjectTypeId);
                var data = dbContext.USP_WorkSupplyOrderSummaryReport(model.StartDate, model.EndDate, model.ProjectTypeId, model.DivisionId, model.DepartmentId, model.StatusId, model.WorkCodeId, model.FinancialYearCode).ToList();
                var _reports = MapperService.AutoMapperGenericsHelper<USP_WorkSupplyOrderSummaryReport_Result, USPWorkSupplyOrderSummaryReportVM>.ConvertToListViewEntity(data);
                return _reports;
            }
        }

        public DataSourceResult GetVUProjectPaymentSummaryReportAsDataSource(DataSourceRequest request, SearchParameterVM model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var list = (from info in dbContext.VUProjectPaymentSummaries
                            select new VUProjectPaymentSummaryVM
                            {
                                FinancialYear = info.FinancialYear,
                                DivisionId = info.DivisionId,
                                Division = info.Division,
                                ProjectId = info.ProjectId,
                                ContractBondNo = info.ContractBondNo,
                                VoucherCode = info.VoucherCode,
                                VoucherNumber = info.VoucherNumber,
                                VoucherDate = info.VoucherDate,
                                PaymentDate = info.PaymentDate,
                                TaxableAmount = info.TaxableAmount,
                                TotalGST = info.TotalGST,
                                TotalTDS = info.TotalTDS,
                                GrossAmount = info.GrossAmount,
                                TotalDeduction = info.TotalDeduction,
                                NetPayable = info.NetPayable,
                                IsWorkCode = info.IsWorkCode,
                                WorkId = info.WorkId,
                                ExpWorkCode = info.ExpWorkCode,
                                ProjectWorkCode = info.ProjectWorkCode,
                                WorkCodeDescription = info.WorkCodeDescription,
                                PartyId = info.PartyId,
                                PartyCode = info.PartyCode,
                                PartyName = info.PartyName,
                                PartyAddress = info.PartyAddress,
                                PAN = info.PAN,
                                GSTNo = info.GSTNo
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
                            let bt = dbcontext.BudgetTypeMasters.FirstOrDefault(b=>b.BudgetTypeId==wc.WorkCodeTypeId)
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
                var list = (from config in dbcontext.BudgetTypeMasters
                            //where config.BudgetTypeName.ToUpper() == "PROJECTTYPE"
                            select new DropDownViewModel
                            {
                                Id = config.BudgetTypeId,
                                Text = config.BudgetTypeName,
                                Value = config.BudgetTypeId.ToString(),
                                ActionType = "PROJECTTYPE",
                                FilterType = "PROJECTTYPE"
                            });
                return list?.ToDataSourceResult(request);
            }
        }
    }
}
