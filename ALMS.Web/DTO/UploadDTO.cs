using ALMS.Core.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ALMS.Web.DTO
{
    public class UploadDTO:BaseDTO
    {
       
        public int UploadId { get; set; }
       
        [DisplayName("File Category")]
        public string Category { get; set; }
        [DisplayName("File Name")]
        public string FileName { get; set; }
        [DisplayName("File Reference")]
        public string RefId { get; set; }
        [DisplayName("DirectoryPath")]
        public string Directory { get; set; }
        [DisplayName("Comment")]
        public string Comment { get; set; }


        public List<Upload> Upload { get; set; }
    }

    public class StateDTO
    {
        public int Id { get; set; }
       
        [DisplayName("State")]
        public string State { get; set; }
        [DisplayName("LGA")]
        public string LGA { get; set; }
    }
}