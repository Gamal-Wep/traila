using TrailA.Models;

namespace TrailA.Repo.INterfac
{
    public interface IDriver
    {

        public List<Driver> GetAll();
        public void AddDriver(Driver driver);
        public Driver GetById(int id);
        public void Saved();
    }
}
