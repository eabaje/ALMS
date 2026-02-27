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
   public class Notifications:BaseEntity
    {
        [Key]
        public int NotifyId { get; set; }
        public override int Id => NotifyId;

        [DisplayName("Notify Date")]
        public DateTime? NotifyDate { get; set; }
        [DisplayName("NotificationType")]
        public NotificationType? Type { get; set; }

        [DisplayName("Recipient")]
        public string? RecipientId { get; set; }

        [DisplayName("Recipient")]
        public string? Recipient { get; set; }

        [DisplayName("Message")]
        public string? Message { get; set; }



    }
}
