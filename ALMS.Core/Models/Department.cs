using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALMS.Core.Models
{
   public class Department
    {

        [DisplayName("Reference Number")]
        [Key]
        public int Id { get; set; }
        [DisplayName("Job ID")]

        public string Companyid { get; set; }
        [DisplayName("Job ID")]

        public string Dept { get; set; }
    }


    
}
