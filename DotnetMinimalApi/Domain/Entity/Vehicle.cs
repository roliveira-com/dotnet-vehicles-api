using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DotnetMinimalApi.Domain.Entity
{
    public class Vehicle
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; } = default!;

        [Required]
        [StringLength(150)]
        public string Modelo { get; set; } = default!;

        [Required]
        [StringLength(150)]
        public string Marca { get; set; } = default!;

        [Required]
        [StringLength(4)]
        public int Ano { get; set; } = default!;
    }
}