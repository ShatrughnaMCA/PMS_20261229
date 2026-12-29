using Kendo.Mvc.UI;
using NST.Noida.ERP.PMS.Models.BusinessModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.PMS.BusinessLogics.ProjectOverViewServices
{
    public interface IProjectOverViewServices
    {
        bool SaveData(OverviewStatusDetailVM projectOverViews);
        List<OverviewStatusDetailVM> EditOverviewStatus(List<OverviewStatusDetailVM> projectOverViews);
        DataSourceResult GetAllProjectOverviewStatusData(DataSourceRequest request, int projectId);
        DataSourceResult GetAllProjectOverviewStatusData(DataSourceRequest request, int projectId, string baseUrl);
        ProjectOverViewsVM GetProjectDetailsOverview(int ProjectId, string baseUrl);
    }
}
