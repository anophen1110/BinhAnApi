using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Domain.PO.Models
{
    public class SYS_SETTING_DYNAMIC_CHECK_DATA_OPTION_COLUMNResult
    {
        public Guid Id { get; set; }
        public string? SchemaName { get; set; }
        public string? TableName { get; set; }
        public int? TotalDataOptionColumns { get; set; }
        public bool? IsEnough { get; set; }
        public string? MissingColumns { get; set; }
    }
}
