using System.Web.Mvc;

namespace NST.Noida.ERP.PMS.Web.Areas.ProjectTask
{
    public class ProjectTaskAreaRegistration : AreaRegistration 
    {
        public override string AreaName 
        {
            get 
            {
                return "ProjectTask";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context) 
        {
            context.MapRoute(
                "ProjectTask_default",
                "ProjectTask/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}