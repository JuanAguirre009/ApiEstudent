using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using apiestudiante.Services;
using Microsoft.AspNetCore.Mvc;

namespace apiestudiante.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmailController : ControllerBase
    {
        private readonly IEmailService _emailService;

        public EmailController(IEmailService emailService)
        {
            _emailService = emailService;
        }
        [HttpPost]
        public async Task<ActionResult> EnviarEmail(string Email, string asunto, string cuerpo)
        {
            await _emailService.EnviarEmail(Email, asunto, cuerpo);
            return Ok();
        }
    }
}