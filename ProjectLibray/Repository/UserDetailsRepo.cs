using Microsoft.EntityFrameworkCore;
using ProjectLibray.IRepo;
using ProjectLibray.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectLibray.Repository
{
    public class UserDetailsRepo : IUserDetails
    {
        public readonly UserDetailDbContext _context;
        public UserDetailsRepo(UserDetailDbContext context)
        {
            _context = context;
        }

        public async Task<bool> AddUser(UserDetails userDetail)
        {
            try
            {
                await _context.UserDetails.AddAsync(userDetail);
                await _context.SaveChangesAsync();
                return true;
            }catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<List<UserDetails>> GetUsersList()
        {
            var res = await _context.UserDetails.ToListAsync();
            return res;
        }

        public async Task<UserDetails> GetUser(int id)
        {
            var res = await _context.UserDetails.Where(x => x.Id == id).FirstOrDefaultAsync();
            return res;
        }

        public async Task<bool> EditUser(UserDetails userDetail)
        {
            try
            {
                _context.UserDetails.Update(userDetail);
                await _context.SaveChangesAsync();
                return true;
            }catch (Exception e)
            {
                return false;
            }
        }

    }
}
