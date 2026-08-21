using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinBank.Core.Models;

namespace WinBank.Core.Services;

public interface IUserService
{
    User GetUserByUsername(string username);
    public User CreateUser(string name, string lastName, string email, string phone, string username, string password);
    public User UpdateUser(User user, string name, string email, string phone, string username, string password);
    User GetUserById(int id);
    List<User> GetUsers();
    bool Login(string username, string password);
    bool VerifyPassword(string inputPassword, string storedHashedPassword);
}
