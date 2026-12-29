using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.PMS.Models.BusinessModels
{
    public class ProjectMilestoneVariationVM
    {
        public int MilestoneId { get; set; }
        public string TentativeExcelFileName { get; set; }
        public Nullable<decimal> NewCB_TenderAmount { get; set; }
        public Nullable<decimal> NewCBAmount { get; set; }
        public Nullable<decimal> AboveBelowCBAmt {
            get
            {
                if (NewCB_TenderAmount != 0 && NewCBAmount != 0)
                    return (((NewCB_TenderAmount - NewCBAmount) / NewCB_TenderAmount) * 100);
                else
                    return 0;
            }
        }
    }
}
