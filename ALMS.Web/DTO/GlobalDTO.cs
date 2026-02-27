using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ALMS.Web.DTO
{
    public class GlobalDTO
    {
    
        public int Id { get; set; }
        public int GlobalId { get; set; }
        public string GlobalName { get; set; }
        public Nullable<System.DateTime> AlertDate { get; set; }
        public string Label { get; set; }
        public string Value { get; set; }
        public string Comment { get; set; }



    }
}