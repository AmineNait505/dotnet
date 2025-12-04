using Misty.Models;

namespace Misty.DataAccess.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _db;

        public IRepository<Artist> Artist { get; private set; }
        public IRepository<Album> Album { get; private set; }
        public IRepository<Genre> Genre { get; private set; }

        public UnitOfWork(ApplicationDbContext db)
        {
            _db = db;
            Artist = new Repository<Artist>(_db);
            Album = new Repository<Album>(_db);
            Genre = new Repository<Genre>(_db);
        }

        public void Save()
        {
            _db.SaveChanges();
        }
    }
}
