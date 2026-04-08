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
    public class StateProvinceCommand : Command
    {
        public Guid Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string ShortName { get; set; }
        public Guid CountryId { get; set; }
        public string Note { get; set; }
        public int Status { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }

    public class StateProvinceAddCommand : StateProvinceCommand
    {
        public StateProvinceAddCommand(Guid id, string code, string name, string? shortName, Guid countryId, string? note,int status, Guid? createdBy, DateTime? createdDate)
        {
            Id = id;
            Code = code;
            Name = name;
            ShortName = shortName;
            CountryId = countryId;
            Note = note;
            Status = status;
            CreatedBy = createdBy;
            CreatedDate = createdDate;
        }
        public override bool IsValid()
        {
            ValidationResult = new StateProvinceAddCommandValidation().Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class StateProvinceEditCommand : StateProvinceCommand
    {
        public StateProvinceEditCommand(Guid id, string code, string name, string? shortName, Guid countryId, string? note, int status, Guid? createdBy, DateTime? createdDate, Guid? updatedBy, DateTime? updatedDate)
        {
            Id = id;
            Code = code;
            Name = name;
            ShortName = shortName;
            CountryId = countryId;
            Note = note;
            Status = status;
            CreatedBy = createdBy;
            CreatedDate = createdDate;
            UpdatedBy = updatedBy;
            UpdatedDate = updatedDate;
        }
        public override bool IsValid()
        {
            ValidationResult = new StateProvinceEditCommandValidation().Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class StateProvinceDeleteCommand : StateProvinceCommand
    {
        public StateProvinceDeleteCommand(Guid id)
        {
            Id = id;
        }
        public override bool IsValid()
        {
            ValidationResult = new StateProvinceDeleteCommandValidation().Validate(this);
            return ValidationResult.IsValid;
        }
    }
}
