using EA.Domain.PO.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Application.PO.DTOs
{
    public class SortItemDto
    {
        public Guid Id { get; set; }
        public int SortOrder { get; set; }
    }
}
