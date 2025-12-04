using Misty.Models;

namespace Misty.DataAccess.Repository
{
    public interface IUnitOfWork
    {
        IRepository<Artist> Artist { get; }
        IRepository<Album> Album { get; }
        IRepository<Genre> Genre { get; }
        void Save();
    }
}
