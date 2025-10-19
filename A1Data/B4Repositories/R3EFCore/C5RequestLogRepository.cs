using Iryna501.A1Data.B1Context;
using Iryna501.A1Data.B2Entities;
using Iryna501.A1Data.B4Repositories.R2Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Iryna501.A1Data.B4Repositories.R3EFCore
{
    public class C5RequestLogRepository : IBaseRepository<E5RequestLog>
    {
        private readonly AppDbContext _context;

        public C5RequestLogRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<E5RequestLog>> GetAllAsync()
        {
            return await _context.RequestLogs.OrderByDescending(r => r.Timestamp).ToListAsync();
        }

        public async Task<E5RequestLog> GetByIdAsync(Guid id)
        {
            return await _context.RequestLogs.FindAsync(id);
        }

        public async Task AddAsync(E5RequestLog entity)
        {
            _context.RequestLogs.Add(entity);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(E5RequestLog entity)
        {
            _context.RequestLogs.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await _context.RequestLogs.FindAsync(id);
            if (entity != null)
            {
                _context.RequestLogs.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}