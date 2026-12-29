using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.PMS.Models.BusinessModels
{
    public class ProjectReportVM
    {
        public Nullable<int> DepartmentId { get; set; }
        public string Department { get; set; }
        public string TotalCount { get; set; }
    }
}
