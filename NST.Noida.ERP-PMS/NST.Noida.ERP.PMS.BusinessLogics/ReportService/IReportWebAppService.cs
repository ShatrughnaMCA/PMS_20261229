using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Kendo.Mvc.UI;
using NST.Noida.ERP.PMS.Models;
using NST.Noida.ERP.PMS.Models.BusinessModels;

namespace NST.Noida.ERP.PMS.BusinessLogics.ReportService
{
    public interface IReportWebAppService
    {
        DataSourceResult GetProjectReportsForWebApplication(DataSourceRequest request, ProjectReportParameterVM prvm);
        DataSourceResult GetProjectReportsByCategoryForWebApplication(DataSourceRequest request, ProjectReportParameterVM prvm);
        DataSourceResult GetProjectInfoDetailsAsDataSource(DataSourceRequest request, ProjectViewModel model);
        DataSourceResult GetTotalProjectCountByDivisionAsDataSource(DataSourceRequest request, ProjectViewModel model);
        DataSourceResult GetAllProjectsReportTotalCount(DataSourceRequest request, WebAppProjectReportVM model);
        DataSourceResult GetProjectReportByWorkCircle(DataSourceRequest request, ProjectViewModel model);
        DataSourceResult GetCategoryListByDept(DataSourceRequest request, int? departmentId);
        DataSourceResult GetDepartmentList(DataSourceRequest request);
        DataSourceResult GetProjectReportByType(DataSourceRequest request, ProjectReportParameterVM model);
    }
}
