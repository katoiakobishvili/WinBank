using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using WinBank.Core.Models;
using WinBank.Infrastructure;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace WinBank.Core.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public User CreateUser(string name, string lastName, string email, string phone, string username, string password)
    {
        if (!IsValidEmail(email))
        {
            throw new Exception("Please enter a valid email address.");
        }
        if (!IsValidPassword(password))
        {
            throw new Exception("Please enter a valid password.");
        }

        var existingUser = _userRepository.GetUserByUsername(username);
        if (existingUser != null)
        {
            throw new Exception("Username already taken.");
        }
        var user = new User
        {
            Name = name,
            LastName = lastName,
            Email = email,
            Phone = phone,
            UserName = username,
            Password = HashPassword(password),
            CreatedOn = DateTime.Now
        };

        _userRepository.CreateUser(user);
        return user;
    }
    public User UpdateUser(User user, string name, string email, string phone, string username, string password)
    {
        if (!IsValidEmail(email))
        {
            throw new Exception("Please enter a valid email address.");
        }
        if (!IsValidPassword(password))
        {
            throw new Exception("Please enter a valid password.");
        }

        user.Name = name;
        user.Email = email; 
        user.Phone = phone;
        user.UserName = username;
        user.Password = HashPassword(password);

        _userRepository.UpdateUser(user);
        return user;
    }
    public User? GetUserById(int id)
    {
        return _userRepository.GetUserById(id);
    }
    public List<User> GetUsers()
    {
        return _userRepository.GetUsers();
    }
    public User GetUserByUsername(string username)
    {
        return _userRepository.GetUserByUsername(username);
    }
    public bool Login(string username, string password)
    {
        var user = _userRepository.GetUserByUsername(username);
        if (user == null)
            return false;

        return VerifyPassword(password, user.Password);
    }
    private bool IsValidEmail(string email)
    {
        string pattern = @"^[\w\.\-]+@[\w\-]+\.[a-zA-Z]{2,}$";
        return Regex.IsMatch(email, pattern);
    }
    private bool IsValidPassword(string password)
    {
        string pattern = @"^(?=.*[A-Z])(?=.*\d)(?=.*[^\w\s]).{8,}$";
        return Regex.IsMatch(password, pattern);
    }
    public static string HashPassword(string password)
    {
        using var sha = System.Security.Cryptography.SHA256.Create();
        var bytes = Encoding.UTF8.GetBytes(password);
        var hash = sha.ComputeHash(bytes);
        return Convert.ToBase64String(hash);
    }
    public bool VerifyPassword(string inputPassword, string storedHashedPassword)
    {
        return HashPassword(inputPassword) == storedHashedPassword;
    }
}       