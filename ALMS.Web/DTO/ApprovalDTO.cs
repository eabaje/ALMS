using ALMS.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ALMS.Web.DTO
{
    public class ApprovalDTO
    {
        public Approval approvals { get; set; }
        public List<Job> Jobs { get; set; }
        public List<Approval> Approvals { get; set; }
    }
}