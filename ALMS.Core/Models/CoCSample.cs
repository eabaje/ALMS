using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALMS.Core.Models
{
  

public class CoCSample:BaseEntity
{
        [Key]
        public int CoCSampleId { get; set; } 
        public override int Id => CoCSampleId;

        [DisplayName("Ref ID")]
        public string? RefID { get; set; }

        [DisplayName("Sample Date")]
        public DateTime SampleDate { get; set; }

        [DisplayName("Lab Sample ID")]
        public string? LabSampleID { get; set; }

        [DisplayName("Lab Sample Name")]
        public string? LabSampleName { get; set; }

        [DisplayName("Client Sample ID")]
        public string? ClientSampleID { get; set; }

        [DisplayName("Sample Depth Name")]
        public string? SampleDepth { get; set; }
        [DisplayName("Sample Type")]
        public string? SampleType { get; set; }

        [DisplayName("Sample Condition")]
        public string? SampleCondition { get; set; }

        [DisplayName("Preservation Method")]
        public string? PreservationMethod { get; set; }

        [DisplayName("Comment")]
        public string? Comment { get; set; }
  
        public CoC CoC { get; set; }
    }

}