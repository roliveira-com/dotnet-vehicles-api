using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using DotnetMinimalApi.Repository.DB;
using DotnetMinimalApi.Domain.Service;
using DotnetMinimalApi.Domain.Entity;
using DotnetMinimalApi.Domain.DTO;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Extensions.Configuration;
using DotnetMinimalTests.Helpers;
using Microsoft.Extensions.DependencyInjection;
using DotnetMinimalTests.Mocks;
using DotnetMinimalApi.Domain.Enum;
using System.Reflection;

namespace DotnetMinimalTests.Domain.Service
{
    [TestClass]
    public class UserAdminServiceTest
    {   
        private DBConfig CreateDBContext()
        {
            var currentPath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            var targetPath = Path.GetFullPath(Path.Combine(currentPath ?? "", "..", "..", ".."));

            var builder = new ConfigurationBuilder()
                .SetBasePath(targetPath ?? Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.Test.json", optional: false, reloadOnChange: true)
                .AddEnvironmentVariables();

            var configuration = builder.Build();

            return new DBConfig(configuration);
        }


        [TestMethod]
        public void Add_AddsUserToDatabase()
        {
            var db = CreateDBContext();
            db.Database.ExecuteSqlRaw("TRUNCATE TABLE DOTNET_LAB_Admins");

            var service = new UserAdminService(db);

            var user = new UserAdmin
            {
                Email = "test@example.com",
                Senha = "pass123",
                Perfil = UserProfile.Admin.ToString()
            };
            service.Add(user);

            Assert.AreEqual(1, db.DOTNET_LAB_Admins.Count());
            var stored = db.DOTNET_LAB_Admins.First();
            Assert.AreEqual("test@example.com", stored.Email);
            Assert.AreEqual("pass123", stored.Senha);
        }

        // [TestMethod]
        // public void Edit_UpdatesUser()
        // {
        //     var dbName = Guid.NewGuid().ToString();
        //     using var db = CreateDbContext(dbName);

        //     var user = new UserAdmin { Email = "old@example.com", Senha = "oldpass" };
        //     db.DOTNET_LAB_Admins.Add(user);
        //     db.SaveChanges();

        //     var service = new UserAdminService(db);
        //     user.Email = "new@example.com";
        //     user.Senha = "newpass";
        //     service.Edit(user);

        //     var updated = db.DOTNET_LAB_Admins.Find(user.Id);
        //     Assert.NotNull(updated);
        //     Assert.AreEqual("new@example.com", updated.Email);
        //     Assert.AreEqual("newpass", updated.Senha);
        // }

        // [TestMethod]
        // public void GetAll_PaginationAndEmailFilter()
        // {
        //     var dbName = Guid.NewGuid().ToString();
        //     using var db = CreateDbContext(dbName);

        //     // Seed 25 users: user1..user25
        //     for (int i = 1; i <= 25; i++)
        //     {
        //         db.DOTNET_LAB_Admins.Add(new UserAdmin
        //         {
        //             Email = $"user{i}@example.com",
        //             Senha = $"pass{i}"
        //         });
        //     }
        //     // Add a couple with "special" in email
        //     db.DOTNET_LAB_Admins.Add(new UserAdmin { Email = "special1@example.com", Senha = "s1" });
        //     db.DOTNET_LAB_Admins.Add(new UserAdmin { Email = "special2@example.com", Senha = "s2" });

        //     db.SaveChanges();

        //     var service = new UserAdminService(db);

        //     // Page 2 (items 11-20) assuming page size 10
        //     var page2 = service.GetAll(2);
        //     Assert.AreEqual(10, page2.Count);
        //     //Assert.Contains(page2, u => u.Email == "user11@example.com");

        //     // Filter by email containing "special"
        //     var filtered = service.GetAll(1, "special");
        //     Assert.IsTrue(filtered.Count >= 2);
        //     Assert.IsTrue(filtered.All(u => u.Email.Contains("special")));
        // }

        // [TestMethod]
        // public void GetById_ReturnsUser()
        // {
        //     var dbName = Guid.NewGuid().ToString();
        //     using var db = CreateDbContext(dbName);

        //     var user = new UserAdmin { Id = 999, Email = "iduser@example.com", Senha = "p" };
        //     db.DOTNET_LAB_Admins.Add(user);
        //     db.SaveChanges();

        //     var service = new UserAdminService(db);
        //     var found = service.GetById(999);

        //     Assert.IsNotNull(found);
        //     Assert.AreEqual(999, found.Id);
        //     Assert.AreEqual("iduser@example.com", found.Email);
        // }

        // [TestMethod]
        // public void Login_ReturnsUser_WhenCredentialsMatch_AndNullOtherwise()
        // {
        //     var dbName = Guid.NewGuid().ToString();
        //     using var db = CreateDbContext(dbName);

        //     var user = new UserAdmin { Email = "login@example.com", Senha = "secret" };
        //     db.DOTNET_LAB_Admins.Add(user);
        //     db.SaveChanges();

        //     var service = new UserAdminService(db);

        //     var dtoGood = new LoginDTO { Email = "login@example.com", Senha = "secret" };
        //     var resultGood = service.Login(dtoGood);
        //     Assert.IsNotNull(resultGood);
        //     Assert.AreEqual("login@example.com", resultGood.Email);

        //     var dtoBad = new LoginDTO { Email = "login@example.com", Senha = "wrong" };
        //     var resultBad = service.Login(dtoBad);
        //     Assert.IsNull(resultBad);
        // }

        // [TestMethod]
        // public void Remove_DeletesUser()
        // {
        //     var dbName = Guid.NewGuid().ToString();
        //     using var db = CreateDbContext(dbName);

        //     var user = new UserAdmin { Email = "toremove@example.com", Senha = "x" };
        //     db.DOTNET_LAB_Admins.Add(user);
        //     db.SaveChanges();

        //     var service = new UserAdminService(db);
        //     // reload to simulate typical usage
        //     var stored = db.DOTNET_LAB_Admins.First();
        //     service.Remove(stored);

        //     Assert.IsTrue(db.DOTNET_LAB_Admins.ToList().IsNullOrEmpty());
        // }
    }
}