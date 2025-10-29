using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DotnetMinimalApi.Domain.Enum;

namespace DotnetMinimalApi.Domain.ModelViews
{
    public record class UserAdminView
    {
        public int Id { get; set; }

        public string Email { get; set; }

        public string Perfil { get; set; }
    }
}