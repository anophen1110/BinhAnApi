using EA.Domain.PO.Interfaces;
using EA.NetDevPack.Context;
using FluentValidation.Results;
using EA.NetDevPack.Messaging;
using MediatR;
using EA.Domain.PO.Models;
using Microsoft.EntityFrameworkCore;
using EA.Infra.PO.Context;
using EA.NetDevPack.Data;

namespace EA.Application.PO.Commands.Handler
{
    public class BankCommandHandler : CommandHandler, IRequestHandler<AddBankCommand, ValidationResult>,
                                                       IRequestHandler<DeleteBankCommand, ValidationResult>,
                                                       IRequestHandler<EditBankCommand, ValidationResult>
    {
        private readonly IBankRepository _repository;
        private readonly IContextUser _context;
       
        public BankCommandHandler(IBankRepository repository, IContextUser context)
        {
            _repository = repository;
            _context = context;
        }
        public async Task<ValidationResult> Handle(AddBankCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValid(_repository)) return request.ValidationResult;

            var item = new Bank()
            {
                Id = request.Id,
                Name = request.Name,
                ShortName = request.ShortName,
                Code = request.Code,
                Status = request.Status,
                Address = request.Address,
                DisplayOrder = request.DisplayOrder,
                EnglishName = request.EnglishName,
                Note = request.Note,
                SwiftCode = request.SwiftCode,
                Image = request.Image,
                CreatedBy = _context.GetUserId(),
                CreatedByName = _context.UserName,
                CreatedDate = DateTime.Now
            };

            _repository.Add(item);
            return await Commit(_repository.UnitOfWork);
        }
        public async Task<ValidationResult> Handle(EditBankCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValid(_repository)) return request.ValidationResult;

            var item = await _repository.GetById(request.Id);
            if (item is null) return new ValidationResult(new List<ValidationFailure>() { new ValidationFailure("Bank", "not exists") });

            item.Name = request.Name;
            item.ShortName = request.ShortName;
            item.Code = request.Code;
            item.Status = request.Status;
            item.Address = request.Address;
            item.DisplayOrder = request.DisplayOrder;
            item.EnglishName = request.EnglishName;
            item.SwiftCode = request.SwiftCode;
            item.Note = request.Note;
            item.Image = request.Image;
            item.UpdatedBy = _context.GetUserId();
            item.UpdatedByName = _context.UserName;
            item.UpdatedDate = DateTime.Now;

            _repository.Update(item);
            return await Commit(_repository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(DeleteBankCommand request, CancellationToken cancellationToken)
        {
            try
            {
                if (!request.IsValid(_repository)) return request.ValidationResult;

                var item = await _repository.GetById(request.Id);
                if (item is null) return new ValidationResult(new List<ValidationFailure>() { new ValidationFailure("Bank", "not exists") });

                _repository.Remove(new Bank
                {
                    Id = request.Id
                });
                return await Commit(_repository.UnitOfWork);
            } catch (Exception ex)
            {
                if ((ex.InnerException?.Message ?? "").Contains("DELETE"))
                {
                    return new ValidationResult(new List<ValidationFailure>() { new ValidationFailure("Error", "Bank has been used, cannot delete") });
                }
                return new ValidationResult(new List<ValidationFailure>() { new ValidationFailure("Error", "DelelteFailure") });
            }
            
        }

    }
}
