using System.Web.Mvc;

namespace NST.Noida.ERP.PMS.Web.Areas.General
{
    public class GeneralAreaRegistration : AreaRegistration 
    {
        public override string AreaName 
        {
            get 
            {
                return "General";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context) 
        {
            context.MapRoute(
                "General_default",
                "General/{controller}/{action}/{id}",
                new { action = "ProjectClosure", id = UrlParameter.Optional }
            );
        }
    }
}