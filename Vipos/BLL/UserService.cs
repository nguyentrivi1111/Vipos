using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vipos.DAL;
using Vipos.MODEL;

namespace Vipos.BLL
{
    public class UserService
    {
        private UserRepo _userRepo;
        public UserService()
        {
            _userRepo = new UserRepo();
        }
        public MODEL.User AuthenticatedUser(string username, string password)
        {
            MODEL.User user = _userRepo.GetUserByUserName(username);
            if (user == null)
            {
                return null; // Không tồn tại người dùng            
            }
            if (password == user.PasswordHash)
            {
                return user;
            }
            else
            {
                return null;
            }
        }

    }
}
