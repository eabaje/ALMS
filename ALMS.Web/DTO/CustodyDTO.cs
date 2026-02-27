using ALMS.Core.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;
using ALMS.Core;

namespace ALMS.Web.DTO
{
    public class CustodyDTO:BaseDTO
    {
        public int CoCId { get; set; }


        [DisplayName("Reference Number")]

        public string RefID { get; set; }

        [DisplayName("Project ID")]
        public string ProjectId{ get; set; }
        [DisplayName("Project Date")]

        public DateTime? ProjectDate { get; set; }
        [DisplayName("Project Title")]

        public string ProjectTitle { get; set; }
        [DisplayName("Project Manager")]

        public string ProjectManager { get; set; }
        [DisplayName("Client Name")]

        public string ClientName { get; set; }
        [DisplayName("Lab Quote No")]

        public string LabQuoteNo { get; set; }

        [DisplayName("Job Status")]

        public JobStatus JobStatus { get; set; }

        [DisplayName("Approval Status")]

        public  ApproveStatus ApprovalStatus { get; set; }


        //**********************************//
        public int JobResultId { get; set; }

        [DisplayName("Lab Sample ID")]
        public string LabSampleID { get; set; }
        [DisplayName("Client Sample ID")]

        public string ClientSampleID { get; set; }
        [DisplayName("Sample Type")]

        public string SampleType { get; set; }

        [DisplayName("Sample Depth")]

        public string SampleDepth { get; set; }

        [DisplayName("Sample Date")]

        public DateTime? SampleDate { get; set; }


        [DisplayName("Sample Condition")]

        public string SampleCondition { get; set; }
        [DisplayName("Method of Preservation")]

        public string PreservationMethod { get; set; }
        [DisplayName("Contact")]

        public string ContactPerson { get; set; }
        [DisplayName("Sampler")]

        public string Sampler { get; set; }
        [DisplayName("Sample Recieved By")]

        public string SampleRecievedBy { get; set; }
        [DisplayName("Comment")]

        public string Comment { get; set; }

        //*****************************************//

        public string Param { get; set; }
        public string OtherParam { get; set; }

        public string hdCount { get; set; }

        [DisplayName("Parameter Name")]
        public string FieldName { get; set; }
        [DisplayName("Parameter Value")]
        public string FieldValue { get; set; }
        [DisplayName("Reference Number")]
        public DateTime? ReceiptDate { get; set; }
        [DisplayName("Reference Number")]
        public DateTime? DateTo { get; set; }

        public Approval Approval { get; set; }

        public Job Job { get; set; }
        public IEnumerable<Job> Jobs { get; set; }

        public Upload upload { get; set; }
        public IEnumerable<Upload> Upload { get; set; }
        public IEnumerable<JobResult> JobResult { get; set; }
        public CoCParameterConstant CoCParameterConstant { get; set; }
        public IEnumerable<CoCSample> cocSample { get; set; }
       public IEnumerable<CoCParameter>cocParameter { get; set; }
    }
}
  
