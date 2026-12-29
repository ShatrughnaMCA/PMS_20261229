using Kendo.Mvc.UI;
using Kendo.Mvc.Extensions;
using NST.Noida.ERP.PMS.BusinessLogics.ProjectPaymentServices;
using NST.Noida.ERP.PMS.Models.BusinessModels;
using NST.Noida.ERP.PMS.Models.Common;
using System.Collections.Generic;
using System.Configuration;
using System.Web;
using System.Web.Mvc;
using System.IO;

namespace NST.Noida.ERP.PMS.Web.Areas.Payment.Controllers
{
    [SessionCheckConfig]
    public class ManagePaymentController : Controller
    {
        private IPaymentService _paymentService = null;
        public ManagePaymentController()
        {
            _paymentService = new PaymentService();
        }

        public ActionResult SetPayments()
        {
            return View();
        }

        public ActionResult Index()
        {
            return View();
        }

        public ActionResult ManageInvoice()
        {
            ViewBag.ApiUrl = !string.IsNullOrEmpty(ConfigurationManager.AppSettings["ApiUrl"]) ? ConfigurationManager.AppSettings["ApiUrl"] : string.Empty;
            return View();
        }

        public ActionResult Invoice()
        {
            ViewBag.ApiUrl = !string.IsNullOrEmpty(ConfigurationManager.AppSettings["ApiUrl"]) ? ConfigurationManager.AppSettings["ApiUrl"] : string.Empty;
            return View();
        }

        public ActionResult BookInvoice()
        {
            ViewBag.ApiUrl = !string.IsNullOrEmpty(ConfigurationManager.AppSettings["ApiUrl"]) ? ConfigurationManager.AppSettings["ApiUrl"] : string.Empty;
            return View();
        }

        public ActionResult InvoiceEntry(int? id)
        {
            ViewBag.ApiUrl = !string.IsNullOrEmpty(ConfigurationManager.AppSettings["ApiUrl"]) ? ConfigurationManager.AppSettings["ApiUrl"] : string.Empty;
            id = id != null ? ViewBag.InvoiceBookingId = id : null;
            return View();
        }

        public ActionResult InvoiceDetail(int? id)
        {
            return View();
        }

        public ActionResult VendorInvoice()
        {
            return View();
        }

        public JsonResult GetInvoiceDataListAsDataSource([DataSourceRequest]DataSourceRequest request, InvoiceViewModel invoice)
        {
            DataSourceResult invoicelist = _paymentService.GetInvoiceDataListAsDataSource(request, invoice);
            return Json(invoicelist, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetWrockCircleDropDownListAsDataSource([DataSourceRequest]DataSourceRequest request, DropDownViewModel ddvm)
        {
            DataSourceResult wcirclelist = _paymentService.GetWrockCircleDropDownListAsDataSource(request, ddvm);
            return Json(wcirclelist, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetProjectDropDownListAsDataSource([DataSourceRequest]DataSourceRequest request, DropDownViewModel ddvm)
        {
            DataSourceResult projectlist = _paymentService.GetProjectDropDownListAsDataSource(request, ddvm);
            return Json(projectlist, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetPartyDropDownListAsDataSource([DataSourceRequest]DataSourceRequest request, DropDownViewModel ddvm)
        {
            DataSourceResult partylist = _paymentService.GetPartyDropDownListAsDataSource(request, ddvm);
            return Json(partylist, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetWorkCodeDropDownListAsDataSource([DataSourceRequest]DataSourceRequest request, DropDownViewModel ddvm)
        {
            DataSourceResult partylist = _paymentService.GetWorkCodeDropDownListAsDataSource(request, ddvm);
            return Json(partylist, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetPartyDetailById(VendorViewModel party)
        {
            if (party != null)
            {
                party = _paymentService.GetPartyDetailById(party);
                return Json(party, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return null;
            }
        }

        public JsonResult GetInvoiceChargeDetail(InvoiceChargeViewModel invoice)
        {
            List<InvoiceChargeViewModel> chargelist = _paymentService.GetInvoiceChargeDetail(invoice);
            return Json(chargelist, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GeDeductionTypeList(InvoiceChargeViewModel invoice)
        {
            List<InvoiceChargeViewModel> chargelist = _paymentService.GeDeductionTypeList(invoice);
            return Json(chargelist, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetInvoiceChargeListAsDataSource([DataSourceRequest]DataSourceRequest request, InvoiceChargeViewModel invoice)
        {
            List<InvoiceChargeViewModel> chargelist = _paymentService.GetInvoiceChargeDetail(invoice);
            return Json(chargelist.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }
        public JsonResult GeDeductionTypeListAsDataSource([DataSourceRequest]DataSourceRequest request, InvoiceChargeViewModel invoice)
        {
            List<InvoiceChargeViewModel> chargelist = _paymentService.GeDeductionTypeList(invoice);
            return Json(chargelist.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetDocumentTypeList(DocumentViewModel model)
        {
            List<DocumentViewModel> documentlist = _paymentService.GetDocumentTypeList(model);
            return Json(documentlist, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetDocumentListAsDataSource([DataSourceRequest]DataSourceRequest request, DocumentViewModel model)
        {
            var docs = _paymentService.GetDocumentTypeList(model);
            return Json(docs.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }

        public JsonResult IsDuplicateInvoiceNoByPartyId(InvoiceParameter invoiceParameter)
        {
            var result = _paymentService.IsInvoiceNoExistsByVendorCode(invoiceParameter);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetBookingInvoiceListAsDataSource([DataSourceRequest]DataSourceRequest request, InvoiceViewModel invoice)
        {
            DataSourceResult invoicelist = _paymentService.GetBookingInvoiceListAsDataSource(request, invoice);
            return Json(invoicelist, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetInvoiceItemListAsDataSource([DataSourceRequest]DataSourceRequest request, InvoiceViewModel invoice)
        {
            DataSourceResult invoicelist = _paymentService.GetInvoiceItemListAsDataSource(request, invoice);
            return Json(invoicelist, JsonRequestBehavior.AllowGet);
        }

        #region Book Invoice

        public JsonResult GetInvoiceDetailById(InvoiceViewModel invoice)
        {
            invoice = _paymentService.GetInvoiceDetailById(invoice);
            return Json(invoice, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveInvoiceDetail(InvoiceViewModel invoice)
        {
            invoice = _paymentService.SaveInvoiceDetail(invoice);
            return Json(invoice, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SubmitInvoiceDetail(InvoiceViewModel invoice)
        {
            invoice = _paymentService.SubmitInvoiceDetail(invoice);
            return Json(invoice, JsonRequestBehavior.AllowGet);
        }

        public JsonResult UploadBookingDocument(InvoiceViewModel invoiceViewModel, IEnumerable<HttpPostedFileBase> UploadInvoiceParentDoc)
        {
            var files = Request.Files;
            if (invoiceViewModel.BookingNo == null)
            {
                return Json("Booking no not generated.", JsonRequestBehavior.AllowGet);
            }

            var bookingNo = invoiceViewModel.BookingNo.Replace("/", "-");
            var projectId = invoiceViewModel.ProjectId;
            var result = false;

            for (int i = 0; i < files.Count; i++)
            {
                var typeId = i + 1;
                HttpPostedFileBase file = files[i];
                if (file.FileName != "")
                {
                    invoiceViewModel.InvoiceId = typeId;
                    result = _paymentService.UploadBookingDocument(invoiceViewModel, file);
                }
            }

            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult UploadInvoiceDocument(InvoiceViewModel invoiceViewModel, HttpPostedFileBase UploadInvoiceDoc)
        {
            var result = _paymentService.UploadInvoiceDocument(invoiceViewModel, UploadInvoiceDoc);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetWorkCodeDropDownList()
        {
            var result = _paymentService.GetWorkCodeDropDownList();
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetWorkCircleDropDownList()
        {
            var result = _paymentService.GetWorkCircleDropDownList();
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetProjectDropDownList(int? circleCodeUID)
        {
            var result = _paymentService.GetProjectDropDownList(circleCodeUID);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetPartyDropDownList(int? projectId)
        {
            var result = _paymentService.GetPartyDropDownList(projectId);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult CheckInvoiceExists(string invoiceNo)
        {
            var result = _paymentService.CheckInvoiceExists(invoiceNo);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult DeleteBookingInvoice(string invoiceNo, string bookingNo)
        {
            var result = _paymentService.DeleteBookingInvoice(invoiceNo, bookingNo);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveBooking(InvoiceViewModel invoice)
        {
            var result = _paymentService.SaveBooking(invoice);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        #endregion

    }
}