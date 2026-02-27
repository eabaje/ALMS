using ALMS.Infrastructure.DbContexts;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Data;
using System.Threading.Tasks;

namespace ALMS.Infrastructure.Helper
{
  
    public class CreatedByUpdater
    {
        private readonly ApplicationDbContext _context;

        public CreatedByUpdater(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task UpdateCreatedByAsync()
        {
            var connection = _context.Database.GetDbConnection();
            await connection.OpenAsync();

            var command = connection.CreateCommand();
            command.CommandText = @"
                SELECT table_name 
                FROM information_schema.columns 
                WHERE column_name = 'UpdatedBy' 
                AND table_schema = 'public';";

            var tablesWithCreatedBy = new List<string>();

            using (var reader = await command.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    tablesWithCreatedBy.Add(reader.GetString(0));
                }
            }

            Console.WriteLine($"Found {tablesWithCreatedBy.Count} tables with 'CreatedBy' column.");

            foreach (var tableName in tablesWithCreatedBy)
            {
                Console.WriteLine($"Processing table: {tableName}...");

                // Update the CreatedBy value using a subquery that matches username/email to user ID
                var updateSql = $@"
                    UPDATE public.""{tableName}"" AS t
                    SET ""UpdatedBy"" = u.""Id""
                    FROM ""AspNetUsers"" AS u
                    WHERE t.""UpdatedBy"" = u.""UserName"" 
                       OR t.""UpdatedBy"" = u.""Email"";";

                using var updateCommand = connection.CreateCommand();
                updateCommand.CommandText = updateSql;

                var rowsAffected = await updateCommand.ExecuteNonQueryAsync();
                Console.WriteLine($"✅ Updated {rowsAffected} rows in {tableName}.");
            }

            await connection.CloseAsync();
            Console.WriteLine("🎉 CreatedBy column updates completed successfully.");
        }
    }
}
