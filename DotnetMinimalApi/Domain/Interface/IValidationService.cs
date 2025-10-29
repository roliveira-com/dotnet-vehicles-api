using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DotnetMinimalApi.Domain.DTO;
using DotnetMinimalApi.Domain.ModelViews;

namespace DotnetMinimalApi.Domain.Interface
{
    public interface IValidationService
    {
        public ValidationError OnValidate(VehicleDTO vehicle);

        public ValidationError OnAdminValidate(UserAdminDTO user);
    }
}