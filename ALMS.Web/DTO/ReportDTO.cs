using ALMS.Core.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace ALMS.Web.DTO
{
    public class ReportDTO
    {

        public List<AssetGroupDTO> Category { get; set; }
        public List<AssetSubGroupDTO> SubCategory { get; set; }
        
    }

    public class ReportViewModel
    {
        public string Title { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public DataTable Records { get; set; }
    }

}