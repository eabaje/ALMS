using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALMS.Core.Models {
	public class ApplicationUser:IdentityUser {
		
     
        public string? Lastname { get; set; }
        public string? Othernames { get; set; }
        public bool IsEmployee { get; set; } = false;
        public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;
        public DateTime? LastLoginTime { get; set; }

        public DateTime? LastDatePasswordWasChanged { get; set; }

        

        public bool? ForceChangeOfPassword { get; set; }
        public string? Status { get; set; } = "Active";
	    public string? Role { get; set; }
        public string FullName => $"{Lastname} {Othernames}".Trim();

        [DisplayName("Company Name")]
        public string? CompanyName { get; set; }
               
        [DisplayName("Contact Title")]
        public string? ContactTitle { get; set; }

        [DisplayName("Contact Name")]
        public string? ContactName { get; set; }
        [DisplayName("Contact Email")]
        public string? ContactEmail { get; set; }

        [DisplayName("Fax")]
        public string? Fax { get; set; }

        [DisplayName("Phone")]
        public string? Phone { get; set; }

        

        [DisplayName("WebSite")]
        public string? WebSite { get; set; }

        [DisplayName("Address")]
        public string? Address { get; set; }

        [DisplayName("City")]
        public string? City { get; set; }

        [DisplayName("Country")]
        public string? Country { get; set; }


        [DisplayName("Postal Code")]
        public string? PostalCode { get; set; }


        public virtual ICollection<ApplicationUserRole> UserRoles { get; set; } = new List<ApplicationUserRole>();
    }


  

    public class ApplicationRole : IdentityRole
    {

        // Optional: You can add extra custom fields if needed

        [DisplayName("Description")]
        public string? Description { get; set; }

        [DisplayName("Discriminator")]
        public string? Discriminator { get; set; }

        [DisplayName("Status")]
        public string? Status { get; set; }

        public virtual ICollection<ApplicationUserRole> UserRoles { get; set; } = new List<ApplicationUserRole>();

        public ApplicationRole() : base() { }

        public ApplicationRole(string roleName) : base(roleName)
        {
            Name = roleName;
        }
    }

    public class ApplicationUserRole : IdentityUserRole<string>
    {
        // Optional: Add any extra properties you need

       public virtual ApplicationUser Users { get; set; }
        public virtual ApplicationRole Roles { get; set; }

        [DisplayName("Discriminator")]
        public string? Discriminator { get; set; }
        public DateTime? AssignedDate { get; set; } = DateTime.UtcNow;
    }
}
