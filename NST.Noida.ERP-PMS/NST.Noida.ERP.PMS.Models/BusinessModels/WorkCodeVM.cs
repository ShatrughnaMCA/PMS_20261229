using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.PMS.Models.BusinessModels
{
    public class WorkCodeVM
    {
        public int WorkId { get; set; }
        public string WorkCodeId { get; set; }
        public string WorkCodeDescription { get; set; }
        public string WorkAccountCode { get; set; }
        public Nullable<int> WorkDepartmentId { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public Nullable<int> LedgerId { get; set; }
        public string LegacyAccountCode { get; set; }
        public Nullable<int> WorkCodeTypeId { get; set; }
        public string WorkType { get; set; }
    }

    public class WorkCodeViewModel
    {
        public int WorkId { get; set; }
        public string WorkCodeId { get; set; }
        public string WorkCodeDescription { get; set; }
        public string WorkAccountCode { get; set; }
        public Nullable<int> DivisionId { get; set; }
        public string Division { get; set; }
        public Nullable<bool> IsActive { get; set; }      
        public Nullable<int> DepartmentId { get; set; }
        public string Department { get; set; }
        public Nullable<int> LedgerId { get; set; }
        public string LedgerName { get; set; }
        public string LegacyAccountCode { get; set; }
        public Nullable<int> WorkCodeTypeId { get; set; }
        public string WorkCodeType { get; set; }
        public string WorkType { get; set; }
    }
}
