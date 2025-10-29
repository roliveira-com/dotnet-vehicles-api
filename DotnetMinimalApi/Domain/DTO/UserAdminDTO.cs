using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DotnetMinimalApi.Domain.Enum;

namespace DotnetMinimalApi.Domain.DTO
{
    public class UserAdminDTO
    {
        public string Email { get; set; } = default!;

        public string Senha { get; set; } = default!;

        public UserProfile Perfil { get; set; } = default!;
    }
}