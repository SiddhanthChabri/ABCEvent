using ProjectLibray.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectLibray.IRepo
{
    public interface IUserDetails
    {
        Task<bool> AddUser(UserDetails userDetail);
        public Task<bool> EditUser(UserDetails userDetail);
        public Task<List<UserDetails>> GetUsersList();
        public Task<UserDetails> GetUser(int id);
    }
}
