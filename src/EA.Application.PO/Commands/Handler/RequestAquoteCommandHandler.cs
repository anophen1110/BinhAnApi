using DocumentFormat.OpenXml.Office.CustomUI;
using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.Context;
using EA.NetDevPack.Messaging;
using EA.NetDevPack.Utilities;
using FluentValidation.Results;
using MediatR;

namespace EA.Application.PO.Commands
{
    internal class RequestAquoteCommandHandler : CommandHandler, IRequestHandler<RequestAquoteAddCommand, ValidationResult>, IRequestHandler<RequestAquoteDeleteCommand, ValidationResult>, IRequestHandler<RequestAquoteEditCommand, ValidationResult>
    {
        private readonly IRequestAquoteRepository _RequestAquoteRepository;
        private readonly IRequestAquoteProductRepository _RequestAquoteProductRepository;
        private readonly IContextUser _context;

        public RequestAquoteCommandHandler(IContextUser contextUser, 
            IRequestAquoteRepository RequestAquoteRepository,
            IRequestAquoteProductRepository requestAquoteProductRepository)
        {
            _context = contextUser;
            _RequestAquoteRepository = RequestAquoteRepository;
            _RequestAquoteProductRepository=requestAquoteProductRepository;
        }
        public void Dispose()
        {
            _RequestAquoteRepository.Dispose();
        }

        public async Task<ValidationResult> Handle(RequestAquoteAddCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValid(_RequestAquoteRepository)) return request.ValidationResult;
            var createName = _context.UserClaims.FullName;
            var createdBy = _context.GetUserId();
            var createdDate = DateTime.Now;
            RequestAquote item = new RequestAquote();
            item.Id = (Guid)request.Id;
            item.Code = request.Code;
            item.Phone = request.Phone;
            item.Email = request.Email;
            item.DepartmentName = request.DepartmentName;
            item.Note = request.Note;
            item.Status = request.Status;
            item.Priority = request.Priority;
            item.CompletionConfirmationDate = request.CompletionConfirmationDate;
            item.ActualCompletionDate = request.ActualCompletionDate;
            item.RequestDate = request.RequestDate;
            item.RequestDeadlineDate = request.RequestDeadlineDate;
            item.File = request.File;
            item.CreatedBy = createdBy;
            item.CreatedByName = createName;
            item.CreatedDate = createdDate;
            _RequestAquoteRepository.Add(item);

            List<RequestAquoteProduct> details = ObjectMapper<RequestAquoteProductDto, RequestAquoteProduct>.MapToList<RequestAquoteProduct>(request.Details);
            details = details.Select(x =>
            {
                x.CreatedBy = createdBy;
                x.CreatedByName = createName;
                x.CreatedDate = createdDate;
                return x;
            }).ToList();
            _RequestAquoteProductRepository.Add(details);

            return await Commit(_RequestAquoteRepository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(RequestAquoteDeleteCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValid(_RequestAquoteRepository)) return request.ValidationResult;
            var RequestAquote = new RequestAquote
            {
                Id = (Guid)request.Id
            };

            _RequestAquoteRepository.Remove(RequestAquote);
            return await Commit(_RequestAquoteRepository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(RequestAquoteEditCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValid(_RequestAquoteRepository)) return request.ValidationResult;
            var updateName = _context.UserClaims.FullName;
            var updatedBy = _context.GetUserId();
            var updatedDate = DateTime.Now;
            var item = await _RequestAquoteRepository.GetById((Guid)request.Id);
            item.Code = request.Code;
            item.Phone = request.Phone;
            item.Email = request.Email;
            item.DepartmentName = request.DepartmentName;
            item.Note = request.Note;
            item.Status = request.Status;
            item.Priority = request.Priority;
            item.CompletionConfirmationDate = request.CompletionConfirmationDate;
            item.ActualCompletionDate = request.ActualCompletionDate;
            item.RequestDate = request.RequestDate;
            item.RequestDeadlineDate = request.RequestDeadlineDate;
            item.File = request.File;
            item.UpdatedDate = updatedDate;
            item.UpdatedBy = updatedBy;
            item.UpdatedByName = updateName;

            _RequestAquoteRepository.Update(item);

            return await Commit(_RequestAquoteRepository.UnitOfWork);
        }
    }
}
