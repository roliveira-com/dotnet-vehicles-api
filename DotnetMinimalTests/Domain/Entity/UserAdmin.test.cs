using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DotnetMinimalApi.Domain.Entity;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DotnetMinimalTests.Domain.Entity
{
    [TestClass]
    public class UserAdminTest
    {
        [TestMethod]
        public void UserAdminEntityClass()
        {
            var adm = new UserAdmin();

            adm.Id = 1;
            adm.Email = "email@test.com";
            adm.Perfil = "Perfil";
            adm.Senha = "testpassword";

            Assert.AreEqual(1, adm.Id);
            Assert.AreEqual("Perfil", adm.Perfil);
            Assert.AreEqual("testpassword", adm.Senha);
            Assert.AreEqual("email@test.com", adm.Email);
        }
    }
}