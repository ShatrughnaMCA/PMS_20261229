using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.PMS.Models.BusinessModels
{
    public class ProjectOverViewImageVM
    {
        public int proImage_Id { get; set; }
        public Nullable<int> proImage_Status_Id { get; set; }
        public string proImage_Name { get; set; }
        public string proImage_Type { get; set; }
        public Nullable<int> proImage_IsActive { get; set; }
    }
}
