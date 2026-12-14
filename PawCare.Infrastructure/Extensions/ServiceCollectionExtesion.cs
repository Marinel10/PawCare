namespace PawCare.Infrastructure.Extensions
{
    using Microsoft.AspNetCore.Mvc.Diagnostics;
    using System.Security.AccessControl;

    using Microsoft.Extensions.DependencyInjection;
    using System.Reflection;


    using PawCare.Data.Repository.Common;
    using PawCare.Data.Repository.Contracts.Common;


    public static class ServiceCollectionExtesion
    {

        public static IServiceCollection AutoRegisterRepositoryAssebmly(this IServiceCollection servicecollection, Assembly repositoryassebly)
        {
            IEnumerable<Type> repositoryTypes = repositoryassebly
                .GetTypes()
                .Where(t =>
                    t.BaseType != null &&
                    t.BaseType.IsGenericType &&
                    !t.IsAbstract &&
                    (
                        t.BaseType.GetGenericTypeDefinition() == typeof(BaseRepository<>) ||
                        t.BaseType.GetGenericTypeDefinition() == typeof(BaseSoftDeleteableRepository<>)
                    ))
                .ToArray();



            foreach (Type repositoryType in repositoryTypes)
            {
                Type? interfaceType = repositoryType
                    .GetInterfaces()
                    .SingleOrDefault(it => !it.IsGenericType &&
                    (it.GetInterfaces().Any(baseit => baseit.IsGenericType &&
                        (baseit.GetGenericTypeDefinition() == typeof(IRepository<>) ||
                        baseit.GetGenericTypeDefinition() == typeof(ISoftDeleteableRepository<>) ))));

                if (interfaceType != null)
                {
                    servicecollection.AddScoped(interfaceType, repositoryType);

                }
            }

            return servicecollection;
        }



    }
}
