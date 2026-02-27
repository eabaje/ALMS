using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace ALMS.Web.DTO
{
    public class TableDTO
    {
        [DisplayName("Table Id")]
        public string TableId { get; set; }

        [DisplayName("Table Name")]
        public string TableName { get; set; }
      
    }
}