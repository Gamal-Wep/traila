using Microsoft.EntityFrameworkCore;
using TrailA.Models;
using TrailA.Repo.INterfac;

namespace TrailA.Repo.Implmintaion
{
    public class VehicleTypeRepo:IVehicleType
    {
        private readonly AppDbContext _db;
        public VehicleTypeRepo(AppDbContext db) 
        {
            _db = db;
        }

        public void Add(VehicleType vehicleType)
        {
           
                _db.VehicleTypes.Add(vehicleType);
                _db.SaveChanges();
        }

        public List<VehicleType> getall()
        {
            return _db.VehicleTypes.Include(s=>s.Users).ToList();   

        }
    }
}
