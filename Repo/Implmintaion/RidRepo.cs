using Microsoft.EntityFrameworkCore;
using TrailA.Models;
using TrailA.Repo.INterfac;

namespace TrailA.Repo.Implmintaion
{
    public class RidRepo:IRide
    {
        private readonly AppDbContext _db;
        public RidRepo(AppDbContext db)
        {
            _db = db;
        }

        public void Add(Ride ride)
        {
           _db.RideS.Add(ride);
           _db.SaveChanges();
 }

        public List<Ride> GetAll()
        {
            return _db.RideS.Include(s=>s.Users).Include(s=>s.Driver).Include(s=>s.VehicleTypes).ToList();

        }
    }
}
