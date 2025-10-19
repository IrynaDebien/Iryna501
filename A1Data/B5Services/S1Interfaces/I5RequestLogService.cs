using System.Threading.Tasks;
using Iryna501.A1Data.B2Entities;

namespace Iryna501.A1Data.B5Services.S1Interfaces
{
    public interface I5RequestLogService
    {
        Task SaveAsync(E5RequestLog log);
    }
}
