using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.Context;
using EA.NetDevPack.Messaging;
using FluentValidation.Results;
using MediatR;

namespace EA.Application.PO.Commands
{
    internal class ContractTypeCommandHandler : CommandHandler, IRequestHandler<ContractTypeAddCommand, ValidationResult>, IRequestHandler<ContractTypeDeleteCommand, ValidationResult>, IRequestHandler<ContractTypeEditCommand, ValidationResult>
    {
        private readonly IContractTypeRepository _contractTypeRepository;
        private readonly IContextUser _context;

        public ContractTypeCommandHandler(IContractTypeRepository contractTypeRepository, IContextUser contextUser)
        {
            _contractTypeRepository = contractTypeRepository;
            _context = contextUser;
        }
        public void Dispose()
        {
            _contractTypeRepository.Dispose();
        }

        public async Task<ValidationResult> Handle(ContractTypeAddCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValid(_contractTypeRepository)) return request.ValidationResult;
            var createName = _context.UserClaims.FullName;
            var createdBy = _context.GetUserId();
            var createdDate = DateTime.Now;
            var ContractType = new ContractType
            {
                Id = request.Id,
                Code = request.Code,
                Name = request.Name,
                Description = request.Description,
                CheckBoxA = request.CheckBoxA,
                CheckBoxB = request.CheckBoxB,
                Status = request.Status,
                CreatedBy = createdBy,
                CreatedDate = createdDate,
                CreatedByName = createName,
                OrganizationId = request.OrganizationId,
            };

            _contractTypeRepository.Add(ContractType);
            return await Commit(_contractTypeRepository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(ContractTypeDeleteCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValid(_contractTypeRepository)) return request.ValidationResult;
            var ContractType = new ContractType
            {
                Id = request.Id,
            };

            _contractTypeRepository.Remove(ContractType);
            return await Commit(_contractTypeRepository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(ContractTypeEditCommand request, CancellationToken cancellationToken)
        {
            var updateName = _context.UserClaims.FullName;
            var updatedBy = _context.GetUserId();
            var updatedDate = DateTime.Now;
            if (!request.IsValid(_contractTypeRepository)) return request.ValidationResult;
            var item = await _contractTypeRepository.GetById(request.Id);
            item.Code = request.Code;
            item.Name = request.Name;
            item.Description = request.Description;
            item.CheckBoxA = request.CheckBoxA;
            item.CheckBoxB = request.CheckBoxB;
            item.Status = request.Status;
            item.UpdatedBy = updatedBy;
            item.UpdatedDate = updatedDate;
            item.UpdatedByName = updateName;

            _contractTypeRepository.Update(item);
            return await Commit(_contractTypeRepository.UnitOfWork);
        }
    }
}
