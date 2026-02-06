using Microsoft.EntityFrameworkCore;
using UserManagment.Contracts.Repository;
using UserManagment.Models;

namespace UserManagment.Contracts.Implemention
{
    public class UserImplement : IRepository<User>
    {
        UserContext userContext;
        public UserImplement()
        {
            userContext = new();
        }
        public void Create(User obj)
        {
            if(obj is not null)
            {
                userContext.Users.Add(obj);
            }

        }

        public void Delete(int id)
        {
            User user = GetById(id);
            if (user != null)   
            {
                userContext.Remove(user);
            }
        }

        public List<User> GetAll(int page = 1, int pageSize = 5)
        {
            return userContext.Users
                .Skip(((page - 1) * pageSize)).Take(pageSize)
                .ToList();//casting Dbset -->list
        }

        public User GetById(int id)
        {
            if (id is not 0 || id != -1)
            {
                return userContext.Users.FirstOrDefault(u => u.Id == id);
            }
            return null;
        }

        public void Save()
        {
            userContext.SaveChanges();
        }

        public void Upadte(User obj)
        {
            userContext.Update(obj);
        }

    }
}
