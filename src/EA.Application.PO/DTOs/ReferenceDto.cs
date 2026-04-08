using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
#nullable enable
namespace EA.Application.PO.DTOs
{
    public class ReferenceDto
    {
        public Guid? RefId { get; set; }
        public string? RefCode { get; set; }
        public string? Type { get; set; }
        public string? Link { get; set; }
        public string? Product { get; set; }
        public int? Ind { get; set; }
    }
}

