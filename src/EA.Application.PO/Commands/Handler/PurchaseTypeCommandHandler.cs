using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.Infra.PO.Repository;
using EA.NetDevPack.Context;
using EA.NetDevPack.Messaging;
using FluentValidation.Results;
using MediatR;

namespace EA.Application.PO.Commands
{
    internal class PurchaseTypeCommandHandler : CommandHandler,
        IRequestHandler<PurchaseTypeAddCommand, ValidationResult>,
        IRequestHandler<PurchaseTypeDeleteCommand, ValidationResult>,
        IRequestHandler<PurchaseTypeEditCommand, ValidationResult>,
        IRequestHandler<EditPurchaseTypeSortCommand, ValidationResult>
    {
        private readonly IPurchaseTypeRepository _groupCategoryRepository;
        private readonly IContextUser _context;

        public PurchaseTypeCommandHandler(IContextUser contextUser, IPurchaseTypeRepository PurchaseTypeRepository)
        {
            _context = contextUser;
            _groupCategoryRepository = PurchaseTypeRepository;
        }
        public void Dispose()
        {
            _groupCategoryRepository.Dispose();
        }

        public async Task<ValidationResult> Handle(PurchaseTypeAddCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValid(_groupCategoryRepository)) return request.ValidationResult;
            var createName = _context.UserClaims.FullName;
            var createdBy = _context.GetUserId();
            var createdDate = DateTime.Now;
            var groupCategory = new PurchaseType
            {
                Id = request.Id,
                OrganizationId = request.OrganizationId,
                Code = request.Code,
                Type= request.Type,
                Name = request.Name,
                Description = request.Description,
                Status = request.Status,
                DisplayOrder = request.DisplayOrder,
                CreatedBy = createdBy,
                CreatedDate = createdDate,
                CreatedByName = createName,

            };

        _groupCategoryRepository.Add(groupCategory);
            return await Commit(_groupCategoryRepository.UnitOfWork);
    }

    public async Task<ValidationResult> Handle(PurchaseTypeDeleteCommand request, CancellationToken cancellationToken)
    {
            if (!request.IsValid(_groupCategoryRepository)) return request.ValidationResult;
            var groupCategory = new PurchaseType
        {
            Id = request.Id
        };

        _groupCategoryRepository.Remove(groupCategory);
        return await Commit(_groupCategoryRepository.UnitOfWork);
    }

        public async Task<ValidationResult> Handle(EditPurchaseTypeSortCommand request, CancellationToken cancellationToken)
        {
            var datas = await _groupCategoryRepository.GetAll();

            List<PurchaseType> dataUpdate = new List<PurchaseType>();

            foreach (var list in request.List)
            {
                var data = datas.FirstOrDefault(x => x.Id == list.Id);

                if (data is not null)
                {
                    data.DisplayOrder = list.SortOrder ?? 0;
                    dataUpdate.Add(data);
                }
            }
            _groupCategoryRepository.Update(dataUpdate);
            return await Commit(_groupCategoryRepository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(PurchaseTypeEditCommand request, CancellationToken cancellationToken)
    {
            if (!request.IsValid(_groupCategoryRepository)) return request.ValidationResult;
            var updateName = _context.UserClaims.FullName;
            var updatedBy = _context.GetUserId();
            var updatedDate = DateTime.Now;
            var item = await _groupCategoryRepository.GetById(request.Id);
            item.Code = request.Code;
            item.Type = request.Type;
            item.Name = request.Name;
            item.Description = request.Description;
            item.DisplayOrder = request.DisplayOrder;
            item.Status = request.Status;
            item.UpdatedBy = updatedBy;
            item.UpdatedDate = updatedDate;
            item.UpdatedByName = updateName;

            _groupCategoryRepository.Update(item);
            return await Commit(_groupCategoryRepository.UnitOfWork);
}
    }
}
