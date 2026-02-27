using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALMS.Core.Models
{
    public class Asset:BaseEntity
    {
        [Key]
        public int AssetId { get; set; }
        public override int Id => AssetId;
        [DisplayName("Serial No")]
        public string? SerialNo { get; set; }
        [DisplayName("Batch No")]
        public string? BatchNo { get; set; }
        [DisplayName("Category")]
        public int AssetGroupId { get; set; }
        [DisplayName("Item")]
        public string? AssetName { get; set; }
       [DisplayName("Sub Category")]
        public int AssetSubGroupId { get; set; }
        [DisplayName("Description")]

        public string? AssetDescription { get; set; }
        [DisplayName("Area")]
        public string? Location { get; set; }
        [DisplayName("Maker")]

        public string? Manufacturer { get; set; }
        [DisplayName("UnitCost")]

        public decimal UnitCost { get; set; }

        [DisplayName("Unit")]

        public string? Unit { get; set; }
    

        [DisplayName("UnitType")]

        public string? UnitType { get; set; }

        [DisplayName("Qty")]

        public int Qty { get; set; }
        [DisplayName("SupplyDate")]

        public DateTime? SupplyDate { get; set; }
        [DisplayName("ExpiryDate")]

        public DateTime? ExpiryDate { get; set; }
        [DisplayName("Status")]

        public string? Status { get; set; }
        [DisplayName("Maintenance")]

        public string? Maintenance { get; set; }
       [DisplayName("Department")]

       public string? Department { get; set; }
        [DisplayName("Warranty")]

        public string? Warranty { get; set; }

        [ForeignKey("AssetGroupId")]
        public AssetGroup AssetGroup { get; set; }

        [ForeignKey("AssetSubGroupId")]
        public AssetSubGroup AssetSubGroup { get; set; }
    }
}
