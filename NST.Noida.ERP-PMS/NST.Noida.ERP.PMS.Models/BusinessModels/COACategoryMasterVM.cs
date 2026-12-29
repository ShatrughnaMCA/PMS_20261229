using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.PMS.Models.BusinessModels
{
    public partial class COACategoryMasterVM
    {
        public int AccountCategoryId { get; set; }
        public string AccountCategoryDescription { get; set; }
        public string LedgerCode { get; set; }

        public decimal OpeningBalance { get; set; }
        public decimal AmountDebit { get; set; }
        public decimal AmountCredit { get; set; }
        public decimal ClosingBalance { get; set; }
        public int ChildCount { get; set; }
    }
}
