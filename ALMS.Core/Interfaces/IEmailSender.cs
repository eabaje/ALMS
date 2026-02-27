using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALMS.Core.Interfaces
{
    public interface IEmailSender
    {
        Task SendEmailAsync(string email, string subject, string htmlMessage);
      

        //  Task SendGridEmailAsync(string toEmail, string toName, string subject, string htmlMessage);

       // Task<string> SendEmailAsync(string recipientEmail, string recipientName, string subject, string htmlBody);

        Task<string> SendGridEmailAsync(string recipientEmail, string recipientName, string subject, string htmlMessage);

    }

    public interface IEmailTemplateService
    {
      //  Task SendEmailFromMVCTemplateAsync(Controller controller, string templateName, string recipientEmail, string recipientName, object model, string subject);



        /// <summary>
        /// Renders an email template (from Razor view or file) using the provided model.
        /// </summary>
       Task<string> RenderTemplateAsync(string templateName, object model);

        /// <summary>
        /// Sends an email using the provided parameters.
        /// </summary>
       // Task<string> SendEmailAsync(string recipientEmail, string recipientName, string subject, string htmlBody);

        /// <summary>
        /// Renders and sends an email from a named template in one call.
        /// </summary>
        Task<string> SendEmailFromTemplateAsync(string recipientEmail, string recipientName, string subject, string templateName, object model);
    }
}