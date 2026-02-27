using ALMS.Infrastructure.DbContexts;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALMS.Infrastructure.Helper
{
    public static class DbContextHelper
    {
        private static IServiceProvider? _provider;

        public static void Configure(IServiceProvider provider) => _provider = provider;

        public static async Task<TResult> WithDbAsync<TResult>(Func<ApplicationDbContext, Task<TResult>> action)
        {
            if (_provider == null)
                throw new InvalidOperationException("DbContextHelper not configured.");

            await using var scope = _provider.CreateAsyncScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            return await action(context);
        }
    }
}
