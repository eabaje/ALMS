using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ALMS.Core.Interfaces.IRepository;
using ALMS.Core.Models;

namespace ALMS.Core.Interfaces.IUnitOfWork
{
    public interface  IUnitOfWork : IDisposable
    {
        // The EF Core DbContext
        DbContext Context { get; }

        IRepository<Approval> Approvals  { get; }
        IRepository<Asset> Assets  { get; }
        IRepository<AssetGroup> AssetGroups  { get; }
        IRepository<AssetSubGroup> AssetSubGroups  { get; }
        IRepository<Incident> Incidents  { get; }
        IRepository<Job> Jobs  { get; }
        IRepository<JobReview> JobReviews  { get; }
        IRepository<JobResult> JobResults  { get; }
        IRepository<Maintenance> Maintenances  { get; }
        IRepository<CoC> CoCs  { get; }
        IRepository<CoCSample> CoCSamples  { get; }
        IRepository<CoCParameter> CoCParameters  { get; }
        IRepository<Purchase> Purchases  { get; }
        IRepository<Schedule> Schedules  { get; }
        IRepository<Supplier> Suppliers  { get; }
           
        IRepository<CoCParameterConstant> CoCParameterConstants  { get; }

        IRepository<Upload> Uploads  { get; }
        IRepository<ChdGlobal> ChdGlobals  { get; }
        IRepository<Global> Globals  { get; }

        IRepository<Employee> Employees { get; }
        IRepository<Customer> Customers  { get; }
        IRepository<ApplicationUser> Users { get; }
        IRepository<States> States { get; }
        IRepository<ApplicationRole> Roles { get; }

        IRepository<ApplicationUserRole> UserRoles { get; }

        IRepository<Notifications> Notifications { get; }

        //  DbContext Context { get; }
        Task AddRangeAsync(IEnumerable<object> entities);
        Task<int> SaveChangesAsync();
        // ✅ NEW: Safe SQL Execution (read-only operations)
         Task<IEnumerable<T>> ExecuteSqlQueryAsync<T>(string sql, params object[] parameters);


    }
}
