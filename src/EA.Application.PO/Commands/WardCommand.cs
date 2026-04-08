using Consul;
using EA.Application.PO.Commands.Validations;
using EA.NetDevPack.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Application.PO.Commands
{
    public class WardCommand : Command
    {
        public Guid Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string ShortName { get; set; }
        public Guid DistrictId { get; set; }
        public string Note { get; set; }
        public int Status { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }

    public class WardAddCommand : WardCommand
    {
        public WardAddCommand(Guid id, string code, string name, string? shortName, Guid districtId, string? note, int status, Guid? createdBy, DateTime? createdDate)
        {
            Id = id;
            Code = code;
            Name = name;
            ShortName = shortName;
            DistrictId = districtId;
            Note = note;
            Status = status;
            CreatedBy = createdBy;
            CreatedDate = createdDate;
    }
        public override bool IsValid()
        {
            ValidationResult = new WardAddCommandValidation().Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class WardEditCommand : WardCommand
    {
        public WardEditCommand(Guid id, string code, string name, string? shortName, Guid districtId, string? note, int status, Guid? createdBy, DateTime? createdDate, Guid? updatedBy, DateTime? updatedDate)
        {
            Id = id;
            Code = code;
            Name = name;
            ShortName = shortName;
            DistrictId = districtId;
            Note = note;
            Status = status;
            CreatedBy = createdBy;
            CreatedDate = createdDate;
            UpdatedBy = updatedBy;
            UpdatedDate = updatedDate;
        }
        public override bool IsValid()
        {
            ValidationResult = new WardEditCommandValidation().Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class WardDeleteCommand : WardCommand
    {
        public WardDeleteCommand(Guid id)
        {
            Id = id;
        }
        public override bool IsValid()
        {
            ValidationResult = new WardDeleteCommandValidation().Validate(this);
            return ValidationResult.IsValid;
        }
    }
}
