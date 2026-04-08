using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.Context;
using EA.NetDevPack.Messaging;
using FluentValidation.Results;
using MediatR;

namespace EA.Application.PO.Commands
{
    internal class GroupEmployeeCommandHandler : CommandHandler, IRequestHandler<GroupEmployeeAddCommand, ValidationResult>, IRequestHandler<GroupEmployeeDeleteCommand, ValidationResult>, IRequestHandler<GroupEmployeeEditCommand, ValidationResult>
    {
        private readonly IGroupEmployeeRepository _groupEmployeeRepository;
        private readonly IContextUser _context;

        public GroupEmployeeCommandHandler(IContextUser contextUser, IGroupEmployeeRepository groupEmployeeRepository)
        {
            _context = contextUser;
            _groupEmployeeRepository = groupEmployeeRepository;
        }
        public void Dispose()
        {
            _groupEmployeeRepository.Dispose();
        }

        public async Task<ValidationResult> Handle(GroupEmployeeAddCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValid(_groupEmployeeRepository)) return request.ValidationResult;
            var createName = _context.UserClaims.FullName;
            var createdBy = _context.GetUserId();
            var createdDate = DateTime.Now;
            var GroupEmployee = new GroupEmployee
            {
                Id = request.Id,
                Code = request.Code,
                Name = request.Name,
                Description = request.Description,
                Status = request.Status,
                CreatedBy = createdBy,
                CreatedDate = createdDate,
                CreatedByName = createName,
            };

            _groupEmployeeRepository.Add(GroupEmployee);
            return await Commit(_groupEmployeeRepository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(GroupEmployeeDeleteCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValid(_groupEmployeeRepository)) return request.ValidationResult;
            var GroupEmployee = new GroupEmployee
            {
                Id = request.Id
            };

            _groupEmployeeRepository.Remove(GroupEmployee);
            return await Commit(_groupEmployeeRepository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(GroupEmployeeEditCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValid(_groupEmployeeRepository)) return request.ValidationResult;
            var updateName = _context.UserClaims.FullName;
            var updatedBy = _context.GetUserId();
            var updatedDate = DateTime.Now;
            var GroupEmployee = await _groupEmployeeRepository.GetById(request.Id);
            GroupEmployee.Code= request.Code;
            GroupEmployee.Name= request.Name;
            GroupEmployee.Description= request.Description;
            GroupEmployee.Status= request.Status;
            GroupEmployee.UpdatedBy= updatedBy;
            GroupEmployee.UpdatedByName= updateName;
            GroupEmployee.UpdatedDate= updatedDate;

            _groupEmployeeRepository.Update(GroupEmployee);
            return await Commit(_groupEmployeeRepository.UnitOfWork);
        }
    }
}
