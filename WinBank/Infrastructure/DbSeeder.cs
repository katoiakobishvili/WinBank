using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinBank.Core.Models;
using WinBank.Core.Services;

namespace WinBank.Infrastructure;
public static class DbSeeder
{
    public static void Seed(ApplicationDbContext context)
    {
        context.Database.EnsureCreated();

        if (!context.Users.Any(u => u.UserName == "test1"
                || u.UserName == "test2"))
        {
            var testUser1 = new User
            {
                Name = "test",
                LastName = "test",
                UserName = "test1",
                Email = "test",
                Phone = "test",
                Password = UserService.HashPassword("test1")
            };

            var testUser2 = new User
            {
                Name = "test",
                LastName = "test",
                UserName = "test2",
                Email = "test",
                Phone = "test",
                Password = UserService.HashPassword("test2")
            };

            context.Users.Add(testUser1);
            context.Users.Add(testUser2);
            context.SaveChanges();

            var test1Acc = new Account
            {
                Name = "TestAcc01",
                AccountNo = "TestAcc01",
                Val = "GEL",
                Balance = 100,
                UserId = testUser1.Id
            };

            var test2Acc = new Account
            {
                Name = "TestAcc02",
                AccountNo = "TestAcc02",
                Val = "GEL",
                Balance = 100,
                UserId = testUser2.Id
            };

            context.Accounts.Add(test1Acc);
            context.Accounts.Add(test2Acc);
            context.SaveChanges();
        }
    }
}
