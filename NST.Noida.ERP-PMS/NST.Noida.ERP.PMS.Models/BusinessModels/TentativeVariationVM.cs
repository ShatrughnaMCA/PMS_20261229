using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.PMS.Models.BusinessModels
{
    public class TentativeVariationVM
    {
        public int pro_ProjectId { get; set; }
        public decimal pro_VariationAmount { get; set; }
        public string pro_Variation_Approved_By { get; set; }
        public string pro_Variation_Approval_Date { get; set; }
        public DateTime pro_Extended_Date_Completion { get; set; }
        public string pro_Variation_Remark { get; set; }
        public string pro_Variation_Initiation_Date { get; set; }
        public bool pro_Variation_Approved_Flag { get; set; }

        public int ApprovedBy { get; set; }
        public DateTime ApproveDate { get; set; }
        public bool ApprovedFlag { get; set; }
        public string Remark { get; set; }
        public int TabMenuId { get; set; }
        public bool Is_Draft { get; set; }

    }
}
