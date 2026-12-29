using Kendo.Mvc.UI;
using NST.Noida.ERP.PMS.Models.BusinessModels;
using NST.Noida.ERP.PMS.Models.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace NST.Noida.ERP.PMS.DataAccess.ProjectPaymentAccessors
{
    public interface IProjectPaymentAccessor
    {
        List<InvoiceDetailVM> GetAllPayments();
        List<InvoiceDetailVM> GetAllPayments(int projectId);

        InvoiceDetailVM GetPaymentByInvoiceNo(string invoiceId);

        bool UpdatePayment(InvoiceDetailVM invoiceDetailVM);

        bool AddPayment(List<InvoiceDetailVM> invoiceDetailVM);

        bool DeletePayment(List<InvoiceDetailVM> invoiceVM);
        DataSourceResult GetInvoiceDataListAsDataSource(DataSourceRequest request, InvoiceViewModel invoice);
        DataSourceResult GetWrockCircleDropDownListAsDataSource(DataSourceRequest request, DropDownViewModel ddvm);
        DataSourceResult GetProjectDropDownListAsDataSource(DataSourceRequest request, DropDownViewModel ddvm);
        DataSourceResult GetPartyDropDownListAsDataSource(DataSourceRequest request, DropDownViewModel ddvm);
        DataSourceResult GetWorkCodeDropDownListAsDataSource(DataSourceRequest request, DropDownViewModel ddvm);
        VendorViewModel GetPartyDetailById(VendorViewModel party);
        List<InvoiceChargeViewModel> GetInvoiceChargeDetail(InvoiceChargeViewModel invoice);
        List<DocumentViewModel> GetDocumentTypeList(DocumentViewModel model);
        List<InvoiceChargeViewModel> GeDeductionTypeList(InvoiceChargeViewModel invoice);

        InvoiceViewModel GetInvoiceDetailById(InvoiceViewModel invoice);
        DataSourceResult GetBookingInvoiceListAsDataSource(DataSourceRequest request, InvoiceViewModel invoice);
        DataSourceResult GetInvoiceItemListAsDataSource(DataSourceRequest request, InvoiceViewModel invoice);
        Boolean IsInvoiceNoExistsByVendorCode(InvoiceParameter invoiceParameter);

        InvoiceViewModel SaveInvoiceDetail(InvoiceViewModel invoice);
        InvoiceViewModel SubmitInvoiceDetail(InvoiceViewModel invoice);
        bool UploadBookingDocument(InvoiceViewModel invoiceViewModel, HttpPostedFileBase UploadInvoiceParentDoc);
        bool UploadInvoiceDocument(InvoiceViewModel invoice, HttpPostedFileBase UploadInvoiceDoc);
        List<DropDownViewModel> GetWorkCodeDropDownList();
        List<DropDownViewModel> GetWorkCircleDropDownList();
        List<DropDownViewModel> GetProjectDropDownList(int? circleCodeUID);
        List<DropDownViewModel> GetPartyDropDownList(int? projectId);
        bool CheckInvoiceExists(string invoiceNo);
        bool DeleteBookingInvoice(string invoiceNo, string bookingNo);
        InvoiceViewModel SaveBooking(InvoiceViewModel invoiceViewModel);
    }
}
