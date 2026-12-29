using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NST.Noida.ERP.PMS.Common
{
    public class MapperService
    {
        // go to Home Controller to view the implementation
        public class AutoMapperGenericsHelper<TSource, TDestination>
        {
            public static List<TDestination> ConvertToListViewEntity(List<TSource> model)
            {
                var config = new MapperConfiguration(cfg =>
                {
                    cfg.CreateMap<TSource, TDestination>();
                });

                IMapper mapper = config.CreateMapper();
                var mappedResult = mapper.Map<List<TSource>, List<TDestination>>(model);
                return mappedResult;
            }

            public static TDestination ConvertToSingleViewEntity(TSource model)
            {
                var config = new MapperConfiguration(cfg =>
                {
                    cfg.CreateMap<TSource, TDestination>();
                });

                IMapper mapper = config.CreateMapper();
                var mappedResult = mapper.Map<TSource, TDestination>(model);
                return mappedResult;
            }

            public static TDestination MappingToEdit(TSource model , TDestination destination)
            {
                var config = new MapperConfiguration(cfg =>
                {
                    cfg.CreateMap<TSource, TDestination>();
                });

                IMapper mapper = config.CreateMapper();
                var mappedResult = mapper.Map<TSource, TDestination>(model, destination);
                return mappedResult;
            }
        }
    }
}


// to call this mapper class use this expression
// "source" is the data returned from the DB or to be inserted in the DB ( it can be in the form of List or single object)
// var result = MapperService.AutoMapperGenericsHelper<Employee, EmployeeModel>.ConvertToSingleViewEntity(source);
