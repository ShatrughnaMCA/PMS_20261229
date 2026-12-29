using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unity;
using Unity.Extension;

namespace NST.Noida.ERP.PMS.BusinessLogics
{
    public class PMSUnityContainerExtension : UnityContainerExtension
    {
        protected override void Initialize()
        {
            ////AutoMapper
            //var mapper = AutoMapperConfiguration.InitializeAutoMapper().CreateMapper();
            //Container.RegisterInstance<IMapper>(mapper);
            ////HttpClient
            //Container.RegisterType<IHttpClientHelper, HttpClientHelper>();

            Container.RegisterType<IPMSService, PMSService>();
            Container.RegisterType<IPMSReportService, PMSReportService>();
            

        }
    }
}
