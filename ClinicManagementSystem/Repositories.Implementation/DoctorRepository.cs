using ClinicManagementSystem.Contexts;
using ClinicManagementSystem.Entities;
using ClinicManagementSystem.Repositories.Contract;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagementSystem.Repositories.Implementation
{
    public class DoctorRepository:GenericRepository<Doctor>,IDoctorRepository
    {
        public DoctorRepository(ClinicDbContext dbContext) : base(dbContext)
        {

        }
        public async Task<IEnumerable<Doctor>> GetAllWithClinicAsync(CancellationToken ct = default)
      => await _dbContext.Doctors.AsNoTracking()
                  .Include(d => d.Clinic)
                  .OrderBy(d => d.FullName)
                  .ToListAsync(ct);

        public Task<Doctor?> GetByIdWithClinicAsync(int id, CancellationToken ct = default)
            => _dbContext.Doctors.Include(d => d.Clinic).FirstOrDefaultAsync(d => d.Id == id, ct);
    }
}
