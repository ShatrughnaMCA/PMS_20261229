using NST.Noida.ERP.PMS.Models.BusinessModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.PMS.BusinessLogics.ProjectRiskServices
{
    public interface IProjectRiskService
    {
        List<ProjectRiskVM> FetchAllRisksByProjectId(int projectId);
        bool SaveRisks(List<ProjectRiskVM> projectRiskVM);
    }
}
