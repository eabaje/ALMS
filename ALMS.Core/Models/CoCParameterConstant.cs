using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALMS.Core.Models
{
   public class CoCParameterConstant:BaseEntity
    {
        [Key]
        public int CoCParamId { get; set; }
        public override int Id => CoCParamId;

        [DisplayName("Parameter Name")]
        public string? ParamName { get; set; }
        [DisplayName("Parameter Code")]
        public string? ParamConstant { get; set; }
    }
}
