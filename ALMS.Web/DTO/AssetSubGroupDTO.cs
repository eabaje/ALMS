using ALMS.Core.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace ALMS.Web.DTO
{
    public class AssetSubGroupDTO
    {
        [DisplayName("Category")]
        public string Category { get; set; }


        [DisplayName("Sub Category")]
        public string AssetSubGroupId { get; set; }
       
        [DisplayName("Qty")]

        public int Qty { get; set; }

        public List<Asset> Items { get; set; }
    }
}