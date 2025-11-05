using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Ordering.Aplication.Contract.Infraestructure;
using Ordering.Aplication.Models;
using SendGrid;
using SendGrid.Helpers.Mail;
using System;
using System.Threading.Tasks;

/* Van todos los servicios de terceros */

namespace Ordering.Infraestructure.Mail
{
    public class EmailService : IEmailService
    {
        public EmailSettings _emailSettings { get; set; }
        public ILogger<EmailService> _logger { get; }
        public EmailService(IOptions<EmailSettings> emailsettings, ILogger<EmailService> logger)
        {
            _emailSettings = emailsettings.Value;
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<bool> SendEmail(Email email)
        {
            _logger.LogInformation($"[DEBUG] ApiKey: {_emailSettings.ApiKey?.Substring(0, Math.Min(10, _emailSettings.ApiKey?.Length ?? 0))}...");
            _logger.LogInformation($"[DEBUG] FromAddress: {_emailSettings.FromAddress}");
            _logger.LogInformation($"[DEBUG] FromName: {_emailSettings.FromName}");
            
            // Si no hay API Key configurado, simular envío exitoso
            if (string.IsNullOrEmpty(_emailSettings.ApiKey) || _emailSettings.ApiKey == "your-sendgrid-api-key" || _emailSettings.ApiKey == "TU_SENDGRID_API_KEY_AQUI")
            {
                _logger.LogWarning($"Email no enviado (SendGrid no configurado). To: {email.To}, Subject: {email.Subject}");
                return true; // Simular éxito para desarrollo
            }

            try
            {
                var client = new SendGridClient(_emailSettings.ApiKey);
                var subject = email.Subject;
                var to = new EmailAddress(email.To);
                var emailBody = email.Body;

                var from = new EmailAddress
                {
                    Email = _emailSettings.FromAddress,
                    Name = _emailSettings.FromName
                };

                var sendGridMessage = MailHelper.CreateSingleEmail(from, to, subject, emailBody, emailBody);
                var response = await client.SendEmailAsync(sendGridMessage);
                
                _logger.LogInformation($"SendGrid Response: {response.StatusCode}");
                
                if (response.StatusCode == System.Net.HttpStatusCode.Accepted ||
                    response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    _logger.LogInformation($"Email sent successfully to {email.To}");
                    return true;
                }
                
                _logger.LogError($"Email sending failed with status: {response.StatusCode}");
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error sending email: {ex.Message}");
                throw;
            }
        }
    }
}
