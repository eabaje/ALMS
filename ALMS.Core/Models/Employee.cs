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
    public class Employee : BaseEntity
    {

        [Key]
        public int EmpId { get; set; }
        public override int Id => EmpId;

       

        [ForeignKey("Id")]
        public ApplicationUser? User { get; set; }

    }
}
