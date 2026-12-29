using NST.Noida.ERP.PMS.Models.BusinessModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.PMS.DataAccess.ProjectTasksAccessors
{
    public interface IProjectTasksAccessor
    {
        List<ProjectTaskVM> GetProjectTasksByProjectId(int projectId);

        ProjectTaskVM GetProjectTasksByTaskId(int taskId);

        bool AddProjectTasks(List<ProjectTaskVM> projectTaskVM);

        bool UpdateProjectTask(ProjectTaskVM projectTaskVM);

        bool RemoveProjectTasks(List<int> taskIds, int? projectId);

        ProjectTaskVM GetProjectTasksByMileStoneId(int milestoneId);

        bool IsProjectTasksByMileStoneIdExists(int milestoneId);

        List<ProjectTaskVM> GetProjectTasksForOverviewByMileStoneId(int milestoneId);

        int? GetProjectTasksStatusByMileStoneId(int milestoneId);
    }
}
