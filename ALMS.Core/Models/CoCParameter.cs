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
   
    public class CoCParameter:BaseEntity
    {
        [Key]
        public int CoCParamId { get; set; }
        public override int Id => CoCParamId;

        [DisplayName("lab Sample Ref Number")]
        public string? RefID { get; set; }
        

       
        [DisplayName("Parameter Constant")]
        public string? ParamConstant { get; set; }
        [DisplayName("Parameter Name")]
        public string? FieldName { get; set; }
        [DisplayName("Parameter Value")]
        public string? FieldValue { get; set; }
        [DisplayName("Reference Number")]
        public DateTime? ReceiptDate { get; set; }
        [DisplayName("Reference Number")]
        public DateTime? DateTo { get; set; }
        // ✅ Navigation property
        [ForeignKey(nameof(JobId))] 
        public int JobId { get; set; }
        public virtual Job Job { get; set; } = null!;

    }

}
