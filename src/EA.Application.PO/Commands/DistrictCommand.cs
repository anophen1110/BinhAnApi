using Consul;
using EA.Application.PO.Commands.Validations;
using EA.Domain.PO.Models;
using EA.NetDevPack.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Application.PO.Commands
{
    public class DistrictCommand : Command
    {

        public Guid Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string ShortName { get; set; }
        public Guid StateProvinceId { get; set; }
        public string Note { get; set; }
        public int Status { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }

    public class DistrictAddCommand : DistrictCommand
    {
        public DistrictAddCommand(Guid id, string code, string name, string? shortName, Guid stateProvinceId, string? note, int status, Guid? createdBy, DateTime? createdDate)
        {
            Id = id;
            Code = code;
            Name = name;
            ShortName = shortName;
            StateProvinceId = stateProvinceId;
            Note = note;
            Status = status;
            CreatedBy = createdBy;
            CreatedDate = createdDate;
        }
        public override bool IsValid()
        {
            ValidationResult = new DistrictAddCommandValidation().Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class DistrictEditCommand : DistrictCommand
    {
        public DistrictEditCommand(Guid id, string code, string name, string? shortName, Guid stateProvinceId, string? note, int status, Guid? createdBy, DateTime? createdDate, Guid? updatedBy, DateTime? updatedDate)
        {
            Id = id;
            Code = code;
            Name = name;
            ShortName = shortName;
            StateProvinceId = stateProvinceId;
            Note = note;
            Status = status;
            CreatedBy = createdBy;
            CreatedDate = createdDate;
            UpdatedBy = updatedBy;
            UpdatedDate = updatedDate;
        }
        public override bool IsValid()
        {
            ValidationResult = new DistrictEditCommandValidation().Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class DistrictDeleteCommand : DistrictCommand
    {
        public DistrictDeleteCommand(Guid id)
        {
            Id = id;
        }
        public override bool IsValid()
        {
            ValidationResult = new DistrictDeleteCommandValidation().Validate(this);
            return ValidationResult.IsValid;
        }
    }
}
