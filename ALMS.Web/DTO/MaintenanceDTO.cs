using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace ALMS.Web.DTO
{
    public class MaintenanceDTO:BaseDTO
    {

        public int MaintenanceId { get; set; }
      

        [DisplayName("AssetId")]
        public string AssetId { get; set; }
        [DisplayName("Asset")]
        public string AssetName { get; set; }

        [DisplayName("Maintenance Initial Date")]
        public DateTime? MaintenanceDate { get; set; }

        [DisplayName("Maintenance NextDate")]
        public DateTime? MaintenanceNextDate { get; set; }

        [DisplayName("Technician")]
        public string Technician { get; set; }

        [DisplayName("Supervisor")]
        public string Supervisor { get; set; }

        [DisplayName("Condition Before")]
        public string ConditionBefore { get; set; }

        [DisplayName("Condition After")]
        public string ConditionAfter { get; set; }

        [DisplayName("Work Description")]
        public string WorkDescription { get; set; }

        [DisplayName("Comment")]
        public string Comment { get; set; }

        [DisplayName("Action Point")]
        public string ActionPoint { get; set; }
    }
}