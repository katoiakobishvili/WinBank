using Microsoft.EntityFrameworkCore;
using System;
using System.Security.AccessControl;
using System.Security.Cryptography.Pkcs;
using WinBank.Core.Models;

namespace WinBank.Infrastructure;

public class UserRepository : IUserRepository
{
    private readonly ApplicationDbContext _context;
    public UserRepository(ApplicationDbContext context)
    {
        _context = context;
    }
    public User? GetUserById(int id)
    {
        return _context.Users.Include("Accounts").FirstOrDefault(x => x.Id == id);
    }
    public List<User> GetUsers()
    {
        return _context.Users.ToList();
    }
    public void CreateUser(User user)
    {
        _context.Users.Add(user);
        _context.SaveChanges();
    }
    public void UpdateUser(User user)
    {
        _context.Users.Update(user);
        _context.SaveChanges();
    }
    public User GetUserByUsername(string username)
    {
        return _context.Users.Include("Accounts").FirstOrDefault(u => u.UserName == username);
    }
}
