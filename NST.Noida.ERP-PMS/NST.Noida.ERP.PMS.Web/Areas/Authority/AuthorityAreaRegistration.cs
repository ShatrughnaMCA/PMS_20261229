using System.Web.Mvc;

namespace NST.Noida.ERP.PMS.Web.Areas.Authority
{
    public class AuthorityAreaRegistration : AreaRegistration 
    {
        public override string AreaName 
        {
            get 
            {
                return "Authority";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context) 
        {
            context.MapRoute(
                "Authority_default",
                "Authority/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}