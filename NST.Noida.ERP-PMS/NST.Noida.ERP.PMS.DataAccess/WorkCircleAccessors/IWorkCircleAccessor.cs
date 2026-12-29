using NST.Noida.ERP.PMS.Models.BusinessModels;
using NST.Noida.ERP.PMS.Models.Common;
using System.Collections.Generic;

namespace NST.Noida.ERP.PMS.DataAccess.WorkCircleAccessors
{
    public interface IWorkCircleAccessor
    {
        List<ResultMessage> SaveWorkCircleDetails(List<DivisionMasterVM> workCircleList);

        bool AddWorkCircle(DivisionMasterVM workCircle);

        List<DivisionMasterVM> GetAllWorkCircleMaster();

        List<DivisionAreaMasterVM> GetAllWorkCircleDetails();

        DivisionMasterVM GetWorkCircleMaster(string WorkCircle);

        List<DivisionAreaMasterVM> GetAllWorkCircleDetails(int sectorId);

        List<DivisionMasterVM> GetAllWorkCircles();
    }
}
