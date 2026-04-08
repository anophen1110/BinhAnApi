using AutoMapper.Execution;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.Context;
using EA.NetDevPack.Messaging;
using FluentValidation.Results;
using MediatR;
using Newtonsoft.Json.Linq;

namespace EA.Application.PO.Commands
{
    internal class OrderInvoiceCommandHandler : CommandHandler, IRequestHandler<OrderInvoiceAddCommand, ValidationResult>, IRequestHandler<OrderInvoiceDeleteCommand, ValidationResult>, IRequestHandler<OrderInvoiceEditCommand, ValidationResult>
    {
        private readonly IOrderInvoiceRepository _OrderInvoiceRepository;
        private readonly IContextUser _context;

        public OrderInvoiceCommandHandler(IOrderInvoiceRepository OrderInvoiceRepository, IContextUser contextUser)
        {
            _OrderInvoiceRepository = OrderInvoiceRepository;
            _context = contextUser;
        }
        public void Dispose()
        {
            _OrderInvoiceRepository.Dispose();
        }

        public async Task<ValidationResult> Handle(OrderInvoiceAddCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValid(_OrderInvoiceRepository)) return request.ValidationResult;
            var createName = _context.UserClaims.FullName;
            var createdBy = _context.GetUserId();
            var createdDate = DateTime.Now;
            var OrderInvoice = new OrderInvoice
            {
                Id = (Guid)request.Id,
                OrderCode= request.OrderCode,
                OrderId = request.OrderId,
                Value= request.Value,
                Note= request.Note,
                Number= request.Number,
                Serial = request.Serial,
                FormNo = request.FormNo,
                Date= request.Date,
                CreatedDate = createdDate,
                CreatedBy = createdBy,
                CreatedByName = createName
            };

            _OrderInvoiceRepository.Add(OrderInvoice);
            return await Commit(_OrderInvoiceRepository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(OrderInvoiceDeleteCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValid(_OrderInvoiceRepository)) return request.ValidationResult;
            var OrderInvoice = new OrderInvoice
            {
                Id = (Guid)request.Id
            };

            _OrderInvoiceRepository.Remove(OrderInvoice);
            return await Commit(_OrderInvoiceRepository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(OrderInvoiceEditCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValid(_OrderInvoiceRepository)) return request.ValidationResult;
            var updateName = _context.UserClaims.FullName;
            var updatedBy = _context.GetUserId();
            var updatedDate = DateTime.Now;
            var item = await _OrderInvoiceRepository.GetById((Guid)request.Id);
            if (item != null)
            {
                item.OrderCode= request.OrderCode;
                item.OrderId = request.OrderId;
                item.Value= request.Value;
                item.Note= request.Note;
                item.Number= request.Number;
                item.FormNo= request.FormNo;
                item.Serial = request.Serial;
                item.Date= request.Date;
                item.UpdatedBy = updatedBy;
                item.UpdatedDate = updatedDate;
                item.UpdatedByName = updateName;
                _OrderInvoiceRepository.Update(item);
            }
            return await Commit(_OrderInvoiceRepository.UnitOfWork);
        }
    }
}
