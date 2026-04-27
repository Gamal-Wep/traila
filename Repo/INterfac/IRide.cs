using TrailA.Models;

namespace TrailA.Repo.INterfac
{
    public interface IRide
    {
        public void Add(Ride ride);
        public List<Ride> GetAll();

    }
}
