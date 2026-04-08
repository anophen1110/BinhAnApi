using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.Context;
using EA.NetDevPack.Messaging;
using FluentValidation.Results;
using MediatR;

namespace EA.Application.PO.Commands
{
    internal class ShippingMethodCommandHandler : CommandHandler, IRequestHandler<ShippingMethodAddCommand, ValidationResult>, IRequestHandler<ShippingMethodDeleteCommand, ValidationResult>, IRequestHandler<ShippingMethodEditCommand, ValidationResult>
    {
        private readonly IShippingMethodRepository _ShippingMethodRepository;
        private readonly IContextUser _context;

        public ShippingMethodCommandHandler(IShippingMethodRepository ShippingMethodRepository, IContextUser contextUser)
        {
            _ShippingMethodRepository = ShippingMethodRepository;
            _context = contextUser;
        }
        public void Dispose()
        {
            _ShippingMethodRepository.Dispose();
        }

        public async Task<ValidationResult> Handle(ShippingMethodAddCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValid(_ShippingMethodRepository)) return request.ValidationResult;
            var createName = _context.UserClaims.FullName;
            var createdBy = _context.GetUserId();
            var createdDate = DateTime.Now;
            var ShippingMethod = new ShippingMethod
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

            _ShippingMethodRepository.Add(ShippingMethod);
            return await Commit(_ShippingMethodRepository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(ShippingMethodDeleteCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValid(_ShippingMethodRepository)) return request.ValidationResult;
            var ShippingMethod = new ShippingMethod
            {
                Id = request.Id
            };

            _ShippingMethodRepository.Remove(ShippingMethod);
            return await Commit(_ShippingMethodRepository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(ShippingMethodEditCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValid(_ShippingMethodRepository)) return request.ValidationResult;
            var updateName = _context.UserClaims.FullName;
            var updatedBy = _context.GetUserId();
            var updatedDate = DateTime.Now;
            var item = await _ShippingMethodRepository.GetById(request.Id);
            item.Code = request.Code;
            item.Name = request.Name;
            item.Description = request.Description;
            item.Status = request.Status;
            item.UpdatedDate = updatedDate;
            item.UpdatedBy = updatedBy;
            item.UpdatedByName = updateName;


            _ShippingMethodRepository.Update(item);
            return await Commit(_ShippingMethodRepository.UnitOfWork);
        }
    }
}
