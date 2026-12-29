using System;

namespace NST.Noida.ERP.PMS.Models.BusinessModels
{
    public class pro_ApprovedLogHistoryVM
    {
        public int ApproveLog_Id { get; set; }
        public Nullable<int> pro_ProjectId { get; set; }
        public Nullable<int> TabMenuId { get; set; }
        public Nullable<int> ApprovedBy { get; set; }
        public Nullable<System.DateTime> ApproveDate { get; set; }
        public Nullable<int> Status { get; set; }
        public string Remark { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public string CreatedBy { get; set; }

    }
}
