using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using apiestudiante.DTOs;
using apiestudiante.Models;
using apiestudiante.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace apiestudiante.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class EstudianteController : ControllerBase
    {
    private readonly IEstudianteService _estudianteService;
    private readonly IEmailService _emailService;

        public EstudianteController(IEstudianteService estudianteService, IEmailService emailService)
        {
            _estudianteService = estudianteService;
            _emailService = emailService;
        }

        //api/Estudiante
        [HttpGet]
        public async Task<ActionResult<List<Estudiante>>> GetAllEstudiantes()
        {
            var estudiantes = await _estudianteService.GetAllEstudiantesAsync();
            return Ok(estudiantes);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Estudiante>> GetEstudianteById(int id)
        {
            var estudiante = await _estudianteService.GetEstudianteByIdAsync(id);
            if (estudiante == null)
            {
                return NotFound();
            }
            return Ok(estudiante);
        }

        //api/Estudiante
        [HttpPost]
        public async Task<ActionResult<EstudianteDto>> Create([FromBody] CreateEstudianteDto dto)
        {
           
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var estudiante = new Estudiante
            {
                Nombre = dto.Nombre,
                Documento = dto.Documento,
                Correo = dto.Correo,
                Telefono = dto.Telefono,
                Direccion = dto.Direccion,
                Carrera = dto.Carrera,
                Semestre = dto.Semestre
            };

            var creado = await _estudianteService.CreateEstudianteAsync(estudiante);

            // Notificacion
            string asunto = "Registro exitoso";
            string cuerpo = $"Hola {creado.Nombre}, tu registro como estudiante fue exitoso.";
            await _emailService.EnviarEmail(creado.Correo, asunto, cuerpo);

            var result = new EstudianteDto
            {
                Id = creado.Id,
                Nombre = creado.Nombre,
                Correo = creado.Correo,
                Documento = creado.Documento,
                Carrera = creado.Carrera ?? string.Empty,
                Semestre = creado.Semestre ?? 0,
            };

            return CreatedAtAction(nameof(GetEstudianteById), new { id = creado.Id }, result);
        }
        //api/Estudiante/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEstudiante(int id, [FromBody] UpdateEstudianteDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

           
            var estudianteActual = await _estudianteService.GetEstudianteByIdAsync(id);
            if (estudianteActual == null)
            {
                return NotFound();
            }

            
            estudianteActual.Telefono = dto.Telefono;
            estudianteActual.Direccion = dto.Direccion;
            estudianteActual.Carrera = dto.Carrera;
            estudianteActual.Semestre = dto.Semestre;

            var actualizado = await _estudianteService.UpdateEstudianteAsync(id, dto);

            // Notificacion
            string asunto = "Actualización de datos";
            string cuerpo = $"Hola {actualizado.Nombre}, tus datos han sido actualizados correctamente.";
            await _emailService.EnviarEmail(actualizado.Correo, asunto, cuerpo);

            var result = new EstudianteDto
            {
                Id = actualizado.Id,
                Nombre = actualizado.Nombre,
                Correo = actualizado.Correo,
                Telefono = actualizado.Telefono ?? string.Empty,
                Documento = actualizado.Documento,
                Carrera = actualizado.Carrera ?? string.Empty,
                Semestre = actualizado.Semestre ?? 0,
            };

            return Ok(result);
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEstudiante(int id)
        {
            var eliminado = await _estudianteService.DeleteEstudianteAsync(id);
            if (!eliminado)
            {
                return NotFound();
            }
            return NoContent();
        }
        
    }
}