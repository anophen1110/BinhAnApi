using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.Context;
using EA.NetDevPack.Messaging;
using FluentValidation.Results;
using MediatR;

namespace EA.Application.PO.Commands
{
    internal class TermsCommandHandler : CommandHandler, IRequestHandler<TermsAddCommand, ValidationResult>, IRequestHandler<TermsDeleteCommand, ValidationResult>, IRequestHandler<TermsEditCommand, ValidationResult>
    {
        private readonly ITermsRepository _TermsRepository;
        private readonly IContextUser _context;

        public TermsCommandHandler(ITermsRepository termsRepository, IContextUser contextUser)
        {
            _TermsRepository = termsRepository;
            _context = contextUser;
        }
        public void Dispose()
        {
            _TermsRepository.Dispose();
        }

        public async Task<ValidationResult> Handle(TermsAddCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValid(_TermsRepository)) return request.ValidationResult;
            var createName = _context.UserClaims.FullName;
            var createdBy = _context.GetUserId();
            var createdDate = DateTime.Now;
            var Terms = new Terms
            {
                Id = request.Id,
                OrganizationId = request.OrganizationId,
                Code = request.Code,
                Name = request.Name,
                Description = request.Description,
                Status = request.Status,
                Type= request.Type,
                CreatedDate = createdDate,
                CreatedBy = createdBy,
                CreatedByName = createName
            };

            _TermsRepository.Add(Terms);
            return await Commit(_TermsRepository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(TermsDeleteCommand request, CancellationToken cancellationToken)
        {

            var item = await _TermsRepository.GetById(request.Id);
            try
            {
                if (!request.IsValid(_TermsRepository)) return request.ValidationResult;

                if (item is null) return new ValidationResult(new List<ValidationFailure>() { new ValidationFailure("Bank", "not exists") });

                _TermsRepository.Remove(new Terms
                {
                    Id = request.Id
                });
                return await Commit(_TermsRepository.UnitOfWork);
            }
            catch (Exception ex)
            {
                if ((ex.InnerException?.Message ?? "").Contains("DELETE"))
                {
                    string message = item.Type == 1 ? "Contract terms has been used, cannot delete" : "Purchase term has been used, cannot delete";
                    return new ValidationResult(new List<ValidationFailure>() { new ValidationFailure("Error", message) });
                }
                return new ValidationResult(new List<ValidationFailure>() { new ValidationFailure("Error", "DelelteFailure") });
            }
        }

        public async Task<ValidationResult> Handle(TermsEditCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValid(_TermsRepository)) return request.ValidationResult;
            var updateName = _context.UserClaims.FullName;
            var updatedBy = _context.GetUserId();
            var updatedDate = DateTime.Now;
            var item = await _TermsRepository.GetById(request.Id);
            item.Code = request.Code;
            item.Name = request.Name;
            item.Description = request.Description;
            item.Status = request.Status;
            item.UpdatedBy = updatedBy;
            item.UpdatedDate = updatedDate;
            item.UpdatedByName = updateName;

            _TermsRepository.Update(item);
            return await Commit(_TermsRepository.UnitOfWork);
        }
    }
}
