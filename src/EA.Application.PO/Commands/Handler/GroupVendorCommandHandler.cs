using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.Context;
using EA.NetDevPack.Messaging;
using FluentValidation.Results;
using MediatR;

namespace EA.Application.PO.Commands
{
    internal class GroupVendorCommandHandler : CommandHandler, IRequestHandler<GroupVendorAddCommand, ValidationResult>, IRequestHandler<GroupVendorDeleteCommand, ValidationResult>, IRequestHandler<GroupVendorEditCommand, ValidationResult>
    {
        private readonly IGroupVendorRepository _GroupVendorRepository;
        private readonly IContextUser _context;

        public GroupVendorCommandHandler(IContextUser contextUser, IGroupVendorRepository groupVendorRepository)
        {
            _context = contextUser;
            _GroupVendorRepository = groupVendorRepository;
        }
        public void Dispose()
        {
            _GroupVendorRepository.Dispose();
        }

        public async Task<ValidationResult> Handle(GroupVendorAddCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidGroupVendor(_GroupVendorRepository)) return request.ValidationResult;
            var createName = _context.UserClaims.FullName;
            var createdBy = _context.GetUserId();
            var createdDate = DateTime.Now;
            var GroupVendor = new GroupVendor
            {
                Id = request.Id,
                Code = request.Code,
                Name = request.Name,
                Description = request.Description,
                Status = request.Status,
                CreatedBy = createdBy,
                CreatedDate = createdDate,
                CreatedByName = createName,
                OrganizationId = request.OrganizationId,
            };

            _GroupVendorRepository.Add(GroupVendor);
            return await Commit(_GroupVendorRepository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(GroupVendorDeleteCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidGroupVendor(_GroupVendorRepository)) return request.ValidationResult;
            var GroupVendor = new GroupVendor
            {
                Id = request.Id
            };

            _GroupVendorRepository.Remove(GroupVendor);
            return await Commit(_GroupVendorRepository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(GroupVendorEditCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidGroupVendor(_GroupVendorRepository)) return request.ValidationResult;
            var updateName = _context.UserClaims.FullName;
            var updatedBy = _context.GetUserId();
            var updatedDate = DateTime.Now;
            var item = await _GroupVendorRepository.GetById(request.Id);
            item.Code = request.Code;
            item.Name = request.Name;
            item.Description = request.Description;
            item.Status = request.Status;
            item.UpdatedBy = updatedBy;
            item.UpdatedByName = updateName;
            item.UpdatedDate = updatedDate;

            _GroupVendorRepository.Update(item);
            return await Commit(_GroupVendorRepository.UnitOfWork);
        }
    }
}
