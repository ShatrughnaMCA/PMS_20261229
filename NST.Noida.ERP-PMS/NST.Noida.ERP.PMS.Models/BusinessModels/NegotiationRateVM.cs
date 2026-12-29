using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.PMS.Models.BusinessModels
{
    public class NegotiationRateVM
    {
        public int TranPro_pro_ProjectId { get; set; }
        public string TranPro_NegotiationRate { get; set; }
        public Nullable<int> ApprovedBy { get; set; }
        public Nullable<DateTime> ApproveDate { get; set; }
        public Nullable<bool> ApprovedFlag { get; set; }
        public Nullable<bool> TranPro_Negotiation { get; set; }
        public string Remark { get; set; }
        public Nullable<DateTime> TranPro_NegotiationInitiatedDate { get; set; }

        public int TabMenuId { get; set; }
        public bool Is_Draft { get; set; }

        public string ReturnType { get; set; }
    }
}
