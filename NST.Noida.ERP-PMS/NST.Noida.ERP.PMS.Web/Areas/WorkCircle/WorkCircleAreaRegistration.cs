using System.Web.Mvc;

namespace NST.Noida.ERP.PMS.Web.Areas.WorkCircle
{
    public class WorkCircleAreaRegistration : AreaRegistration 
    {
        public override string AreaName 
        {
            get 
            {
                return "WorkCircle";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context) 
        {
            context.MapRoute(
                "WorkCircle_default",
                "WorkCircle/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}