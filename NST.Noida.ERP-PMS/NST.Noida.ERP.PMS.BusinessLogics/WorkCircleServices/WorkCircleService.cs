using NST.Noida.ERP.PMS.Models.BusinessModels;
using System.Linq;
using System.Collections.Generic;
using Kendo.Mvc.Extensions;
using NST.Noida.ERP.PMS.DataAccess.WorkCircleAccessors;
using NST.Noida.ERP.PMS.DataAccess.GeneralAccessors;
using NST.Noida.ERP.PMS.Models.Common;

namespace NST.Noida.ERP.PMS.BusinessLogics.WorkCircleServices
{
    public class WorkCircleService : IWorkCircleService
    {
        IWorkCircleAccessor workCircleAccessor = null;
        IGeneralAccessor generalAccessor = null;

        public WorkCircleService()
        {
            workCircleAccessor = new WorkCircleAccessor();
            generalAccessor = new GeneralAccessor();
        }

        public List<DivisionMasterVM> GetAllWorkCircles()
        {
            return workCircleAccessor.GetAllWorkCircles();
        }

        public List<ResultMessage> SaveWorkCircleDetails(List<DivisionMasterVM> workCircle)
        {
            return workCircleAccessor.SaveWorkCircleDetails(workCircle);
        }

        public bool AddWorkCircle(DivisionMasterVM workCircle)
        {
            return workCircleAccessor.AddWorkCircle(workCircle);
        }
    }
}
