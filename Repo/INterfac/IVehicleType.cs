using TrailA.Models;

namespace TrailA.Repo.INterfac
{
    public interface IVehicleType
    {
        public List<VehicleType> getall();
        public void Add(VehicleType vehicleType);

    }
}
