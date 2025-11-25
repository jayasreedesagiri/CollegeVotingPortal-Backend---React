using College_Voting_Portal.Models;
using College_Voting_Portal.Enum;
using Microsoft.EntityFrameworkCore;
using College_Voting_Portal.RepositoryInterface;

namespace College_Voting_Portal.Repositories
{
    public class ElectionRepository : IElectionRepository
    {
        private readonly VotingDbContext _context;

        public ElectionRepository(VotingDbContext context)
        {
            _context = context;
        }

        public async Task<Election?> GetByIdAsync(int id)
        {
            return await _context.Elections.FindAsync(id);
        }

        public async Task<List<Election>> GetAllAsync()
        {
            return await _context.Elections.ToListAsync();
        }

        public async Task<List<Election>> GetActiveAsync()
        {
            var now = DateTime.Now;
            return await _context.Elections
                .Where(e => e.IsActive && now >= e.StartDate && now <= e.EndDate)
                .ToListAsync();
        }

        public async Task<List<Election>> GetActiveByDepartmentAsync(Department department)
        {
            var now = DateTime.Now;
            return await _context.Elections
                .Where(e => e.IsActive && e.Department == department && now >= e.StartDate && now <= e.EndDate)
                .ToListAsync();
        }

        public async Task<List<Election>> GetUpcomingAsync()
        {
            var now = DateTime.Now;
            return await _context.Elections
                .Where(e => e.IsActive && now < e.StartDate)
                .ToListAsync();
        }

        public async Task<List<Election>> GetUpcomingByDepartmentAsync(Department department)
        {
            var now = DateTime.Now;
            return await _context.Elections
                .Where(e => e.IsActive && e.Department == department && now < e.StartDate)
                .ToListAsync();
        }

        public async Task<List<Election>> GetCompletedAsync()
        {
            var now = DateTime.Now;
            return await _context.Elections
                .Where(e => e.EndDate < now)
                .ToListAsync();
        }

        public async Task<List<Election>> GetCompletedByDepartmentAsync(Department department)
        {
            var now = DateTime.Now;
            return await _context.Elections
                .Where(e => e.Department == department && e.EndDate < now)
                .ToListAsync();
        }

        public async Task<List<Election>> GetByDepartmentAsync(Department department)
        {
            return await _context.Elections
                .Where(e => e.Department == department)
                .ToListAsync();
        }

        public async Task<Election> AddAsync(Election election)
        {
            _context.Elections.Add(election);
            await _context.SaveChangesAsync();
            return election;
        }

        public async Task<Election> UpdateAsync(Election election)
        {
            _context.Elections.Update(election);
            await _context.SaveChangesAsync();
            return election;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var election = await GetByIdAsync(id);
            if (election == null) return false;

            _context.Elections.Remove(election);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<Election>> GetFilteredElectionsAsync(string? search = null, string? status = null, string? department = null)
        {
            var query = _context.Elections.AsQueryable();
            var now = DateTime.Now;
            
            // Debug: Show all elections before filtering
            var debugElections = await query.ToListAsync();
            Console.WriteLine($"Total elections before filtering: {debugElections.Count}");
            foreach (var e in debugElections)
            {
                Console.WriteLine($"Election: {e.Title} - Department: {e.Department}");
            }
            
            // Reset query
            query = _context.Elections.AsQueryable();
            
            // Debug: Log all elections and their departments
            var allElections = await _context.Elections.ToListAsync();
            Console.WriteLine($"Total elections in DB: {allElections.Count}");
            foreach (var e in allElections)
            {
                Console.WriteLine($"Election: {e.Title} - Department: {e.Department} ({(int)e.Department})");
            }

            // Apply search filter
            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(e => (e.Title != null && e.Title.Contains(search)) || (e.Position != null && e.Position.Contains(search)));
            }

            // Apply status filter
            if (!string.IsNullOrWhiteSpace(status) && status != "all")
            {
                switch (status.ToLower())
                {
                    case "not-started":
                        query = query.Where(e => now < e.RegistrationStart);
                        break;
                    case "registration":
                        query = query.Where(e => now >= e.RegistrationStart && now <= e.RegistrationEnd);
                        break;
                    case "approval":
                        query = query.Where(e => now > e.RegistrationEnd && now < e.StartDate);
                        break;
                    case "voting":
                        query = query.Where(e => now >= e.StartDate && now <= e.EndDate);
                        break;
                    case "ended":
                        query = query.Where(e => now > e.EndDate);
                        break;
                }
            }

            // Apply department filter
            if (!string.IsNullOrWhiteSpace(department) && department != "all")
            {
                Console.WriteLine($"Filtering by department: {department}");
                
                // Map department string to enum
                Department? deptEnum = department.ToUpper() switch
                {
                    "CSE" => Department.CSE,
                    "ECE" => Department.ECE,
                    "EEE" => Department.EEE,
                    "MECH" => Department.MECH,
                    "CIVIL" => Department.CIVIL,
                    "IT" => Department.IT,
                    _ => null
                };
                
                if (deptEnum.HasValue)
                {
                    Console.WriteLine($"Mapped to enum: {deptEnum.Value}");
                    query = query.Where(e => e.Department == deptEnum.Value);
                }
                else
                {
                    Console.WriteLine($"Could not map department: {department}");
                }
            }

            return await query.OrderByDescending(e => e.StartDate).ToListAsync();
        }
    }
}