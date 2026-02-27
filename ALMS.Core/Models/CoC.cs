using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALMS.Core.Models
{
    

public class CoC:BaseEntity
{
        [Key]
        public int CoCId { get; set; }
        public override int Id => CoCId;


        [DisplayName("Reference Number")]

        public string? RefID { get; set; }
     
        [DisplayName("Project ID")]
        public string? ProjectId { get; set; }
        [DisplayName("Project Date")]

        public DateTime? ProjectDate { get; set; }
        [DisplayName("Project Title")]

        public string? ProjectTitle { get; set; }
        [DisplayName("Project Manager")]

        public string? ProjectManager { get; set; }
        
        [DisplayName("Client Id")]

        public string? ClientId { get; set; }
        

        
        [DisplayName("Contact")]

        public string? ContactPerson { get; set; }
        [DisplayName("Sampler")]

        public string? Sampler { get; set; }
        [DisplayName("Sample Recieved By")]

        public string? SampleRecievedBy { get; set; }
         [DisplayName("Comment")]

            public string? Comment { get; set; }
     

       

        public virtual ICollection<Job> Jobs { get; set; } = new List<Job>();

    }
}
