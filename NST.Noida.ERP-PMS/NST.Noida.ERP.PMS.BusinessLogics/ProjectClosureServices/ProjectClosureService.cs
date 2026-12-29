using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using NST.Noida.ERP.PMS.BusinessLogics.ProjectClosureServices;
using NST.Noida.ERP.PMS.DataAccess.ProjectClosure;
using NST.Noida.ERP.PMS.Models.BusinessModels;

namespace NST.Noida.ERP.PMS.BusinessLogics.ProjectClosureServices
{
    public class ProjectClosureService : IProjectClosureService
    {
        IProjectClosure projectClosureAccessor = null;
        public ProjectClosureService()
        {
            projectClosureAccessor = new ProjectClosure();
        }

        public List<ProjectInfoVM> GetProjectClosureByProjectName(string projectName)
        {
            var projectClosure = projectClosureAccessor.GetProjectClosureByProjectName(projectName);

            projectClosure = (from projInfo in projectClosure
                              select new ProjectInfoVM
                              {
                                  pro_Name = projInfo.pro_Name,
                                  pro_StartDate = projInfo.pro_StartDate,
                                  pro_EndDate = projInfo.pro_EndDate,
                                  pro_Stackholder = projInfo.pro_Stackholder



                              }).ToList();

            return projectClosure;
        }

        public bool UpdateProjectClosureRemark(ProjectInfoVM projectInfoVMs)
        {
            bool isUpdated = projectClosureAccessor.UpdateProjectClosureRemark(projectInfoVMs);

            return isUpdated;
        }

        public bool UpdateProjectClosures(ProjectInfoVM objUpdateprojclosure)
        {
            bool isUpdated = projectClosureAccessor.UpdateProjectClosure(objUpdateprojclosure);

            return isUpdated;
        }
    }
}
