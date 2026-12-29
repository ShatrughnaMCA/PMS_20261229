
namespace NST.Noida.ERP.PMS.Models.Common
{
    public class FinancialYearVM
    {
        public int Id { get; set; }
        public System.DateTime FYStartDate { get; set; }
        public System.DateTime FYEndDate { get; set; }
        public string FYYearCode { get; set; }
        public bool? IsActive { get; set; }
        public int? CreatedBy { get; set; }
        public System.DateTime? CreatedOn { get; set; }
        public int? ModifiedBy { get; set; }
        public System.DateTime? ModifiedOn { get; set; }
        public bool? IsCurrentFinancialYear { get; set; }

        public int Status { get; set; }
    }
}
