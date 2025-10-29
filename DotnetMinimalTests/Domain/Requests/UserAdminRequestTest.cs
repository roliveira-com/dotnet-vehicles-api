using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using DotnetMinimalApi.Domain.DTO;
using DotnetMinimalApi.Domain.ModelViews;
using DotnetMinimalTests.Helpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DotnetMinimalTests.Domain.Requests
{
    [TestClass]
    public class UserAdminRequestTest
    {
        [ClassInitialize]
        public static void ClassInit(TestContext testContext)
        {
            Setup.ClassInit(testContext);
        }

        [ClassCleanup]
        public static void ClassCleanup()
        {
            Setup.ClassCleanup();
        }

        [TestMethod]
        public async Task TestUserAdminLogin()
        {
            var adminLogin = new LoginDTO
            {
                Email = "test@email.com",
                Senha = "123456",
            };

            var content = new StringContent(JsonSerializer.Serialize(adminLogin), Encoding.UTF8, "Application/json");

            var response = await Setup.client.PostAsync("/admin/login", content);

            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

            var result = await response.Content.ReadAsStringAsync();
            var userLogin = JsonSerializer.Deserialize<LoggedUserView>(result, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            Assert.IsNotNull(userLogin?.Email);
            Assert.IsNotNull(userLogin.Token);
            Assert.IsNotNull(userLogin.Perfil);

        }
    }
}