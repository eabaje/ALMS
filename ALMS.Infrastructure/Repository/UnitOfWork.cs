using ALMS.Core.Interfaces.IRepository;
using ALMS.Core.Interfaces.IUnitOfWork;
using ALMS.Core.Models;
using ALMS.Infrastructure.DbContexts;
using Microsoft.EntityFrameworkCore;
using SendGrid.Helpers.Mail;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALMS.Infrastructure.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _db;
        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

        public DbContext Context => _db;


        // Provide the EF Core DbContext to external callers (like DynamicSqlHelper)
      // public ApplicationDbContext Context => _db;
        public IRepository<Approval> Approvals { get; }
        public IRepository<Asset> Assets { get; }
        public IRepository<AssetGroup> AssetGroups { get; }
        public IRepository<AssetSubGroup> AssetSubGroups { get; }
        public IRepository<Incident> Incidents { get; }
        public IRepository<Job> Jobs { get; }
        public IRepository<JobReview> JobReviews { get; }
        public IRepository<JobResult> JobResults { get; }
        public IRepository<Maintenance> Maintenances { get; }
        public IRepository<CoC> CoCs { get; }
        public IRepository<CoCSample> CoCSamples { get; }
        public IRepository<CoCParameter> CoCParameters { get; }
        public IRepository<Purchase> Purchases { get; }
        public IRepository<Schedule> Schedules { get; }
        public IRepository<Supplier> Suppliers { get; }

        public IRepository<CoCParameterConstant> CoCParameterConstants { get; }

        public IRepository<Upload> Uploads { get; }
        public IRepository<ChdGlobal> ChdGlobals { get; }
        public IRepository<Global> Globals { get; }
        public IRepository<Customer> Customers { get; }
        public IRepository<Employee> Employees { get; }

        public IRepository<States> States { get; }
        public IRepository<ApplicationUser> Users { get; }

        public IRepository<ApplicationUserRole> UserRoles { get; }

        public IRepository<ApplicationRole> Roles { get; }

        public IRepository<Notifications> Notifications { get; }

        public UnitOfWork(ApplicationDbContext db
            
        )
        {
            _db = db;
       // _contextFactory = contextFactory;
//IDbContextFactory<ApplicationDbContext> contextFactory
            Approvals = new Repository<Approval>(_db);
            AssetGroups = new Repository<AssetGroup>(_db);
            AssetSubGroups = new Repository<AssetSubGroup>(_db);
            Assets = new Repository<Asset>(_db);
            Jobs = new Repository<Job>(_db);
            JobReviews = new Repository<JobReview>(_db);
            JobResults = new Repository<JobResult>(_db);
            Incidents = new Repository<Incident>(_db);
            CoCs = new Repository<CoC>(_db);
            CoCParameters = new Repository<CoCParameter>(_db);
            CoCSamples = new Repository<CoCSample>(_db);
            CoCParameterConstants = new Repository<CoCParameterConstant>(_db);
            Customers = new Repository<Customer>(_db);
            Purchases = new Repository<Purchase>(_db);
            Schedules = new Repository<Schedule>(_db);
            Suppliers = new Repository<Supplier>(_db);
            ChdGlobals = new Repository<ChdGlobal>(_db);
            Globals = new Repository<Global>(_db);
            Employees = new Repository<Employee>(_db);
            Users = new Repository<ApplicationUser>(_db);
            UserRoles = new Repository<ApplicationUserRole>(_db);
            Roles = new Repository<ApplicationRole>(_db);
            Notifications = new Repository<Notifications>(_db);
            Uploads = new Repository<Upload>(_db);







        }

        public async Task AddRangeAsync(IEnumerable<object> entities)
        {
            foreach (var entity in entities)
            {
                await _db.AddAsync(entity);
            }
        }

        // ✅ NEW: Safe SQL Execution Method
        // ✅ PostgreSQL-safe raw SQL query executor
        public async Task<IEnumerable<T>> ExecuteSqlQueryAsync<T>(string sql, params object[] parameters)
        {
           // await using var db = _contextFactory.CreateDbContext();

            // Use Database.SqlQueryRaw for non-entity types (e.g. string, int)
            var result = await _db.Database
                .SqlQueryRaw<T>(sql, parameters)
                .ToListAsync();

            return result;
        }

        public async Task<IEnumerable<T>> ExecuteSqlAsync<T>(string sql)
        {
            // await using var db = _contextFactory.CreateDbContext();

            // Use Database.SqlQueryRaw for non-entity types (e.g. string, int)
            var result = await _db.Database
                .SqlQueryRaw<T>(sql)
                .ToListAsync();

            return result;
        }

        public async Task<int> SaveChangesAsync() => await _db.SaveChangesAsync();

        public void Dispose() => _db.Dispose();
        
    }
}
