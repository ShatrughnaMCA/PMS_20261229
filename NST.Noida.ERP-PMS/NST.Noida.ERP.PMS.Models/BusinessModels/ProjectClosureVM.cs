using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.PMS.Models.BusinessModels
{
    public partial class ProjectClosureVM
    {
        
        public string pro_Name { get; set; }
        public string pro_Job { get; set; }
        public Nullable<System.DateTime> pro_StartDate { get; set; }
        public Nullable<System.DateTime> pro_EndDate { get; set; }
        public string pro_Stackholder { get; set; }
        public string dep_Name { get; set; }
        public string TranPro_CBNumber { get; set; }

    }
}
