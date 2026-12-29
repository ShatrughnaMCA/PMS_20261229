using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using NST.Noida.ERP.PMS.Models.BusinessModels;
using NST.Noida.ERP.PMS.BusinessLogics.ProjectClosureServices;



namespace NST.Noida.ERP.PMS.API.Controllers
{
    public class ProjectClosuresController : ApiController
    {
        IProjectClosureService _projectClosureService = null;
        public ProjectClosuresController(IProjectClosureService projectClosureService)
        {
            this._projectClosureService = projectClosureService;
        }
        [HttpGet]
        public HttpResponseMessage GetProjectClosureByProjectName(string projectName)
        {
            var projectClosure = new List<ProjectInfoVM>();
            if (projectName != null)
            {
                projectClosure = _projectClosureService.GetProjectClosureByProjectName(projectName);
            }
            return Request.CreateResponse(HttpStatusCode.OK, projectClosure);
        }
        [HttpPost]
        [ActionName("UpdateProjectClosure")]
        [Route("api/ProjectClosures/UpdateProjectClosure")]
        public HttpResponseMessage UpdateProjectClosure(ProjectInfoVM _ProjectInfoVM)
        {

           // var objUpdateprojclosure = new List<ProjectInfoVM>();

            bool isUpdated = _projectClosureService.UpdateProjectClosures(_ProjectInfoVM);

            return Request.CreateResponse(HttpStatusCode.OK, isUpdated);
        }

        [HttpPost]
        public HttpResponseMessage UpdateProjectClosureRemark(ProjectInfoVM _ProjectInfoVM)
        {

            // var objUpdateprojclosure = new List<ProjectInfoVM>();

            bool isUpdated = _projectClosureService.UpdateProjectClosureRemark(_ProjectInfoVM);

            return Request.CreateResponse(HttpStatusCode.OK, isUpdated);
        }

    }



}
