using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.PMS.Models.AdminModel
{
    public partial class UmUserMasterRole
    {
        public int RefId { get; set; }
        public Nullable<int> UserRefId { get; set; }
        public Nullable<int> RoleId { get; set; }
        public Nullable<bool> isActive { get; set; }
        public string CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }

        public virtual UmRoleMaster UmRoleMaster { get; set; }
        public virtual UmUserMaster UmUserMaster { get; set; }
    }
}
