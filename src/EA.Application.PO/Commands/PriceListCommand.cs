using Consul;
using EA.Application.PO.Commands.Validations;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.Application.PO.DTOs;
using EA.NetDevPack.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DocumentFormat.OpenXml.VariantTypes;
using System.Security.AccessControl;

namespace EA.Application.PO.Commands
{
    public class PriceListCommand : Command
    {
        public Guid Id { get; set; }
        public Guid OrganizationId { get; set; }
        public string? Code { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public int? Status { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? Currency { get; set; }
        public string? CurrencyName { get; set; }
        public int? DisplayOrder { get; set; }
        public int? Type { get; set; }
        public Guid? ObjectGroupId { get; set; }
        public string? ObjectGroupCode { get; set; }
        public string? ObjectGroupName { get; set; }
        public Guid? ObjectId { get; set; }
        public string? ObjectCode { get; set; }
        public string? ObjectName { get; set; }
        public Guid? ParentId { get; set; }
        public string? File { get; set; }
        public bool? IsUploadFile { get; set; }
        public string? DataOption1 { get; set; }
        public string? DataOption2 { get; set; }
        public string? DataOption3 { get; set; }
        public string? DataOption4 { get; set; }
        public string? DataOption5 { get; set; }
        public string? DataOption6 { get; set; }
        public string? DataOption7 { get; set; }
        public string? DataOption8 { get; set; }
        public string? DataOption9 { get; set; }
        public string? DataOption10 { get; set; }
        public string? DataOption11 { get; set; }
        public string? DataOption12 { get; set; }
        public string? DataOption13 { get; set; }
        public string? DataOption14 { get; set; }
        public string? DataOption15 { get; set; }
        public string? DataOption16 { get; set; }
        public string? DataOption17 { get; set; }
        public string? DataOption18 { get; set; }
        public string? DataOption19 { get; set; }
        public string? DataOption20 { get; set; }
        public string? DataOption21 { get; set; }
        public string? DataOption22 { get; set; }
        public string? DataOption23 { get; set; }
        public string? DataOption24 { get; set; }
        public string? DataOption25 { get; set; }
        public string? DataOption26 { get; set; }
        public string? DataOption27 { get; set; }
        public string? DataOption28 { get; set; }
        public string? DataOption29 { get; set; }
        public string? DataOption30 { get; set; }
        public List<PriceListDetailDto>? PriceListDetail { get; set; }
        public List<DeleteByIdDto>? DeletePriceListDetail { get; set; }
    }

    public class PriceListUploadFileCommand : PriceListCommand
    {
        public PriceListUploadFileCommand(
         Guid id,
         string? file
        )
        {
            Id = id;
            File = file;
        }
        public bool IsValidPriceList(IPriceListRepository _context)
        {
            ValidationResult = new PriceListUploadFileCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class PriceListAddCommand : PriceListCommand
    {
        public PriceListAddCommand(
             Guid id,
             Guid organizationId,
            string? code,
            string? name,
            string? description,
            int? status,
            DateTime? startDate,
            DateTime? endDate,
            string? currency,
            string? currencyName,
            int? displayOrder,
            int? type,
            Guid? objectGroupId,
            string? objectGroupCode,
            string? objectGroupName,
            Guid? objectId,
            string? objectCode,
            string? objectName,
            Guid? parentId,
            string? file,
            string? dataOption1,
            string? dataOption2,
            string? dataOption3,
            string? dataOption4,
            string? dataOption5,
            string? dataOption6,
            string? dataOption7,
            string? dataOption8,
            string? dataOption9,
            string? dataOption10,
            string? dataOption11,
            string? dataOption12,
            string? dataOption13,
            string? dataOption14,
            string? dataOption15,
            string? dataOption16,
            string? dataOption17,
            string? dataOption18,
            string? dataOption19,
            string? dataOption20,
            string? dataOption21,
            string? dataOption22,
            string? dataOption23,
            string? dataOption24,
            string? dataOption25,
            string? dataOption26,
            string? dataOption27,
            string? dataOption28,
            string? dataOption29,
            string? dataOption30,
            List<PriceListDetailDto>? details)
        {
            OrganizationId= organizationId;
            Id = id;
            Code = code;
            Name = name;
            Description = description;
            Status = status;
            StartDate = startDate;
            EndDate = endDate;
            Currency = currency;
            CurrencyName = currencyName;
            DisplayOrder = displayOrder;
            Type = type;
            ObjectGroupId = objectGroupId;
            ObjectGroupCode = objectGroupCode;
            ObjectGroupName = objectGroupName;
            ObjectId = objectId;
            ObjectCode = objectCode;
            ObjectName = objectName;
            ParentId = parentId;
            File = file;
            DataOption1 = dataOption1;
            DataOption2 = dataOption2;
            DataOption3 = dataOption3;
            DataOption4 = dataOption4;
            DataOption5 = dataOption5;
            DataOption6 = dataOption6;
            DataOption7 = dataOption7;
            DataOption8 = dataOption8;
            DataOption9 = dataOption9;
            DataOption10 = dataOption10;
            DataOption11 = dataOption11;
            DataOption12 = dataOption12;
            DataOption13 = dataOption13;
            DataOption14 = dataOption14;
            DataOption15 = dataOption15;
            DataOption16 = dataOption16;
            DataOption17 = dataOption17;
            DataOption18 = dataOption18;
            DataOption19 = dataOption19;
            DataOption20 = dataOption20;
            DataOption21 = dataOption21;
            DataOption22 = dataOption22;
            DataOption23 = dataOption23;
            DataOption24 = dataOption24;
            DataOption25 = dataOption25;
            DataOption26 = dataOption26;
            DataOption27 = dataOption27;
            DataOption28 = dataOption28;
            DataOption29 = dataOption29;
            DataOption30 = dataOption30;
            PriceListDetail = details;
        }
        public bool IsValidPriceList(IPriceListRepository _context)
        {
            ValidationResult = new PriceListAddCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class PriceListEditCommand : PriceListCommand
    {
        public PriceListEditCommand(
           Guid id,
           Guid organizationId,
            string? code,
            string? name,
            string? description,
            int? status,
            DateTime? startDate,
            DateTime? endDate,
            string? currency,
            string? currencyName,
            int? displayOrder,
            int? type,
            Guid? objectGroupId,
            string? objectGroupCode,
            string? objectGroupName,
            Guid? objectId,
            string? objectCode,
            string? objectName,
            Guid? parentId,
            string? file,
            bool? isUploadFile,
            string? dataOption1,
            string? dataOption2,
            string? dataOption3,
            string? dataOption4,
            string? dataOption5,
            string? dataOption6,
            string? dataOption7,
            string? dataOption8,
            string? dataOption9,
            string? dataOption10,
            string? dataOption11,
            string? dataOption12,
            string? dataOption13,
            string? dataOption14,
            string? dataOption15,
            string? dataOption16,
            string? dataOption17,
            string? dataOption18,
            string? dataOption19,
            string? dataOption20,
            string? dataOption21,
            string? dataOption22,
            string? dataOption23,
            string? dataOption24,
            string? dataOption25,
            string? dataOption26,
            string? dataOption27,
            string? dataOption28,
            string? dataOption29,
            string? dataOption30,
            List<PriceListDetailDto>? details,
            List<DeleteByIdDto>? deleteDetails)
        {
            OrganizationId = organizationId;
            Id = id;
            Code = code;
            Name = name;
            Description = description;
            Status = status;
            StartDate = startDate;
            EndDate = endDate;
            Currency = currency;
            CurrencyName = currencyName;
            DisplayOrder = displayOrder;
            Type = type;
            ObjectGroupId = objectGroupId;
            ObjectGroupCode = objectGroupCode;
            ObjectGroupName = objectGroupName;
            ObjectId = objectId;
            ObjectCode = objectCode;
            ObjectName = objectName;
            ParentId = parentId;
            File = file;
            IsUploadFile = isUploadFile;
            DataOption1 = dataOption1;
            DataOption2 = dataOption2;
            DataOption3 = dataOption3;
            DataOption4 = dataOption4;
            DataOption5 = dataOption5;
            DataOption6 = dataOption6;
            DataOption7 = dataOption7;
            DataOption8 = dataOption8;
            DataOption9 = dataOption9;
            DataOption10 = dataOption10;
            DataOption11 = dataOption11;
            DataOption12 = dataOption12;
            DataOption13 = dataOption13;
            DataOption14 = dataOption14;
            DataOption15 = dataOption15;
            DataOption16 = dataOption16;
            DataOption17 = dataOption17;
            DataOption18 = dataOption18;
            DataOption19 = dataOption19;
            DataOption20 = dataOption20;
            DataOption21 = dataOption21;
            DataOption22 = dataOption22;
            DataOption23 = dataOption23;
            DataOption24 = dataOption24;
            DataOption25 = dataOption25;
            DataOption26 = dataOption26;
            DataOption27 = dataOption27;
            DataOption28 = dataOption28;
            DataOption29 = dataOption29;
            DataOption30 = dataOption30;
            PriceListDetail = details;
            DeletePriceListDetail = deleteDetails;
        }
        public bool IsValidPriceList(IPriceListRepository _context)
        {
            ValidationResult = new PriceListEditCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class PriceListDeleteCommand : PriceListCommand
    {
        public PriceListDeleteCommand(Guid id)
        {
            Id = id;
        }
        public bool IsValidPriceList(IPriceListRepository _context)
        {
            ValidationResult = new PriceListDeleteCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }
}
