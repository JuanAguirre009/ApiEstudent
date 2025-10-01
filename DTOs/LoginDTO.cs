using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace apiestudiante.DTOs
{
    public class LoginDTO
    {
        public string Correo { get; set; } = null!;
        public string Clave { get; set; } = null!;
    }
}
