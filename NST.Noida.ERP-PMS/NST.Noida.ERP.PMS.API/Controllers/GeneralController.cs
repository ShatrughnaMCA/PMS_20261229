using Kendo.Mvc.UI;
using NST.Noida.ERP.PMS.BusinessLogics.GeneralServices;
using NST.Noida.ERP.PMS.Models.BusinessModels;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using NST.Noida.ERP.PMS.Models.Common;
using System.Configuration;
using System.IO;
using System.Web;
using System.Threading.Tasks;
using System;
using System.Linq;
using NST.Noida.ERP.PMS.Models;
using NST.Noida.ERP.PMS.Models.AdminModel;
using NST.Noida.ERP.PMS.API.Filter;
using log4net;
using Kendo.Mvc.Extensions;

namespace NST.Noida.ERP.PMS.API.Controllers
{
    [CustomExceptionFilter]
    public class GeneralController : ApiController
    {
        //Log
        private static readonly ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private string apiUrl = !string.IsNullOrEmpty(ConfigurationManager.AppSettings["ApiUrlLMS"]) ? ConfigurationManager.AppSettings["ApiUrlLMS"] : string.Empty;

        IGeneralService _generalService = null;
        public GeneralController(IGeneralService generalService)
        {
            this._generalService = generalService;
        }

        #region Department Methods

        [HttpGet]
        [ActionName("GetAllDeparments")]
        [Route("api/General/GetAllDeparments")]
        public HttpResponseMessage GetAllDeparments()
        {
            var department = new List<DepartmentVM>();
            {
                department = _generalService.GetAllDepartments();
            }
            return Request.CreateResponse(HttpStatusCode.OK, department);
        }

        #endregion

        #region Master Data Config Methods

        #region Kendo Methods Using DataSourceResult

        [HttpGet]
        [ActionName("GetMasterDataTypeNameList")]
        [Route("api/General/GetMasterDataTypeNameList")]
        public DataSourceResult GetMasterDataTypeNameList([System.Web.Http.ModelBinding.ModelBinder(typeof(WebApiDataSourceRequestModelBinder))]DataSourceRequest request)
        {
            return _generalService.GetMasterDataTypeNameList(request);
        }

        [HttpGet]
        [ActionName("GetAllConfigValuesByTypeName")]
        [Route("api/General/GetAllConfigValuesByTypeName")]
        public HttpResponseMessage GetAllConfigValuesByTypeName([System.Web.Http.ModelBinding.ModelBinder(typeof(WebApiDataSourceRequestModelBinder))]DataSourceRequest request, string masterDataType)
        {
            if (!string.IsNullOrEmpty(masterDataType))
            {
                return Request.CreateResponse(HttpStatusCode.OK, _generalService.GetAllConfigValuesByTypeName(request, masterDataType));
            }
            return Request.CreateResponse(HttpStatusCode.NotFound, string.Empty);
        }

        #endregion

        [HttpGet]
        [ActionName("GetConfigValuesListByTypeName")]
        [Route("api/General/GetConfigValuesListByTypeName")]
        public List<SelectList> GetConfigValuesListByTypeName(string masterDataType)
        {
            if (!string.IsNullOrEmpty(masterDataType))
            {
                return _generalService.GetConfigValuesListByTypeName(masterDataType);
            }
            return null;
        }

        [HttpPost]
        [ActionName("AddNewConfigValue")]
        [Route("api/General/AddNewConfigValue")]
        public HttpResponseMessage AddNewConfigValue(MasterDataConfigVM masterData)
        {
            return Request.CreateResponse(HttpStatusCode.OK, _generalService.AddNewConfigValue(masterData));
        }

        [HttpPut]
        [ActionName("UpdateConfigValue")]
        [Route("api/General/UpdateConfigValue")]
        public HttpResponseMessage UpdateConfigValue(MasterDataConfigVM masterData)
        {
            return Request.CreateResponse(HttpStatusCode.OK, _generalService.UpdateConfigValue(masterData));
        }

        [HttpPost]
        [ActionName("DeleteConfigValue")]
        [Route("api/General/DeleteConfigValue")]
        public HttpResponseMessage DeleteConfigValue(MasterDataConfigVM masterData)
        {
            return Request.CreateResponse(HttpStatusCode.OK, _generalService.DeleteConfigValue(masterData));
        }

        #endregion

        #region Status Methods

        [HttpGet]
        [ActionName("GetStatusList")]
        [Route("api/General/GetStatusList")]
        public List<SelectList> GetStatusList()
        {
            var statusList = _generalService.GetAllStatus();
            return statusList;
        }

        #endregion

        #region Contractor Methods

        [HttpGet]
        [ActionName("GetPartyData")]
        [Route("api/General/GetPartyData")]
        public DataSourceResult GetPartyData([System.Web.Http.ModelBinding.ModelBinder(typeof(WebApiDataSourceRequestModelBinder))]DataSourceRequest request)
        {
            return _generalService.GetPartyData(request);
        }

        [HttpGet]
        [ActionName("GetPartyDropDown")]
        [Route("api/General/GetPartyDropDown")]
        public PartyMasterVM GetPartyDropDown()
        {
            var data = _generalService.GetPartyDropDown();
            return data;
        }

        [HttpGet]
        [ActionName("GetAccountCategoryDropDown")]
        [Route("api/General/GetAccountCategoryDropDown")]
        public List<COACategoryMasterVM> GetAccountCategoryDropDown()
        {
            var data = _generalService.GetAccountCategoryDropDown();
            return data;
        }

        [HttpGet]
        [ActionName("GetAllHeadDropDown")]
        [Route("api/General/GetAllHeadDropDown")]
        public List<COALedgerDetailVM> GetAllHeadDropDown(int? accountCategoryId)
        {
            var result = _generalService.GetAllHeadDropDown(accountCategoryId);
            return result;
        }

        [HttpGet]
        [ActionName("GetPrimaryDropDown")]
        [Route("api/General/GetPrimaryDropDown")]
        public List<COALedgerDetailVM> GetPrimaryDropDown(int? accountHeadId)
        {
            var result = _generalService.GetPrimaryDropDown(accountHeadId);
            return result;
        }

        [HttpGet]
        [ActionName("GetPartyById")]
        [Route("api/General/GetPartyById")]
        public PartyMasterVM GetPartyById(int id)
        {
            var data = new PartyMasterVM();
            if (id > 0)
            {
                data = _generalService.GetPartyById(id);
            }
            return data;
        }

        [HttpPost]
        [ActionName("SaveParty")]
        [Route("api/General/SaveParty")]
        public PartyMasterVM SaveParty(PartyMasterVM partyVM)
        {
            var data = _generalService.SaveParty(partyVM);
            return data;
        }

        [HttpGet]
        [Route("api/General/GetContractors")]
        public List<PartyMasterVM> GetContractors()
        {
            var contractors = _generalService.GetAllContractors();
            return contractors;
        }

        [HttpGet]
        [Route("api/General/GetContractorList")]
        public List<PartyMasterVM> GetContractorList()
        {
            var contractors = _generalService.GetContractorList();
            return contractors;
        }
        [HttpGet]
        [ActionName("GetContractorDetailsById")]
        [Route("api/General/GetContractorDetailsById")]
        public PartyMasterVM GetContractorDetailsById(int? con_Id)
        {
            PartyMasterVM contractorVM = new PartyMasterVM();
            contractorVM = _generalService.GetContractorDetailsById(con_Id);
            return contractorVM;
        }
        
        [HttpPost]
        [ActionName("SaveContractor")]
        [Route("api/General/SaveContractor")]
        public bool SaveContractor(ContractorVM contractor)
        {
            var isSaved = _generalService.SaveContractor(contractor);
            return isSaved;
        }

        [HttpGet]
        [ActionName("GetContractorById")]
        [Route("api/General/GetContractorById")]
        public ContractorVM GetContractorById(int con_Id)
        {
            ContractorVM contractorVM = new ContractorVM();
            contractorVM = _generalService.GetContractorById(con_Id);
            return contractorVM;
        }

        [HttpGet]
        [ActionName("RemoveContractorById")]
        [Route("api/General/RemoveContractorById")]
        public bool RemoveContractorById(int con_Id)
        {
            var isDeleted = _generalService.DeleteContractorById(con_Id);
            return isDeleted;
        }

        #endregion

        #region Dashboard Charts

        [HttpGet]
        [Route("api/General/GetDashboardCharts")]
        public List<DashBoardChartsVM> GetDashboardCharts(int financialYear)
        {
            //CurrentUserDetail DetailsUser = new CurrentUserDetail();
            //DetailsUser= Session["CurrentUserDetail"];
            var dashCharts = new DashBoardChartsVM();
            dashCharts.FinancialYear = financialYear;
            var dashBoardChartsData = _generalService.GetDashboardCharts(dashCharts);
            return dashBoardChartsData;
        }

        [HttpGet]
        [ActionName("GetPIMSUsers")]
        [Route("api/General/GetPIMSUsers")]
        public HttpResponseMessage GetPIMSUsers()
        {
            var pimsUsers = _generalService.GetPIMSUsers();
            return Request.CreateResponse(HttpStatusCode.OK, pimsUsers);
        }

        [HttpGet]
        [ActionName("GetApproversListByApplicationId")]
        [Route("api/General/GetApproversListByApplicationId")]
        public HttpResponseMessage GetApproversListByApplicationId(int logedInUserId, int applicationId)
        {
            var getUsers = _generalService.GetApproversListByApplicationId(logedInUserId, applicationId);
            return Request.CreateResponse(HttpStatusCode.OK, getUsers);
        }
        #endregion

        [HttpGet]
        [ActionName("GetStateList")]
        [Route("api/General/GetStateList")]
        public HttpResponseMessage GetStateList()
        {
            var stateMasterVM = new List<StateMasterVM>();
            {
                stateMasterVM = _generalService.GetStateList();
            }
            return Request.CreateResponse(HttpStatusCode.OK, stateMasterVM);
        }

        [HttpGet]
        [ActionName("GetAllSectors")]
        [Route("api/General/GetAllSectors")]
        public HttpResponseMessage GetAllSectors()
        {
            var sectorVM = _generalService.GetAllSectors();

            return Request.CreateResponse(HttpStatusCode.OK, sectorVM);
        }

        [HttpGet]
        [ActionName("GetAllSectorsByIds")]
        [Route("api/General/GetAllSectorsByIds")]
        public HttpResponseMessage GetAllSectorsByIds(string SectorIDs)
        {
            var _sectorLst = new List<int?>();
            var lstQuery = SectorIDs.Split(',');
            foreach (var x in lstQuery)
            {
                _sectorLst.Add(Convert.ToInt32(x));
            }
            var sectorVM = _generalService.GetAllSectors();
            sectorVM = (from x in sectorVM
                        join y in _sectorLst on x.Value equals y
                        select x).ToList();

            return Request.CreateResponse(HttpStatusCode.OK, sectorVM);
        }
        [HttpGet]
        [ActionName("GetAllVillages")]
        [Route("api/General/GetAllVillages")]
        public System.Net.Http.HttpResponseMessage GetAllVillages()
        {
            var sectors = _generalService.GetAllVillages();
            return Request.CreateResponse(HttpStatusCode.OK, sectors);
        }

        //[HttpGet]
        //[ActionName("GetAllVillages")]
        //[Route("api/General/GetAllVillages")]
        //public HttpResponseMessage GetAllVillages()
        //{
        //    var villageVM = _generalService.GetAllVillages(apiUrl);
        //    return Request.CreateResponse(HttpStatusCode.OK, villageVM);
        //}

        [HttpGet]
        [ActionName("GetProjectYears")]
        [Route("api/General/GetProjectYears")]
        public HttpResponseMessage GetProjectYears()
        {
            var selectList = new List<SelectList>();
            {
                selectList = _generalService.GetProjectYears();
            }
            return Request.CreateResponse(HttpStatusCode.OK, selectList);
        }
        [HttpPost]
        [ActionName("UploadDataFilesMobile")]
        [Route("api/General/UploadDataFilesMobile")]
        public HttpResponseMessage UploadDataFilesMobile()
        {
            string logMsgs = string.Format("Enters at " + DateTime.Now);
            log.Error(logMsgs);
            string documentPath = string.Empty;
            int CountFile = 0;
            bool returnMessage = false;
            try
            {
                System.Web.HttpFileCollection files = System.Web.HttpContext.Current.Request.Files;
                string parentId = HttpContext.Current.Request.Params["parentId"];
                string folderName = HttpContext.Current.Request.Params["folderName"];

                string savePath = HttpContext.Current.Server.MapPath("~") + ConfigurationManager.AppSettings["UploadedProjectFilesPathMobile"] + folderName + "/" + parentId;
                //string savePath = "C:\\Users\\niharika.sahoo\\Desktop\\PIMS_FMS CHALLAN INTEGRATION\\PMSTest";

                for (int i = 0; i < files.Count; i++)
                {
                    HttpPostedFile file = files[i];
                    if (file.FileName != "")
                    {
                        if (!Directory.Exists(savePath))
                        {
                            Directory.CreateDirectory(savePath);
                        }
                        string extension = Path.GetExtension(file.FileName);
                        var fileSavePath = (savePath + "/" + file.FileName);
                        file.SaveAs(fileSavePath);
                        CountFile = CountFile + 1;
                    }
                    var fileSize = file.ContentLength / 1024;
                    log.Error("file-" + CountFile + " as " + file.FileName + " of size: " + fileSize + " save at " + DateTime.Now + " in " + savePath);
                    //WriteToFile("file-" + CountFile + " as " + file.FileName +" of size: "+ fileSize + " save at " + DateTime.Now + " in " + savePath);
                }
                if (CountFile > 0)
                {
                    returnMessage = true;
                }
                else
                {
                    returnMessage = false;
                }
            }
            catch(Exception ex)
            {
                log.Error("catch- " + ex.Message.ToString() + " at " + DateTime.Now);
                //WriteToFile("catch- " +ex.Message.ToString() + " at "+DateTime.Now);
            }
            //log.Error("****************************************************" + Environment.NewLine);
            //WriteToFile("****************************************************"+ Environment.NewLine);
            return Request.CreateResponse(HttpStatusCode.OK, returnMessage);
        }
        #region
        [HttpGet]
        [ActionName("ProjectCategoryGraph")]
        [Route("api/General/ProjectCategoryGraph")]
        public System.Net.Http.HttpResponseMessage ProjectMainGraph(int reportTypeId)
        {
            ProjectReportParameterVM projectReportParameterVM = new ProjectReportParameterVM();
            projectReportParameterVM.ReportTypeId = reportTypeId;
            // System.DateTime.Now.AddDays(-365), System.DateTime.Now
            if (projectReportParameterVM.FromDate == Convert.ToDateTime("1/1/0001 12:00:00 AM"))
            {
                projectReportParameterVM.FromDate = System.DateTime.Now.AddDays(-360);
            }
            if (projectReportParameterVM.ToDate == Convert.ToDateTime("1/1/0001 12:00:00 AM"))
            {
                projectReportParameterVM.ToDate = System.DateTime.Now;
            }

            var projectMainGraph = _generalService.ProjectReports(projectReportParameterVM);
            return Request.CreateResponse(HttpStatusCode.OK, projectMainGraph);
        }

        


        [HttpGet]
        [ActionName("ProjectCategorybyInspectonDays")]
        [Route("api/General/ProjectCategorybyInspectonDays")]
        public System.Net.Http.HttpResponseMessage ProjectCategorybyInspectonDays(int reportTypeId, int range)
        {
            ProjectReportParameterVM projectReportParameterVM = new ProjectReportParameterVM();
            projectReportParameterVM.ReportTypeId = reportTypeId;
            projectReportParameterVM.LastInspectionDays = range;
            // System.DateTime.Now.AddDays(-365), System.DateTime.Now
            if (projectReportParameterVM.FromDate == Convert.ToDateTime("1/1/0001 12:00:00 AM"))
            {
                projectReportParameterVM.FromDate = System.DateTime.Now.AddDays(-360);
            }
            if (projectReportParameterVM.ToDate == Convert.ToDateTime("1/1/0001 12:00:00 AM"))
            {
                projectReportParameterVM.ToDate = System.DateTime.Now;
            }

            var projectMainGraph = _generalService.ProjectReports(projectReportParameterVM);
            return Request.CreateResponse(HttpStatusCode.OK, projectMainGraph);
        }

        [HttpGet]
        [ActionName("ProjectWorkCircleGraphByCategoryId")]
        [Route("api/General/ProjectWorkCircleGraphByCategoryId")]
        public System.Net.Http.HttpResponseMessage ProjectDrilDownGraph(int categoryId)
        {
            ProjectReportParameterVM projectReportParameterVM = new ProjectReportParameterVM();
            projectReportParameterVM.CategoryId = categoryId;
            var projectWorkCircleGraph = _generalService.ProjectReportsByCategory(projectReportParameterVM);
            return Request.CreateResponse(HttpStatusCode.OK, projectWorkCircleGraph);
        }
        [HttpGet]
        [ActionName("ProjectDetailsByWorkCircleId")]
        [Route("api/General/ProjectDetailsByWorkCircleId")]
        public System.Net.Http.HttpResponseMessage ProjectDetailsByWorkCircleId(int workCircleId,int locationId)
        {
            ProjectReportParameterVM projectReportParameterVM = new ProjectReportParameterVM();
            projectReportParameterVM.WorkCircleId = workCircleId;
            projectReportParameterVM.LocationId = locationId;


             var projectWorkCircleGraph = _generalService.ProjectDetailsByWorkCircles(projectReportParameterVM);
            return Request.CreateResponse(HttpStatusCode.OK, projectWorkCircleGraph);
        }
        [HttpGet]
        [ActionName("GetLocations")]
        [Route("api/General/GetLocations")]
        public System.Net.Http.HttpResponseMessage GetLocations(int reportTypeId)
        {
            ProjectReportParameterVM projectReportParameterVM = new ProjectReportParameterVM();
            projectReportParameterVM.ReportTypeId = reportTypeId;
            var projectWorkCircleGraph = _generalService.ProjectReportsLocations(projectReportParameterVM);
            return Request.CreateResponse(HttpStatusCode.OK, projectWorkCircleGraph);
        }
        [HttpGet]
        [ActionName("ProjectCategoryGraphByLocationId")]
        [Route("api/General/ProjectCategoryGraphByLocationId")]
        public System.Net.Http.HttpResponseMessage ProjectMainGraphByLocationId(int reportTypeId, int LocationId)
        {
            ProjectReportParameterVM projectReportParameterVM = new ProjectReportParameterVM();
            projectReportParameterVM.ReportTypeId = 1;
            projectReportParameterVM.DepartmentId = LocationId;
            // System.DateTime.Now.AddDays(-365), System.DateTime.Now
            if (projectReportParameterVM.FromDate == Convert.ToDateTime("1/1/0001 12:00:00 AM"))
            {
                projectReportParameterVM.FromDate = System.DateTime.Now.AddDays(-360);
            }
            if (projectReportParameterVM.ToDate == Convert.ToDateTime("1/1/0001 12:00:00 AM"))
            {
                projectReportParameterVM.ToDate = System.DateTime.Now;
            }

            var projectMainGraph = _generalService.ProjectReports(projectReportParameterVM);
            return Request.CreateResponse(HttpStatusCode.OK, projectMainGraph);
        }

        #endregion
        #region Log 
        private void WriteToFile(string Message)
        {
            string path = AppDomain.CurrentDomain.BaseDirectory + "\\Logs";
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            //string savePath = "C:\\Users\\niharika.sahoo\\Desktop\\PIMS_FMS CHALLAN INTEGRATION\\PMSTest";
            string filepath = AppDomain.CurrentDomain.BaseDirectory + "\\Logs\\ServiceLog_" + DateTime.Now.Date.ToShortDateString().Replace('/', '_') + ".txt";//AppDomain.CurrentDomain.BaseDirectory +
            if (!File.Exists(filepath))
            {
                // Create a file to write to.   
                using (StreamWriter sw = File.CreateText(filepath))
                {
                    sw.WriteLine(Message);
                }
            }
            else
            {
                using (StreamWriter sw = File.AppendText(filepath))
                {
                    sw.WriteLine(Message);
                }
            }
        }
        #endregion




        [HttpGet]
        [ActionName("ProjectCategoryGraphII")]
        [Route("api/General/ProjectCategoryGraphII")]
        public HttpResponseMessage ProjectMainGraphII([System.Web.Http.ModelBinding.ModelBinder(typeof(WebApiDataSourceRequestModelBinder))]DataSourceRequest request, int reportTypeId)
        {
            if (request != null)
            {
                ProjectReportParameterVM projectReportParameterVM = new ProjectReportParameterVM();
                projectReportParameterVM.ReportTypeId = reportTypeId;

                // System.DateTime.Now.AddDays(-365), System.DateTime.Now
                if (projectReportParameterVM.FromDate == Convert.ToDateTime("1/1/0001 12:00:00 AM"))
                {
                    projectReportParameterVM.FromDate = System.DateTime.Now.AddDays(-360);
                }
                if (projectReportParameterVM.ToDate == Convert.ToDateTime("1/1/0001 12:00:00 AM"))
                {
                    projectReportParameterVM.ToDate = System.DateTime.Now;
                }

                var projectMainGraph = _generalService.GetProjectReportsForWebApplication(projectReportParameterVM);
                return Request.CreateResponse(HttpStatusCode.OK, projectMainGraph.ToDataSourceResult(request));
            }
            return Request.CreateResponse(HttpStatusCode.Unauthorized, string.Empty);
        }

        [HttpGet]
        [ActionName("ProjectReportByWorkCircleAndCategoryId")]
        [Route("api/General/ProjectReportByWorkCircleAndCategoryId")]
        public System.Net.Http.HttpResponseMessage ProjectReportByWorkCircleAndCategoryId([System.Web.Http.ModelBinding.ModelBinder(typeof(WebApiDataSourceRequestModelBinder))]DataSourceRequest request, int categoryId)
        {
            ProjectReportParameterVM projectReportParameterVM = new ProjectReportParameterVM();
            projectReportParameterVM.CategoryId = categoryId;
            projectReportParameterVM.ReportTypeId = 1;
            var projectWorkCircleGraph = _generalService.ProjectReportsByCategoryForWebApplication(projectReportParameterVM);
            return Request.CreateResponse(HttpStatusCode.OK, projectWorkCircleGraph.ToDataSourceResult(request));
        }

    }
}
