using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace ALMS.Web.DTO
{
    public class SupplierDTO:BaseDTO
    {

        [DisplayName("Supplied By ")]
        public int SupplierId { get; set; }
     

        [DisplayName("Asset")]
        public string AssetGroupId { get; set; }

        [DisplayName("Supplier Date")]
        public DateTime? SupplyDate { get; set; }


        [DisplayName("Catalogue")]
        public string Catalogue { get; set; }

        [DisplayName("Supplier Name")]
        public string SupplierName { get; set; }

        [DisplayName("Supplier Detail")]
        public string SupplierDetail { get; set; }

        [DisplayName("Phone")]
        public string Phone { get; set; }

        [DisplayName("Email")]
        public string Email { get; set; }


        // Purchase 
        public string PurchaseId { get; set; }

        [DisplayName("Purchase Date")]
        public DateTime? PurchaseDate { get; set; }

        [DisplayName("Asset Purchased ")]

        public string AssetId { get; set; }

       

      


        [DisplayName("Description")]
        public string Description { get; set; }

        [DisplayName("Qty")]
        public string Qty { get; set; }

        [DisplayName("Price")]
        public string Price { get; set; }

        [DisplayName("Line Total")]
        public string LineTotal { get; set; }

        [DisplayName("Shipping Method")]
        public string ShippingMethod { get; set; }

        [DisplayName("Shipping Term")]
        public string ShippingTerm { get; set; }
    }
}