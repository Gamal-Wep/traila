using Microsoft.EntityFrameworkCore;
using TrailA.Models;
using TrailA.Repo.INterfac;

namespace TrailA.Repo.Implmintaion
{
    public class DriverRepo:IDriver
    {
        private readonly AppDbContext _db;
        public DriverRepo(AppDbContext db)
        {
            _db = db;
        }

        public void AddDriver(Driver driver)
        {
           _db.DriverS.Add(driver);
            _db.SaveChanges();
        }

        public List<Driver> GetAll()
        {
            return _db.DriverS.Include(s=>s.user).ToList();
        }

        public Driver GetById(int id)
        {
           var i = _db.DriverS.FirstOrDefault(s=>s.DriverId == id);
            return i;
        }
        public void Saved()
        {
            _db.SaveChanges();
        }
    }
}
