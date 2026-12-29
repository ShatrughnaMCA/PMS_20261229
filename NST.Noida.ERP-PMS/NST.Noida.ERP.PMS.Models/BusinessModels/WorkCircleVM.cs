using System.Collections.Generic;

namespace NST.Noida.ERP.PMS.Models.BusinessModels
{
    public class WorkCircleVM
    {
        public WorkCircleVM()
        {
            this.workcirclemaster = new WorkCircleMasterVM();
            this.workcircledetailslist = new List<WorkCircleDetailsVM>();
        }

        public WorkCircleMasterVM workcirclemaster;
        public List<WorkCircleDetailsVM> workcircledetailslist;
        public bool isVisible { get; set; }
        public bool IsTaskCollapsable { get; set; }
    }
}
