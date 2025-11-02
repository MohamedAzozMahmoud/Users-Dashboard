using Users_Dashboard.Models;

namespace Users_Dashboard.Interfaces
{
    public interface IUser
    {
        public User Add(User user); 
        public void Update(User user);
        public void Delete(int id);
        public User GetUserById(int Id);
        public List<User> GetAllUsers();
        public int Save();
    }
}
