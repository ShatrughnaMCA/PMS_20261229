using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.PMS.Models.AdminModel
{
    public partial class UmApplicationMaster
    {
        public UmApplicationMaster()
        {
            this.UmMenuMasters = new HashSet<UmMenuMaster>();
            this.UmRoleAppTrans = new HashSet<UmRoleAppTran>();
            this.UmRoleMasterTrans = new HashSet<UmRoleMasterTran>();
        }

        public int ApplicationId { get; set; }
        public string ApplicationName { get; set; }
        public string ApplicationUrl { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public string CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }

        public virtual ICollection<UmMenuMaster> UmMenuMasters { get; set; }
        public virtual ICollection<UmRoleAppTran> UmRoleAppTrans { get; set; }
        public virtual ICollection<UmRoleMasterTran> UmRoleMasterTrans { get; set; }
    }
}
