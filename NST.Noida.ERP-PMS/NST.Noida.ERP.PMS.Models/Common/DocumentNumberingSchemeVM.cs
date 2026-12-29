using NST.Noida.ERP.PMS.Models.BusinessModels;
using System.Collections.Generic;

namespace NST.Noida.ERP.PMS.Models.Common
{
    public class DocumentNumberingSchemeVM
    {
        public DocumentNumberingSchemeVM()
        {
            this.ModuleList = new List<ConfigurationVM>();
            this.StyleList = new List<ConfigurationVM>();
            this.DocModeList = new List<ConfigurationVM>();
            this.FinancialYearList = new List<FinancialYearVM>();
        }

        public int Id { get; set; }
        public string ModuleName { get; set; }
        public int? FinancialYear { get; set; }
        public string FullModuleName
        {
            get { return DNSModuleNames.GetModuleNameCode(ModuleName); }
            set { DNSModuleNames.GetModuleNameCode(ModuleName); }
        }
        public string DocDesc { get; set; }
        public string DocType { get; set; }
        public System.DateTime DocStartDate { get; set; }
        public System.DateTime DocEndDate { get; set; }
        public string DocMode { get; set; }
        public string DocPrefix { get; set; }
        public string DocSuffix { get; set; }
        public int DocBodyLen { get; set; }
        public int DocTotalLen { get; set; }
        public bool DocNumFill { get; set; }
        public string DocCharFill { get; set; }
        public int DocStartNo { get; set; }
        public int DocEndNo { get; set; }
        public int DocCurrNo { get; set; }
        public int BranchId { get; set; }
        public System.DateTime? CreatedOn { get; set; }
        public int? CreatedBy { get; set; }
        public System.DateTime? ModifiedOn { get; set; }
        public int? ModifiedBy { get; set; }

        public List<ConfigurationVM> ModuleList;
        public List<ConfigurationVM> StyleList;
        public List<ConfigurationVM> DocModeList;
        public List<FinancialYearVM> FinancialYearList { get; set; }

        public string DocumentNumber { get; set; }
        public int status { get; set; }
        public string FinancialYearCode { get; set; }
    }

    public class DNSModuleNames
    {
        public static string GetModuleNameCode(string ModuleName)
        {
            var moduleNameCode = string.Empty;
            switch (ModuleName)
            {
                case DocumentModules.ReceiptIncomeCode:
                    moduleNameCode = DocumentModules.sReceiptIncome;
                    break;
                case DocumentModules.ExpenseVoucherCode:
                    moduleNameCode = DocumentModules.sExpenseVoucher;
                    break;
                case DocumentModules.JournalVoucherCode:
                    moduleNameCode = DocumentModules.sJournalVoucher;
                    break;
                case DocumentModules.PaymentCode:
                    moduleNameCode = DocumentModules.sPayment;
                    break;
                case DocumentModules.ReceiptDueCode:
                    moduleNameCode = DocumentModules.sReceiptDue;
                    break;
                case DocumentModules.ChequeIssueRTGSCode:
                    moduleNameCode = DocumentModules.sChequeIssueRTGS;
                    break;
                case DocumentModules.WorkCodeBudgetTransferCode:
                    moduleNameCode = DocumentModules.sWorkCodeBudgetTransfer;
                    break;
                case DocumentModules.BookingInvoiceCode:
                    moduleNameCode = DocumentModules.sBookingInvoice;
                    break;
            }
            return moduleNameCode;
        }

        public static class DocumentModules
        {
            public const string sReceiptIncome = "Receipt Income";
            public const string ReceiptIncomeCode = "RI";

            public const string sExpenseVoucher = "Expense Voucher";
            public const string ExpenseVoucherCode = "ExV";

            public const string sJournalVoucher = "Journal Voucher";
            public const string JournalVoucherCode = "JV";

            public const string sPayment = "Payment";
            public const string PaymentCode = "Py";

            public const string sReceiptDue = "Receipt Due";
            public const string ReceiptDueCode = "RD";

            public const string sChequeIssueRTGS = "Cheque Issue RTGS";
            public const string ChequeIssueRTGSCode = "CIR";

            public const string sWorkCodeBudgetTransfer = "Work Code Budget Transfer";
            public const string WorkCodeBudgetTransferCode = "WCBT";

            public const string sBookingInvoice = "Booking Invoice";
            public const string BookingInvoiceCode = "BkgInv";


        }
    }
}
