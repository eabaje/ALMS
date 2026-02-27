using ALMS.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALMS.Core.Models
{
   public  class Schedule : BaseEntity
    {
        [Key]
        public int SchdeuleId { get; set; }
        public override int Id => SchdeuleId;

        [DisplayName("Asset")]
        public int AssetId { get; set; }

        [DisplayName("Frequency")]
        public int Frequency { get; set; }

        [DisplayName("Status")]
        public Status Status { get; set; }
        public Asset Asset { get; set; }
     //  public Maintenance Maintenance { get; set; }
    }
}
