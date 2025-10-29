using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DotnetMinimalApi.Domain.DTO;
using DotnetMinimalApi.Domain.Interface;
using DotnetMinimalApi.Domain.ModelViews;

namespace DotnetMinimalApi.Domain.Service
{
    public class ValidationService : IValidationService
    {
        public ValidationError OnValidate(VehicleDTO vehicle)
        {
            var validations = new ValidationError
            {
                Messages = new List<string>(),
                IsInvalid = false
            };

            if (string.IsNullOrEmpty(vehicle.Marca))
            {
                validations.IsInvalid = true;
                validations.Messages.Add("A Marca do veículo não pode estar vazia");
            }

            if (string.IsNullOrEmpty(vehicle.Modelo))
            {
                validations.IsInvalid = true;
                validations.Messages.Add("O Modelo do veículo precisa ser informado");
            }


            if (vehicle.Ano < 1950)
            {
                validations.IsInvalid = true;
                validations.Messages.Add("Veículos fabricados antes de 1950 não podem ser inseridos");
            }

            return validations;
        }

        public ValidationError OnAdminValidate(UserAdminDTO user)
        {
            var validations = new ValidationError
            {
                Messages = new List<string>(),
                IsInvalid = false
            };

            if (string.IsNullOrEmpty(user.Email))
            {
                validations.IsInvalid = true;
                validations.Messages.Add("O Email de ser preenchido");
            }

            if (string.IsNullOrEmpty(user.Senha))
            {
                validations.IsInvalid = true;
                validations.Messages.Add("A Senha deve ser definida");
            }

            return validations;
        }
  }
}