using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinBank.Core.Models;

namespace WinBank.Infrastructure;

public interface IUserRepository
{  
    User? GetUserById(int id);
    List<User> GetUsers();
    void CreateUser(User user);
    void UpdateUser(User user);
    User GetUserByUsername(string username);
}
