using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALMS.Core.Models
{
   public class Purchase:BaseEntity
    {
        [Key]
        public int PurchaseId { get; set; }
        public override int Id => PurchaseId;

        [DisplayName("Purchase Date")]
        public DateTime? PurchaseDate { get; set; }

        [DisplayName("Asset Purchased ")]

        public string? AssetId { get; set; }

        [DisplayName("Supplied By ")]

        public string? SupplierId { get; set; }


        [DisplayName("Description")]
        public string? Description { get; set; }

        [DisplayName("Qty")]
        public string? Qty { get; set; }

        [DisplayName("Price")]
        public string? Price { get; set; }

        [DisplayName("Line Total")]
        public string? LineTotal { get; set; }

        [DisplayName("Shipping Method")]
        public string? ShippingMethod { get; set; }

        [DisplayName("Shipping Term")]
        public string? ShippingTerm { get; set; }

        public Asset Asset { get; set; }
        public Supplier Supplier { get; set; }
    }
}
