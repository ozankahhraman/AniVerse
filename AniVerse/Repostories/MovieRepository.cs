using AniVerse.Data.Context;
using AniVerse.Data.Entity;
using Microsoft.EntityFrameworkCore;

namespace AniVerse.Repostories
{
    public class MovieRepository : GenericRepository<Movie>
    {
        Context db = new Context();
        public List<Movie> GetList()
        {
            return db.Movies
                .Include(m=>m.Categories)
                .ToList();
        }
    }
}
