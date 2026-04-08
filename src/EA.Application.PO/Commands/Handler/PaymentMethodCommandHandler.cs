using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.Infra.PO.Repository;
using EA.NetDevPack.Context;
using EA.NetDevPack.Messaging;
using FluentValidation.Results;
using MediatR;

namespace EA.Application.PO.Commands
{
    internal class PaymentMethodCommandHandler : CommandHandler,
        IRequestHandler<PaymentMethodAddCommand, ValidationResult>,
        IRequestHandler<PaymentMethodDeleteCommand, ValidationResult>,
        IRequestHandler<PaymentMethodEditCommand, ValidationResult>,
        IRequestHandler<EditPaymentMethodSortCommand, ValidationResult>
    {
        private readonly IPaymentMethodRepository _paymentMethodRepository;
        private readonly IContextUser _context;

        public PaymentMethodCommandHandler(IContextUser contextUser, IPaymentMethodRepository PaymentMethodRepository)
        {
            _paymentMethodRepository = PaymentMethodRepository;
            _context = contextUser;
        }
        public void Dispose()
        {
            _paymentMethodRepository.Dispose();
        }

        public async Task<ValidationResult> Handle(PaymentMethodAddCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValid(_paymentMethodRepository)) return request.ValidationResult;
            var createName = _context.UserClaims.FullName;
            var createdBy = _context.GetUserId();
            var createdDate = DateTime.Now;
            var paymentMethod = new PaymentMethod
            {
                Id = request.Id,
                OrganizationId= request.OrganizationId,
                Code = request.Code,
                Name = request.Name,
                Description = request.Description,
                Status = request.Status,
                DisplayOrder = request.DisplayOrder,
                CreatedDate = createdDate,
                CreatedBy = createdBy,
                CreatedByName = createName

            };

            _paymentMethodRepository.Add(paymentMethod);
            return await Commit(_paymentMethodRepository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(PaymentMethodDeleteCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValid(_paymentMethodRepository)) return request.ValidationResult;
            var paymentMethod = new PaymentMethod
            {
                Id = request.Id
            };

            _paymentMethodRepository.Remove(paymentMethod);
            return await Commit(_paymentMethodRepository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(EditPaymentMethodSortCommand request, CancellationToken cancellationToken)
        {
            var datas = await _paymentMethodRepository.GetAll();

            List<PaymentMethod> dataUpdate = new List<PaymentMethod>();

            foreach (var list in request.List)
            {
                var data = datas.FirstOrDefault(x => x.Id == list.Id);

                if (data is not null)
                {
                    data.DisplayOrder = list.SortOrder ?? 0;
                    dataUpdate.Add(data);
                }
            }
            _paymentMethodRepository.Update(dataUpdate);
            return await Commit(_paymentMethodRepository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(PaymentMethodEditCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValid(_paymentMethodRepository)) return request.ValidationResult;
            var updateName = _context.UserClaims.FullName;
            var updatedBy = _context.GetUserId();
            var updatedDate = DateTime.Now;
            var item = await _paymentMethodRepository.GetById(request.Id);

            item.Code = request.Code;
            item.Name = request.Name;
            item.Description = request.Description;
            item.Status = request.Status;
            item.DisplayOrder = request.DisplayOrder;
            item.UpdatedDate = updatedDate;
            item.UpdatedBy = updatedBy;
            item.UpdatedByName = updateName;

            _paymentMethodRepository.Update(item);
            return await Commit(_paymentMethodRepository.UnitOfWork);
        }
    }
}
