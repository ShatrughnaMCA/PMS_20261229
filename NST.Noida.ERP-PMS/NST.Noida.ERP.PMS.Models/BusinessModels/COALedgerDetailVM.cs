using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.PMS.Models.BusinessModels
{
    public partial class COALedgerDetailVM
    {
        public int LedgerId { get; set; }
        public int AccountTypeId { get; set; }
        public string LedgerName { get; set; }
        public string AccountLedegerCode { get; set; }
        public Nullable<int> AccountCategoryId { get; set; }
        public Nullable<int> AccountHeadId { get; set; }
        public Nullable<int> PrimaryAccountId { get; set; }
        public Nullable<int> IntemediateAccountId { get; set; }
        public Nullable<int> DivisionalAccountId { get; set; }
        public string LogicalDigit { get; set; }

        public decimal OpeningBalance { get; set; }
        public decimal AmountDebit { get; set; }
        public decimal AmountCredit { get; set; }
        public decimal ClosingBalance { get; set; }
        public int ChildCount { get; set; }
    }
}
