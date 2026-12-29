using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Kendo.Mvc.UI;
using Kendo.Mvc.Extensions;
using NST.Noida.ERP.PMS.Common;
using NST.Noida.ERP.PMS.Entities;
using NST.Noida.ERP.PMS.Models;
using NST.Noida.ERP.PMS.Models.BusinessModels;
using NST.Noida.ERP.PMS.Common.Constants;

namespace NST.Noida.ERP.PMS.DataAccess.ReportAccessors
{
    public class ReportWebAppAccessor : IReportWebAppAccessor
    {
        public DataSourceResult GetAllProjectsReportTotalCount(DataSourceRequest request, WebAppProjectReportVM model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var reports = new List<WebAppProjectReportVM>();
                var allCount = dbContext.usp_ProjectAllReports_s(1).ToList(); // 1 for all data
                reports = MapperService.AutoMapperGenericsHelper<usp_ProjectAllReports_s_Result, WebAppProjectReportVM>.ConvertToListViewEntity(allCount);
                return reports.ToDataSourceResult(request);
            }
        }

        public DataSourceResult GetCategoryListByDept(DataSourceRequest request, int? departmentId)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var workCircleList = dbContext.DivisionMasters.Where(w => w.DepartmentId == departmentId).ToList();
                var workDetail = MapperService.AutoMapperGenericsHelper<DivisionMaster, DivisionMasterVM>.ConvertToListViewEntity(workCircleList);
                return workDetail.ToDataSourceResult(request);
            }
        }

        public DataSourceResult GetDepartmentList(DataSourceRequest request)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var deptList = (from dept in dbContext.DepartmentMasters
                                where dept.IsActive == true
                                select new DepartmentVM
                                {
                                    dep_Id = dept.DepartmentId,
                                    dep_Name = dept.DepartmentName
                                });
                //var dept = dbContext.DepartmentMasters.ToList();
                //var deptList = MapperService.AutoMapperGenericsHelper<DepartmentMaster,DepartmentVM>.ConvertToListViewEntity(dept);
                return deptList.ToDataSourceResult(request);
            }
        }

        public DataSourceResult GetProjectInfoDetailsAsDataSource(DataSourceRequest request, ProjectViewModel model)
        {
            //List<int?> doc = new List<int?>();
            //var DepartmentList = GetUserDepartmentList(loginUserId);
            //var list = new List<ProjectInfoVM>();
            //if (DepartmentList.Count > 0)
            //{
            //    foreach (var item in DepartmentList)
            //    {
            //        doc.Add(item.DepartmentId);
            //    }
            //}
            //var workCircleList = GetWorkCircleMasterList(doc);
            try
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    int count = 1;
                    var allProject = (from pi in dbContext.ProjectInfoes
                                      join vwProjSector in dbContext.Sector_deatil_withprojectid on pi.pro_ProjectId equals vwProjSector.pro_projectid
                                      where (model.DivisionId == null || pi.CircleCodeUID == model.DivisionId)
                                      select new ProjectViewModel
                                      {
                                          pro_ProjectId = pi.pro_ProjectId,
                                          pro_ParentProjectId = pi.pro_ParentProjectId,
                                          pro_Name = pi.pro_Name,
                                          pro_StartDate = pi.pro_StartDate,
                                          pro_EndDate = pi.pro_EndDate,
                                          //pro_StackholderName = dbContext.MasterDataConfig_PMS.FirstOrDefault(con => con.config_Id == pi.ProjectDriven).config_MasterDataValue,
                                          pro_ContractorCode = pi.pro_ContractorCode,
                                          //pro_ContractorName = dbContext.Contractors.FirstOrDefault(con => con.con_ContractorId == pi.pro_ContractorCode).con_Name,
                                          pro_ContractorName = (from c in dbContext.PartyMasters join trns in dbContext.pro_Tran_Project on c.PartyId equals trns.TranPro_con_ContractorId where trns.TranPro_pro_ProjectId == pi.pro_ProjectId select c.PartyName).FirstOrDefault(), //dbContext.Contractors.FirstOrDefault(con => con.con_ContractorId == pi.pro_ContractorCode).con_Name,
                                          Is_Draft = pi.Is_Draft,
                                          mileStoneExists = (dbContext.ProjectMileStones.FirstOrDefault(con => con.mil_pro_ProjectId == pi.pro_ProjectId) == null) ? 0 : 1,
                                          pro_status = pi.pro_status,
                                          pro_Status_Name = pi.pro_status == PMSConstant.STATUS_ACTIVE_ID ? PMSConstant.STATUS_ACTIVE : (pi.pro_status == PMSConstant.STATUS_MONITORED_ID ? PMSConstant.STATUS_MONITORED : ((pi.pro_status == PMSConstant.STATUS_CLOSED_ID && pi.ApprovedFlag != null) ? PMSConstant.STATUS_CLOSED : PMSConstant.STATUS_ACTIVE)),
                                          //is_Draft_Name = pi.Is_Draft == true ? StatusType.s_draft : string.Empty
                                          pro_IsActive = (dbContext.pro_ApprovedLogHistory.Where(x => x.pro_ProjectId == pi.pro_ProjectId && x.Status == PMSConstant.STATUS_APPROVED_ID).ToList().Count > 0) ? 1 : 0,
                                          is_Draft_Name = pi.Is_Draft == true ? PMSConstant.STATUS_DRAFT : (pi.ApprovedFlag == true ? "Approved" : (pi.ApprovedFlag == false ? "Rejected" : "Waiting for Approval")),
                                          ApprovedFlag = pi.ApprovedFlag,
                                          pro_AddedBy = pi.pro_AddedBy,
                                          ApprovedBy = pi.ApprovedBy,
                                          pro_Department = pi.EngineeringDepartment,
                                          Work_circle_name = vwProjSector.SectorName,
                                          dep_Name = pi.EngineeringDepartment > 0 ? dbContext.DepartmentMasters.Where(x => x.DepartmentId == pi.EngineeringDepartment).Select(x => x.DepartmentName).FirstOrDefault() : string.Empty,
                                          IsVillage = pi.pro_Is_Village == true ? "Yes" : "No",
                                          WorkCircleName = dbContext.DivisionMasters.Where(x => x.DivisionId == pi.CircleCodeUID).Select(c => c.DivisionName).FirstOrDefault()
                                      });
                    //if (Type == 1)
                    //{
                    //    list = allProject.Where(a => (a.pro_Status_Name == PMSConstant.STATUS_ACTIVE || a.pro_Status_Name == StatusType.s_monitored) && a.is_Draft_Name != StatusType.Rejected).ToList();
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

                    return allProject?.ToDataSourceResult(request);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSourceResult GetProjectReportByType(DataSourceRequest request, ProjectReportParameterVM model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var reports = new List<ProjectViewModel>();
                var projectReportsbyType= dbContext.usp_GetAllProjectReports(model.DepartmentId, model.CategoryId,model.LocationId,model.FromDate,model.ToDate,model.ReportTypeId).ToList();
                reports = MapperService.AutoMapperGenericsHelper<usp_GetAllProjectReports_Result, ProjectViewModel>.ConvertToListViewEntity(projectReportsbyType);
                return reports.ToDataSourceResult(request);
            }
        }

        public DataSourceResult GetProjectReportByWorkCircle(DataSourceRequest request, ProjectViewModel model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var reports = new List<ProjectViewModel>();
                var projectReportsbyCategory = dbContext.usp_ProjectReportsByWorkCircle_new(model.CircleCodeUID,model.ActionType).ToList(); 
                reports = MapperService.AutoMapperGenericsHelper<usp_ProjectReportsByWorkCircle_new_Result, ProjectViewModel>.ConvertToListViewEntity(projectReportsbyCategory);
                return reports.ToDataSourceResult(request);
            }
        }

        public DataSourceResult GetProjectReportsByCategoryForWebApplication(DataSourceRequest request, ProjectReportParameterVM prvm)
        {
            var reports = new List<WebAppProjectReportVM>();
            try
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    if (prvm.FromDate == Convert.ToDateTime("1/1/0001 12:00:00 AM"))
                    {
                        prvm.FromDate = System.DateTime.Now.AddDays(-360);
                    }
                    if (prvm.ToDate == Convert.ToDateTime("1/1/0001 12:00:00 AM"))
                    {
                        prvm.ToDate = System.DateTime.Now;
                    }
                    var projectReportsbyCategory = dbContext.usp_ProjectReportsByCategoryNew(prvm.CategoryId, 0, (int)prvm.ReportTypeId, 0).ToList(); // 1 for category base data
                    reports = MapperService.AutoMapperGenericsHelper<usp_ProjectReportsByCategoryNew_Result, WebAppProjectReportVM>.ConvertToListViewEntity(projectReportsbyCategory);
                    //var projectReports = dbContext.usp_ProjectReports(prvm.DepartmentId, prvm.FromDate, prvm.ToDate, prvm.ReportTypeId, prvm.LastInspectionDays).ToList();
                    //reports = MapperService.AutoMapperGenericsHelper<usp_ProjectReports_Result, WebAppProjectReportVM>.ConvertToListViewEntity(projectReports);
                }

                foreach (var item in reports)
                {
                    item.ReportTypeId = prvm.ReportTypeId;

                    //projectReportParameterVM.CategoryId = item.DepartmentId;
                    //item.LstWorkcircleData = ProjectReportsByCategory(projectReportParameterVM);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return reports?.ToDataSourceResult(request);
        }

        public DataSourceResult GetProjectReportsForWebApplication(DataSourceRequest request, ProjectReportParameterVM prvm)
        {
            var reports = new List<WebAppProjectReportVM>();
            try
            {
                using (var dbContext = new NoidaPMSEntities())
                {
                    if (prvm.FromDate == Convert.ToDateTime("1/1/0001 12:00:00 AM"))
                    {
                        prvm.FromDate = System.DateTime.Now.AddDays(-360);
                    }
                    if (prvm.ToDate == Convert.ToDateTime("1/1/0001 12:00:00 AM"))
                    {
                        prvm.ToDate = System.DateTime.Now;
                    }
                    //var projectReportsbyCategory = dbContext.usp_ProjectReportsByCategoryNew(prvm.CategoryId, 0, (int)prvm.ReportTypeId, 0).ToList(); // 1 for category base data
                    //reports = MapperService.AutoMapperGenericsHelper<usp_ProjectReportsByCategoryNew_Result, WebAppProjectReportVM>.ConvertToListViewEntity(projectReportsbyCategory);
                    var projectReports = dbContext.usp_ProjectReports(prvm.DepartmentId, prvm.FromDate, prvm.ToDate, prvm.ReportTypeId, prvm.LastInspectionDays).ToList();
                    reports = MapperService.AutoMapperGenericsHelper<usp_ProjectReports_Result, WebAppProjectReportVM>.ConvertToListViewEntity(projectReports);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return reports?.ToDataSourceResult(request);
        }

        public DataSourceResult GetTotalProjectCountByDivisionAsDataSource(DataSourceRequest request, ProjectViewModel model)
        {
            using (var dbContext = new NoidaPMSEntities())
            {
                var allProject = (from pi in dbContext.ProjectInfoes//.GroupBy(g=>new { g.CircleCodeUID})
                                  orderby pi.CircleCodeUID
                                  group pi by  pi.CircleCodeUID into g
                                  //join wc in dbContext.WorkCircleMaster_PMS on g.CircleCodeUID equals wc.WorkCircleCode
                                  select new 
                                  {
                                      WorkCircleId = g.Key,
                                      Total = g.Count()
                                  }).ToList();

                var prolist = new List<ProjectViewModel>();
                int count = 1;
                foreach(var item in allProject)
                {
                    var pro = new ProjectViewModel();
                    //pro.SNo = count++;
                    pro.TotalProject = item.Total;
                    pro.DivisionId = item.WorkCircleId;
                    pro.DivisionName = dbContext.DivisionMasters.FirstOrDefault(w => w.DivisionId == item.WorkCircleId).DivisionName;
                    pro.WorkCircleCode = item.WorkCircleId.ToString();
                    pro.WorkCircleName = dbContext.DivisionMasters.FirstOrDefault(w => w.DivisionId == item.WorkCircleId).DivisionName;
                    prolist.Add(pro);
                }
                prolist = prolist.OrderBy(o => o.DivisionName).ToList();
                prolist.ForEach(x => x.SNo = count++);
                
                return prolist?.ToDataSourceResult(request);
            }
        }
    }
}
