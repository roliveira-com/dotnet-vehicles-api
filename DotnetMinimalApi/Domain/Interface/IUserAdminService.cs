using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DotnetMinimalApi.Domain.DTO;
using DotnetMinimalApi.Domain.Entity;

namespace DotnetMinimalApi.Domain.Interface
{
    public interface IUserAdminService
    {
        public UserAdmin? Login(LoginDTO loginDto);
        public List<UserAdmin> GetAll(int? page, string? email = null);

        public UserAdmin? GetById(int id);

        public void Add(UserAdmin vehicle);

        public void Edit(UserAdmin vehicle);

        public void Remove(UserAdmin vehicle);
    }
}