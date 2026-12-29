using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using NST.Noida.ERP.PMS.DataAccess.ProjectOverViewAccessors;
using NST.Noida.ERP.PMS.Models.BusinessModels;

namespace NST.Noida.ERP.PMS.BusinessLogics.ProjectOverViewServices
{
    public class ProjectOverViewServices : IProjectOverViewServices
    {
        IProjectOverViewAccessors _IProjectOverViewAccessors = null;

        public ProjectOverViewServices()
        {
            _IProjectOverViewAccessors = new ProjectOverViewAccessors();
        }

        public DataSourceResult GetAllProjectOverviewStatusData(DataSourceRequest request, int projectId)
        {
            var allProjectOverviewStatusData = _IProjectOverViewAccessors.GetAllProjectOverviewStatusData(projectId);
            return allProjectOverviewStatusData.ToDataSourceResult(request);
        }

        public DataSourceResult GetAllProjectOverviewStatusData(DataSourceRequest request, int projectId,string baseUrl)
        {
            var allProjectOverviewStatusData = _IProjectOverViewAccessors.GetAllProjectOverviewStatusData(projectId);

            // Mapping ImageName
            foreach (var item in allProjectOverviewStatusData)
            {
                if (!string.IsNullOrEmpty(item.ImageName))
                {
                    string downloadPath = baseUrl + "/" + Convert.ToString(projectId) + "/" + item.ImageName;
                    item.ImageName = downloadPath;
                }
            }

          

            return allProjectOverviewStatusData.ToDataSourceResult(request);
        }


        public bool SaveData(OverviewStatusDetailVM overviewStatusDetailVM)
        {
            bool IsInserted = _IProjectOverViewAccessors.SaveData(overviewStatusDetailVM);
            return IsInserted;
        }

        public List<OverviewStatusDetailVM> EditOverviewStatus(List<OverviewStatusDetailVM> projectOverViews)
        {
            List<OverviewStatusDetailVM> data = _IProjectOverViewAccessors.EditOverviewStatus(projectOverViews);
            return data;
        }

        public ProjectOverViewsVM GetProjectDetailsOverview(int ProjectId, string baseUrl)
        {
            ProjectOverViewsVM data = _IProjectOverViewAccessors.GetProjectDetailsOverview(ProjectId, baseUrl);
            if (!string.IsNullOrEmpty(data.imageName))
            {
                string downloadPath = baseUrl + "/" + Convert.ToString(ProjectId) + "/" + data.imageName;
                data.imageName = downloadPath;
            }

            return data;
        }

    }
}
