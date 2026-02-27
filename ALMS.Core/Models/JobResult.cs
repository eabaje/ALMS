using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALMS.Core.Models
{
    public class JobResult : BaseEntity
    {

        [Key]
        public int JobResultId { get; set; }
        public override int Id => JobResultId;

        [DisplayName("Sample Id")]
        public string? SampleId { get; set; }

        [DisplayName("Project Ref.")]
        public string? ProjectId { get; set; }

        [DisplayName("Parameter")]
        public string? Parameter { get; set; }

        [DisplayName("Result")]
        public string? Result { get; set; }
       
    }
}
