using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.PMS.Models.AdminModel
{
    public partial class UmRoleMaster
    {
        public UmRoleMaster()
        {
            this.UmRoleAppTrans = new HashSet<UmRoleAppTran>();
            this.UmRoleMasterTrans = new HashSet<UmRoleMasterTran>();
            this.UmUserMasterRoles = new HashSet<UmUserMasterRole>();
        }

        public int RoleId { get; set; }
        public string RoleName { get; set; }
        public string RoleType { get; set; }
        public string RoleDescription { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public string CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }

        public virtual ICollection<UmRoleAppTran> UmRoleAppTrans { get; set; }
        public virtual ICollection<UmRoleMasterTran> UmRoleMasterTrans { get; set; }
        public virtual ICollection<UmUserMasterRole> UmUserMasterRoles { get; set; }
    }
}
