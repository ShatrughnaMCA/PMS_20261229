using NST.Noida.ERP.PMS.Models.BusinessModels;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using Kendo.Mvc.UI;
using NST.Noida.ERP.PMS.BusinessLogics.WorkCircleServices;
using System.Collections.Generic;
using NST.Noida.ERP.PMS.Models.Common;

namespace NST.Noida.ERP.PMS.API.Controllers
{
    public class WorkCircleController : ApiController
    {
        IWorkCircleService _workCircleService = null;
        public WorkCircleController(IWorkCircleService workCircleService)
        {
            this._workCircleService = workCircleService;
        }

        [HttpPost]
        [ActionName("SaveWorkCircleDetails")]
        [Route("api/WorkCircle/SaveWorkCircleDetails")]
        public HttpResponseMessage SaveWorkCircleDetails(List<DivisionMasterVM> workCircleVM)
        {
            var resultMessage = new List<ResultMessage>();
            if (resultMessage != null)
            {
                resultMessage = _workCircleService.SaveWorkCircleDetails(workCircleVM);
            }
            return Request.CreateResponse(HttpStatusCode.OK, resultMessage);
        }

        [HttpGet]
        [ActionName("GetAllWorkCodeData")]
        [Route("api/WorkCircle/GetAllWorkCodeData")]
        public HttpResponseMessage GetAllWorkCodeData([System.Web.Http.ModelBinding.ModelBinder(typeof(WebApiDataSourceRequestModelBinder))]DataSourceRequest request)
        {
            if (request != null)
            {
                var projects = this._workCircleService.GetAllWorkCircles();
                return Request.CreateResponse(HttpStatusCode.OK, projects);
            }
            return Request.CreateResponse(HttpStatusCode.OK, string.Empty);
        }


        [HttpPost]
        [ActionName("AddWorkCircle")]
        [Route("api/WorkCircle/AddWorkCircle")]
        public HttpResponseMessage AddWorkCircle(DivisionMasterVM workCircleVM)
        {
            var workCircleDetailVM = false;
            if (workCircleVM != null)
            {
                workCircleDetailVM = _workCircleService.AddWorkCircle(workCircleVM);
            }
            return Request.CreateResponse(HttpStatusCode.OK, workCircleDetailVM);
        }

    }
}
