using EA.NetDevPack.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.Data.SqlClient;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using EA.Domain.PO.Models;
using EA.NetDevPack.Utilities;
using Newtonsoft.Json;
using EA.NetDevPack.FopExpression;

namespace EA.Application.PO.Queries
{
    public class RequestInspectionQuery : FopQuery, IQuery<PagedResult<List<RequestInspectionDto>>>
    {
         public RequestInspectionQuery(string? keyword, string? filter, string? order, int pageNumber, int pageSize)
        {
            Keyword = keyword;
            Filter = filter;
            Order = order;
            PageNumber = pageNumber;
            PageSize = pageSize;
        }
        public string? Keyword { get; set; }
    }
    public class RequestInspectionQueryById : IQuery<RequestInspectionDto>
    {
        public RequestInspectionQueryById()
        {
        }

        public RequestInspectionQueryById(Guid id)
        {
            Id = id;
        }

        public Guid Id { get; set; }
    }
    public class RequestInspectionQueryHandler : IQueryHandler<RequestInspectionQuery, PagedResult<List<RequestInspectionDto>>>,
        IQueryHandler<RequestInspectionQueryById, RequestInspectionDto>
    {
        private readonly IRequestInspectionRepository _RequestInspectionRepository;
        public RequestInspectionQueryHandler(IRequestInspectionRepository groupCategoryRespository)
        {
            _RequestInspectionRepository = groupCategoryRespository;
        }

        public async Task<PagedResult<List<RequestInspectionDto>>> Handle(RequestInspectionQuery request, CancellationToken cancellationToken)
        {
            var response = new PagedResult<List<RequestInspectionDto>>();
            var fopRequest = FopExpressionBuilder<RequestInspection>.Build(request.Filter, request.Order, request.PageNumber, request.PageSize);
            var (datas, count) = await _RequestInspectionRepository.Filter(request.Keyword, fopRequest);
            var data = datas.Select(x => new RequestInspectionDto()
            {
                Id = x.Id,
                OrganizationId = x.OrganizationId,
                Code = x.Code,
                PurchaseOrderId = x.PurchaseOrderId,
                Type = x.Type,
                RequestEmployeeId = x.RequestEmployeeId,
                RequestEmployeeCode = x.RequestEmployeeCode,
                RequestEmployeeName = x.RequestEmployeeName,
                ObjectId = x.ObjectId,
                ObjectCode = x.ObjectCode,
                ObjectName = x.ObjectName,
                RequestDate = x.RequestDate,
                Status = x.Status,
                DeliveryEmployee = x.DeliveryEmployee,
                InvoiceNumber = x.InvoiceNumber,
                InvoiceDate = x.InvoiceDate,
                WarehouseId = x.WarehouseId,
                WarehouseCode = x.WarehouseCode,
                WarehouseName = x.WarehouseName,
                CurrencyCode = x.CurrencyCode,
                ExchangeRate = x.ExchangeRate,
                Calculation = x.Calculation,
                DeclarationNumber = x.DeclarationNumber,
                Priority = x.Priority,
                ObjectDeclareTax = x.ObjectDeclareTax,
                Note = x.Note,
                CheckAll = x.CheckAll,
                CreatedDate = x.CreatedDate,
                UpdatedDate = x.UpdatedDate,
                CreatedBy = x.CreatedBy,
                UpdatedBy = x.UpdatedBy,
                CreatedByName = x.CreatedByName,
                UpdatedByName = x.UpdatedByName
            }).ToList();
            response.Items = data;
            response.TotalCount = count;
            response.PageNumber = request.PageNumber;
            response.PageSize = request.PageSize;
            return response;
        }
        public async Task<RequestInspectionDto> Handle(RequestInspectionQueryById request, CancellationToken cancellationToken)
        {
            var a = await _RequestInspectionRepository.GetById(request.Id);
            var result = ObjectMapper<RequestInspection, RequestInspectionDto>.MapToObject<RequestInspectionDto>(a);
            result.Files = JsonConvert.DeserializeObject<List<FileDto>>(string.IsNullOrEmpty(a.File) ? "" : a.File);
            result.Details = a.RequestInspectionDetails.Select(x =>
            {
                RequestInspectionDetailDto rs = ObjectMapper<RequestInspectionDetail, RequestInspectionDetailDto>.MapToObject<RequestInspectionDetailDto>(x);
                rs.ProductId = x.PurchaseProduct.ProductId;
                rs.ProductCode = x.PurchaseProduct.ProductCode;
                rs.ProductCodeNcc = x.PurchaseProduct.ProductCodeNcc;
                rs.ProductName = x.PurchaseProduct.ProductName;
                rs.ProductNameNcc = x.PurchaseProduct.ProductNameNcc;
                rs.ProductImage = x.PurchaseProduct.ProductImage;
                rs.Quantity = x.PurchaseProduct.Quantity;
                rs.QuantityRemaining = x.PurchaseProduct.Quantity;
                rs.UnitCode = x.PurchaseProduct.UnitCode;
                rs.UnitName = x.PurchaseProduct.UnitName;
                return rs;
            }).ToList();
            return result;
        }
    }
}