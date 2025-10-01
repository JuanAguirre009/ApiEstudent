using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace apiestudiante.Services
{
    public interface IEmailService 
    {
        Task EnviarEmail(string EmailReceptor, string asunto, string cuerpo);
    }

    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;
        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public async Task EnviarEmail(string EmailReceptor, string asunto, string cuerpo)
        {
            var emailEmisor = _configuration.GetValue<string>("CONFIGURACIONES_EMAIL:Email");
            var password = _configuration.GetValue<string>("CONFIGURACIONES_EMAIL:Password");
            var host = _configuration.GetValue<string>("CONFIGURACIONES_EMAIL:Host");
            var port = _configuration.GetValue<int>("CONFIGURACIONES_EMAIL:Port");

            var smtpCliente = new SmtpClient(host, port);
            smtpCliente.EnableSsl = true;
            smtpCliente.UseDefaultCredentials = false;
            smtpCliente.Credentials = new NetworkCredential(emailEmisor, password);
            var mailMessage = new MailMessage(emailEmisor!, EmailReceptor, asunto, cuerpo);
            mailMessage.IsBodyHtml = true; // Indica que el cuerpo es HTML
            await smtpCliente.SendMailAsync(mailMessage);


        }
    }

}
