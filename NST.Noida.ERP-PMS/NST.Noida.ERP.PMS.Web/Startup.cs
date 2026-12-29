using Microsoft.Owin;
using Microsoft.Owin.Security.OAuth;
using Owin;
using System;
using System.Web.Http;

//[assembly: OwinStartupAttribute(typeof(NST.Noida.ERP.PMS.Web.Startup))]
[assembly: OwinStartup(typeof(NST.Noida.ERP.PMS.Web.Startup))]
namespace NST.Noida.ERP.PMS.Web
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
