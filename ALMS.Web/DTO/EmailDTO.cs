
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Web;

namespace ALMS.Web.DTO
{
    //public class EmailViewModel
    //{
    //    public string Othernames { get; set; }
    //    public string Lastname { get; set; }
    //    public string Url { get; set; }
    //    public string Username { get; set; }
    //    public string Password { get; set; }
    //    public string Pin { get; set; }
    //    public string Code { get; set; }
    //    public string Amount { get; set; }
    //    public string Narration { get; set; }
    //    public string Date { get; set; }
    //    public string Balance { get; set; }
    //   // public EmailType EmailType { get; set; }
    //}

    public class EmailDTO
    {
        public string RecipientName { get; set; }
        public string ProjectTitle { get; set; }
        public string? Subject { get; set; }
        public string ProjectRef { get; set; }
        public string CallbackUrl { get; set; }
        public string SenderName { get; set; }
    }

}
