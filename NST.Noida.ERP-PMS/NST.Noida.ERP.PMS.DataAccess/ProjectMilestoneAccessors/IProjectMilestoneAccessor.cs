using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NST.Noida.ERP.PMS.Entities;
using NST.Noida.ERP.PMS.Models.BusinessModels;

namespace NST.Noida.ERP.PMS.DataAccess.ProjectMilestoneAccessors
{
    public interface IProjectMilestoneAccessor
    {
        List<ProjectMileStoneVM> FetchAllMilestonesById(int projectId);

        List<ProjectMileStoneVM> GetMilestonesByMilId(int milId);

        bool InsertMilestone(List<ProjectMileStoneVM> projectInsert);

        bool UpdateMilestone(List<ProjectMileStoneVM> projectUpdate);

        bool DeleteMilestone(List<ProjectMileStoneVM> milestone);

        bool RemoveProjectMilestone(List<int> milIds, int? projectId);

        List<ProjectMilestoneTasksVM> GetAllMilestoneWithTasksById(int projectId);

        int AddMilestone(List<ProjectMilestoneTasksVM> projectInsertVM);

        bool SaveTentativeVaritionMilestone(ProjectMilestoneVariationVM TentativeVariationVM);

    }
}
