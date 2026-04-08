using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.Context;
using EA.NetDevPack.Messaging;
using FluentValidation.Results;
using MediatR;

namespace EA.Application.PO.Commands
{
    internal class DeliveryMethodCommandHandler : CommandHandler, IRequestHandler<DeliveryMethodAddCommand, ValidationResult>, IRequestHandler<DeliveryMethodDeleteCommand, ValidationResult>, IRequestHandler<DeliveryMethodEditCommand, ValidationResult>
    {
        private readonly IDeliveryMethodRepository _deliveryMethodRepository;
        private readonly IContextUser _context;

        public DeliveryMethodCommandHandler(IDeliveryMethodRepository DeliveryMethodRepository, IContextUser contextUser)
        {
            _deliveryMethodRepository = DeliveryMethodRepository;
            _context = contextUser;
        }
        public void Dispose()
        {
            _deliveryMethodRepository.Dispose();
        }

        public async Task<ValidationResult> Handle(DeliveryMethodAddCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValid(_deliveryMethodRepository)) return request.ValidationResult;
            var createName = _context.UserClaims.FullName;
            var createdBy = _context.GetUserId();
            var createdDate = DateTime.Now;
            var DeliveryMethod = new DeliveryMethod
            {
                Id = request.Id,
                OrganizationId= request.OrganizationId,
                Code = request.Code,
                Name = request.Name,
                Description = request.Description,
                Status = request.Status,
                CreatedBy = createdBy,
                CreatedDate = createdDate,
                CreatedByName = createName
            };

            _deliveryMethodRepository.Add(DeliveryMethod);
            return await Commit(_deliveryMethodRepository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(DeliveryMethodDeleteCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValid(_deliveryMethodRepository)) return request.ValidationResult;
            var DeliveryMethod = new DeliveryMethod
            {
                Id = request.Id
            };

            _deliveryMethodRepository.Remove(DeliveryMethod);
            return await Commit(_deliveryMethodRepository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(DeliveryMethodEditCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValid(_deliveryMethodRepository)) return request.ValidationResult;
            var updateName = _context.UserClaims.FullName;
            var updatedBy = _context.GetUserId();
            var updatedDate = DateTime.Now;
            var item = await _deliveryMethodRepository.GetById(request.Id);
            item.Code = request.Code;
            item.Name = request.Name;
            item.Description = request.Description;
            item.Status = request.Status;
            item.UpdatedDate = updatedDate;
            item.UpdatedBy = updatedBy;
            item.UpdatedByName = updateName;


            _deliveryMethodRepository.Update(item);
            return await Commit(_deliveryMethodRepository.UnitOfWork);
        }
    }
}
