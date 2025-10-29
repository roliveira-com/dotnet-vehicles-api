using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DotnetMinimalApi.Domain.Entity;
using Microsoft.EntityFrameworkCore;

namespace DotnetMinimalApi.Repository.DB
{
    public class DBConfig : DbContext
    {
        private readonly IConfiguration _configAppSettings;

        public DBConfig(IConfiguration configAppSettings)
        {
            _configAppSettings = configAppSettings;
        }
        public DbSet<UserAdmin> DOTNET_LAB_Admins { get; set; } = default!;
        public DbSet<Vehicle> DOTNET_LAB_Vehicles { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<UserAdmin>().HasData(
                new UserAdmin
                {
                    Id = 1,
                    Email = "admin@admin.com.br",
                    Senha = "123456",
                    Perfil = "Admin"
                }
            );
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                var connectionString = _configAppSettings.GetConnectionString("mysql")?.ToString();

                if (!string.IsNullOrEmpty(connectionString))
                {
                    optionsBuilder.UseMySql(
                        connectionString,
                        ServerVersion.AutoDetect(connectionString)
                    );
                }
            }
        }
    }
}