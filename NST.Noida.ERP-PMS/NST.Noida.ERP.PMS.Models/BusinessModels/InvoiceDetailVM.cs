using System;
using System.Collections.Generic;

namespace NST.Noida.ERP.PMS.Models.BusinessModels
{
    public class InvoiceDetailVM
    {
        public int inv_Id { get; set; }
        public Nullable<int> inv_pro_ProjectId { get; set; }
        public string inv_InvoiceNo { get; set; }
        public Nullable<System.DateTime> inv_InvoiceDate { get; set; }
        public Nullable<double> inv_InvoiceAmount { get; set; }
        public Nullable<double> inv_CGST { get; set; }
        public Nullable<double> inv_SGST { get; set; }
        public Nullable<double> inv_IGST { get; set; }
        public Nullable<double> inv_TotalAmount { get; set; }
        public Nullable<double> inv_AmountPaid { get; set; }
        public string inv_InvoicePath { get; set; }
        public Nullable<System.DateTime> inv_AmountPaidDate { get; set; }
        public Nullable<int> inv_Process { get; set; }
        public Nullable<System.DateTime> inv_SystemCreatedDate { get; set; }
        public Nullable<System.DateTime> inv_LastModifiedDate { get; set; }
        public string inv_AddedBy { get; set; }
        public string inv_UpdatedBy { get; set; }
        public Nullable<int> inv_IsActive { get; set; }

        public string inv_Process_Name { get; set; }
        public string data_Type { get; set; }
        public bool IsVisible { get; set; }

        public string project { get; set; }
        public string PaymentProcessStatus { get; set; }

        public Nullable<int> ApprovedBy { get; set; }
        public Nullable<System.DateTime> ApproveDate { get; set; }
        public Nullable<bool> ApprovedFlag { get; set; }
        public string Remark { get; set; }

        public Nullable<bool> Is_Draft { get; set; }
        public Nullable<int> TabMenuId { get; set; }

        public Nullable<int> ApprovedByPayment { get; set; }
        public Nullable<DateTime> ApproveDatePayment { get; set; }
        public Nullable<int> ApprovedFlagPayment { get; set; }

        public Nullable<decimal> GrossAmount { get; set; }
        public Nullable<decimal> IncomeTax { get; set; }
        public Nullable<decimal> LabourCess { get; set; }
        public Nullable<decimal> CGST { get; set; }
        public Nullable<decimal> SGST { get; set; }
        public Nullable<decimal> IGST { get; set; }
        public Nullable<decimal> Security { get; set; }
        public Nullable<decimal> MiscellaneousDeposit { get; set; }
        public Nullable<decimal> OtherDeductionOrRecoveryAmount { get; set; }
        public Nullable<decimal> NetAmount { get; set; }

        public Nullable<double> inv_CGST_out { get; set; }
        public Nullable<double> inv_SGST_out { get; set; }
        public Nullable<double> inv_IGST_out { get; set; }
    }

    public class InvoiceViewModel
    {
        public Nullable<int> BookingId { get; set; }
        public Nullable<int> InvoiceId { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public string BookingNo { get; set; }
        public string InvoiceNo { get; set; }
        public Nullable<int> WorkDepartmentId { get; set; }
        public Nullable<int> ProjectId { get; set; }
        public string ProjectName { get; set; }
        public Nullable<int> PartyId { get; set; }
        public string WorkCode { get; set; }
        public string VendorCode { get; set; }
        public string VendorName { get; set; }
        public string VendorAddress { get; set; }
        public string InvoiceCode { get; set; }
        public string InvoiceDate { get; set; }
        public string BalanceBudget { get; set; }
        public string InvoiceBillAmount { get; set; }
        public string BankName { get; set; }
        public string AccountNo { get; set; }
        public string IFSCCode { get; set; }
        public string ActionType { get; set; }

        public string BondNo { get; set; }
        public string WorkCircle { get; set; }
        public string WorkCodeId { get; set; }
        public Nullable<DateTime> InvoiceEntryDate { get; set; }
        public Nullable<decimal> InvoiceTotalAmount { get; set; }
        public string InvoiceProcessName { get; set; }
        public string WorkDepartment { get; set; }
        public Nullable<DateTime> BookingDate { get; set; }
        public Nullable<int> ReturnTypeId { get; set; }

        public List<InvoiceDocumentVM> AttachmentList { get; set; }
        public List<InvoiceDocumentVM> InvoiceBillList { get; set; }
        public List<GeneratedInvoiceVM> PartyInvoiceList { get; set; }
        public GeneratedInvoiceVM PartyInvoice { get; set; }
        public List<InvoiceGridVM> InvoiceItemList { get; set; }
        public bool? IsDuplicate { get; set; }
        public int? StatusId { get; set; }

        public string StatusMessage { get; set; }
        public bool IsSuccess { get; set; }
        public int LoginUserId { get; set; }
        public List<BookingInvoiceDeductionVM> BookingInvoiceDeductionList { get; set; }
    }

    public class InvoiceVVM
    {
        public string InvoiceNo { get; set; }
        public string WorkDepartmentId { get; set; }
        public string ProjectId { get; set; }
        public string ProjectName { get; set; }
        public string PartyId { get; set; }
        public string WorkCode { get; set; }
        public string VendorCode { get; set; }
        public string VendorName { get; set; }
        public string VendorAddress { get; set; }
        public string InvoiceCode { get; set; }
        public string InvoiceDate { get; set; }
        public string BalanceBudget { get; set; }
        public string InvoiceBillAmount { get; set; }
        public string BankName { get; set; }
        public string AccountNo { get; set; }
        public string IFSCCode { get; set; }

        public List<InvoiceDocumentVM> AttachmentList { get; set; }
        public List<InvoiceDocumentVM> InvoiceBillList { get; set; }
        public List<GeneratedInvoiceVM> PartyInvoiceList { get; set; }
    }

    public class GeneratedInvoiceVM
    {
        public Nullable<int> InvoiceId { get; set; }
        public Nullable<int> SNo { get; set; }
        public string BookingNo { get; set; }
        public string InvoiceNo { get; set; }
        public string PartyCode { get; set; }
        public string InvoiceDocPath { get; set; }
        public Nullable<decimal> GrossAmount { get; set; }
        public Nullable<decimal> Tax { get; set; }
        public Nullable<decimal> NetAmount { get; set; }
        public string Status { get; set; }
        public Nullable<decimal> InvoiceBillAmount { get; set; }
        public Nullable<DateTime> InvoiceDate { get; set; }

        public string InvoiceDocumentPath { get; set; }
        public List<InvoiceGridVM> InvoiceItemList { get; set; }
    }

    public class InvoiceGridVM
    {
        public Nullable<int> Id { get; set; }
        public Nullable<int> BookingInvoiceDetail { get; set; }
        public Nullable<int> SNo { get; set; }
        public string ServiceName { get; set; }
        public int? WorkCodeId { get; set; }
        public string WorkCode { get; set; }
        public Nullable<decimal> NetAmount { get; set; }
        public Nullable<decimal> CGST { get; set; }
        public Nullable<decimal> SGST { get; set; }
        public Nullable<decimal> IGST { get; set; }
        public Nullable<decimal> EducationCess { get; set; }
        public Nullable<decimal> LabourCess { get; set; }
        public Nullable<decimal> OtherCess { get; set; }

        public Nullable<decimal> CgstInPercent { get; set; }
        public Nullable<decimal> SgstInPercent { get; set; }
        public Nullable<decimal> IgstInPercent { get; set; }

        public bool? IsGSTDisabled { get; set; }
        public bool? IsDisabled { get; set; }
        public bool? IsEdit { get; set; }
    }

    public class InvoiceDocumentVM
    {
        public Nullable<int> Id { get; set; }
        public Nullable<int> SNo { get; set; }
        public Nullable<int> InvoiceNo { get; set; }
        public Nullable<int> DocumentId { get; set; }
        public Nullable<int> DocumentTypeId { get; set; }
        public string DocumentName { get; set; }
        public string DocumentType { get; set; }
        public string DocumentPath { get; set; }
    }

    public class InvoiceParameter
    {
        public string InvoiceNo { get; set; }
        public int VendorId { get; set; }
    }

    public class BookingInvoiceDeductionVM
    {
        public int BookingInvoiceDeductionId { get; set; }
        public Nullable<int> InvoiceId { get; set; }
        public Nullable<decimal> CGST { get; set; }
        public Nullable<decimal> SGST { get; set; }
        public Nullable<decimal> IGST { get; set; }
        public Nullable<decimal> IncomeTax { get; set; }
        public Nullable<decimal> LabourCess { get; set; }
        public Nullable<decimal> OtherCess { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public Nullable<int> BookingInvoiceDetailId { get; set; }
    }
}
