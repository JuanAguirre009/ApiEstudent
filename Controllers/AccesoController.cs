using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using apiestudiante.Custom;
using apiestudiante.Models;
using apiestudiante.DTOs;
using apiestudiante.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace apiestudiante.Controllers
{
    [Route("api/[controller]")]
    [AllowAnonymous]
    [ApiController]
    public class AccesoController : ControllerBase
    {
        private readonly DbestudiantesContext _dbestudiantescontext;
        private readonly Utilidades _utilidades;
        private readonly IEmailService _emailService;

        public AccesoController(DbestudiantesContext dbestudiantescontext, Utilidades utilidades, IEmailService emailService)
        {
            _dbestudiantescontext = dbestudiantescontext;
            _utilidades = utilidades;
            _emailService = emailService;
        }

        [HttpPost]
        [Route("Registrar")]
        public async Task<IActionResult> Registrar(UsuarioDTO objeto)
        {
            var modeloUsuario = new Usuario
            {
                Nombre = objeto.Nombre,
                Correo = objeto.Correo,
                Clave = _utilidades.encriptarSHA256(objeto.Clave)
            };

            await _dbestudiantescontext.Usuarios.AddAsync(modeloUsuario);
            await _dbestudiantescontext.SaveChangesAsync();

            if (modeloUsuario.IdUsuario != 0)
            {
                await _emailService.EnviarEmail(
                    modeloUsuario.Correo,
                    "Registro exitoso",
                    $"Hola {modeloUsuario.Nombre},\n\n" +
                    $"Tu usuario ha sido creado correctamente en nuestra plataforma.\n" +
                    $"Puedes acceder con tu correo registrado: {modeloUsuario.Correo}\n\n" +
                    $"Si tienes alguna duda, responde a este correo.\n\n" +
                    $"Saludos,\nEquipo de Soporte Estudiantes"
                );
                return StatusCode(StatusCodes.Status201Created, new { mensaje = "Usuario registrado con exito" });
            }


            else
            {
                return StatusCode(StatusCodes.Status400BadRequest, new { mensaje = "Error al registrar usuario" });
            }
        }

        [HttpPost]
        [Route("Login")]
        public async Task<IActionResult> Login(LoginDTO objeto)
        {
            var usuarioEncontrado = await _dbestudiantescontext.Usuarios.Where(u =>
                u.Correo == objeto.Correo &&
                u.Clave == _utilidades.encriptarSHA256(objeto.Clave)
            ).FirstOrDefaultAsync();


            if (usuarioEncontrado == null)
            {
                return StatusCode(StatusCodes.Status200OK, new { isSuccess = false, mensaje = "Credenciales invalidas", token = "" });
            }
            else
            {
                return StatusCode(StatusCodes.Status200OK, new { isSuccess = true, mensaje = "Login exitoso", token = _utilidades.GenerarJWT(usuarioEncontrado) });
            }
        }
        [HttpDelete]
        [Route("Eliminar/{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var usuario = await _dbestudiantescontext.Usuarios.FindAsync(id);
            if (usuario == null)
            {
                return NotFound(new { mensaje = "Usuario no encontrado" });
            }

            _dbestudiantescontext.Usuarios.Remove(usuario);
            await _dbestudiantescontext.SaveChangesAsync();

            return Ok(new { mensaje = "Usuario eliminado correctamente" });
        }


        
    }
}
