using Iryna501.A1Data.B2Entities;

namespace Iryna501.A1Data.B4Repositories.R2Interfaces
{
    public interface I4TimestampRepository
    {
        void Save(E4Timestamp entity);
        List<E4Timestamp> GetAll();
    }
}


