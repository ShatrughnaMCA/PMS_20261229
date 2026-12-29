using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.PMS.Models.BusinessModels
{
    public class ConfigurationVM
    {
        public int ConfigurationId { get; set; }
        public string ConfigType { get; set; }
        public string ConfigText { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
    }

    public class ConfigurationViewModel
    {
        public int Id { get; set; }
        public Nullable<int> ConfigId { get; set; }
        public string ConfigType { get; set; }
        public string ConfigValue { get; set; }
        public string ConfigCode { get; set; }
        public Nullable<int> ConfigRefId { get; set; }
        public string ConfigRefType { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
    }
}
