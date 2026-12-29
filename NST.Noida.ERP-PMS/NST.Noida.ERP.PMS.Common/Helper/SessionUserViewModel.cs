using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.PMS.Common
{
    public class SessionUserInfoModel
    {
        public int UserID { get; set; }
        public int MenuId { get; set; }
        public Nullable<int> RoleId { get; set; }
        public Nullable<int> ApplicationId { get; set; }
        public Nullable<int> OptionalId { get; set; }
        public Nullable<int> UserProfileId { get; set; }

        public string UserName { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Mobile { get; set; }
        public string ModifiedBy { get; set; }
        public string CreatedBy { get; set; }
        public string RoleType { get; set; }
        //public string RoleName { get; set; }       
        public string UserProfile { get; set; }

        public Nullable<bool> IsActive { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }

        public UserRoleModel RoleMaster { get; set; }
        public List<UserRoleModel> MultiRole { get; set; }
        public List<UserApplicationModel> ApplicationMaster { get; set; }
        public List<UserApplicationMenuModel> MenuMaster { get; set; }
        public List<UserDepartmentModel> DepartmentMaster { get; set; }
        public List<int> RequestList { get; set; }
    }

    public class UserDepartmentModel
    {
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public Nullable<bool> Status { get; set; }
        public string CreatedBy { get; set; }
        public Nullable<System.DateTime> CreateDate { get; set; }
        public string ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
    }
    public class UserApplicationMenuModel
    {
        public int MenuId { get; set; }
        public Nullable<int> MenuPathId { get; set; }
        public string MenuName { get; set; }
        public Nullable<int> MenuParentId { get; set; }
        public Nullable<int> ApplicationId { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public string CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }

        public UserApplicationModel ApplicationMaster { get; set; }

        public Nullable<bool> IsRead { get; set; }
        public Nullable<bool> IsWrite { get; set; }
        public Nullable<bool> IsUpdate { get; set; }
        public Nullable<bool> Isdelete { get; set; }
    }

    public class UserApplicationModel
    {
        public int ApplicationId { get; set; }
        public string ApplicationName { get; set; }
        public string ApplicationUrl { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public string CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }

        public List<UserApplicationMenuModel> MenusList { get; set; }
    }

    public partial class UserRoleModel
    {
        public UserRoleModel()
        {
            //this.UmRoleAppTrans = new HashSet<UmRoleAppTran>();
            //this.UmRoleMasterTrans = new HashSet<UmRoleMasterTran>();
            //this.UmUserMasterRoles = new HashSet<UmUserMasterRole>();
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

        //public virtual ICollection<UmRoleAppTran> UmRoleAppTrans { get; set; }
        //public virtual ICollection<UmRoleMasterTran> UmRoleMasterTrans { get; set; }
        //public virtual ICollection<UmUserMasterRole> UmUserMasterRoles { get; set; }
    }
}
