using ALMS.Core.Interfaces.IUnitOfWork;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace ALMS.Infrastructure.Helper
{
    public static class UserHelper
    {

        private static IHttpContextAccessor? _httpContextAccessor;
      
        private static IWebHostEnvironment _env;
        private static ILogger _logger;
        // Called once in Program.cs
        public static void Configure(IHttpContextAccessor httpContextAccessor)
        {
             _httpContextAccessor = httpContextAccessor;
           
           
            // _env = env ?? throw new ArgumentNullException(nameof(env));
            //  _logger = logger ?? throw new ArgumentNullException();
        }
        public static ClaimsPrincipal? CurrentUser => _httpContextAccessor?.HttpContext?.User;

        public static string? GetUserId()
        {
            return CurrentUser?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        }



        public static string? GetUserEmail()
        {
            return CurrentUser?.FindFirst(ClaimTypes.Email)?.Value;
        }

        public static bool IsInRole(string role)
        {
            return CurrentUser?.IsInRole(role) ?? false;
        }


        
        public static bool IsAdminUser()
        {
            var user = _httpContextAccessor?.HttpContext?.User;

            if (user?.Identity?.IsAuthenticated ?? false)
            {
                return user.IsInRole("SysAdmin") || user.IsInRole("LabAdmin");
            }

            return false;
        }



    }
}
