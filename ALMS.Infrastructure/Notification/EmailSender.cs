using ALMS.Core.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using SendGrid;
using SendGrid.Helpers.Mail;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALMS.Infrastructure.Notification {
    public class EmailSender : IEmailSender {
        public string SendGridSecret;
        public string fromEmail;
        public string fromName;


        private readonly IConfiguration _configuration;
       // private readonly IOptions<EmailSettings> _options;
        public EmailSender(IConfiguration configuration)
        {
            _configuration = configuration;
            SendGridSecret = _configuration["SendGrid:SecretKey"];
            fromEmail = _configuration["SendGrid:fromEmail"];
            fromName = _configuration["SendGrid:fromName"];

        }
      
        public Task SendEmailAsync(string email, string subject, string htmlMessage) {
            //logic to send email

            var client = new SendGridClient(SendGridSecret);

            var from = new EmailAddress(fromEmail, fromName);
            var to = new EmailAddress(email);
            var message = MailHelper.CreateSingleEmail(from, to, subject, "", htmlMessage);

            return client.SendEmailAsync(message);


        }

        //public async Task SendGridEmailAsync(string toEmail, string toName, string subject, string htmlMessage)
        //{
        //    var apiKey = _configuration["SendGrid:ApiKey"];
        //    var client = new SendGrid.SendGridClient(apiKey);
        //    var from = new SendGrid.Helpers.Mail.EmailAddress("no-reply@yourapp.com", "YourApp Support");
        //    var to = new SendGrid.Helpers.Mail.EmailAddress(toEmail, toName);

        //    var msg = MailHelper.CreateSingleEmail(from, to, subject, null, htmlMessage);
        //    await client.SendEmailAsync(msg);
        //}

        public async Task<string> SendGridEmailAsync(string recipientEmail, string recipientName, string subject, string htmlMessage)
        {
            var apiKey = _configuration["SendGrid:ApiKey"];
            var client = new SendGrid.SendGridClient(apiKey);
            var from = new SendGrid.Helpers.Mail.EmailAddress("no-reply@yourapp.com", "YourApp Support");
            var to = new SendGrid.Helpers.Mail.EmailAddress(recipientEmail, recipientName);

            var msg = MailHelper.CreateSingleEmail(from, to, subject, null, htmlMessage);
            var response = await client.SendEmailAsync(msg);

            return response.IsSuccessStatusCode
            ? "Email sent successfully."
            : $"Failed to send email: {response.StatusCode}";
        }


    }
}

