using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALMS.Core.Models
{
   public class Incident:BaseEntity
    {
        [Key]
        public int IncidentId { get; set; }
        public override int Id => IncidentId;

        [DisplayName("Incident Date")]
        public DateTime? IncidentDate { get; set; }

        [DisplayName("Asset Involved ")]
        public string? AssetId { get; set; }

        [DisplayName("Incident Type")]
        public string? IncidentType { get; set; }


        [DisplayName("Item Name")]
        public string? ItemName { get; set; }

       
        [DisplayName("Quantity")]
        public int Qty { get; set; }

        [DisplayName("Comment")]
        public string? Comment { get; set; }

        [DisplayName("Status")]
        public string? Status { get; set; }
        public Asset Asset { get; set; }
    }

   }

