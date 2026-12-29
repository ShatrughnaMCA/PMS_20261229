using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using NST.Noida.ERP.PMS.BusinessLogics.ProjectTasksService;
using NST.Noida.ERP.PMS.Models.BusinessModels;

namespace NST.Noida.ERP.PMS.API.Controllers
{
    public class ProjectTasksController : ApiController
    {
        IProjectTasksService _projectTasksService = null;
        public ProjectTasksController(IProjectTasksService projectTasksService)
        {
            this._projectTasksService = projectTasksService;
        }

        public HttpResponseMessage GetProjectTasksByProjectId(int projectId)
        {
            var projTask = new List<ProjectTaskVM>();
            if (projectId > 0)
            {
                projTask = _projectTasksService.GetProjectTasksByProjectId(projectId);
            }
            return Request.CreateResponse(HttpStatusCode.OK, projTask);
        }


        [HttpGet]
        [ActionName("GetProjectTasksByMileStoneId")]
        [Route("api/ProjectTasks/GetProjectTasksByMileStoneId")]
        public HttpResponseMessage GetProjectTasksByMileStoneId(int milestoneId)
        {
            var flag = false;
            if (milestoneId > 0)
            {
                flag = _projectTasksService.GetProjectTasksByMileStoneId(milestoneId);
            }
            return Request.CreateResponse(HttpStatusCode.OK, flag);
        }

        [HttpGet]
        [ActionName("GetProjectTasksForOverviewByMileStoneId")]
        [Route("api/ProjectTasks/GetProjectTasksForOverviewByMileStoneId")]
        public HttpResponseMessage GetProjectTasksForOverviewByMileStoneId(int milestoneId)
        {
            List<ProjectTaskVM> TaskData = new List<ProjectTaskVM>();
            if (milestoneId > 0)
            {
                TaskData = _projectTasksService.GetProjectTasksForOverviewByMileStoneId(milestoneId);
            }
            return Request.CreateResponse(HttpStatusCode.OK, TaskData);
        }


        [HttpPost]
        [ActionName("AddEditProjectTask")]
        [Route("api/ProjectTasks/AddEditProjectTask")]
        public HttpResponseMessage AddEditProjectTask(List<ProjectTaskVM> projectTaskVM)
        {
            var flag = false;
            if (projectTaskVM != null)
            {
                if (projectTaskVM.Count() > 0)
                {
                    flag = _projectTasksService.AddEditProjectTask(projectTaskVM);
                }

            }
            return Request.CreateResponse(HttpStatusCode.OK, flag);
        }
    }
}
