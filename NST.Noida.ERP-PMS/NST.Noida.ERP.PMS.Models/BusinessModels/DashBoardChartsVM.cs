
namespace NST.Noida.ERP.PMS.Models.BusinessModels
{
    public class DashBoardChartsVM
    {
        public string FilterType { get; set; }
        public int? CountFirst { get; set; }
        public int? CountSecond { get; set; }
        public string Name { get; set; }

        public int FinancialYear { get; set; }
    }
}
