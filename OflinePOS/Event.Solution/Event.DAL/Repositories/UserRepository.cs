using Event.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Event.DAL.Repositories
{
    public class UserRepository
    {
        private readonly ApplicationDbContext _dbContext;

        public UserRepository( ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
            
        }


        public async Task AddUserAsync(User user)
        {
            _dbContext.Users.Add(user);
            await _dbContext.SaveChangesAsync();
        }


        public User GetUserByEmail(string email)
        {
            
               return _dbContext.Users.FirstOrDefault(u => u.Email == email);

            
        }
    }
}
