using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace apiestudiante.DTOs
{
    public class UsuarioDTO
    {
        public string Nombre { get; set; } = null!;
        public string Correo { get; set; } = null!;
        public string Clave { get; set; } = null!;
    }
}
