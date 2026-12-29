using System.Web.Mvc;

namespace NST.Noida.ERP.PMS.Web.Areas.ProjectRisk
{
    public class ProjectRiskAreaRegistration : AreaRegistration 
    {
        public override string AreaName 
        {
            get 
            {
                return "ProjectRisk";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context) 
        {
            context.MapRoute(
                "ProjectRisk_default",
                "ProjectRisk/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}