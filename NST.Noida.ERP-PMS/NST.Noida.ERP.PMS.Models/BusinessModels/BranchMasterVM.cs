
using System;

namespace NST.Noida.ERP.PMS.Models.BusinessModels
{
    public class BranchMasterVM
    {
        public Nullable<int> bankId { get; set; }
        public int branchId { get; set; }
        public string branchName { get; set; }
        public string accountNumber { get; set; }
        public string IFSCcode { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public string Bank_BranchCode { get; set; }
        public Nullable<int> BranchLedgerId { get; set; }

        public string ActiveInactiveStatus { get; set; }
    }
}
