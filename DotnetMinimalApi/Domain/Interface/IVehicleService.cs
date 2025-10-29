using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DotnetMinimalApi.Domain.DTO;
using DotnetMinimalApi.Domain.Entity;

namespace DotnetMinimalApi.Domain.Interface
{
    public interface IVehicleService
    {
        public List<Vehicle> GetAll(int? page, string? nome = null, string? marca = null);

        public Vehicle? GetById(int id);

        public void Add(Vehicle vehicle);

        public void Edit(Vehicle vehicle);

        public void Remove(Vehicle vehicle);
    }
}