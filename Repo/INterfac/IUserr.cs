using TrailA.Models;

namespace TrailA.Repo.INterfac
{
    public interface IUserr
    {
        public void Add(User user);
        public void Remove(User user);  
        public void Edit(User u);
        public List<User> GetAll(); 
        public User GetById(int id);
        public List<User> Serche(string email);
    }
}
