using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.PMS.Models.BusinessModels
{
    public class ApprovedRejectCommentVM
    {
        public int ApproveLog_Id { get; set; }
        public Nullable<int> pro_ProjectId { get; set; }
        public Nullable<int> TabMenuId { get; set; }
        public string Remark { get; set; }
        public Nullable<int> ApprovedBy { get; set; }
        public Nullable<System.DateTime> ApproveDate { get; set; }
        public Nullable<int> ApprovedFlag { get; set; }
       
    }
}
