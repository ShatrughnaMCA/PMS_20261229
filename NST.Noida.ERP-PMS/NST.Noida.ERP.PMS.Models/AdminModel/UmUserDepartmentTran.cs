using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.PMS.Models.AdminModel
{
    public partial class UmUserDepartmentTran
    {
        public int Id { get; set; }
        public Nullable<int> UserRefId { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public Nullable<bool> Status { get; set; }
        public string CreatedBy { get; set; }
        public Nullable<System.DateTime> CreateDate { get; set; }
        public string ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }

        public virtual UmDepartmentMaster UmDepartmentMaster { get; set; }
        public virtual UmUserMaster UmUserMaster { get; set; }
    }
}
