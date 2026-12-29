using System.Web.Http;
using Unity;
using Unity.WebApi;
using NST.Noida.ERP.PMS.BusinessLogics.ProjectTasksService;
using NST.Noida.ERP.PMS.BusinessLogics.ProjectServices;
using NST.Noida.ERP.PMS.BusinessLogics.GeneralService;
using NST.Noida.ERP.PMS.BusinessLogics.GeneralServices;
using NST.Noida.ERP.PMS.BusinessLogics.ProjectRiskServices;
using NST.Noida.ERP.PMS.BusinessLogics.ProjectMilestoneService;
using NST.Noida.ERP.PMS.BusinessLogics.ProjectClosureServices;
using NST.Noida.ERP.PMS.BusinessLogics.ProjectPaymentServices;
using NST.Noida.ERP.PMS.BusinessLogics.ProjectOverViewServices;
using NST.Noida.ERP.PMS.BusinessLogics.WorkCircleServices;
using NST.Noida.ERP.PMS.BusinessLogics;

namespace NST.Noida.ERP.PMS.API
{
    public static class UnityConfig
    {
        public static void RegisterComponents()
        {
            var container = new UnityContainer();
            
            RegisterType(container);

            GlobalConfiguration.Configuration.DependencyResolver = new UnityDependencyResolver(container);
        }

        public static void RegisterType(UnityContainer container)
        {
            // register all your components with the container here
            // it is NOT necessary to register your controllers
            container.RegisterType<IProjectTasksService, ProjectTasksService>();
            container.RegisterType<IProjectService, ProjectService>();
            container.RegisterType<IGeneralService, GeneralService>();
            container.RegisterType<IProjectRiskService, ProjectRiskService>();
            container.RegisterType<IProjectMilestoneService, ProjectMilestoneService>();
            container.RegisterType<IProjectClosureService, ProjectClosureService>();
            container.RegisterType<IPaymentService, PaymentService>();
            container.RegisterType<IProjectOverViewServices, ProjectOverViewServices>();
            container.RegisterType<IWorkCircleService, WorkCircleService>();

            container.RegisterType<IPMSService, PMSService>();
        }
    }
}