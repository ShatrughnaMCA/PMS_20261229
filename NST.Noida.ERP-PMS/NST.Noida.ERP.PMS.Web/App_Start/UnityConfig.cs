using NST.Noida.ERP.PMS.BusinessLogics;
using NST.Noida.ERP.PMS.Common;
using System.Web.Mvc;
using Unity;
using Unity.Mvc5;

namespace NST.Noida.ERP.PMS.Web
{
    public static class UnityConfig
    {
        public static void RegisterComponents()
        {
			var container = new UnityContainer();

            // register all your components with the container here
            // it is NOT necessary to register your controllers

            // e.g. container.RegisterType<ITestService, TestService>();
            container.RegisterType<ISessionUtility, SessionUtility>();
            container.AddNewExtension<PMSUnityContainerExtension>();
            DependencyResolver.SetResolver(new UnityDependencyResolver(container));
        }
    }
}