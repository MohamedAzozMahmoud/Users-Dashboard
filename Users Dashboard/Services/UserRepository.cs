using Users_Dashboard.Context;
using Users_Dashboard.Interfaces;
using Users_Dashboard.Models;

namespace Users_Dashboard.Services
{
    public class UserRepository :IUser
    {
        private readonly AppDbContext context;

        public UserRepository(AppDbContext _context)
        {
            context = _context;
        }

        public User Add(User user)
        {
            context.Users.Add(user);
            return user;
        }

        public void Delete(int id)
        {
            User user =GetUserById(id);
            context.Users.Remove(user);
        }

        public List<User> GetAllUsers()
        {
            return context.Users.ToList();
        }

        public User GetUserById(int Id)
        {
            return context.Users.FirstOrDefault(x => x.Id == Id);
        }

        public void Update(User user)
        {
            context.Users.Update(user);
        }
        public int Save()
        {
            return context.SaveChanges();
        }
    }
}
