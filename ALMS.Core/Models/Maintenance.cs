using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALMS.Core.Models
{
   public  class Maintenance : BaseEntity

    {
        [Key]
        public int MaintenanceId { get; set; }
        public override int Id => MaintenanceId;

        [DisplayName("Asset")]
        public string? AssetId { get; set; }

        [DisplayName("Maintenance Initial Date")]
        public DateTime? MaintenanceDate { get; set; }

        [DisplayName("Maintenance NextDate")]
        public DateTime? MaintenanceNextDate { get; set; }

        [DisplayName("Technician")]
        public string? Technician { get; set; }

        [DisplayName("Supervisor")]
        public string? Supervisor { get; set; }

        [DisplayName("Condition Before")]
        public string? ConditionBefore { get; set; }

        [DisplayName("Condition After")]
        public string? ConditionAfter { get; set; }

        [DisplayName("Work Description")]
        public string? WorkDescription { get; set; }

        [DisplayName("Comment")]
        public string? Comment { get; set; }

        [DisplayName("Action Point")]
        public string? ActionPoint { get; set; }

        [DisplayName("File Name")]
        public string? FileName { get; set; }

     
        public Asset Asset { get; set; }

    }

}
