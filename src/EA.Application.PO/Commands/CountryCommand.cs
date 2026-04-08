using Consul;
using EA.Application.PO.Commands.Validations;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.Messaging;
using MassTransit.Internals.GraphValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace EA.Application.PO.Commands
{
    public class CountryCommand : Command
    {
        public Guid Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string? ShortName { get; set; }
        public string LocalName { get; set; }
        public string? Note { get; set; }
        public int DisplayOrder { get; set; }
        public int Status { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }

    public class CountryAddCommand : CountryCommand
    {
        public CountryAddCommand(Guid id, string code, string name, string? shortName, string localName, string? note, int displayOrder, int status, Guid? createdBy, DateTime? createdDate)
        {
            Id = id;
            Code = code;
            Name = name;
            ShortName = shortName;
            LocalName = localName;
            Note = note;
            DisplayOrder = displayOrder;
            Status = status;
            CreatedBy = createdBy;
            CreatedDate = createdDate;
        }
        public override bool IsValid()
        {
            ValidationResult = new CountryAddCommandValidation().Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class CountryEditCommand : CountryCommand
    {
        public CountryEditCommand(Guid id, string code, string name, string? shortName, string localName, string? note, int displayOrder, int status, Guid? createdBy, DateTime? createdDate, Guid? updatedBy, DateTime? updatedDate)
        {
            Id = id;
            Code = code;
            Name = name;
            ShortName = shortName;
            LocalName = localName;
            Note = note;
            DisplayOrder = displayOrder;
            Status = status;
            CreatedBy = createdBy;
            CreatedDate = createdDate;
            UpdatedBy = updatedBy;
            UpdatedDate = updatedDate;
        }
        public override bool IsValid()
        {
            ValidationResult = new CountryEditCommandValidation().Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class CountryDeleteCommand : CountryCommand
    {
        public CountryDeleteCommand(Guid id)
        {
            Id = id;
        }
        public override bool IsValid()
        {
            ValidationResult = new CountryDeleteCommandValidation().Validate(this);
            return ValidationResult.IsValid;
        }
    }
}
