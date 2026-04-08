using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.FopExpression;
using EA.NetDevPack.Queries;
using MassTransit.Initializers;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Net;

namespace EA.Application.PO.Queries
{
    public class ImportWarehouseReceiptQueryComboBox : IQuery<IEnumerable<ComboBoxDto>>
    {
        public ImportWarehouseReceiptQueryComboBox(int? status)
        {
            Status = status;
        }
        public int? Status { get; set; }
    }
    public class ImportWarehouseReceiptQueryCheckCode : IQuery<bool>
    {

        public ImportWarehouseReceiptQueryCheckCode(string code)
        {
            Code = code;
        }

        public string Code { get; set; }
    }
    public class ImportWarehouseReceiptQueryById : IQuery<ImportWarehouseReceiptDto>
    {
        public ImportWarehouseReceiptQueryById()
        {
        }

        public ImportWarehouseReceiptQueryById(Guid id)
        {
            Id = id;
        }

        public Guid Id { get; set; }
    }

    public class ImportWarehouseReceiptPagingQuery : FopQuery, IQuery<PagedResult<List<ImportWarehouseReceiptDto>>>
    {
        public ImportWarehouseReceiptPagingQuery(Dictionary<string, object> parameters, string? filter, string? order, int pageNumber, int pageSize)
        {
            Parameters = parameters;
            Filter = filter;
            Order = order;
            PageNumber = pageNumber;
            PageSize = pageSize;
        }

        public Dictionary<string, object> Parameters { get; set; }
        public string? Filter { get; set; }
        public string? Order { get; set; }
    }
    public class ImportWarehouseReceiptQueryHandler : 
                                             IQueryHandler<ImportWarehouseReceiptQueryCheckCode, bool>,
                                             IQueryHandler<ImportWarehouseReceiptQueryById, ImportWarehouseReceiptDto>,
                                             IQueryHandler<ImportWarehouseReceiptPagingQuery, PagedResult<List<ImportWarehouseReceiptDto>>>
    {
        private readonly IImportWarehouseReceiptRepository _repository;
        private readonly IObjectRepository _objectRepository;
        private readonly IImportWarehouseReceiptProductRepository _importWarehouseReceiptProductRepository;
        public ImportWarehouseReceiptQueryHandler(
            IImportWarehouseReceiptRepository importWarehouseReceiptRepository,
            IImportWarehouseReceiptProductRepository importWarehouseReceiptProductRepository,
            IObjectRepository objectRepository
            )
        {
            _repository = importWarehouseReceiptRepository;
            _importWarehouseReceiptProductRepository = importWarehouseReceiptProductRepository;
            _objectRepository = objectRepository;   
        }

        public async Task<bool> Handle(ImportWarehouseReceiptQueryCheckCode request, CancellationToken cancellationToken)
        {
            var data = await _repository.GetByCode(request.Code);
            if (data is null)
            {
                return false;
            }
            return true;
        }

        public async Task<ImportWarehouseReceiptDto> Handle(ImportWarehouseReceiptQueryById request, CancellationToken cancellationToken)
        {
            var item = await _repository.GetById(request.Id);
            var details = await _importWarehouseReceiptProductRepository.GetByParentId(item.Id);
            var employee = await _objectRepository.GetById(item.EmployeeId ?? Guid.Empty);
            var result = new ImportWarehouseReceiptDto()
            {
                Id = item.Id,
                Code = item.Code,
                ImportWarehouseId = item.ImportWarehouseId,
                ImportDate = item.ImportDate,
                EmployeeId = item.EmployeeId,
                Employee = item.EmployeeId is not null ? string.Format("{0} - {1}", item?.EmployeeCode, item?.EmployeeName) : "",
                EmployeeImage = employee?.Image,
                Note = item.Note,
                Status = item.Status,
                ApproveBy = item.ApproveBy,
                ApproveDate = item.ApproveDate,
                ApproveByName = item.ApproveByName,
                ApproveComment = item.ApproveComment,
                CreatedByName = item.CreatedByName,
                UpdatedByName = item.UpdatedByName,
                CreatedBy = item.CreatedBy,
                CreatedDate = item.CreatedDate,
                UpdatedBy = item.UpdatedBy,
                UpdatedDate = item.UpdatedDate,
                Details = details.Select(x =>
                {
                    return new ImportWarehouseReceiptProductDto()
                    {
                        Id = x.Id,
                        ImportWarehouseReceiptId = x.ImportWarehouseReceiptId,
                        ImportWarehouseProductId = x.ImportWarehouseProductId,
                        ProductName = x.ImportWarehouseProduct.ProductName,
                        ProductCode = x.ImportWarehouseProduct.ProductCode,
                        ProductId = x.ImportWarehouseProduct.ProductId,
                        ProductImage = x.ImportWarehouseProduct.ProductImage,
                        Origin = x.ImportWarehouseProduct.Origin,
                        QuantityRequest = x.ImportWarehouseProduct.QuantityRequest,
                        QuantityImported = x.ImportWarehouseProduct.QuantityImported,
                        QuantityImportRequest = x.ImportWarehouseProduct.QuantityImportRequest,
                        UnitName = x.ImportWarehouseProduct.UnitName,
                        UnitCode = x.ImportWarehouseProduct.UnitCode,
                        UnitType = x.ImportWarehouseProduct.UnitType,
                        PurchaseOrderCode = x.ImportWarehouseProduct.PurchaseOrderCode,
                        DisplayOrder = x.DisplayOrder,
                        QuantityImport = x.QuantityImport,
                        Note = x.Note
                    };
                }).ToList()
            };
            return result;
        }

        public async Task<PagedResult<List<ImportWarehouseReceiptDto>>> Handle(ImportWarehouseReceiptPagingQuery request, CancellationToken cancellationToken)
        {
            var response = new PagedResult<List<ImportWarehouseReceiptDto>>();
            var fopRequest = FopExpressionBuilder<ImportWarehouseReceipt>.Build(request.Filter, request.Order, request.PageNumber, request.PageSize);
            var (datas, count) = await _repository.Filter(request.Parameters, fopRequest);

            var data = datas.Select(item => new ImportWarehouseReceiptDto()
            {
                Id = item.Id,
                Code = item.Code,
                ImportWarehouseId = item.ImportWarehouseId,
                ImportDate = item.ImportDate,
                EmployeeId = item.EmployeeId,
                Employee = item.EmployeeId is not null ? string.Format("{0} - {1}", item?.EmployeeCode, item?.EmployeeName) : "",
                Note = item.Note,
                Status = item.Status,
                ApproveBy = item.ApproveBy,
                ApproveDate = item.ApproveDate,
                ApproveByName = item.ApproveByName,
                ApproveComment = item.ApproveComment,
                CreatedByName = item.CreatedByName,
                UpdatedByName = item.UpdatedByName,
                CreatedBy = item.CreatedBy,
                CreatedDate = item.CreatedDate,
                UpdatedBy = item.UpdatedBy,
                UpdatedDate = item.UpdatedDate,
                TotalQuantityImport = item.TotalQuantityImport
            }).ToList();
            response.Items = data;
            response.TotalCount = count;
            response.PageNumber = request.PageNumber;
            response.PageSize = request.PageSize;
            return response;
        }
    }
}
