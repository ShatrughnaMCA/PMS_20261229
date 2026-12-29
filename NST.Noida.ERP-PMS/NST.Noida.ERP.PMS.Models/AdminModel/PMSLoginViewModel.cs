using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.PMS.Models.AdminModel
{
    public class PMSLoginViewModel
    {
        public string Uname { get; set; }
        public string Upassword { get; set; }
        public string ApplicationId { get; set; }
        public string Department { get; set; }
        public string EncryptedUserName { get; set; }
        public string EncryptedPassword { get; set; }
        public string LoginFrom { get; set; }
    }
}
