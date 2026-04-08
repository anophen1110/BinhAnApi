using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.Infra.PO.Repository;
using EA.NetDevPack.Context;
using EA.NetDevPack.Messaging;
using FluentValidation.Results;
using MediatR;
using System.Net;
using System.Numerics;
using System.Reflection;
using System.Xml.Linq;

namespace EA.Application.PO.Commands
{
    internal class VendorBankCommandHandler : CommandHandler, IRequestHandler<VendorBankAddCommand, ValidationResult>, IRequestHandler<VendorBankDeleteCommand, ValidationResult>, IRequestHandler<VendorBankEditCommand, ValidationResult>
    {
        private readonly IVendorBankRepository _VendorBankRepository;
        private readonly IContextUser _Context;

        public VendorBankCommandHandler(IVendorBankRepository VendorBankRepository, IContextUser contextUser)
        {
            _VendorBankRepository = VendorBankRepository;
            _Context = contextUser;
        }
        public void Dispose()
        {
            _VendorBankRepository.Dispose();
        }

        public async Task<ValidationResult> Handle(VendorBankAddCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidVendor(_VendorBankRepository)) return request.ValidationResult;
            var item = new VendorBank
            {
                Id = request.Id,
                VendorId = request.VendorId,
                EmployeeId = request.EmployeeId,
                BankId= request.BankId,
                BankCode= request.BankCode,
                BankName= request.BankName,
                BankShortName= request.BankShortName,
                BankBranch= request.BankBranch,
                AccountName= request.AccountName,
                AccountNumber= request.AccountNumber,
                IsDefault= request.IsDefault,
                Status= request.Status,
                SortOrder= request.SortOrder,
                CreatedBy = _Context.GetUserId(),
                CreatedDate = DateTime.Now,
                CreatedByName = _Context.UserClaims.FullName
            };

            _VendorBankRepository.Add(item);
            return await Commit(_VendorBankRepository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(VendorBankDeleteCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidVendor(_VendorBankRepository)) return request.ValidationResult;
            var item = new VendorBank
            {
                Id = request.Id
            };
            _VendorBankRepository.Remove(item);
            return await Commit(_VendorBankRepository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(VendorBankEditCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidVendor(_VendorBankRepository)) return request.ValidationResult;
            var item = await _VendorBankRepository.GetById(request.Id);
            item.BankId= request.BankId;
            item.BankCode= request.BankCode;
            item.BankName= request.BankName;
            item.AccountName= request.AccountName;
            item.AccountNumber= request.AccountNumber;
            item.BankBranch= request.BankBranch;
            item.IsDefault = request.IsDefault;
            item.Status= request.Status;
            item.SortOrder= request.SortOrder;
            item.UpdatedBy = _Context.GetUserId();
            item.UpdatedDate = DateTime.Now;
            item.CreatedByName = _Context.UserClaims.FullName;
            _VendorBankRepository.Update(item);
            return await Commit(_VendorBankRepository.UnitOfWork);
        }
    }
}
