using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Domain.PO.Models
{
    public partial class SYS_SP_GET_Table_DataViewsResult
    {
        public Guid Id { get; set; }
        public string Status { get; set; }
        public string DataJson { get; set; }
        public string Description { get; set; }
    }
    public partial class SP_GET_COUNT_RECORD_MENU
    {
        public Guid Id { get; set; }
        public string Screen { get; set; }
        public int Count { get; set; }
    }
}
