
using ALMS.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ALMS.Web.DTO
{
    public class UserDTO
    {
        public string UserId { get; set; }
        public string Username { get; set; }

        public string FullName { get; set; }
        public string Email { get; set; }
        public bool? IsEmployee { get; set; }
        public string Role { get; set; }

        public string Status { get; set; }
        public DateTime? RegistrationDate { get; set; }
    }
}