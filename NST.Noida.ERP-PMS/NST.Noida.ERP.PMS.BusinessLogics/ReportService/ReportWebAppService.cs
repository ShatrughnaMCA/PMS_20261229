using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Kendo.Mvc.UI;
using NST.Noida.ERP.PMS.DataAccess.ReportAccessors;
using NST.Noida.ERP.PMS.Models;
using NST.Noida.ERP.PMS.Models.BusinessModels;

namespace NST.Noida.ERP.PMS.BusinessLogics.ReportService
{
    public class ReportWebAppService : IReportWebAppService
    {
        IReportWebAppAccessor _reportAccessor;
        public ReportWebAppService()
        {
            _reportAccessor = new ReportWebAppAccessor();
        }

        public DataSourceResult GetAllProjectsReportTotalCount(DataSourceRequest request, WebAppProjectReportVM model)
        {
            return _reportAccessor.GetAllProjectsReportTotalCount(request, model);
        }

        public DataSourceResult GetCategoryListByDept(DataSourceRequest request, int? departmentId)
        {
            return _reportAccessor.GetCategoryListByDept(request, departmentId);
        }

        public DataSourceResult GetDepartmentList(DataSourceRequest request)
        {
            return _reportAccessor.GetDepartmentList(request);
        }

        public DataSourceResult GetProjectInfoDetailsAsDataSource(DataSourceRequest request, ProjectViewModel model)
        {
            return _reportAccessor.GetProjectInfoDetailsAsDataSource(request, model);
        }

        public DataSourceResult GetProjectReportByType(DataSourceRequest request, ProjectReportParameterVM model)
        {
            return _reportAccessor.GetProjectReportByType(request, model);
        }

        public DataSourceResult GetProjectReportByWorkCircle(DataSourceRequest request, ProjectViewModel model)
        {
            return _reportAccessor.GetProjectReportByWorkCircle(request, model);
        }

        public DataSourceResult GetProjectReportsByCategoryForWebApplication(DataSourceRequest request, ProjectReportParameterVM prvm)
        {
            return _reportAccessor.GetProjectReportsByCategoryForWebApplication(request, prvm);
        }

        public DataSourceResult GetProjectReportsForWebApplication(DataSourceRequest request, ProjectReportParameterVM prvm)
        {
            return _reportAccessor.GetProjectReportsForWebApplication(request, prvm);
        }

        public DataSourceResult GetTotalProjectCountByDivisionAsDataSource(DataSourceRequest request, ProjectViewModel model)
        {
            return _reportAccessor.GetTotalProjectCountByDivisionAsDataSource(request, model);
        }
    }
}
