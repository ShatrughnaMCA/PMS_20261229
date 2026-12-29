using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.PMS.Models.BusinessModels
{
    public class ProjectInfo_TeamVM
    {
        public int pro_ProjectId { get; set; }
        public Nullable<int> ProjectEr { get; set; }
        public Nullable<int> ProjectAsstEr { get; set; }
        public Nullable<int> ProjectJuniorEr { get; set; }
        public Nullable<bool> Is_Draft { get; set; }

        public string ProjectErName { get; set; }
        public string ProjectAsstErName { get; set; }
        public string ProjectJuniorErName { get; set; }

        public int ApprovedBy { get; set; }
        public DateTime ApproveDate { get; set; }
        public bool ApprovedFlag { get; set; }
        public string Remark { get; set; }
        public int TabMenuId { get; set; }

        public string NITApproveCommitteeFirstMember { get; set; }
        public string NITApproveCommitteeSecondMember { get; set; }
        public string NITApproveCommitteeThirdMember { get; set; }
        public string NITApproveCommitteeFourthMember { get; set; }
        public string NITApproveCommitteeFifthMember { get; set; }

    }
}
