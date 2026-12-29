using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using NST.Noida.ERP.PMS.BusinessLogics.ProjectRiskServices;
using NST.Noida.ERP.PMS.Models.BusinessModels;

namespace NST.Noida.ERP.PMS.API.Controllers
{
    public class ProjectRisksController : ApiController
    {
        IProjectRiskService _projectRiskService = null;
        public ProjectRisksController(IProjectRiskService projectRiskService)
        {
            this._projectRiskService = projectRiskService;
        }

       
        [HttpGet]
        [ActionName("GetProjectRisksByProjectId")]
        [Route("api/ProjectRisks/GetProjectRisksByProjectId")]
        public HttpResponseMessage GetProjectRisksByProjectId(int projectId)
        {
            var projectRisks = new List<ProjectRiskVM>();
            if (projectId > 0)
            {
                projectRisks = _projectRiskService.FetchAllRisksByProjectId(projectId);
            }
            return Request.CreateResponse(HttpStatusCode.OK, projectRisks); 
        }

        [HttpPost]
        [ActionName("SaveProjectRisks")]
        [Route("api/ProjectRisks/SaveProjectRisks")]
        public HttpResponseMessage SaveProjectRisks(List<ProjectRiskVM> projectRiskList)
        {
            var isInserted = false;
            if (projectRiskList != null)
            {
                isInserted = _projectRiskService.SaveRisks(projectRiskList);
            }
            return Request.CreateResponse(HttpStatusCode.OK, isInserted);
        }
    }
}
