using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.Infra.PO.Repository;
using EA.NetDevPack.Context;
using EA.NetDevPack.Messaging;
using FluentValidation.Results;
using MediatR;

namespace EA.Application.PO.Commands
{
    internal class VendorAddressCommandHandler : CommandHandler, IRequestHandler<VendorAddressAddCommand, ValidationResult>, IRequestHandler<VendorAddressDeleteCommand, ValidationResult>, IRequestHandler<VendorAddressEditCommand, ValidationResult>
    {
        private readonly IVendorAddressRepository _VendorAddressRepository;
        private readonly IContextUser _Context;

        public VendorAddressCommandHandler(IVendorAddressRepository VendorAddressRepository, IContextUser contextUser)
        {
            _VendorAddressRepository = VendorAddressRepository;
            _Context = contextUser;
        }
        public void Dispose()
        {
            _VendorAddressRepository.Dispose();
        }

        public async Task<ValidationResult> Handle(VendorAddressAddCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidVendor(_VendorAddressRepository)) return request.ValidationResult;
            var item = new VendorAddress
            {
                Id = request.Id,
                VendorId = request.VendorId,
                EmployeeId = request.EmployeeId,
                Name = request.Name,
                Country = request.Country,
                Province= request.Province,
                District= request.District,
                Ward = request.Ward,
                Address= request.Address,
                Email= request.Email,
                Phone= request.Phone,
                ZipCode= request.ZipCode,
                BillingDefault= request.BillingDefault,
                ShippingDefault= request.ShippingDefault,
                Note= request.Note,
                Status= request.Status,
                DisplayOrder= request.DisplayOrder,
                CreatedBy = _Context.GetUserId(),
                CreatedByName = _Context.UserClaims.FullName,
                CreatedDate = DateTime.Now
            };

            _VendorAddressRepository.Add(item);
            return await Commit(_VendorAddressRepository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(VendorAddressDeleteCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidVendor(_VendorAddressRepository)) return request.ValidationResult;
            var item = new VendorAddress
            {
                Id = request.Id
            };
            _VendorAddressRepository.Remove(item);
            return await Commit(_VendorAddressRepository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(VendorAddressEditCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidVendor(_VendorAddressRepository)) return request.ValidationResult;
            var item = await _VendorAddressRepository.GetById(request.Id);
            item.Name = request.Name;
            item.Country = request.Country;
            item.Province= request.Province;
            item.District= request.District;
            item.Ward = request.Ward;
            item.Address= request.Address;
            item.Email= request.Email;
            item.Phone= request.Phone;
            item.ZipCode= request.ZipCode;
            item.BillingDefault= request.BillingDefault;
            item.ShippingDefault= request.ShippingDefault;
            item.Note= request.Note;
            item.Status= request.Status;
            item.DisplayOrder= request.DisplayOrder;
            item.UpdatedBy = _Context.GetUserId();
            item.UpdatedByName = _Context.UserClaims.FullName;
            item.UpdatedDate = DateTime.Now;

            _VendorAddressRepository.Update(item);
            return await Commit(_VendorAddressRepository.UnitOfWork);
        }
    }
}
