using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALMS.Core.Models
{ 
    public class AuditLog
    {
        [Key]
        public long ID { get; set; }
        public Guid AuditLogID { get; set; }
        public string? IPAddress { get; set; }
        public string? UserName { get; set; }
        public DateTime EventDate { get; set; }
        public string? EventType { get; set; }
        public string? DataType { get; set; }
        public string? TableName { get; set; }
        public string? RecordID { get; set; }
        public string? ColumnName { get; set; }
        public string? OriginalValue { get; set; }
        public string? NewValue { get; set; }
    }

    public class AuditModel
    {
        public AuditModel()
        {
            Changes = new List<AuditDelta>();
        }
        public string? UserName { get; set; }
        public string? EventType { get; set; }
        public string? DataType { get; set; }
        public string? EventDate { get; set; }
        public string? RecordID { get; set; }
        public string? IPAddress { get; set; }
        public List<AuditDelta> Changes { get; set; }
    }

    public class AuditDelta
    {
        public string? FieldName { get; set; }
        public string? ValueBefore { get; set; }
        public string? ValueAfter { get; set; }
    }
}
