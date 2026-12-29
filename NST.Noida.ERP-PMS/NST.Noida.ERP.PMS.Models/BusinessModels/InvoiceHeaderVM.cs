using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.PMS.Models.BusinessModels
{
    public class InvoiceHeaderVM
    {
        public int invh_PaymentId { get; set; }
        public string invh_InvoiceNo { get; set; }
        public Nullable<System.DateTime> invh_InvoiceDate { get; set; }
        public string invh_GST_IGST { get; set; }
        public string invh_FilePath { get; set; }
        public string invh_Process { get; set; }
        public Nullable<int> invh_pro_ProjectId { get; set; }
        public Nullable<double> invh_TotalAmount { get; set; }
        public Nullable<System.DateTime> invh_SystemCreatedDate { get; set; }
        public Nullable<System.DateTime> invh_LastModifiedDate { get; set; }
        public string invh_AddedBy { get; set; }
        public string invh_UpdatedBy { get; set; }
        public Nullable<int> invh_IsActive { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<InvoiceDetailVM> InvoiceDetails { get; set; }
        
    }
}
