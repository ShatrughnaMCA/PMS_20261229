using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.PMS.Models.BusinessModels
{
   
         public class PaymentReportModel
        {
            public DateTime? StartDate { get; set; }
            public DateTime? EndDate { get; set; }
           
        }

        public class PaymentReportData
    {
            public string Project { get; set; }

            public decimal? Amount { get; set; }
          
        }
   
}
