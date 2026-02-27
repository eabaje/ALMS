using ALMS.Core.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace ALMS.Web.DTO
{
    public class AssetDTO:BaseDTO
    {
        public int AssetId { get; set; }
        
        [DisplayName("Serial No")]
        public string SerialNo { get; set; }
        [DisplayName("Batch No")]
        public string BatchNo { get; set; }
        [DisplayName("Category")]
        public string AssetGroupId { get; set; }
        [DisplayName("Item")]
        public string AssetName { get; set; }
        [DisplayName("Sub Category")]
        public string AssetSubGroupId { get; set; }
        [DisplayName("Description")]

        public string AssetDescription { get; set; }
        [DisplayName("Location")]
        public string Location { get; set; }
        [DisplayName("Manufacturer")]

        public string Manufacturer { get; set; }
        [DisplayName("UnitCost")]

        public decimal UnitCost { get; set; }
        [DisplayName("Qty")]

        public int Qty { get; set; }
        [DisplayName("SupplyDate")]

        public DateTime? SupplyDate { get; set; }
        [DisplayName("ExpiryDate")]

        public DateTime? ExpiryDate { get; set; }
        [DisplayName("Status")]

        public string Status { get; set; }
        [DisplayName("Maintenance")]

        public string Maintenance { get; set; }
        [DisplayName("Department")]

        public string Department { get; set; }
        [DisplayName("Warranty")]

        public string Warranty { get; set; }

        public virtual AssetGroup AssetGroup { get; set; }

    }
}