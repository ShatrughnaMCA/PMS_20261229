using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NST.Noida.ERP.PMS.Web.Areas.ProjectClosure
{
    public class ProjectClosureAreaRegistration:AreaRegistration
    {
        public override string AreaName
        {
            get
            {
                return "ProjectClosure";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapRoute(
                "ProjectClosure_default",
                "ProjectClosure/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}