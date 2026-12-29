using NST.Noida.ERP.PMS.BusinessLogics.ProjectPaymentServices;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using NST.Noida.ERP.PMS.Models.BusinessModels;
using System.Web.Http;
using Kendo.Mvc.UI;
using Kendo.Mvc.Extensions;
using NST.Noida.ERP.PMS.Models.Common;

namespace NST.Noida.ERP.PMS.API.Controllers
{
    public class ProjectPaymentController : ApiController
    {
        IPaymentService _paymentService = null;
        public ProjectPaymentController(IPaymentService paymentService)
        {
            this._paymentService = paymentService;
        }

        [HttpGet]
        [ActionName("GetProjectPaymentsByProjectId")]
        [Route("api/ProjectPayment/GetProjectPaymentsByProjectId")]
        public HttpResponseMessage GetProjectPaymentsByProjectId(int projectId)
        {
            var projectPayments = new List<InvoiceDetailVM>();
            if (projectId > 0)
            {
                projectPayments = _paymentService.GetAllPayments(projectId);
            }
            return Request.CreateResponse(HttpStatusCode.OK, projectPayments);
        }

        [HttpPost]
        [ActionName("SavePayment")]
        [Route("api/ProjectPayment/SavePayment")]
        public HttpResponseMessage SavePayment(List<InvoiceDetailVM> payment)
        {
            var result = false;
            if (payment != null)
            {
                result = _paymentService.SavePayment(payment);
            }
            return Request.CreateResponse(HttpStatusCode.OK, result);
        }

        [HttpGet]
        [ActionName("GetPaymentByInvoiceNo")]
        [Route("api/ProjectPayment/GetPaymentByInvoiceNo")]
        public InvoiceDetailVM GetPaymentByInvoiceNo(string invoiceNo)
        {
            var invoiceVM = new InvoiceDetailVM();
            invoiceVM = _paymentService.GetPaymentByInvoiceNo(invoiceNo);
            return invoiceVM;
        }

        [HttpPost]
        [ActionName("GetPaymentReportData")]
        [Route("api/ProjectPayment/GetPaymentReportData")]
        public HttpResponseMessage GetPaymentReportData(PaymentReportModel PaymentReport)
        {
            var paymentReportData = new List<InvoiceDetailVM>();
            paymentReportData = _paymentService.GetAllPayments(PaymentReport);
            return Request.CreateResponse(HttpStatusCode.OK, paymentReportData);
           
        }


        [HttpGet]
        [ActionName("GetInvoiceDataListAsDataSource")]
        [Route("api/ProjectPayment/GetInvoiceDataListAsDataSource")]
        public HttpResponseMessage GetInvoiceDataListAsDataSource([System.Web.Http.ModelBinding.ModelBinder(typeof(WebApiDataSourceRequestModelBinder))]DataSourceRequest request, InvoiceViewModel invoice)
        {
            if (request != null)
            {
                DataSourceResult invoicelist = _paymentService.GetInvoiceDataListAsDataSource(request, invoice);
                return Request.CreateResponse(HttpStatusCode.OK, invoicelist);
            }
            return Request.CreateResponse(HttpStatusCode.Unauthorized, string.Empty);
        }

        [HttpGet]
        [ActionName("GetWrockCircleDropDownListAsDataSource")]
        [Route("api/ProjectPayment/GetWrockCircleDropDownListAsDataSource")]
        public HttpResponseMessage GetWrockCircleDropDownListAsDataSource([System.Web.Http.ModelBinding.ModelBinder(typeof(WebApiDataSourceRequestModelBinder))]DataSourceRequest request, DropDownViewModel ddvm)
        {
            if (request != null)
            {
                //DropDownViewModel ddvm = new DropDownViewModel();
                //ddvm.RefId = RefId;
                DataSourceResult invoicelist = _paymentService.GetWrockCircleDropDownListAsDataSource(request, ddvm);
                return Request.CreateResponse(HttpStatusCode.OK, invoicelist);
            }
            return Request.CreateResponse(HttpStatusCode.Unauthorized, string.Empty);
        }

        [HttpGet]
        [ActionName("GetProjectDropDownListAsDataSource")]
        [Route("api/ProjectPayment/GetProjectDropDownListAsDataSource")]
        public HttpResponseMessage GetProjectDropDownListAsDataSource([System.Web.Http.ModelBinding.ModelBinder(typeof(WebApiDataSourceRequestModelBinder))]DataSourceRequest request, DropDownViewModel ddvm)
        {
            if (request != null)
            {
                //DropDownViewModel ddvm = new DropDownViewModel();
                //ddvm.RefId = RefId;
                DataSourceResult invoicelist = _paymentService.GetProjectDropDownListAsDataSource(request, ddvm);
                return Request.CreateResponse(HttpStatusCode.OK, invoicelist);
            }
            return Request.CreateResponse(HttpStatusCode.Unauthorized, string.Empty);
        }

        [HttpGet]
        [ActionName("GetPartyDropDownListAsDataSource")]
        [Route("api/ProjectPayment/GetPartyDropDownListAsDataSource")]
        public HttpResponseMessage GetPartyDropDownListAsDataSource([System.Web.Http.ModelBinding.ModelBinder(typeof(WebApiDataSourceRequestModelBinder))]DataSourceRequest request, DropDownViewModel ddvm)
        {
            if (request != null)
            {
                DataSourceResult invoicelist = _paymentService.GetPartyDropDownListAsDataSource(request, ddvm);
                return Request.CreateResponse(HttpStatusCode.OK, invoicelist);
            }
            return Request.CreateResponse(HttpStatusCode.Unauthorized, string.Empty);
        }

        [HttpGet]
        [ActionName("GetPartyDetailById")]
        [Route("api/ProjectPayment/GetPartyDetailById")]
        public VendorViewModel GetPartyDetailById(VendorViewModel party)
        {
            if(party != null)
            {
                party = _paymentService.GetPartyDetailById(party);
                return party;
            }
            else
            {
                return null;
            }
        }

        [HttpGet]
        [ActionName("GetInvoiceChargeDetail")]
        [Route("api/ProjectPayment/GetInvoiceChargeDetail")]
        public List<InvoiceChargeViewModel> GetInvoiceChargeDetail(InvoiceChargeViewModel invoice)
        {
            //InvoiceChargeViewModel invoice = new InvoiceChargeViewModel();
            //invoice.IsAdd = IsAdd;
            List<InvoiceChargeViewModel> chargelist = _paymentService.GetInvoiceChargeDetail(invoice);
            return chargelist;
        }

        [HttpGet]
        [ActionName("GeDeductionTypeList")]
        [Route("api/ProjectPayment/GeDeductionTypeList")]
        public List<InvoiceChargeViewModel> GeDeductionTypeList(InvoiceChargeViewModel invoice)
        {
            //InvoiceChargeViewModel invoice = new InvoiceChargeViewModel();
            //invoice.IsAdd = IsAdd;
            List<InvoiceChargeViewModel> chargelist = _paymentService.GeDeductionTypeList(invoice);
            return chargelist;
        }

        [HttpGet]
        [ActionName("GetDocumentTypeList")]
        [Route("api/ProjectPayment/GetDocumentTypeList")]
        public List<DocumentViewModel> GetDocumentTypeList(DocumentViewModel model)
        {
            List<DocumentViewModel> documentlist = _paymentService.GetDocumentTypeList(model);
            return documentlist;
        }
    }
}