using System.Web.Mvc;

namespace NST.Noida.ERP.PMS.Web.Areas.ProjectStatus
{
    public class ProjectStatusAreaRegistration : AreaRegistration 
    {
        public override string AreaName 
        {
            get 
            {
                return "ProjectStatus";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context) 
        {
            context.MapRoute(
                "ProjectStatus_default",
                "ProjectStatus/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}