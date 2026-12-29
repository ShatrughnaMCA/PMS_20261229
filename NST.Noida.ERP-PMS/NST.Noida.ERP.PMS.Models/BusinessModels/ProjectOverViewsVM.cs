using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Configuration;

namespace NST.Noida.ERP.PMS.Models.BusinessModels
{
    public class ProjectOverViewsVM
    {
        //public int OverAllProgress { get; set; }
        //public int CurrentStatus { get; set; }
        public int pro_ProjectId { get; set; }
        public string pro_Name { get; set; }
        public Nullable<System.DateTime> pro_StartDate { get; set; }
        public Nullable<System.DateTime> pro_EndDate { get; set; }
        public Nullable<int> pro_Category { get; set; }
        public Nullable<int> pro_Type { get; set; }
        public string pro_Village_Sector_Id { get; set; }
        public Nullable<bool> pro_Is_Village { get; set; }
        public Nullable<decimal> pro_EstimatedCost { get; set; }
        public Nullable<int> TranPro_con_ContractorId { get; set; }
        public string TranPro_CBNumber { get; set; }
        public string TranPro_ContractorBondAmount { get; set; }
        public string con_Name { get; set; }
        public string pro_CategoryName { get; set; }
        public string pro_TypeName { get; set; }
        public string pro_Village_SectorName { get; set; }

        public Nullable<int> CurrentStatusId { get; set; }
        public string ProDescription { get; set; }
        public string config_MasterDataValue { get; set; }
        public string mil_Name { get; set; }
        public string tas_Name { get; set; }
        public Nullable<DateTime> LastModDate { get; set; }
        public Nullable<DateTime> CreatedDate { get; set; }

        public Nullable<DateTime> InspectedDate { get; set; }
        public string imageName { get; set; }
        public int? DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public string WorkCircle { get; set; }
        public int? WorkCircleId { get; set; }
        public Nullable<decimal> pro_EstimatedCostNegotiated { get; set; }
    }
}
