using EA.Domain.PO.Interfaces;
using EA.NetDevPack.Context;
using FluentValidation.Results;
using EA.NetDevPack.Messaging;
using MediatR;
using EA.Domain.PO.Models;
using Microsoft.EntityFrameworkCore;
using EA.Infra.PO.Context;
using EA.NetDevPack.Data;
using Microsoft.Data.SqlClient;
using System.Xml.Linq;
using EA.Infra.PO.Repository;

namespace EA.Application.PO.Commands.Handler
{
    public class TargetSetupCommandHandler : CommandHandler, IRequestHandler<AddTargetSetupCommand, ValidationResult>,
                                                       IRequestHandler<DeleteTargetSetupCommand, ValidationResult>,
                                                       IRequestHandler<EditTargetSetupCommand, ValidationResult>,
                                                       IRequestHandler<TargetSetupSortCommand, ValidationResult>
    {
        private readonly ITargetSetupRepository _repository;
        private readonly ISupplierReviewsDetailRepository _supplierReviewsDetailRepository;

        public TargetSetupCommandHandler(ITargetSetupRepository repository, ISupplierReviewsDetailRepository supplierReviewsDetailRepository)
        {
            _repository = repository;
            _supplierReviewsDetailRepository = supplierReviewsDetailRepository;
        }
        public async Task<ValidationResult> Handle(AddTargetSetupCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValid(_repository)) return request.ValidationResult;

            var item = request.Detail?.Select(x => new TargetSetup()
            {
                Id = x.Id,
                Code = x.Code,
                Name = x.Name,
                Formula = x.Formula,
                ParentId = x.ParentId,
                Description = x.Description,
                MaximumScore = x.MaximumScore,
                CriteriaGroupId = x.CriteriaGroupId,
                SortOrder = x.SortOrder,
                Status = x.Status,
                MethodEvaluete = x.MethodEvaluete,
                CreatedBy = x.CreatedBy,
                PassingScore = x.PassingScore,
                CreatedByName = x.CreatedByName,
                CreatedDate = x.CreatedDate
            });

            _repository.Add(item);

            return await Commit(_repository.UnitOfWork);
        }
        public async Task<ValidationResult> Handle(EditTargetSetupCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValid(_repository)) return request.ValidationResult;

            var id = request.Detail?.Select(x => x.Id).First();
            var listid = await _repository.GetById((Guid)id);

            var item = request.Detail?.Where(x => x.Id == id)?.Select(x => new TargetSetup()
            {
                Id = x.Id,
                Code = x.Code,
                Name = x.Name,
                Formula = x.Formula,
                ParentId = x.ParentId,
                Description = x.Description,
                MaximumScore = x.MaximumScore,
                SortOrder = x.SortOrder,
                Status = x.Status,
                MethodEvaluete = x.MethodEvaluete,
                PassingScore = x.PassingScore,
                CreatedDate = listid.CreatedDate,
                CreatedBy = listid.CreatedBy,
                CreatedByName = listid.CreatedByName,
                CriteriaGroupId = x.CriteriaGroupId,
                UpdatedBy = x.UpdatedBy,
                UpdatedDate = x.UpdatedDate,
                UpdatedByName = x.UpdatedByName
            });

            if(item is not null && item.Count() > 0)
            {
                _repository.Update(item);
            }

            return await Commit(_repository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(DeleteTargetSetupCommand request, CancellationToken cancellationToken)
        {
            if(request.Id is not null && request.Id.Count() > 0)
            {
                var usedIds = await _supplierReviewsDetailRepository.GetByTargetSetupIds(request.Id);

                if (usedIds.Any())
                {
                    return new ValidationResult(new List<ValidationFailure> { new ValidationFailure("TargetSetup", "Cannot delete because it is used in SupplierReviewsDetail.") });
                }
                var ids = request.Id.Select(x => new TargetSetup() { Id = x });
                _repository.Remove(ids);
            }else
            {
                return new ValidationResult(new List<ValidationFailure>() { new ValidationFailure("TargetSetup", "not exists") });
            }
            return await Commit(_repository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(TargetSetupSortCommand request, CancellationToken cancellationToken)
        {
                var item = request.List?.Select(x => new TargetSetup()
                {
                    Id = x.Id,
                    SortOrder = x.SortOrder,
                });

                _repository.UpdateField(item);

                return await Commit(_repository.UnitOfWork);
        }
    }
}
