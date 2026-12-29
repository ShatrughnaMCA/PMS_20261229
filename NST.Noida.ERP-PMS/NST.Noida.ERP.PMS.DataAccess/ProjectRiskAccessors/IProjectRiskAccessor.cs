using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NST.Noida.ERP.PMS.Models.BusinessModels;

namespace NST.Noida.ERP.PMS.DataAccess.ProjectRiskAccessors
{
    public interface IProjectRiskAccessor
    {
        List<ProjectRiskVM> FetchAllRisksByProjectId(int projectId);
        bool InsertRisks(List<ProjectRiskVM> projectRiskVM);
        bool DeleteRisks(List<ProjectRiskVM> projectRiskVM);
        bool UpdateRisks(List<ProjectRiskVM> projectRiskVM);
        bool SaveRisks(List<ProjectRiskVM> projectRiskVM);
    }
}
