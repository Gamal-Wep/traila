using TrailA.Models;
using TrailA.Repo.INterfac;

namespace TrailA.Repo.Implmintaion
{
    public class UserRepo : IUserr
    {
        private readonly AppDbContext _db;
        public UserRepo(AppDbContext db)
        {
            _db = db;
        }

        public void Add(User user)
        {
            _db.UserS.Add(user);
            _db.SaveChanges();

        }
        public List <User> Serche(string Email)
        {
            var i= _db.UserS.AsQueryable();
            if (!string.IsNullOrEmpty(Email))
            {
                i=i.Where(i=>i.Email.Contains(Email));
            }
            return i.ToList();
        }

        public void Edit(User u)
        {
            var i = _db.UserS.Find(u.UserId);
            if (i != null)
            {
                i.Email = u.Email;
                i.Rides = u.Rides;
                i.Name = u.Name;
                i.Password = u.Password;
                i.Role = u.Role;
                i.Phone = u.Phone;
                _db.SaveChanges();

            }
            

        }

        public List<User> GetAll()
        {
            return _db.UserS.ToList();
        }

        public void Remove(User user)
        {

            _db.Remove(user);
            _db.SaveChanges();
        }

        public User GetById(int id)
        {
            var user = _db.UserS.FirstOrDefault(s => s.UserId == id);
            return user;
        }


    }
}