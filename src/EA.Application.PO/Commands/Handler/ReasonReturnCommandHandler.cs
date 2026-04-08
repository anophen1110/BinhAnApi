using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.Context;
using EA.NetDevPack.Messaging;
using FluentValidation.Results;
using MediatR;

namespace EA.Application.PO.Commands
{
    internal class ReasonReturnCommandHandler : CommandHandler, IRequestHandler<ReasonReturnAddCommand, ValidationResult>, IRequestHandler<ReasonReturnDeleteCommand, ValidationResult>, IRequestHandler<ReasonReturnEditCommand, ValidationResult>
    {
        private readonly IReasonReturnRepository _ReasonReturnRepository;
        private readonly IContextUser _context;

        public ReasonReturnCommandHandler(IContextUser contextUser, IReasonReturnRepository ReasonReturnRepository)
        {
            _context = contextUser;
            _ReasonReturnRepository = ReasonReturnRepository;
        }
        public void Dispose()
        {
            _ReasonReturnRepository.Dispose();
        }

        public async Task<ValidationResult> Handle(ReasonReturnAddCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidReasonReturn(_ReasonReturnRepository)) return request.ValidationResult;
            var createName = _context.UserClaims.FullName;
            var createdBy = _context.GetUserId();
            var createdDate = DateTime.Now;
            var ReasonReturn = new ReasonReturn
            {
                Id = request.Id,
                Name = request.Name,
                Description = request.Description,
                Status = request.Status,
                CreatedBy = createdBy,
                CreatedDate = createdDate,
                CreatedByName = createName,
            };

            _ReasonReturnRepository.Add(ReasonReturn);
            return await Commit(_ReasonReturnRepository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(ReasonReturnDeleteCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidReasonReturn(_ReasonReturnRepository)) return request.ValidationResult;
            var ReasonReturn = new ReasonReturn
            {
                Id = request.Id
            };

            _ReasonReturnRepository.Remove(ReasonReturn);
            return await Commit(_ReasonReturnRepository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(ReasonReturnEditCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidReasonReturn(_ReasonReturnRepository)) return request.ValidationResult;
            var updateName = _context.UserClaims.FullName;
            var updatedBy = _context.GetUserId();
            var updatedDate = DateTime.Now;
            var reasonReturn = await _ReasonReturnRepository.GetById(request.Id);

            reasonReturn.Name = request.Name;
            reasonReturn.Description = request.Description;
            reasonReturn.Status = request.Status;
            reasonReturn.UpdatedBy = updatedBy;
            reasonReturn.UpdatedDate = updatedDate;
            reasonReturn.UpdatedByName = updateName;

            _ReasonReturnRepository.Update(reasonReturn);
            return await Commit(_ReasonReturnRepository.UnitOfWork);
        }
    }
}
