using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALMS.Core.Models
{
    public class AssetSubGroup:BaseEntity
    {
        [Key]
        public int AssetSubGroupId { get; set; }
        public override int Id => AssetSubGroupId;
        [DisplayName("Item Category")]
         public int AssetGroupId { get; set; }

        [DisplayName("Sub Category")]
        public string? SubCategory { get; set; }
       
     
        public virtual AssetGroup AssetGroup { get; set; }
    }

}
