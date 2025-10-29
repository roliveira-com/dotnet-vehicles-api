using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DotnetMinimalApi.Domain.DTO;
using DotnetMinimalApi.Domain.Entity;
using DotnetMinimalApi.Domain.Enum;
using DotnetMinimalApi.Domain.Interface;
using Microsoft.AspNetCore.Http.HttpResults;
using Xunit.Sdk;

namespace DotnetMinimalTests.Mocks
{
  public class UserAdminServiceMock : IUserAdminService
  {
        private static List<UserAdmin> userAdmins = new List<UserAdmin>()
        {
          new UserAdmin
          {
            Id = 1,
            Email = "test@email.com",
            Senha = "123456",
            Perfil = UserProfile.Admin.ToString()
          }
        };
        public void Add(UserAdmin admin)
        {
            admin.Id = userAdmins.Count() + 1;
            userAdmins.Add(admin);
        }

        public void Edit(UserAdmin adm)
        {
            var edited = GetById(adm.Id);

            if (edited == null) throw new KeyNotFoundException($"UserAdmin with id {adm.Id} not found.");
            
            userAdmins.Remove(edited);
            userAdmins.Add(adm);
        }

        public List<UserAdmin> GetAll(int? page, string? email = null)
        {
            return userAdmins;
        }

        public UserAdmin? GetById(int id)
        {
            return userAdmins.Find(admin => admin.Id == id);
        }

        public UserAdmin? Login(LoginDTO loginDto)
        {
            return userAdmins.Find(admins => admins.Email == loginDto.Email && admins.Senha == loginDto.Senha);
        }

        public void Remove(UserAdmin admin)
        {
            userAdmins.Remove(admin);
        }
  }
}