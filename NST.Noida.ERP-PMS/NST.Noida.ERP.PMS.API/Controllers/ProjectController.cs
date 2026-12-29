using NST.Noida.ERP.PMS.BusinessLogics.ProjectServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using NST.Noida.ERP.PMS.Models.BusinessModels;
using System.Net;
using NST.Noida.ERP.PMS.BusinessLogics.GeneralServices;
using Kendo.Mvc.UI;
using Kendo.Mvc.Extensions;
using NST.Noida.ERP.PMS.Models.Common;

namespace NST.Noida.ERP.PMS.API.Controllers
{
    public class ProjectController : ApiController
    {

        IProjectService _projectService = null;
        IGeneralService _generalService = null;

        public ProjectController(IProjectService projectService, IGeneralService generalService)
        {
            this._projectService = projectService;
            this._generalService = generalService;
        }

        [HttpPost]
        [ActionName("AddNewProject")]
        [Route("api/Project/AddNewProject")]
        public HttpResponseMessage AddNewProject(ProjectMaster projectMaster)
        {
            var projectId = 0;
            if (projectMaster != null)
            {
                projectId = _projectService.AddNewProject(projectMaster);
            }
            return Request.CreateResponse(HttpStatusCode.OK, projectId);
        }


        [HttpPost]
        [ActionName("UpdateProject")]
        [Route("api/Project/UpdateProject")]
        public HttpResponseMessage UpdateProject(int projectId)
        {
            bool updateStatus = false;
            if (projectId != null && projectId != 0)
            {
                updateStatus = _projectService.UpdateProject(projectId);
            }
            return Request.CreateResponse(HttpStatusCode.OK, updateStatus);
        }

        #region new Code on 09 November 2018


        [HttpPost]
        [ActionName("AddProjectTeam")]
        [Route("api/Project/AddProjectTeam")]
        public HttpResponseMessage AddProjectTeam(ProjectInfo_TeamVM projectInfo_TeamVM)
        {
            bool resultUpdate = false;
            if (projectInfo_TeamVM != null)
            {
                resultUpdate = _projectService.AddUpdateProjectTeam(projectInfo_TeamVM);
            }
            return Request.CreateResponse(HttpStatusCode.OK, resultUpdate);
        }

        [HttpPost]
        [ActionName("AddUpdateNITRates")]
        [Route("api/Project/AddUpdateNITRates")]
        public HttpResponseMessage AddUpdateNITRates(ProjectInfo_NITVM projectInfo_NITVM)
        {
            bool resultUpdate = false;
            if (projectInfo_NITVM != null)
            {
                resultUpdate = _projectService.AddUpdateNITRates(projectInfo_NITVM);
            }
            return Request.CreateResponse(HttpStatusCode.OK, resultUpdate);
        }

        [HttpPost]
        [ActionName("AddWorkCodeDetails")]
        [Route("api/Project/AddWorkCodeDetails")]
        public HttpResponseMessage AddWorkCodeDetails(pro_Tran_WorkCodeVM workcodedetails)
        {
            int resultUpdate = 0; ;
            if (workcodedetails != null)
            {
                resultUpdate = _projectService.AddUdateWorkCodeDetails(workcodedetails);
            }
            return Request.CreateResponse(HttpStatusCode.OK, resultUpdate);
        }

        [HttpPost]
        [ActionName("AddContractorProTransDetails")]
        [Route("api/Project/AddContractorProTransDetails")]
        //public HttpResponseMessage AddContractorProTransDetails(pro_Tran_ProjectVM proTranProject)
        public HttpResponseMessage AddContractorProTransDetails(ContractorWithPDFVM proTranProject)
        {
            int resultUpdate = 0;
            if (proTranProject != null)
            {
                resultUpdate = _projectService.AddUdateContractorDetails(proTranProject);
            }
            return Request.CreateResponse(HttpStatusCode.OK, resultUpdate);
        }

        [HttpPost]
        [ActionName("ContractorBondAlreadyExist")]
        [Route("api/Project/ContractorBondAlreadyExist")]
        public HttpResponseMessage ContractorBondAlreadyExist(ContractorWithPDFVM proTranProject)
        {
            int resultUpdate = 0;
            if (proTranProject != null)
            {
                resultUpdate = _projectService.ContractorBondAlreadyExist(proTranProject);
            }
            return Request.CreateResponse(HttpStatusCode.OK, resultUpdate);
        }


        // here when result is less then 4 then will not enabled submit button. here 4 means record has to enter for project, nit, workcode,contractor and engineers details
        [HttpGet]
        [ActionName("EnabledDisabledSubmit")]
        [Route("api/Project/EnabledDisabledSubmit")]
        public HttpResponseMessage EnabledDisabledSubmit(int ProjectId)
        {
            int resultUpdate = 0;
            if (ProjectId != null && ProjectId != 0)
            {
                resultUpdate = _projectService.EnabledDisabledSubmit(ProjectId);
                if (resultUpdate > 5)
                {
                    resultUpdate = 0;
                }
            }

            return Request.CreateResponse(HttpStatusCode.OK, resultUpdate);
        }

        //
        #endregion  new Code on 09 November 2018
        [HttpGet]
        [Route("api/Project/GetAllProjects")]
        [ActionName("GetAllProjects")]
        public HttpResponseMessage GetAllProjects(int logedInUserId = 0)
        {
            List<ProjectInfoVM> projList = _projectService.BindProjects(logedInUserId);
            return Request.CreateResponse(HttpStatusCode.OK, projList);
        }

        [HttpGet]
        [ActionName("GetProjectDetailsByProjectId")]
        [Route("api/Project/GetProjectDetailsByProjectId")]
        public HttpResponseMessage GetProjectDetailsByProjectId(int projectId)
        {
            ProjectInfoVM projDetailsVM = new ProjectInfoVM();
            if (projectId > 0)
            {
                projDetailsVM = _projectService.GetProjectDetailsByProjectId(projectId);
            }
            return Request.CreateResponse(HttpStatusCode.OK, projDetailsVM);
        }

        [HttpGet]
        [ActionName("GetAllProjectDetailsByProjectId")]
        [Route("api/Project/GetAllProjectDetailsByProjectId")]
        public HttpResponseMessage GetAllProjectDetailsByProjectId(int projectId)
        {
            ProjectMaster projDetailsVM = new ProjectMaster();
            if (projectId > 0)
            {
                projDetailsVM = _projectService.GetAllProjectDetailsByProjectId(projectId);
            }
            return Request.CreateResponse(HttpStatusCode.OK, projDetailsVM);
        }

        [HttpGet]
        [ActionName("GetDataForButtonsByProjectId")]
        [Route("api/Project/GetDataForButtonsByProjectId")]
        public HttpResponseMessage GetDataForButtonsByProjectId(int projectId)
        {
            ProjectInfoVM projDetailsVM = new ProjectInfoVM();
            if (projectId > 0)
            {
                projDetailsVM = _projectService.GetDataForButtonsByProjectId(projectId);
            }
            return Request.CreateResponse(HttpStatusCode.OK, projDetailsVM);
        }


        [HttpGet]
        [ActionName("GetViewAllProjectDetailsByProjectId")]
        [Route("api/Project/GetViewAllProjectDetailsByProjectId")]
        public HttpResponseMessage GetViewAllProjectDetailsByProjectId(int projectId)
        {
            ProjectMaster projDetailsVM = new ProjectMaster();
            if (projectId > 0)
            {
                projDetailsVM = _projectService.GetViewAllProjectDetailsByProjectId(projectId);
            }
            return Request.CreateResponse(HttpStatusCode.OK, projDetailsVM);
        }



        [HttpGet]
        [ActionName("GetAllProjectData")]
        [Route("api/Project/GetAllProjectData")]
        public HttpResponseMessage GetAllProjectData([System.Web.Http.ModelBinding.ModelBinder(typeof(WebApiDataSourceRequestModelBinder))]DataSourceRequest request, int parentProjId = 0, int loginUserId =0)
        {
            if (request != null)
            {
                var projects = _projectService.GetAllProjects(parentProjId,loginUserId, request);
                return Request.CreateResponse(HttpStatusCode.OK, projects);
            }
            return Request.CreateResponse(HttpStatusCode.Unauthorized, string.Empty);
        }

        [HttpGet]
        [ActionName("GetAllProjectDataByDept")]
        [Route("api/Project/GetAllProjectDataByDept")]
        public HttpResponseMessage GetAllProjectDataByDept([System.Web.Http.ModelBinding.ModelBinder(typeof(WebApiDataSourceRequestModelBinder))]DataSourceRequest request, int parentProjId = 0, int loginUserId = 0,int? proType = 0)
        {
            if (request != null)
            {
                var projects = _projectService.GetAllProjectDataByDept(parentProjId, loginUserId, request,proType);
                return Request.CreateResponse(HttpStatusCode.OK, projects);
            }
            return Request.CreateResponse(HttpStatusCode.Unauthorized, string.Empty);
        }


        [HttpPost]
        [ActionName("DeleteAllImagesById")]
        [Route("api/Project/DeleteAllImagesById")]
        public HttpResponseMessage DeleteAllImagesById(int[] idToDelete)
        {
            List<ProjectImageVM> result = new List<ProjectImageVM>();
            result = _projectService.DeleteAllImagesById(idToDelete);
            return Request.CreateResponse(HttpStatusCode.OK, result);
        }

        // Changes Added By Rajat Kumar Sangal as on 14/11/2018
        [HttpGet]
        [ActionName("GetProjectTeamDataByProjectId")]
        [Route("api/Project/GetProjectTeamDataByProjectId")]
        public HttpResponseMessage GetProjectTeamDataByProjectId(int projectId)
        {
            ProjectInfo_TeamVM projectInfo_TeamVM = new ProjectInfo_TeamVM();
            if (projectId > 0)
            {
                projectInfo_TeamVM = _projectService.GetProjectTeamDataByProjectId(projectId);
            }
            return Request.CreateResponse(HttpStatusCode.OK, projectInfo_TeamVM);
        }

        [HttpGet]
        [ActionName("GetNITRatesDataByProjectId")]
        [Route("api/Project/GetNITRatesDataByProjectId")]
        public HttpResponseMessage GetNITRatesDataByProjectId(int projectId)
        {
            ProjectInfo_NITVM projectInfo_NITVM = new ProjectInfo_NITVM();
            if (projectId > 0)
            {
                projectInfo_NITVM = _projectService.GetNITRatesDataByProjectId(projectId);
            }
            return Request.CreateResponse(HttpStatusCode.OK, projectInfo_NITVM);
        }

        [HttpGet]
        [ActionName("GetContractorpro_Tran_ProjectDataByProjectId")]
        [Route("api/Project/GetContractorpro_Tran_ProjectDataByProjectId")]
        public HttpResponseMessage GetContractorpro_Tran_ProjectDataByProjectId(int projectId)
        {
            pro_Tran_ProjectVM pro_Tran_ProjectVM = new pro_Tran_ProjectVM();
            if (projectId > 0)
            {
                pro_Tran_ProjectVM = _projectService.GetContractorpro_Tran_ProjectDataByProjectId(projectId);
            }
            return Request.CreateResponse(HttpStatusCode.OK, pro_Tran_ProjectVM);
        }
        // Changes Ended By Rajat Kumar Sangal as on 14/11/2018

        [HttpPost]
        [ActionName("AddUpdateVariation")]
        [Route("api/Project/AddUpdateVariation")]
        public HttpResponseMessage AddUpdateVariation(TentativeVariationVM tentativeVariationVM)
        {
            int result = 0;
            //TentativeVariationVM tentativeVariationVM = new TentativeVariationVM();
            if (tentativeVariationVM != null)
            {
                result = _projectService.AddUpdateVariation(tentativeVariationVM);
            }
            return Request.CreateResponse(HttpStatusCode.OK, result);
        }

        [HttpPost]
        [ActionName("AddUpdateNegotiationRate")]
        [Route("api/Project/AddUpdateNegotiationRate")]
        public HttpResponseMessage AddUpdateNegotiationRate(NegotiationRateVM negotiationRateVM)
        {
            int result = 0;
            //TentativeVariationVM tentativeVariationVM = new TentativeVariationVM();
            if (negotiationRateVM != null)
            {
                result = _projectService.AddUpdateNegotiationRate(negotiationRateVM);
            }
            return Request.CreateResponse(HttpStatusCode.OK, result);
        }

        [HttpPost]
        [ActionName("AddUpdateVariationRemark")]
        [Route("api/Project/AddUpdateVariationRemark")]
        public HttpResponseMessage AddUpdateVariationRemark(TentativeVariationVM tentativeVariationVM)
        {
            int result = 0;
            //TentativeVariationVM tentativeVariationVM = new TentativeVariationVM();
            if (tentativeVariationVM != null)
            {
                result = _projectService.AddUpdateVariationRemark(tentativeVariationVM);
            }
            return Request.CreateResponse(HttpStatusCode.OK, result);
        }

        [HttpPost]
        [ActionName("AddUpdateNegotiationRemark")]
        [Route("api/Project/AddUpdateNegotiationRemark")]
        public HttpResponseMessage AddUpdateNegotiationRemark(NegotiationRateVM negotiationRateVM)
        {
            int result = 0;
            //TentativeVariationVM tentativeVariationVM = new TentativeVariationVM();
            if (negotiationRateVM != null)
            {
                result = _projectService.AddUpdateNegotiationRemark(negotiationRateVM);
            }
            return Request.CreateResponse(HttpStatusCode.OK, result);
        }

        [HttpPost]
        [ActionName("AddUpdateProjectRemark")]
        [Route("api/Project/AddUpdateProjectRemark")]
        public HttpResponseMessage AddUpdateProjectRemark(ProjectInfoVM projectInfoVM)
        {
            int result = 0;
            if (projectInfoVM != null)
            {
                result = _projectService.AddUpdateProjectRemark(projectInfoVM);
            }
            return Request.CreateResponse(HttpStatusCode.OK, result);
        }

        [HttpGet]
        [ActionName("GetProjectTypeByCategoryId1")]
        [Route("api/Project/GetProjectTypeByCategoryId1")]
        public List<SelectList> GetProjectTypeByCategoryId(int ProjectCategory)
        {
            //var workCircleMasterVM = new List<SelectList>();
            {
                return _projectService.GetProjectTypeByCategoryId(ProjectCategory);
            }
            //return Request.CreateResponse(HttpStatusCode.OK, workCircleMasterVM);
        }


        [HttpGet]
        [ActionName("GetProjectTypeByCategoryId")]
        [Route("api/Project/GetProjectTypeByCategoryId")]
        public List<SelectList> GetProjectTypeByCategoryId()
        {
            //var workCircleMasterVM = new List<SelectList>();
            {
                return _projectService.GetProjectTypeByCategoryId();
            }
            //return Request.CreateResponse(HttpStatusCode.OK, workCircleMasterVM);
        }

        [HttpGet]
        [ActionName("GetProjectAwardedThroughList")]
        [Route("api/Project/GetProjectAwardedThroughList")]
        public List<SelectList> GetProjectAwardedThroughList()
        {
            {
                return _projectService.GetProjectAwardedThroughList();
            }
        }


        [HttpGet]
        [ActionName("GetWorkCodeCategoryId")]
        [Route("api/Project/GetWorkCodeCategoryId")]
        public List<SelectList> GetWorkCodeCategoryId(int ProjectCategory, int WorkCircleId)
        {
            //var workCircleMasterVM = new List<SelectList>();
            {
                return _projectService.GetWorkCodeCategoryId(ProjectCategory, WorkCircleId);
            }
            //return Request.CreateResponse(HttpStatusCode.OK, workCircleMasterVM);
        }




        [HttpGet]
        [ActionName("GetVillSectorFlagForDropDown")]
        [Route("api/Project/GetVillSectorFlagForDropDown")]
        public List<SelectList> GetVillSectorFlagForDropDown(int ProjectCategory, int ProjectType = 0)
        {
            //var workCircleMasterVM = new List<SelectList>();
            {
                return _projectService.GetVillSectorFlagForDropDown(ProjectCategory, ProjectType);
            }
            //return Request.CreateResponse(HttpStatusCode.OK, workCircleMasterVM);
        }


        [HttpPost]
        [ActionName("GetAllSectorsFromWorkCircle")]
        [Route("api/Project/GetAllSectorsFromWorkCircle")]
        public HttpResponseMessage GetAllSectorsFromWorkCircle(VillageSector VillageSecotrVM)
        {
            var result = new List<int?>();
            var sectorVillageVM = new List<SelectList>();
            if (VillageSecotrVM.CategoryValue > 0 && VillageSecotrVM.VillSectorValue !=null)
            {
                result = _projectService.GetAllSectorsFromWorkCircle((int)VillageSecotrVM.VillSectorValue, (int)VillageSecotrVM.CategoryValue, (int)VillageSecotrVM.ProjectTypeValue, (int)VillageSecotrVM.ProjectID);
                if ((int)VillageSecotrVM.VillSectorValue == 0)
                {
                    sectorVillageVM = _generalService.GetAllSectors();
                    //sectorVillageVM = (from x in sectorVillageVM
                    //                   join y in result on x.Value equals y
                    //            select x).ToList();
                }
                else
                {
                    sectorVillageVM = _generalService.GetAllVillages();
                    //sectorVillageVM = (from x in sectorVillageVM
                    //                   join y in result on x.Value equals y
                    //                   select x).ToList();
                }

                return Request.CreateResponse(HttpStatusCode.OK, sectorVillageVM);
            }
            return Request.CreateResponse(HttpStatusCode.BadRequest, sectorVillageVM);
        }

        [HttpPost]
        [ActionName("GetWorkCircleByCategoryId")]
        [Route("api/Project/GetWorkCircleByCategoryId")]
        public List<SelectList> GetWorkCircleByCategoryId(VillageSector VillageSecotrVM)
        {
            int CategoryValue = (int)VillageSecotrVM.CategoryValue;
            int VillSectorValue = (int)VillageSecotrVM.VillSectorValue;
            int ProjectTypeValue = (int)VillageSecotrVM.ProjectTypeValue;
            string SectorVillage = VillageSecotrVM.SectorVillageCode;
            int CurrentUserId = (int)VillageSecotrVM.LoginId;
            {
                //int VillSectorValue, int ProjectCategory, int ProjectType, string SectorVillage
                return _projectService.GetWorkCircleByCategoryId(VillSectorValue ,CategoryValue, ProjectTypeValue, SectorVillage,CurrentUserId);
            }
        }

        #region before 15 Jan 2019
        [HttpGet]
        [ActionName("GetWorkCircleByCategoryId1")]
        [Route("api/Project/GetWorkCircleByCategoryId1")]
        public List<SelectList> GetWorkCircleByCategoryId1(int ProjectCategory)
        {
            //var workCircleMasterVM = new List<SelectList>();
            {
                return _projectService.GetWorkCircleByCategoryId(ProjectCategory);
            }
            //return Request.CreateResponse(HttpStatusCode.OK, workCircleMasterVM);
        }
        #endregion




        //[HttpGet]
        //[ActionName("ApproveRejectComments")]
        //[Route("api/Project/ApproveRejectComments")]
        //public List<ApprovedRejectCommentVM> ApproveRejectComments(int projectId, int TabMenuId=0)
        //{

        //    return _projectService.ApproveRejectComments(projectId, TabMenuId);
        //}

        [HttpGet]
        [ActionName("ApproveRejectComments")]
        [Route("api/Project/ApproveRejectComments")]
        public HttpResponseMessage ApproveRejectComments([System.Web.Http.ModelBinding.ModelBinder(typeof(WebApiDataSourceRequestModelBinder))]DataSourceRequest request, int projectId) // List
        {
            if (request != null)
            {
                var projectremarks = _projectService.ApproveRejectComments(request, projectId);
                return Request.CreateResponse(HttpStatusCode.OK, projectremarks);
            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.Unauthorized, string.Empty);
            }
        }

        [HttpGet]
        [ActionName("GetPMSCategory")]
        [Route("api/Project/GetPMSCategory")]
        public List<SelectList> GetPMSCategory() // List
        {
            var categories = _projectService.GetPMSCategory();
            return categories;
        }

        [HttpGet]
        [ActionName("ProjectDraftTypeName")]
        [Route("api/Project/ProjectDraftTypeName")]
        public string ProjectDraftTypeName(int ProjectID) // List
        {
            var categories = _projectService.ProjectDraftTypeName(ProjectID);
            return categories;
        }


        //skumar
        [HttpGet]
        [ActionName("GetInvoiceDataListAsDataSource")]
        [Route("api/Project/GetInvoiceDataListAsDataSource")]
        public HttpResponseMessage GetInvoiceDataListAsDataSource([System.Web.Http.ModelBinding.ModelBinder(typeof(WebApiDataSourceRequestModelBinder))]DataSourceRequest request, InvoiceViewModel invoice)
        {
            if (request != null)
            {
                DataSourceResult invoicelist = _projectService.GetInvoiceDataListAsDataSource(request,invoice);
                return Request.CreateResponse(HttpStatusCode.OK, invoicelist);
            }
            return Request.CreateResponse(HttpStatusCode.Unauthorized, string.Empty);
        }
    }
}