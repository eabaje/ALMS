using ALMS.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALMS.Core.Models
{
    public class JobReview:BaseEntity
    {
        [Key]
        public int JobReviewId { get; set; }
        public override int Id => JobReviewId;

        [DisplayName("Review Date")]
        public DateTime? ReviewDate { get; set; }

       

        [DisplayName("Reviewed By ")]
        public string? Reviewer { get; set; }

        [DisplayName("Comment")]
        public string? Comment { get; set; }

        [DisplayName("Review")]
        public string? Review { get; set; }

        [DisplayName("Accepted?")]
        public bool Accepted { get; set; }

        [DisplayName("Approval Status")]
        public ApproveStatus ApprovalStatus { get; set; }


        [ForeignKey(nameof(Job))]
       
        public int JobId { get; set; }  
        public  Job? Job { get; set; }

        public virtual ApplicationUser User { get; set; }

    }
}
