using ALMS.Core.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace ALMS.Web.DTO
{
    public class AssetGroupDTO : BaseDTO
    {

        public int AssetId { get; set; }

        [DisplayName("AssetGroupId")]
        public int AssetGroupId { get; set; }

        [DisplayName("AssetSubGroupId")]
        public int AssetSubGroupId { get; set; }

        [DisplayName("Serial No")]
        public string SerialNo { get; set; }
        [DisplayName("Batch No")]
        public string BatchNo { get; set; }
        [DisplayName("Category")]
        public string AssetGroupName { get; set; }

        [DisplayName("Category")]

        public string? Category { get; set; }
        [DisplayName("Description")]

        public string? Description { get; set; }
        [DisplayName("Unit of Measure")]

        public string? UnitMeasure { get; set; }

        [DisplayName("Item")]
        public string AssetName { get; set; }

        [DisplayName("Sub Category")]
        public string AssetSubGroupName { get; set; }

        [DisplayName("Description")]

        public string AssetDescription { get; set; }
        [DisplayName("Unit of Measure")]

     


        public int Qty { get; set; }
    }
}