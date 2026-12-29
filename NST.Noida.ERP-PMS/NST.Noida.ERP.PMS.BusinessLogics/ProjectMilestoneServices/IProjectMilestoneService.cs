using NST.Noida.ERP.PMS.Models.BusinessModels;
using NST.Noida.ERP.PMS.Models.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.PMS.BusinessLogics.ProjectMilestoneService
{
    public interface IProjectMilestoneService
    {
        List<ProjectMileStoneVM> FetchAllMilestonesById(int projectId);

        bool SaveAllMilestonesService(List<ProjectMileStoneVM> allMilestones);

        bool UpdateProjectStatus(List<ProjectMileStoneVM> projectMilestonesStatus);

        List<SelectList> GetMilestonesListByProjectId(int projectId);

        bool AddAllMilestonesService(ProjectInfoVM projectInfoVM);

        List<ProjectMilestoneTasksVM> GetAllMilestoneWithTasksById(int projectId);

        bool SaveProjectMilestoneWithTasks(List<ProjectMilestoneTasksVM> allMilestonesWithTasks);

        bool SaveTentativeVaritionMilestone(ProjectMilestoneVariationVM TentativeVariationVM);
    }
}
