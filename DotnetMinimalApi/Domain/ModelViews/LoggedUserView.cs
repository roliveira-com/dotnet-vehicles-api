using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DotnetMinimalApi.Domain.ModelViews
{
    public class LoggedUserView
    {
        public string Email { get; set; }

        public string Perfil { get; set; }

        public string Token { get; set; }
    }
}