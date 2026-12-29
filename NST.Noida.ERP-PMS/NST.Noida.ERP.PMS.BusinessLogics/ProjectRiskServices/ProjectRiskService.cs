using NST.Noida.ERP.PMS.Common.Constants;
using NST.Noida.ERP.PMS.DataAccess.ProjectRiskAccessors;
using NST.Noida.ERP.PMS.Models.BusinessModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.PMS.BusinessLogics.ProjectRiskServices
{
    public class ProjectRiskService : IProjectRiskService
    {
        IProjectRiskAccessor projectRiskAccessor = null;

        #region Constructor
        public ProjectRiskService()
        {
            projectRiskAccessor = new ProjectRiskAccessor();
        }
        #endregion


       
        #region Service Public Methods
        public List<ProjectRiskVM> FetchAllRisksByProjectId(int projectId)
        {
            var projectRisks = projectRiskAccessor.FetchAllRisksByProjectId(projectId);

            var risks = (from risk in projectRisks
                         select new ProjectRiskVM
                         {
                             ris_Id = risk.ris_Id,
                             ris_Risk_Issue = risk.ris_Risk_Issue,
                             ris_Mitigation = risk.ris_Mitigation,
                             ris_IsActive = risk.ris_IsActive,
                             ris_AssignedTo = risk.ris_AssignedTo,
                             ris_Status = risk.ris_Status,
                             ris_StatusName = risk.ris_StatusName//GetStatus(risk.ris_Status)
                         }).ToList();

            return risks;
        }

        public bool SaveRisks(List<ProjectRiskVM> projectRiskVM)
        {
            foreach (var risk in projectRiskVM)
            {
                if (risk.ris_IsActive == PMSConstant.STATUS_INACTIVE_ID)
                {
                    risk.ris_LastModifiedDate = DateTime.Now;
                }
                else if (risk.ris_Id == 0)
                {
                    risk.ris_IsActive = PMSConstant.STATUS_ACTIVE_ID;
                    risk.ris_SytemCreatedDate = DateTime.Now;
                }
                else if(risk.ris_IsEdited)
                {
                    risk.ris_LastModifiedDate = DateTime.Now;
                }
            }
            var isSaved = projectRiskAccessor.SaveRisks(projectRiskVM);
            return isSaved;
        }
        #endregion
    }
}
