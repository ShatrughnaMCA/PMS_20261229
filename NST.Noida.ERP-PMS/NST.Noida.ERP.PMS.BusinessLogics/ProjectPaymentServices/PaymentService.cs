using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NST.Noida.ERP.PMS.Common.Constants;
using NST.Noida.ERP.PMS.DataAccess.GeneralAccessors;
using NST.Noida.ERP.PMS.DataAccess.ProjectPaymentAccessors;
using NST.Noida.ERP.PMS.DataAccess.ProjectAccessors;
using NST.Noida.ERP.PMS.Models.BusinessModels;
using Kendo.Mvc.UI;
using NST.Noida.ERP.PMS.Models.Common;
using System.Web;

namespace NST.Noida.ERP.PMS.BusinessLogics.ProjectPaymentServices
{
    public class PaymentService : IPaymentService
    {
        IProjectPaymentAccessor paymentAccessor = null;
        IProjectAccessor projectAccessor = null;


        IGeneralAccessor generalAccessor = null;
        public PaymentService()
        {
            paymentAccessor = new ProjectPaymentAccessor();
            generalAccessor = new GeneralAccessor();
            projectAccessor = new ProjectAccessors();
        }

        public List<InvoiceDetailVM> GetAllPayments(PaymentReportModel PaymentReport)
        {
            var payments = new List<InvoiceDetailVM>();
            var inprocessName = generalAccessor.GetConfigValuesListByTypeName(PMSConstant.CONFIG_INVOICE_STATUS);

            payments = paymentAccessor.GetAllPayments();
            var project = projectAccessor.GetAllProjects();

            payments = (from projects in project
                        join invoiceDetail in payments on projects.pro_ProjectId equals invoiceDetail.inv_pro_ProjectId
                        where projects.pro_StartDate >= PaymentReport.StartDate && projects.pro_StartDate <= PaymentReport.EndDate
                        select new InvoiceDetailVM
                        {
                            project = projects.pro_Name,
                            inv_Id = invoiceDetail.inv_Id,
                            inv_pro_ProjectId = invoiceDetail.inv_pro_ProjectId,
                            inv_InvoiceNo = invoiceDetail.inv_InvoiceNo,
                            inv_InvoiceDate = invoiceDetail.inv_InvoiceDate,
                            inv_InvoiceAmount = invoiceDetail.inv_InvoiceAmount,
                            inv_CGST = invoiceDetail.inv_CGST,
                            inv_SGST = invoiceDetail.inv_SGST,
                            inv_IGST = invoiceDetail.inv_IGST,
                            inv_TotalAmount = invoiceDetail.inv_TotalAmount,
                            inv_AmountPaid = invoiceDetail.inv_AmountPaid,
                            inv_InvoicePath = invoiceDetail.inv_InvoicePath,
                            inv_AmountPaidDate = invoiceDetail.inv_AmountPaidDate,
                            inv_Process = invoiceDetail.inv_Process,
                            inv_SystemCreatedDate = invoiceDetail.inv_SystemCreatedDate,
                            inv_LastModifiedDate = invoiceDetail.inv_LastModifiedDate,
                            inv_AddedBy = invoiceDetail.inv_AddedBy,
                            inv_UpdatedBy = invoiceDetail.inv_UpdatedBy,
                            inv_IsActive = invoiceDetail.inv_IsActive,
                            PaymentProcessStatus = invoiceDetail.inv_Process == PMSConstant.INVOICE_PAID ? "Paid" : "Unpaid",

                            inv_Process_Name = invoiceDetail.inv_Process != null ? (inprocessName.Where(m => m.config_Id == invoiceDetail.inv_Process).FirstOrDefault() != null ? inprocessName.Where(m => m.config_Id == invoiceDetail.inv_Process).FirstOrDefault().config_MasterDataValue : string.Empty) : string.Empty,
                        }).ToList();



            return payments;
        }

        public List<InvoiceDetailVM> GetAllPayments(int projectId)
        {
            var payments = new List<InvoiceDetailVM>();
            var inprocessName = generalAccessor.GetConfigValuesListByTypeName(PMSConstant.CONFIG_INVOICE_STATUS);

            payments = paymentAccessor.GetAllPayments(projectId);
            payments = (from invoiceDetail in payments
                        select new InvoiceDetailVM
                        {
                            inv_Id = invoiceDetail.inv_Id,
                            inv_pro_ProjectId = invoiceDetail.inv_pro_ProjectId,
                            inv_InvoiceNo = invoiceDetail.inv_InvoiceNo,
                            inv_InvoiceDate = invoiceDetail.inv_InvoiceDate,
                            inv_InvoiceAmount = invoiceDetail.inv_InvoiceAmount,
                            inv_CGST = invoiceDetail.inv_CGST,
                            inv_SGST = invoiceDetail.inv_SGST,
                            inv_IGST = invoiceDetail.inv_IGST,
                            inv_TotalAmount = invoiceDetail.inv_TotalAmount,
                            inv_AmountPaid = invoiceDetail.inv_AmountPaid,
                            inv_InvoicePath = invoiceDetail.inv_InvoicePath,
                            inv_AmountPaidDate = invoiceDetail.inv_AmountPaidDate,
                            inv_Process = invoiceDetail.inv_Process,
                            inv_SystemCreatedDate = invoiceDetail.inv_SystemCreatedDate,
                            inv_LastModifiedDate = invoiceDetail.inv_LastModifiedDate,
                            inv_AddedBy = invoiceDetail.inv_AddedBy,
                            inv_UpdatedBy = invoiceDetail.inv_UpdatedBy,
                            inv_IsActive = invoiceDetail.inv_IsActive,
                            inv_Process_Name = invoiceDetail.inv_Process != null ? (inprocessName.Where(m => m.config_Id == invoiceDetail.inv_Process).FirstOrDefault() != null ? inprocessName.Where(m => m.config_Id == invoiceDetail.inv_Process).FirstOrDefault().config_MasterDataValue : string.Empty) : string.Empty,
                            ApprovedByPayment = invoiceDetail.ApprovedByPayment,
                            ApproveDatePayment = invoiceDetail.ApproveDatePayment,
                            ApprovedFlagPayment = invoiceDetail.ApprovedFlagPayment,

                            GrossAmount = invoiceDetail.GrossAmount,
                            IncomeTax = invoiceDetail.IncomeTax,
                            LabourCess = invoiceDetail.LabourCess,
                            CGST = invoiceDetail.CGST,
                            SGST = invoiceDetail.SGST,
                            IGST = invoiceDetail.IGST,
                            Security = invoiceDetail.Security,
                            MiscellaneousDeposit = invoiceDetail.MiscellaneousDeposit,
                            OtherDeductionOrRecoveryAmount = invoiceDetail.OtherDeductionOrRecoveryAmount,
                            NetAmount = invoiceDetail.NetAmount
                        }).ToList();
            return payments;
        }

        public InvoiceDetailVM GetPaymentByInvoiceNo(string invoiceId)
        {
            var paymentVM = new InvoiceDetailVM();
            paymentVM = paymentAccessor.GetPaymentByInvoiceNo(invoiceId);
            return paymentVM;
        }

        public bool SavePayment(List<InvoiceDetailVM> invoiceVM)
        {
            var flag = false;
            var invoice_Deleted = invoiceVM.Where(m => m.data_Type == PMSConstant.STATUS_DELETED).ToList();
            if (invoice_Deleted != null && invoice_Deleted.Count() > 0)
            {
                flag = DeletePayment(invoice_Deleted);
            }

            var invoice_Updated = invoiceVM.Where(m => m.data_Type == PMSConstant.STATUS_UPDATED).ToList();

            if (invoice_Updated != null && invoice_Updated.Count() > 0)
            {
                for (int i = 0; i < invoice_Updated.Count(); i++)
                {
                    if (invoice_Updated[i].inv_Id > 0)
                    {
                        flag = UpdateInvoiceDetails(invoice_Updated[i]);
                    }
                }
            }

            var invoice_Created = invoiceVM.Where(m => m.data_Type == PMSConstant.STATUS_CREATED).ToList();
            if (invoice_Created != null && invoice_Created.Count() > 0)
            {
                flag = AddInvoiceDetails(invoice_Created);
            }

            return flag;

        }

        #region Private Methods

        private bool UpdateInvoiceDetails(InvoiceDetailVM invoiceVM)
        {
            var flag = false;
            flag = paymentAccessor.UpdatePayment(invoiceVM);
            return flag;
        }

        private bool AddInvoiceDetails(List<InvoiceDetailVM> invoiceVM)
        {
            var flag = false;
            flag = paymentAccessor.AddPayment(invoiceVM);
            return flag;
        }

        private bool DeletePayment(List<InvoiceDetailVM> invoiceVM)
        {
            bool isDeleted = false;
            isDeleted = paymentAccessor.DeletePayment(invoiceVM);
            return isDeleted;
        }

        public DataSourceResult GetInvoiceDataListAsDataSource(DataSourceRequest request, InvoiceViewModel invoice)
        {
            return paymentAccessor.GetInvoiceDataListAsDataSource(request, invoice);
        }

        public DataSourceResult GetWrockCircleDropDownListAsDataSource(DataSourceRequest request, DropDownViewModel ddvm)
        {
            return paymentAccessor.GetWrockCircleDropDownListAsDataSource(request, ddvm);
        }

        public DataSourceResult GetProjectDropDownListAsDataSource(DataSourceRequest request, DropDownViewModel ddvm)
        {
            return paymentAccessor.GetProjectDropDownListAsDataSource(request, ddvm);
        }

        public DataSourceResult GetPartyDropDownListAsDataSource(DataSourceRequest request, DropDownViewModel ddvm)
        {
            return paymentAccessor.GetPartyDropDownListAsDataSource(request, ddvm);
        }

        public DataSourceResult GetWorkCodeDropDownListAsDataSource(DataSourceRequest request, DropDownViewModel ddvm)
        {
            return paymentAccessor.GetWorkCodeDropDownListAsDataSource(request, ddvm);
        }

        public VendorViewModel GetPartyDetailById(VendorViewModel party)
        {
            return paymentAccessor.GetPartyDetailById(party);
        }

        public List<InvoiceChargeViewModel> GetInvoiceChargeDetail(InvoiceChargeViewModel invoice)
        {
            return paymentAccessor.GetInvoiceChargeDetail(invoice);
        }

        public List<DocumentViewModel> GetDocumentTypeList(DocumentViewModel model)
        {
            return paymentAccessor.GetDocumentTypeList(model);
        }

        public List<InvoiceChargeViewModel> GeDeductionTypeList(InvoiceChargeViewModel invoice)
        {
            return paymentAccessor.GeDeductionTypeList(invoice);
        }

        public InvoiceViewModel SubmitInvoiceDetail(InvoiceViewModel invoice)
        {
            return paymentAccessor.SubmitInvoiceDetail(invoice);
        }

        public InvoiceViewModel SaveInvoiceDetail(InvoiceViewModel invoice)
        {
            return paymentAccessor.SaveInvoiceDetail(invoice);
        }

        public bool UploadBookingDocument(InvoiceViewModel invoiceViewModel, HttpPostedFileBase UploadInvoiceParentDoc)
        {
            return paymentAccessor.UploadBookingDocument(invoiceViewModel, UploadInvoiceParentDoc);
        }

        public bool UploadInvoiceDocument(InvoiceViewModel invoice, HttpPostedFileBase UploadInvoiceDoc)
        {
            return paymentAccessor.UploadInvoiceDocument(invoice, UploadInvoiceDoc);
        }

        public InvoiceViewModel GetInvoiceDetailById(InvoiceViewModel invoice)
        {
            return paymentAccessor.GetInvoiceDetailById(invoice);
        }
        public Boolean IsInvoiceNoExistsByVendorCode(InvoiceParameter invoiceParameter)
        {
            return paymentAccessor.IsInvoiceNoExistsByVendorCode(invoiceParameter);
        }

        public DataSourceResult GetBookingInvoiceListAsDataSource(DataSourceRequest request, InvoiceViewModel invoice)
        {
            return paymentAccessor.GetBookingInvoiceListAsDataSource(request, invoice);
        }

        public DataSourceResult GetInvoiceItemListAsDataSource(DataSourceRequest request, InvoiceViewModel invoice)
        {
            return paymentAccessor.GetInvoiceItemListAsDataSource(request, invoice);
        }

        public List<DropDownViewModel> GetWorkCodeDropDownList()
        {
            return paymentAccessor.GetWorkCodeDropDownList();
        }

        public List<DropDownViewModel> GetWorkCircleDropDownList()
        {
            return paymentAccessor.GetWorkCircleDropDownList();
        }

        public List<DropDownViewModel> GetProjectDropDownList(int? circleCodeUID)
        {
            return paymentAccessor.GetProjectDropDownList(circleCodeUID);
        }

        public List<DropDownViewModel> GetPartyDropDownList(int? projectId)
        {
            return paymentAccessor.GetPartyDropDownList(projectId);
        }

        public bool CheckInvoiceExists(string invoiceNo)
        {
            return paymentAccessor.CheckInvoiceExists(invoiceNo);
        }

        public bool DeleteBookingInvoice(string invoiceNo, string bookingNo)
        {
            return paymentAccessor.DeleteBookingInvoice(invoiceNo, bookingNo);
        }

        public InvoiceViewModel SaveBooking(InvoiceViewModel invoiceViewModel)
        {
            return paymentAccessor.SaveBooking(invoiceViewModel);
        }

        #endregion
    }
}
