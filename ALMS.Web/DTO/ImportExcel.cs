using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ALMS.Web.DTO
{
    public class ImportExcel
    {
        public int id { get; set; }
        public string ddlTable { get; set; }
        public string SheetName { get; set; }
        public string mapping { get; set; }
        public string txtSQL { get; set; }
    }
}