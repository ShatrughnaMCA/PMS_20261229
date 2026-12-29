using NST.Noida.ERP.PMS.Models.BusinessModels;
using NST.Noida.ERP.PMS.Models.Common;
using System.Collections.Generic;

namespace NST.Noida.ERP.PMS.BusinessLogics.WorkCircleServices
{
    public interface IWorkCircleService
    {
        List<ResultMessage> SaveWorkCircleDetails(List<DivisionMasterVM> workCircle);

        List<DivisionMasterVM> GetAllWorkCircles();

        bool AddWorkCircle(DivisionMasterVM workCircle);
    }
}
