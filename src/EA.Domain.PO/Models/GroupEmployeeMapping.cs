#nullable disable
using EA.NetDevPack.Domain;
using EA.Domain.PO.Models;
using System;

namespace EA.Domain.PO.Models
{
    public partial class GroupEmployeeMapping : Entity, IAggregateRoot
    {
        public Guid Id { get; set; }
        public Guid? EmployeeId { get; set; }
        public Guid? GroupEmployeeId { get; set; }
        public bool? IsLeader { get; set; }
        public virtual GroupEmployee? GroupEmployee { get; set; }
    }
}
