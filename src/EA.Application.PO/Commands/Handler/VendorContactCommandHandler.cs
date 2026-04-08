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
    internal class VendorContactCommandHandler : CommandHandler, IRequestHandler<VendorContactAddCommand, ValidationResult>, IRequestHandler<VendorContactDeleteCommand, ValidationResult>, IRequestHandler<VendorContactEditCommand, ValidationResult>
    {
        private readonly IVendorContactRepository _VendorContactRepository;
        private readonly IContextUser _Context;

        public VendorContactCommandHandler(IVendorContactRepository VendorContactRepository, IContextUser contextUser)
        {
            _VendorContactRepository = VendorContactRepository;
            _Context = contextUser;
        }
        public void Dispose()
        {
            _VendorContactRepository.Dispose();
        }

        public async Task<ValidationResult> Handle(VendorContactAddCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidVendor(_VendorContactRepository)) return request.ValidationResult;
            var item = new VendorContact
            {
                Id = request.Id,
                VendorId = request.VendorId,
                EmployeeId = request.EmployeeId,
                Gender = request.Gender,
                Facebook = request.Facebook,
                Tags = request.Tags,
                Address = request.Address,
                Name = request.Name,
                JobTitle = request.JobTitle,
                Email = request.Email,
                Phone = request.Phone,
                Note = request.Note,
                Status = request.Status,
                DisplayOrder = request.DisplayOrder,
                CreatedBy = _Context.GetUserId(),
                CreatedDate = DateTime.Now
            };

            _VendorContactRepository.Add(item);
            return await Commit(_VendorContactRepository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(VendorContactDeleteCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidVendor(_VendorContactRepository)) return request.ValidationResult;
            var item = new VendorContact
            {
                Id = request.Id
            };
            _VendorContactRepository.Remove(item);
            return await Commit(_VendorContactRepository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(VendorContactEditCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidVendor(_VendorContactRepository)) return request.ValidationResult;
            var item = await _VendorContactRepository.GetById(request.Id);
            item.Gender = request.Gender;
            item.Facebook = request.Facebook;
            item.Tags = request.Tags;
            item.Address = request.Address;
            item.Name = request.Name;
            item.JobTitle = request.JobTitle;
            item.Email = request.Email;
            item.Phone = request.Phone;
            item.Note = request.Note;
            item.Status = request.Status;
            item.DisplayOrder = request.DisplayOrder;
            item.UpdatedBy = _Context.GetUserId();
            item.UpdatedDate = DateTime.Now;

            _VendorContactRepository.Update(item);
            return await Commit(_VendorContactRepository.UnitOfWork);
        }
    }
}
