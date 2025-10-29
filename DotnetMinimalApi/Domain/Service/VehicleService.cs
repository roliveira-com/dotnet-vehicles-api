using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading.Tasks;
using DotnetMinimalApi.Domain.DTO;
using DotnetMinimalApi.Domain.Entity;
using DotnetMinimalApi.Domain.Interface;
using DotnetMinimalApi.Repository.DB;
using Microsoft.EntityFrameworkCore;

namespace DotnetMinimalApi.Domain.Service
{
    public class VehicleService : IVehicleService
    {
        private readonly DBConfig _dbConnection;
        public VehicleService(DBConfig dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public void Add(Vehicle vehicle)
        {
            _dbConnection.DOTNET_LAB_Vehicles.Add(vehicle);
            _dbConnection.SaveChanges();
        }

        public void Edit(Vehicle vehicle)
        {
            _dbConnection.DOTNET_LAB_Vehicles.Update(vehicle);
            _dbConnection.SaveChanges();
        }

        public List<Vehicle> GetAll(int? page = 1, string? nome = null, string? marca = null)
        {
            // if (!string.IsNullOrEmpty(nome))
            // {
            //     return _dbConnection.DOTNET_LAB_Vehicles.Where((v) => v.Modelo.ToLower() == nome.ToLower()).ToList();
            // }

            // if (!string.IsNullOrEmpty(marca))
            // {
            //     return _dbConnection.DOTNET_LAB_Vehicles.Where((v) => v.Marca.ToLower() == marca.ToLower()).ToList();
            // }
            int itensPorPagina = 10;
            var query = _dbConnection.DOTNET_LAB_Vehicles.AsQueryable();
            if (!string.IsNullOrEmpty(nome))
            {
                query = query.Where(v => EF.Functions.Like(v.Modelo.ToLower(), $"%{nome}%"));
            }

            int currentPage = page ?? 1;
            query = query.Skip((currentPage - 1) * itensPorPagina).Take(itensPorPagina);

            return query.ToList();
        }

        public Vehicle? GetById(int id)
        {
            return _dbConnection.DOTNET_LAB_Vehicles.Where(vehicle => vehicle.Id == id).FirstOrDefault();
        }

        public void Remove(Vehicle vehicle)
        {
            _dbConnection.DOTNET_LAB_Vehicles.Remove(vehicle);
            _dbConnection.SaveChanges();
        }
  }
}