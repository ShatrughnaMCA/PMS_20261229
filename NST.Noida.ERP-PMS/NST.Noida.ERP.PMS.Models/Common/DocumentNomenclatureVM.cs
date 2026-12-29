using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.PMS.Models
{
    public class DocumentNomenclatureVM
    {
        public int Id { get; set; }
        public string FinancialYear { get; set; }
        public string ModuleName { get; set; }
        public string Description { get; set; }
        public string ModuleType { get; set; }
        public System.DateTime StartDate { get; set; }
        public System.DateTime EndDate { get; set; }
        public string Prefix { get; set; }
        public string Suffix { get; set; }
        public int BodyLength { get; set; }
        public int TotalLength { get; set; }
        public bool IsNumeric { get; set; }
        public string CharacterFill { get; set; }
        public int StartingNo { get; set; }
        public int EndingNo { get; set; }
        public int CurrentNo { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }

        public string Message { get; set; }
        public string DocumentNo { get; set; }
    }

    public class NomenclatureInfoVM
    {
        public int Id { get; set; }
        public string FinancialYear { get; set; }
        public string ModuleName { get; set; }
        public string Description { get; set; }
        public string ModuleType { get; set; }
        public System.DateTime StartDate { get; set; }
        public System.DateTime EndDate { get; set; }
        public string Prefix { get; set; }
        public string Suffix { get; set; }
        public int BodyLength { get; set; }
        public int TotalLength { get; set; }
        public bool IsNumeric { get; set; }
        public string CharacterFill { get; set; }
        public int StartingNo { get; set; }
        public int EndingNo { get; set; }
        public int CurrentNo { get; set; }
        public string UDF01 { get; set; }
        public string UDF02 { get; set; }
        public string UDF03 { get; set; }
        public string UDF04 { get; set; }
        public string UDF05 { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }

        public string DocumentNo { get; set; }
        public string Message { get; set; }
    }

    public static class PMSDocument
    {
        public const string RECEIPT_INCOME = "RECEIPT_INCOME";
        public const string EXPENSE_VOUCHER = "EXPENSE_VOUCHER";
        public const string JOURNAL_VOUCHER = "JOURNAL_VOUCHER";
        public const string PAYMENT_VOUCHER = "PAYMENT_VOUCHER";
        public const string CASH_VOUCHER = "CASH_VOUCHER";
        public const string CASH_PAYMENT = "CASH_PAYMENT";
        public const string RTGS_CHEQUE = "RTGS_CHEQUE";
        public const string PARTY_CHEQUE = "PARTY_CHEQUE";
        public const string PROJECT_INVOICE = "PROJECT_INVOICE";
        public const string ORDER_INVOICE = "ORDER_INVOICE";
        public const string CONTRACT_BOND = "CONTRACT_BOND";
    }

    public class DivisionRegisterInfoVM
    {
        public int Id { get; set; }
        public string FinancialYear { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public string DivisionCode { get; set; }
        public Nullable<int> RegisterNo { get; set; }
        public Nullable<int> BondSerialNo { get; set; }
        public Nullable<int> OrderSerialNo { get; set; }
        public Nullable<int> CARegisterNo { get; set; }
        public Nullable<int> OtherRefNo { get; set; }
        public string Description { get; set; }
        public int StatusId { get; set; }
        public bool IsActive { get; set; }
        public string UDF01 { get; set; }
        public string UDF02 { get; set; }
        public string UDF03 { get; set; }
        public string UDF04 { get; set; }
        public string UDF05 { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }

        public string Division { get; set; }
    }
}
