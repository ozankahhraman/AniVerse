using AniVerse.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace AniVerse.Repostories
{
    public class GenericRepository<T> where T: class, new()
    {
        Context db = new Context();

        public List<T> TList()
        {
            return db.Set<T>().ToList();
        }

        public void TAdd(T t)
        {
            db.Set<T>().Add(t);
            db.SaveChanges();
        }

        public void TRemove(T t)
        {
            db.Set<T>().Remove(t);
            db.SaveChanges();
        }

        public void TUpdate(T t)
        {
            db.Set<T>().Update(t);
            db.SaveChanges();
        }

        public T TGet(int id)
        {
            return db.Set<T>().Find(id);
        }


    }
}
