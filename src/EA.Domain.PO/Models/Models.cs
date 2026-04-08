using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Domain.PO.Models
{
    public class FilterParams
    {
        public string? Key { get; set; }
        public string? Value { get; set; }
        public string? Ope { get; set; }
    }
}
