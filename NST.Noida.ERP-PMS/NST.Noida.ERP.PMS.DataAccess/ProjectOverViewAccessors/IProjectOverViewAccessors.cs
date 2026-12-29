using NST.Noida.ERP.PMS.Models.BusinessModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.PMS.DataAccess.ProjectOverViewAccessors
{
    public interface IProjectOverViewAccessors
    {
        bool SaveData(OverviewStatusDetailVM overviewStatusDetailVM);
        //bool SaveProjectImages(List<ProjectOverViewImageVM> projectImageVM, int statusid);

        List<OverviewStatusDetailVM> EditOverviewStatus(List<OverviewStatusDetailVM> projectOverViews);

        List<OverviewStatusDetailVM> GetAllProjectOverviewStatusData(int projectId);

        ProjectOverViewsVM GetProjectDetailsOverview(int ProjectId, string baseUrl);
    }
}
