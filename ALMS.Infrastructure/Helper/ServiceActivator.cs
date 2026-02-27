using ALMS.Core.Interfaces.IUnitOfWork;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALMS.Infrastructure.Helper
{
    public static class ServiceActivator
    {
        private static IServiceProvider? _serviceProvider;

        // Called during app startup
        public static void Configure(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }
        public static IUnitOfWork GetUnitOfWork()
        {
            if (_serviceProvider == null)
                throw new InvalidOperationException("ServiceActivator not configured.");

            var scope = _serviceProvider.CreateScope();
            return scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
        }
        // Retrieve a required service safely
        //public static T GetService<T>() where T : notnull
        //{
        //    if (_serviceProvider == null)
        //        throw new InvalidOperationException("ServiceActivator has not been configured. Call Configure() during app startup.");

        //    return _serviceProvider.GetRequiredService<T>();
        //}

        //// Retrieve optional service (returns null if not found)
        //public static T? GetOptionalService<T>() where T : class
        //{
        //    return _serviceProvider?.GetService<T>();
        //}

    }
}
