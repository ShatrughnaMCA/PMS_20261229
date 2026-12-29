using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.PMS.Models.BusinessModels
{
    public class BlockVM
    {
        public int BlockId { get; set; }

        public string BlockName { get; set; }
        public bool IsActive { get; set; }
       public int? CreatedBy { get; set; }
        public DateTime?  CreatedDate { get; set; }
        public int? ModifiedBy { get; set; }
        public DateTime?  ModifiedDate { get; set; }

    }
}
