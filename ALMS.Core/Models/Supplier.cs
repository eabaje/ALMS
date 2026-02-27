using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALMS.Core.Models
{
   


    public class Supplier:BaseEntity
    {
        [Key]
        public int SupplierId { get; set; }
        public override int Id => SupplierId;

        [DisplayName("Asset")]
        public string? AssetGroupId { get; set; }

        [DisplayName("Supplier Date")]
        public DateTime? SupplyDate { get; set; }


        [DisplayName("Catalogue")]
        public string? Catalogue { get; set; }

        [DisplayName("Supplier Name")]
        public string? SupplierName { get; set; }

        [DisplayName("Supplier Detail")]
        public string? SupplierDetail { get; set; }

        [DisplayName("Phone")]
        public string? Phone { get; set; }

        [DisplayName("Email")]
        public string? Email { get; set; }
    }

}
