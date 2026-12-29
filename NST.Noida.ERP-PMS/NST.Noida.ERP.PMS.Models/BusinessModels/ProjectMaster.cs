using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.PMS.Models.BusinessModels
{
    public class ProjectMaster
    {
        public List<pro_Tran_WorkCodeVM> pro_Tran_WorkCode = new List<pro_Tran_WorkCodeVM>();
        public List<pro_Tran_NITVM> pro_Tran_NIT = new List<pro_Tran_NITVM>();
        public List<pro_Tran_ScopeOfWorkVM> pro_Tran_ScopeOfWork = new List<pro_Tran_ScopeOfWorkVM>();
        public pro_Tran_ProjectVM pro_Tran_Project = new pro_Tran_ProjectVM();
        public List<ProjectImageVM> projectImageVM = new List<ProjectImageVM>();
        public List<ProjectSubCategoryVM> projectSubCategoryVM = new List<ProjectSubCategoryVM>();
        public ProjectInfo_TeamVM projTeamDetailsVM = new ProjectInfo_TeamVM();



        public List<ProjectMileStoneVM> projectMileStoneVM = new List<ProjectMileStoneVM>();
        public List<ProjectRiskVM> projectRiskVM = new List<ProjectRiskVM>();

        public List<ProjectTaskVM>  projectTaskVM = new List<ProjectTaskVM>();

        public List<InvoiceDetailVM> invoiceDetailVM = new List<InvoiceDetailVM>();
        public ProjectInfoVM projectInfo { get; set; }

    }
}
