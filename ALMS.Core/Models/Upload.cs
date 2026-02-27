using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALMS.Core.Models
{
   public  class Upload:BaseEntity
    {
        [Key]
        public int UploadId { get; set; }
        public override int Id => UploadId;
        [DisplayName("File Category")]
         public string? Category { get; set; }
        [DisplayName("File Name")]
        public string? FileName { get; set; }
        [DisplayName("File Reference")]
        public string? RefId { get; set; }
        [DisplayName("DirectoryPath")]
        public string? Directory { get; set; }
        [DisplayName("Comment")]
        public string? Comment { get; set; }

    }
}
