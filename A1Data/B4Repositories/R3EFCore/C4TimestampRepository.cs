using Iryna501.A1Data.B1Context;
using Iryna501.A1Data.B2Entities;
using Iryna501.A1Data.B4Repositories.R2Interfaces;

namespace Iryna501.A1Data.B4Repositories.R3EfCore
{
    public class C4TimestampRepository : I4TimestampRepository
    {
        private readonly AppDbContext _db;

        public C4TimestampRepository(AppDbContext db)
        {
            _db = db;
        }

        public void Save(E4Timestamp entity)
        {
            _db.Set<E4Timestamp>().Add(entity);
            _db.SaveChanges();
        }

        public List<E4Timestamp> GetAll()
        {
            return _db.Set<E4Timestamp>().OrderByDescending(t => t.Id).ToList();
        }
    }
}
