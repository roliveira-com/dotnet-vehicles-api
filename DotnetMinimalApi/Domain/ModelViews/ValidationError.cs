using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DotnetMinimalApi.Domain.ModelViews
{
    public class ValidationError
    {
        public List<string> Messages { get; set; }
        public bool IsInvalid { get; set; }
    }
}