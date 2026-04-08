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
using DocumentFormat.OpenXml.Office2010.Excel;
using Newtonsoft.Json;

namespace EA.Application.PO.Commands.Handler
{
    public class CriteriaGroupCommandHandler : CommandHandler, IRequestHandler<AddCriteriaGroupCommand, ValidationResult>,
                                                       IRequestHandler<DeleteCriteriaGroupCommand, ValidationResult>,
                                                       IRequestHandler<EditCriteriaGroupCommand, ValidationResult>
    {
        private readonly ICriteriaGroupRepository _repository;
        private readonly ITargetSetupRepository _targetSetupRepository;

        public CriteriaGroupCommandHandler(ICriteriaGroupRepository repository, ITargetSetupRepository targetSetupRepository)
        {
            _repository = repository;
            _targetSetupRepository = targetSetupRepository;
        }
        public async Task<ValidationResult> Handle(AddCriteriaGroupCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValid()) return request.ValidationResult;

            var item = new CriteriaGroup() { 
                Id = request.Id,
                Name = request.Name,
                Code = request.Code,
                SortOrder = request.SortOrder,
                Status = request.Status,
                Description = request.Description,
                CreatedBy = request.CreatedBy,
                CreatedDate = request.CreatedDate,
                CreatedByName = request.CreatedByName,
            };
            _repository.Add(item);

            return await Commit(_repository.UnitOfWork);
        }
        public async Task<ValidationResult> Handle(EditCriteriaGroupCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValid()) return request.ValidationResult;
            var item = await _repository.GetById(request.Id);
            if(item is null)
            {
                return new ValidationResult(new List<ValidationFailure>() { new ValidationFailure("CriteriaGroup", "not exists") });
            }

            item.Code = request.Code;
            item.Name = request.Name;
            item.Description = request.Description;
            item.UpdatedDate = request.UpdatedDate; 
            item.UpdatedBy = request.UpdatedBy;
            item.UpdatedByName = request.UpdatedByName;
            item.Status = request.Status;
            item.SortOrder = request.SortOrder;

            _repository.Update(item);

            return await Commit(_repository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(DeleteCriteriaGroupCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var item = await _repository.GetById(request.Id);

                var check = await _targetSetupRepository.CheckUsedYet(request.Id);

                if (item is null)
                {
                    return new ValidationResult(new List<ValidationFailure>() { new ValidationFailure("CriteriaGroup", "not exists") });
                }

                if (check)
                {
                    return new ValidationResult(new List<ValidationFailure>() { new ValidationFailure(item.Name, "used") });
                }

                _repository.Remove(item);

                return await Commit(_repository.UnitOfWork);
            }
            catch (Exception ex)
            {
                if ((ex.InnerException?.Message ?? "").Contains("DELETE"))
                {
                    return new ValidationResult(new List<ValidationFailure>() { new ValidationFailure("Error", "Record has been used, cannot delete") });
                }
                return new ValidationResult(new List<ValidationFailure>() { new ValidationFailure("Error", "DelelteFailure") });
            }
            
        }
    }
}
