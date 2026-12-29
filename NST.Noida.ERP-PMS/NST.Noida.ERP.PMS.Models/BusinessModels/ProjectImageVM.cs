using System;

namespace NST.Noida.ERP.PMS.Models.BusinessModels
{
    public class ProjectImageVM
    {
        public int proImage_Id { get; set; }
        public Nullable<int> proImage_ProjectId { get; set; }
        public string proImage_Name { get; set; }
        public string proImage_Type { get; set; }
        public Nullable<int> proImage_IsActive { get; set; }
    }
}
