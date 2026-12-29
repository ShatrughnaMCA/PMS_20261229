//using NST.Noida.ERP.PMS.BusinessLogics.ProjectMilestoneService;
//using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using NST.Noida.ERP.PMS.BusinessLogics.ProjectMilestoneService;
using NST.Noida.ERP.PMS.Models.BusinessModels;
using NST.Noida.ERP.PMS.Common;

namespace NST.Noida.ERP.PMS.API.Controllers
{
    public class ProjectMilestoneController : ApiController
    {
        IProjectMilestoneService _projectMilestoneService = null;
        public ProjectMilestoneController(IProjectMilestoneService ProjectMilestoneService)
        {
            this._projectMilestoneService = ProjectMilestoneService;
        }

        #region Project Milestone 

        [HttpGet]
        [ActionName("FetchAllMilestonesById")]
        [Route("api/ProjectMilestone/FetchAllMilestonesById")]
        public HttpResponseMessage FetchAllMilestonesById(int projectId)
        {
            var projMilestone = new List<ProjectMileStoneVM>();
            if (projectId > 0)
            {
                projMilestone = _projectMilestoneService.FetchAllMilestonesById(projectId);
            }
            return Request.CreateResponse(HttpStatusCode.OK, projMilestone);
        }

        [HttpGet]
        [ActionName("GetAllMilestoneWithTasksById")]
        [Route("api/ProjectMilestone/GetAllMilestoneWithTasksById")]
        public HttpResponseMessage GetAllMilestoneWithTasksById(int projectId)
        {
            var projMilestone = new List<ProjectMilestoneTasksVM>();
            if (projectId > 0)
            {
                projMilestone = _projectMilestoneService.GetAllMilestoneWithTasksById(projectId);
            }
            return Request.CreateResponse(HttpStatusCode.OK, projMilestone);
        }        

        [HttpPost]
        [ActionName("SaveProjectMilestone")]
        [Route("api/ProjectMilestone/SaveProjectMilestone")]
        public HttpResponseMessage SaveProjectMilestone(List<ProjectMileStoneVM> allMilestones)
        {
            bool IsSaved = _projectMilestoneService.SaveAllMilestonesService(allMilestones);
            return Request.CreateResponse(HttpStatusCode.OK, IsSaved);
        }

        [HttpPost]
        [ActionName("SaveProjectMilestoneWithTasks")]
        [Route("api/ProjectMilestone/SaveProjectMilestoneWithTasks")]
        public HttpResponseMessage SaveProjectMilestoneWithTasks(List<ProjectMilestoneTasksVM> allMilestonesWithTasks)
        {
           
            bool IsSaved = _projectMilestoneService.SaveProjectMilestoneWithTasks(allMilestonesWithTasks);
            return Request.CreateResponse(HttpStatusCode.OK, IsSaved);
        }


        [HttpGet]
        [ActionName("GetMilestonesListByProjectId")]
        [Route("api/ProjectMilestone/GetMilestonesListByProjectId")]
        public HttpResponseMessage GetMilestonesListByProjectId(int projectId)
        {
            var data = _projectMilestoneService.GetMilestonesListByProjectId(projectId);
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        #endregion

        #region Project Milestone Status

        [HttpPost]
        [ActionName("UpdateProjectStatus")]
        [Route("api/ProjectMilestone/UpdateProjectStatus")]
        public HttpResponseMessage UpdateProjectStatus(List<ProjectMileStoneVM> allMilestones)
        {
            bool IsUpdated = _projectMilestoneService.UpdateProjectStatus(allMilestones);
            return Request.CreateResponse(HttpStatusCode.OK, IsUpdated);
        }

        #endregion

        #region Milestone Tentative Variation
        [HttpPost]
        [ActionName("SaveTentativeVaritionMilestone")]
        [Route("api/ProjectMilestone/SaveTentativeVaritionMilestone")]
        public HttpResponseMessage SaveTentativeVaritionMilestone(ProjectMilestoneVariationVM TentativeVariationVM)
        {
            bool IsSaved = _projectMilestoneService.SaveTentativeVaritionMilestone(TentativeVariationVM);
            return Request.CreateResponse(HttpStatusCode.OK, IsSaved);
        }
        #endregion

    }
}
