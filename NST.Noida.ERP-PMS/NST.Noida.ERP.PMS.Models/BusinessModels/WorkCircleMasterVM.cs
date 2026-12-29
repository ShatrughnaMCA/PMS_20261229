
namespace NST.Noida.ERP.PMS.Models.BusinessModels
{
    public class WorkCircleMasterVM
    {
        public int WorkCircleCode { get; set; }
        public string WorkCircle { get; set; }
        public int? ProjectCategory { get; set; }
        public int? ProjectType { get; set; }
        public bool? IsActive { get; set; }
        public int CreatedBy { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public int? ModifiedBy { get; set; }
        public System.DateTime? ModifiedDate { get; set; }

        public string ProjectCategoryName { get; set; }
        public string ProjectTypeName { get; set; }
        public bool isVisible { get; set; }
    }
}
