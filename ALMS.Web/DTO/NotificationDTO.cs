using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ALMS.Web.DTO
{
    public class NotificationDTO
    {
     
        public int JobAlert { get; set; }
        public int IncidentAlert { get; set; }
        public int ApprovalAlert { get; set; }
        
    }
}