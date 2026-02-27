using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALMS.Core.Models
{
    public class ChdGlobal:BaseEntity
    {
        [Key]
        public int ChdGlobalId { get; set; }
        public override int Id => ChdGlobalId;
        [DisplayName("Global ID")]

        public int? GlobalId { get; set; }
        [DisplayName("Label")]

        public string? Label { get; set; }
        [DisplayName("Value")]

        public string? Value { get; set; }
     
       
    }
}
