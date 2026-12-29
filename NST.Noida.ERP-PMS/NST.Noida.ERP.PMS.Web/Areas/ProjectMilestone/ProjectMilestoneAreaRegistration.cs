using System.Web.Mvc;

namespace NST.Noida.ERP.PMS.Web.Areas.ProjectMilestone
{
    public class ProjectMilestoneAreaRegistration : AreaRegistration 
    {
        public override string AreaName 
        {
            get 
            {
                return "ProjectMilestone";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context) 
        {
            context.MapRoute(
                "ProjectMilestone_default",
                "ProjectMilestone/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}