using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALMS.Core.Models
{
   public class Laboratory : BaseEntity
    {
        [Key]
        public int LabId { get; set; }
        public override int Id => LabId;

        [DisplayName("Lab Name")]
        public string? LabName { get; set; }

        [DisplayName("Contact Name")]
        public string? ContactName { get; set; }


        [DisplayName("Contact Phone")]
        public string? ContactPhone { get; set; }

        [DisplayName("Contact Email")]
        public string? Email { get; set; }

        [DisplayName("Address")]
        public string? Address { get; set; }

        [DisplayName("Country")]
        public string? Country { get; set; }


        [DisplayName("Services offered")]
        public string? ServiceOffered { get; set; }


    }
}
