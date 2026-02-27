using ALMS.Core.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace ALMS.Web.DTO
{
    public class IncidentDTO : BaseDTO
    {
        public int IncidentId { get; set; }
       

        [DisplayName("Incident Date")]
        public DateTime? IncidentDate { get; set; }

        [DisplayName("Asset Involved ")]
        public string AssetId { get; set; }

        [DisplayName("Incident Type")]
        public string IncidentType { get; set; }


        [DisplayName("Item Name")]
        public string ItemName { get; set; }

        [DisplayName("Batch No")]

        public string BatchNo { get; set; }

        [DisplayName("Quantity")]
        public int Qty { get; set; }

        [DisplayName("Comment")]
        public string Comment { get; set; }

        [DisplayName("Status")]
        public string Status { get; set; }
        public Asset Asset { get; set; }
    }
}