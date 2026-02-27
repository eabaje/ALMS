using ALMS.Core.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ALMS.Infrastructure.DbContexts
{
    public class ApplicationDbContext : IdentityDbContext<
        ApplicationUser,
        ApplicationRole,
        string,
        IdentityUserClaim<string>,
        ApplicationUserRole,
        IdentityUserLogin<string>,
        IdentityRoleClaim<string>,
        IdentityUserToken<string>>

    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options,

            IHttpContextAccessor httpContextAccessor

            ) : base(options) 
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public DbSet<AuditLog> AuditLogs { get; set; }


        public  DbSet<Approval> Approvals { get; set; }
        // public  DbSet<User> Users { get; set; }
        public  DbSet<Asset> Assets { get; set; }
        public  DbSet<AssetGroup> AssetGroups { get; set; }
        public  DbSet<AssetSubGroup> AssetSubGroups { get; set; }
        public  DbSet<Incident> Incidents { get; set; }
        public  DbSet<Job> Jobs { get; set; }
        public  DbSet<JobReview> JobReviews { get; set; }
        public  DbSet<JobResult> JobResults { get; set; }
        public  DbSet<Maintenance> Maintenances { get; set; }
        public  DbSet<CoC>CoCs { get; set; }
        public  DbSet<CoCSample> CoCSamples { get; set; }
        public  DbSet<CoCParameter> CoCParameters { get; set; }
        public  DbSet<Purchase> Purchases { get; set; }
        public  DbSet<Schedule> Schedules { get; set; }
        public  DbSet<Supplier> Suppliers { get; set; }
        // public  DbSet<User> User { get; set; }
        public  DbSet<CoCParameterConstant> CoCParameterConstants { get; set; }
        public DbSet<States> States { get; set; }
        public  DbSet<Upload> Uploads { get; set; }
        public  DbSet<ChdGlobal> ChdGlobals { get; set; }
        public  DbSet<Global> Globals { get; set; }
     //   public  DbSet<Customer> Customers { get; set; }
        public DbSet<Notifications> Notifications { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

			base.OnModelCreating(modelBuilder);

            //modelBuilder.Entity<Category>().HasData(
            //             new Category { Id = 1, Name = "Action", DisplayOrder = 1 },
            //             new Category { Id = 2, Name = "SciFi", DisplayOrder = 2 },
            //             new Category { Id = 3, Name = "History", DisplayOrder = 3 }
            //             );
            modelBuilder.Entity<ApplicationUserRole>(userRole =>
            {
                userRole.HasKey(ur => new { ur.UserId, ur.RoleId });

                userRole.HasOne(ur => ur.Users)
                    .WithMany(u => u.UserRoles)
                    .HasForeignKey(ur => ur.UserId)
                    .IsRequired();

                userRole.HasOne(ur => ur.Roles)
                    .WithMany(r => r.UserRoles)
                    .HasForeignKey(ur => ur.RoleId)
                    .IsRequired();
            });
        }

        public async Task<int> SaveChangesAsync()
        {
            // Extract user info from HttpContext
            string? userName = _httpContextAccessor.HttpContext?.User?.Identity?.Name
                               ?? "System";
            string? ipAddress = _httpContextAccessor.HttpContext?.Connection?.RemoteIpAddress?.ToString()
                                ?? "Unknown";

            var auditEntries = new List<AuditLog>();
            var changeTime = DateTime.UtcNow;

            // Capture all relevant entity changes
            foreach (var entry in ChangeTracker.Entries()
                .Where(e => e.State is EntityState.Added or EntityState.Modified or EntityState.Deleted))
            {
                auditEntries.AddRange(GetAuditRecordsForChange(entry, userName, ipAddress, changeTime));
            }

            // Save primary entity changes first
            var result = await base.SaveChangesAsync();

            // Save audit records
            if (auditEntries.Any())
            {
                AuditLogs.AddRange(auditEntries);
                await base.SaveChangesAsync();
            }

            return result;
        }

        private List<AuditLog> GetAuditRecordsForChange(EntityEntry entry, string userName, string ipAddress, DateTime changeTime)
        {
            var result = new List<AuditLog>();

            var entityType = entry.Context.Model.FindEntityType(entry.Entity.GetType());
            var tableName = entityType?.GetTableName() ?? entry.Entity.GetType().Name;
            var keyName = entityType?.FindPrimaryKey()?.Properties?.FirstOrDefault()?.Name;
            var keyValue = keyName != null ? entry.Property(keyName).CurrentValue?.ToString() : Guid.NewGuid().ToString();

            var auditableProps = entry.Entity.GetType()
                .GetProperties()
                .Where(p => Attribute.IsDefined(p, typeof(AuditableAttribute)))
                .Select(p => p.Name)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            if (entry.State == EntityState.Added)
            {
                var deltas = new List<AuditDelta>();
                foreach (var prop in entry.Properties)
                {
                    if (auditableProps.Count > 0 && !auditableProps.Contains(prop.Metadata.Name))
                        continue;

                    deltas.Add(new AuditDelta
                    {
                        FieldName = prop.Metadata.Name,
                        ValueBefore = "(null)",
                        ValueAfter = prop.CurrentValue?.ToString()
                    });
                }

                result.Add(new AuditLog
                {
                    AuditLogID = Guid.NewGuid(),
                    IPAddress = ipAddress,
                    UserName = userName,
                    EventDate = changeTime,
                    EventType = "CREATE",
                    TableName = tableName,
                    RecordID = keyValue,
                    ColumnName = "ALL",
                    OriginalValue = "None",
                    NewValue = JsonConvert.SerializeObject(deltas)
                });
            }
            else if (entry.State == EntityState.Deleted)
            {
                result.Add(new AuditLog
                {
                    AuditLogID = Guid.NewGuid(),
                    IPAddress = ipAddress,
                    UserName = userName,
                    EventDate = changeTime,
                    EventType = "DELETE",
                    TableName = tableName,
                    RecordID = keyValue,
                    ColumnName = "ALL",
                    OriginalValue = JsonConvert.SerializeObject(entry.OriginalValues.ToObject()),
                    NewValue = null
                });
            }
            else if (entry.State == EntityState.Modified)
            {
                foreach (var prop in entry.Properties)
                {
                    if (!prop.IsModified)
                        continue;

                    if (auditableProps.Count > 0 && !auditableProps.Contains(prop.Metadata.Name))
                        continue;

                    var originalValue = prop.OriginalValue?.ToString();
                    var currentValue = prop.CurrentValue?.ToString();

                    if (originalValue != currentValue)
                    {
                        result.Add(new AuditLog
                        {
                            AuditLogID = Guid.NewGuid(),
                            IPAddress = ipAddress,
                            UserName = userName,
                            EventDate = changeTime,
                            EventType = "UPDATE",
                            TableName = tableName,
                            RecordID = keyValue,
                            ColumnName = prop.Metadata.Name,
                            OriginalValue = originalValue,
                            NewValue = currentValue
                        });
                    }
                }
            }

            return result;
        }

        [AttributeUsage(AttributeTargets.Property)]
        public class AuditableAttribute : Attribute { }
    }

 }
    

