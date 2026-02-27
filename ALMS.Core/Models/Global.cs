using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALMS.Core.Models
{
    public class Global:BaseEntity
    {
        [Key]

        public int GlobalId { get; set; }
        public override int Id => GlobalId;

        [DisplayName("Global Name")]
        public string? GlobalName { get; set; }

        public virtual ICollection<ChdGlobal> ChdGlobal { get; set; }



    }
}
