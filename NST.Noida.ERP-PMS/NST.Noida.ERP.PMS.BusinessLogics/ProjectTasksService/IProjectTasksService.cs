using NST.Noida.ERP.PMS.Models.BusinessModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.PMS.BusinessLogics.ProjectTasksService
{
    public interface IProjectTasksService
    {
        List<ProjectTaskVM> GetProjectTasksByProjectId(int projectId);

        bool AddEditProjectTask(List<ProjectTaskVM> projectTaskVM);

        bool GetProjectTasksByMileStoneId(int milestoneId);

        List<ProjectTaskVM> GetProjectTasksForOverviewByMileStoneId(int milestoneId);

    }
}
