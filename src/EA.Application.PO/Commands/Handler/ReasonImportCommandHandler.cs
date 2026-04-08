using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.Context;
using EA.NetDevPack.Messaging;
using FluentValidation.Results;
using MediatR;

namespace EA.Application.PO.Commands
{
    internal class ReasonImportCommandHandler : CommandHandler, IRequestHandler<ReasonImportAddCommand, ValidationResult>, IRequestHandler<ReasonImportDeleteCommand, ValidationResult>, IRequestHandler<ReasonImportEditCommand, ValidationResult>
    {
        private readonly IReasonImportRepository _ReasonImportRepository;
        private readonly IContextUser _context;

        public ReasonImportCommandHandler(IContextUser contextUser, IReasonImportRepository ReasonImportRepository)
        {
            _context = contextUser;
            _ReasonImportRepository = ReasonImportRepository;
        }
        public void Dispose()
        {
            _ReasonImportRepository.Dispose();
        }

        public async Task<ValidationResult> Handle(ReasonImportAddCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidReasonImport(_ReasonImportRepository)) return request.ValidationResult;
            var createName = _context.UserClaims.FullName;
            var createdBy = _context.GetUserId();
            var createdDate = DateTime.Now;
            var ReasonImport = new ReasonImport
            {
                Id = request.Id,
                Name = request.Name,
                Description = request.Description,
                Status = request.Status,
                CreatedBy = createdBy,
                CreatedDate = createdDate,
                CreatedByName = createName,
            };

            _ReasonImportRepository.Add(ReasonImport);
            return await Commit(_ReasonImportRepository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(ReasonImportDeleteCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidReasonImport(_ReasonImportRepository)) return request.ValidationResult;
            var ReasonImport = new ReasonImport
            {
                Id = request.Id
            };

            _ReasonImportRepository.Remove(ReasonImport);
            return await Commit(_ReasonImportRepository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(ReasonImportEditCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidReasonImport(_ReasonImportRepository)) return request.ValidationResult;
            var updateName = _context.UserClaims.FullName;
            var updatedBy = _context.GetUserId();
            var updatedDate = DateTime.Now;
            var reasonImport = await _ReasonImportRepository.GetById(request.Id);

            reasonImport.Name = request.Name;
            reasonImport.Description = request.Description;
            reasonImport.Status = request.Status;
            reasonImport.UpdatedBy = updatedBy;
            reasonImport.UpdatedDate = updatedDate;
            reasonImport.UpdatedByName = updateName;

            _ReasonImportRepository.Update(reasonImport);
            return await Commit(_ReasonImportRepository.UnitOfWork);
        }
    }
}
