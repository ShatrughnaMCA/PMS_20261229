using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.PMS.Models.BusinessModels
{
    public class ProjectInfo_NITVM
    {
        public int pro_ProjectId { get; set; }
        public Nullable<decimal> pro_Justification_Amount { get; set; }
        public Nullable<decimal> pro_Nit_Amount { get; set; }
        public Nullable<System.DateTime> pro_Nit_Approval_Date { get; set; }
        public int ApprovedBy { get; set; }
        public DateTime ApproveDate { get; set; }
        public bool ApprovedFlag { get; set; }
        public string Remark { get; set; }
        public int TabMenuId { get; set; }
        public bool Is_Draft { get; set; }

        public Nullable<decimal> TenderAmount { get; set; }
        public Nullable<decimal> BOQAmount { get; set; }
        public Nullable<decimal> CessRate { get; set; }
        public Nullable<decimal> pro_JustificationRate { get; set; }
        public Nullable<decimal> pro_Justification_BelowAbove { get; set; }
        public Nullable<decimal> pro_Nit_Rate { get; set; }

        public Nullable<decimal> pro_Nit_BelowAbove { get; set; }
        public string pro_VendorName { get; set; }
    }
}
