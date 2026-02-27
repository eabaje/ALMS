using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALMS.Core.Models
{
    public class AssetGroup:BaseEntity
    {
        [Key]
        public int AssetGroupId { get; set; }
        public override int Id => AssetGroupId;

        [DisplayName("Category")]

        public string? Category { get; set; }
        [DisplayName("Description")]

        public string? Description { get; set; }
        [DisplayName("Unit of Measure")]

        public string? UnitMeasure { get; set; }
       
     
    }
}
