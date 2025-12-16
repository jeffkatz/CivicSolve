using SQLite;
using CivicSolve.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CivicSolve.Data
{
    public class ReportDatabase
    {
        SQLiteAsyncConnection _database;

        async Task Init()
        {
            if (_database is not null)
                return;

            _database = new SQLiteAsyncConnection(Constants.DatabasePath, Constants.Flags);
            await _database.CreateTableAsync<User>();
            await _database.CreateTableAsync<Report>();
            
            // Seed if empty
            var count = await _database.Table<User>().CountAsync();
            if (count == 0)
            {
                await _database.InsertAsync(new User { Name = "Citizen John", Role = "Citizen", Contact = "john@example.com" });
                await _database.InsertAsync(new User { Name = "Admin Sarah", Role = "Admin", Contact = "sarah@muni.gov.za" });
                
                // Seed some reports
                 await _database.InsertAsync(new Report { 
                    Title = "Deep Pothole on Jan Smuts",
                    DefectType = "Pothole",
                    Description = "Large pothole causing traffic slowdown.",
                    Latitude = -33.9258,
                    Longitude = 18.4232,
                    Status = "InProgress",
                    CreatedAt = DateTime.Now.AddDays(-2),
                    UserId = 1 
                });
            }
        }

        public async Task<List<Report>> GetReportsAsync()
        {
            await Init();
            return await _database.Table<Report>().ToListAsync();
        }

        public async Task<List<Report>> GetReportsByUserAsync(int userId)
        {
            await Init();
            return await _database.Table<Report>().Where(r => r.UserId == userId).ToListAsync();
        }

        public async Task<Report> GetReportAsync(int id)
        {
            await Init();
            return await _database.Table<Report>().Where(i => i.Id == id).FirstOrDefaultAsync();
        }

        public async Task<int> SaveReportAsync(Report report)
        {
            await Init();
            if (report.Id != 0)
                return await _database.UpdateAsync(report);
            else
                return await _database.InsertAsync(report);
        }

        public async Task<int> SaveUserAsync(User user)
        {
            await Init();
            if (user.Id != 0)
                return await _database.UpdateAsync(user);
            else
                return await _database.InsertAsync(user);
        }
        
        public async Task<User> GetUserByEmailAsync(string email) {
             await Init();
             return await _database.Table<User>().Where(u => u.Contact == email).FirstOrDefaultAsync();
        }
        
        // Helper to get logic for Map
        public async Task<List<Report>> GetNearbyReportsAsync() {
             await Init();
             // Return all for now, clustering handled by UI
             return await _database.Table<Report>().ToListAsync();
        }
    }
}
