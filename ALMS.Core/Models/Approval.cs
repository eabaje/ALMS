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
   public class Approval:BaseEntity
    {
        [Key]
        public int ApprovalId { get; set; }
        public override int Id => ApprovalId;

        [DisplayName("Project")]
        public string? ProjectId { get; set; }
       
        [DisplayName("Job Status")]
        public JobStatus JobStatus { get; set; }

        [DisplayName("Assigned To")]
        public string? AssignedTo { get; set; }

        [DisplayName("Analysis")]
        public string? Analysis { get; set; }

        [DisplayName("Analysis Method")]
        public string? AnalysisMethod { get; set; }

        [DisplayName("Approval Status")]
        public ApproveStatus ApprovalStatus { get; set; }

        [DisplayName("Approval Date")]
        public DateTime ApprovalDate { get; set; }

        [DisplayName("Approved By")]
        public string? ApprovedBy { get; set; }

        [DisplayName("% Completion")]
        public string? PercentageComplete { get; set; }

        [DisplayName("Days Left")]
        public string? DaysLeft { get; set; }

        [DisplayName("Comment")]
        public string? Comment { get; set; }


        public virtual CoC CoC { get; set; }
    }
}
