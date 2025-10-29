using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DotnetMinimalApi.Domain.DTO;
using DotnetMinimalApi.Domain.Entity;
using DotnetMinimalApi.Domain.Interface;
using DotnetMinimalApi.Domain.ModelViews;
using DotnetMinimalApi.Repository.DB;
using Microsoft.EntityFrameworkCore;

namespace DotnetMinimalApi.Domain.Service
{
    public class UserAdminService : IUserAdminService
    {
        private readonly DBConfig _dbConnection;
        public UserAdminService(DBConfig DbConnection)
        {
            _dbConnection = DbConnection;
        }

    public void Add(UserAdmin user)
    {
        _dbConnection.DOTNET_LAB_Admins.Add(user);
        _dbConnection.SaveChanges();
    }

    public void Edit(UserAdmin user)
    {
        _dbConnection.DOTNET_LAB_Admins.Update(user);
        _dbConnection.SaveChanges();
    }

        public List<UserAdmin> GetAll(int? page, string? email = null)
        {
            int itensPorPagina = 10;
            var query = _dbConnection.DOTNET_LAB_Admins.AsQueryable();
            if (!string.IsNullOrEmpty(email))
            {
                query = query.Where(v => EF.Functions.Like(v.Email.ToString(), $"%{email}%"));
            }

            int currentPage = page ?? 1;
            query = query.Skip((currentPage - 1) * itensPorPagina).Take(itensPorPagina);

            return query.ToList();
        }

    public UserAdmin? GetById(int id)
    {
        return _dbConnection.DOTNET_LAB_Admins.Where(user => user.Id == id).FirstOrDefault();
    }

    public UserAdmin? Login(LoginDTO loginDto)
    {
        var userLogin = _dbConnection.DOTNET_LAB_Admins.Where(user => user.Email == loginDto.Email).FirstOrDefault();
        if (userLogin != null && userLogin.Senha == loginDto.Senha)
        {
            return userLogin;
        }
        else
        {
            return null;
        }
    }

    public void Remove(UserAdmin user)
    {
        _dbConnection.DOTNET_LAB_Admins.Remove(user);
        _dbConnection.SaveChanges();
    }
  }
}