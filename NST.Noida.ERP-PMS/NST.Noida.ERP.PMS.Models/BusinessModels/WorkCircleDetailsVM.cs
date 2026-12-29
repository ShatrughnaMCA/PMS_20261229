
using System.Collections.Generic;

namespace NST.Noida.ERP.PMS.Models.BusinessModels
{
    public class WorkCircleDetailsVM
    {
        public int CircleCodeUID { get; set; }
        public int WorkCircleCode { get; set; }
        public int? SectorID { get; set; }
        public string BlockID { get; set; }
        public bool? IsVillage { get; set; }
        public int? VillageID { get; set; }
        public bool? IsActive { get; set; }

        public string SectorName { get; set; }
        public string BlockName { get; set; }
        public bool isVisible { get; set; }

        public List<int> BlockList { get; set; }
        public bool IsFirstRow { get; set; }
        public string IsVillageName { get; set; }
    }
}
