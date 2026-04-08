using Consul;
using EA.Application.PO.Commands.Validations;
using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Application.PO.Commands
{
    public class RequestAquoteCommand : Command
    {
        public Guid? Id { get; set; }
        public string? Code { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? DepartmentName { get; set; }
        public string? Note { get; set; }
        public int? Status { get; set; }
        public int? Priority { get; set; }
        public DateTime? CompletionConfirmationDate { get; set; }
        public DateTime? ActualCompletionDate { get; set; }
        public DateTime? RequestDate { get; set; }
        public DateTime? RequestDeadlineDate { get; set; }
        public List<RequestAquoteProductDto>? Details { get; set; }
        public string? File { get; set; }
    }

    public class RequestAquoteAddCommand : RequestAquoteCommand
    {
        public RequestAquoteAddCommand(
            Guid? Id,
            string? Code,
            string? Phone,
            string? Email,
            string? DepartmentName,
            string? Note,
            int? Status,
            int? Priority,
            DateTime? CompletionConfirmationDate,
            DateTime? ActualCompletionDate,
            DateTime? RequestDate,
            DateTime? RequestDeadlineDate,
            List<RequestAquoteProductDto>? Details,
            string? File
        )
        {
            this.Id = Id;
            this.Code = Code;
            this.Phone = Phone;
            this.Email = Email;
            this.DepartmentName = DepartmentName;
            this.Note = Note;
            this.Status = Status;
            this.Priority = Priority;
            this.CompletionConfirmationDate = CompletionConfirmationDate;
            this.ActualCompletionDate = ActualCompletionDate;
            this.RequestDate = RequestDate;
            this.RequestDeadlineDate = RequestDeadlineDate;
            this.File = File;
            this.Details = Details;
        }
        public bool IsValid(IRequestAquoteRepository _context)
        {
            ValidationResult = new RequestAquoteAddCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class RequestAquoteEditCommand : RequestAquoteCommand
    {
        public RequestAquoteEditCommand(
            Guid? Id,
            string? Code,
            string? Phone,
            string? Email,
            string? DepartmentName,
            string? Note,
            int? Status,
            int? Priority,
            DateTime? CompletionConfirmationDate,
            DateTime? ActualCompletionDate,
            DateTime? RequestDate,
            DateTime? RequestDeadlineDate,
            List<RequestAquoteProductDto>? Details,
            string? File
        )
        {
            this.Id = Id;
            this.Code = Code;
            this.Phone = Phone;
            this.Email = Email;
            this.DepartmentName = DepartmentName;
            this.Note = Note;
            this.Status = Status;
            this.Priority = Priority;
            this.CompletionConfirmationDate = CompletionConfirmationDate;
            this.ActualCompletionDate = ActualCompletionDate;
            this.RequestDate = RequestDate;
            this.RequestDeadlineDate = RequestDeadlineDate;
            this.File = File;
            this.Details = Details;
        }
        public bool IsValid(IRequestAquoteRepository _context)
        {
            ValidationResult = new RequestAquoteEditCommandValidation(_context, (Guid)Id).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class RequestAquoteDeleteCommand : RequestAquoteCommand
    {
        public RequestAquoteDeleteCommand(Guid id)
        {
            Id = id;
        }
        public bool IsValid(IRequestAquoteRepository _context)
        {
            ValidationResult = new RequestAquoteDeleteCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }
}
