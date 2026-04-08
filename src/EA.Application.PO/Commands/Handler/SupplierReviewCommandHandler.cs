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
using DocumentFormat.OpenXml.InkML;
using EA.NetDevPack.Utilities;
using EA.Application.PO.DTOs;

namespace EA.Application.PO.Commands.Handler
{
    public class SupplierReviewCommandHandler : CommandHandler, IRequestHandler<AddSupplierReviewCommand, ValidationResult>,
                                                       IRequestHandler<DeleteSupplierReviewCommand, ValidationResult>,
                                                       IRequestHandler<EditSupplierReviewCommand, ValidationResult>,
                                                       IRequestHandler<SupplierReviewUploadFileCommand, ValidationResult>
    {
        private readonly IContextUser _context;
        private readonly ISupplierReviewRepository _repository;
        private readonly ISupplierReviewsDetailRepository _supplierReviewsDetailRepository;

        public SupplierReviewCommandHandler(ISupplierReviewRepository repository, ISupplierReviewsDetailRepository supplierReviewsDetailRepository, IContextUser context)
        {
            _repository = repository;
            _supplierReviewsDetailRepository = supplierReviewsDetailRepository;
            _context = context;
        }
        public async Task<ValidationResult> Handle(SupplierReviewUploadFileCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.GetById(request.Id);
            item.File = request.File;
            item.UpdatedBy = _context.GetUserId();
            item.UpdatedByName = _context.UserClaims.FullName;
            item.UpdatedDate = DateTime.Now;
            _repository.Update(item);

            return await Commit(_repository.UnitOfWork);
        }
        public async Task<ValidationResult> Handle(AddSupplierReviewCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValid()) return request.ValidationResult;

            var item = ObjectMapper<AddSupplierReviewCommand, SupplierReview>.MapToObject<SupplierReview>(request);

            var detail = ObjectMapper<SupplierReviewDetailDto, SupplierReviewsDetail>.MapToList<SupplierReviewsDetail>(request.Detail);

            _repository.Add(item);

            _supplierReviewsDetailRepository.Add(detail);

            return await Commit(_repository.UnitOfWork);
        }
        public async Task<ValidationResult> Handle(EditSupplierReviewCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValid()) return request.ValidationResult;
            var item = await _repository.GetById(request.Id);
            if(item is null)
            {
                return new ValidationResult(new List<ValidationFailure>() { new ValidationFailure("SupplierReview", "not exists") });
            }

            var data = ObjectMapper<EditSupplierReviewCommand, SupplierReview>.MapToObject<SupplierReview>(request);
            data.Id = item.Id;
            data.OrganizationId = item.OrganizationId;
            data.CreatedBy= item.CreatedBy;
            data.CreatedDate= item.CreatedDate;
            data.CreatedByName= item.CreatedByName;
            var detailU = ObjectMapper<SupplierReviewDetailDto, SupplierReviewsDetail>.MapToList<SupplierReviewsDetail>(request.Detail?.Where(x => x.Id is not null).ToList());
            var detailA = ObjectMapper<SupplierReviewDetailDto, SupplierReviewsDetail>.MapToList<SupplierReviewsDetail>(request.Detail?.Where(x => x.Id is null).ToList())
                .Select(x =>
                {
                    x.Id = Guid.NewGuid();
                    x.SupplierReviewsId = data.Id;
                    return x;
                });

            _repository.Update(data);

            if(detailU is not null && detailU.Count() > 0)
            {
                _supplierReviewsDetailRepository.Update(detailU);
            }

            if (detailA is not null  && detailA.Count() > 0)
            {
                _supplierReviewsDetailRepository.Add(detailA);
            }
            if (request.Deletes is not null && request.Deletes.Count() > 0)
            {
                var d = request.Deletes.Select(x => new SupplierReviewsDetail() { Id = x });
                _supplierReviewsDetailRepository.Remove(d);
            }
            return await Commit(_repository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(DeleteSupplierReviewCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.GetById(request.Id);
            if (item is null)
            {
                return new ValidationResult(new List<ValidationFailure>() { new ValidationFailure("SupplierReview", "not exists") });
            }

            _repository.Remove(item);

            return await Commit(_repository.UnitOfWork);
        }
    }
}
