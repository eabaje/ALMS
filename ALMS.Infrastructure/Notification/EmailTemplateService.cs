using ALMS.Core.Interfaces;
using ALMS.Infrastructure.Helper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using RazorLight;
using SendGrid;
using System.IO;
using System.Threading.Tasks;

namespace ALMS.Infrastructure.Notification
{
   

    public class EmailTemplateService : IEmailTemplateService
    {
        
        private readonly IEmailSender _emailManager;
        private readonly IRazorLightEngine _razorEngine;
        private readonly ISendGridClient _sendGridClient;

        public EmailTemplateService( IEmailSender emailManager)
        {
           // _viewRenderHelper = viewRenderHelper;
            _emailManager = emailManager;


            // Razor engine to render HTML from templates (e.g., /EmailTemplates/JobReviewNotification.cshtml)
            _razorEngine = new RazorLightEngineBuilder()
                .UseFileSystemProject(Path.Combine(Directory.GetCurrentDirectory(), "Views/EmailTemplate"))
                .UseMemoryCachingProvider()
                .Build();
        }
        public async Task<string> RenderTemplateAsync(string templateName, object model)
        {
            try
            {
                string templatePath = $"{templateName}.cshtml";
                return await _razorEngine.CompileRenderAsync(templatePath, model);
            }
            catch (Exception ex)
            {
                return $"<p>Error rendering template: {ex.Message}</p>";
            }
        }
        //public async Task SendEmailFromMVCTemplateAsync(Controller controller, string templateName, string recipientEmail, string recipientName, object model, string subject)
        //{
        //    if (string.IsNullOrWhiteSpace(recipientEmail))
        //        return;

        //    var body = await _viewRenderHelper.RenderViewToStringAsync(controller, $"/Views/Emails/{templateName}.cshtml", model);
        //    string htmlBody = await RenderTemplateAsync(templateName, model);

        //    await _emailManager.SendEmailAsync(recipientEmail, recipientName, subject, body);
        //}
        public async Task<string> SendEmailFromTemplateAsync(string recipientEmail, string recipientName, string subject, string templateName, object model)
        {
            if (string.IsNullOrWhiteSpace(recipientEmail))
                return "Failed to send email: No recipient email";
            string htmlBody = await RenderTemplateAsync(templateName, model);
            return await _emailManager.SendGridEmailAsync(recipientEmail, recipientName, subject, htmlBody);
        }
    }
}
