using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace apiestudiante.DTOs
{
    public class UpdateEstudianteDto
    {
        public string Telefono { get; set; } = null!;
        public string Direccion { get; set; } = null!;
        public string Carrera { get; set; } = null!;
        public int Semestre { get; set; }
        
    }
}