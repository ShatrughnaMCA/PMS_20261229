using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;
using NST.Noida.ERP.PMS.Models.BusinessModels;


namespace NST.Noida.ERP.PMS.BusinessLogics.ProjectClosureServices
{
    public interface IProjectClosureService
    {
        List<ProjectInfoVM> GetProjectClosureByProjectName(string projectName);
        bool UpdateProjectClosures(ProjectInfoVM projectInfoVMs);
        bool UpdateProjectClosureRemark(ProjectInfoVM projectInfoVMs);

    }
}
