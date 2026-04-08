using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Domain.PO.Models
{
    public class SYS_API_SOURCE_GET_COMBOBOXResult
    {
        public Guid Id { get; set; }
        public string? Key { get; set; }
        public string? Label { get; set; }
        public Guid Value { get; set; }
        public string? Method { get; set; }
        public string? Url { get; set; }
        public string? Body { get; set; }
    }
}
