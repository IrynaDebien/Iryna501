using Iryna501.A1Data.B1Context;
using Iryna501.A1Data.B2Entities;
using Iryna501.A1Data.B5Services.S1Interfaces;
using System.Threading.Tasks;

namespace Iryna501.A1Data.B5Services.S2Services
{
    public class S5RequestLogService : I5RequestLogService
    {
        private readonly AppDbContext _context;

        public S5RequestLogService(AppDbContext context)
        {
            _context = context;
        }

        public async Task SaveAsync(E5RequestLog log)
        {
            _context.RequestLogs.Add(log);
            await _context.SaveChangesAsync();
        }
    }
}
