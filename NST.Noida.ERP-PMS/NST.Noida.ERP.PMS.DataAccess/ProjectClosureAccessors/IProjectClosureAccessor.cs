using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NST.Noida.ERP.PMS.Entities;
using NST.Noida.ERP.PMS.Common;
using NST.Noida.ERP.PMS.Models.BusinessModels;

namespace NST.Noida.ERP.PMS.DataAccess.ProjectClosure
{
     public interface IProjectClosure
    {
        List<ProjectInfoVM> GetProjectClosureByProjectName(string projectName);
        bool UpdateProjectClosure(ProjectInfoVM objUpdateprojclosure);

        bool UpdateProjectClosureRemark(ProjectInfoVM objUpdateprojclosure);
    }
}
