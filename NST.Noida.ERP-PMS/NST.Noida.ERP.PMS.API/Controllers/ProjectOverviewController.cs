using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using Kendo.Mvc.UI;
using NST.Noida.ERP.PMS.BusinessLogics.ProjectOverViewServices;
using NST.Noida.ERP.PMS.Models.BusinessModels;

namespace NST.Noida.ERP.PMS.API.Controllers
{
    public class ProjectOverviewController : ApiController
    {
        private string apiUrl = !string.IsNullOrEmpty(ConfigurationManager.AppSettings["ApiUrlLMS"]) ? ConfigurationManager.AppSettings["ApiUrlLMS"] : string.Empty;
        IProjectOverViewServices _IProjectOverViewServices = null;
        string folderName = "Overview";

        public ProjectOverviewController(IProjectOverViewServices iProjectOverViewServices)
        {
            this._IProjectOverViewServices = iProjectOverViewServices;
        }

        [HttpPost]
        [ActionName("AddOverviewStatus")]
        [Route("api/ProjectOverview/AddOverviewStatus")]
        public HttpResponseMessage AddOverviewStatus(OverviewStatusDetailVM overviewStatusDetailVM)
        {
            bool IsInserted = false;
            if (overviewStatusDetailVM != null)
            {
                IsInserted = _IProjectOverViewServices.SaveData(overviewStatusDetailVM);
            }
            return Request.CreateResponse(HttpStatusCode.OK, IsInserted);
        }

        [HttpPost]
        [ActionName("EditOverviewStatus")]
        [Route("api/ProjectOverview/EditOverviewStatus")]
        public HttpResponseMessage EditOverviewStatus(List<OverviewStatusDetailVM> overviewStatusDetailVM)
        {
            List<OverviewStatusDetailVM> data = new List<OverviewStatusDetailVM>();
            if (overviewStatusDetailVM != null)
            {
                data = _IProjectOverViewServices.EditOverviewStatus(overviewStatusDetailVM);
            }
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpGet]
        [ActionName("GetAllProjectOverviewStatusData")]
        [Route("api/ProjectOverview/GetAllProjectOverviewStatusData")]
        public HttpResponseMessage GetAllProjectOverviewStatusData([System.Web.Http.ModelBinding.ModelBinder(typeof(WebApiDataSourceRequestModelBinder))]DataSourceRequest request, int projectId) // List
        {
            if (request != null)
            {
                var baseurl_lms = ConfigurationManager.AppSettings["baseUrl"] + ConfigurationManager.AppSettings["UploadedProjectFilesPathMobile"] + folderName + "/";

                var statusandupdates = _IProjectOverViewServices.GetAllProjectOverviewStatusData(request, projectId, baseurl_lms);
                return Request.CreateResponse(HttpStatusCode.OK, statusandupdates);
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.Unauthorized, string.Empty);
            }
        }


        [HttpGet]
        [ActionName("GetProjectDetailsOverview")]
        [Route("api/ProjectOverview/GetProjectDetailsOverview")]
        public HttpResponseMessage GetProjectDetailsOverview(int ProjectId) // List
        {
            var baseurl_lms = ConfigurationManager.AppSettings["baseUrl"] + ConfigurationManager.AppSettings["UploadedProjectFilesPathMobile"] + folderName + "/";
            var projectDetails = _IProjectOverViewServices.GetProjectDetailsOverview(ProjectId, baseurl_lms);
            return Request.CreateResponse(HttpStatusCode.OK, projectDetails);

        }
    }
}
