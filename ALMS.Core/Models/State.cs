using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALMS.Core.Models
{
    public class States
    {

        [DisplayName("Reference Number")]
        [Key]
        public int Id { get; set; }
        [DisplayName("State")]
        public string State { get; set; }
        [DisplayName("LGA")]
        public string LGA { get; set; }

        
    }
}
