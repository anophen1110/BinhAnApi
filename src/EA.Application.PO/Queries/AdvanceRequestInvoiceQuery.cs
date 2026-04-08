using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.FopExpression;
using EA.NetDevPack.Queries;
using MassTransit.Initializers;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Newtonsoft.Json;

namespace EA.Application.PO.Queries
{
    public class AdvanceRequestInvoicePagingQuery : FopQuery, IQuery<PagedResult<List<AdvanceRequestInvoiceDto>>>
    {
        public AdvanceRequestInvoicePagingQuery(string? keyword, string? filter, string? order, int pageNumber, int pageSize)
        {
            Keyword = keyword;
            Filter = filter;
            Order = order;
            PageNumber = pageNumber;
            PageSize = pageSize;
        }
        public string? Keyword { get; set; }
        public string? Filter { get; set; }
        public string? Order { get; set; }
    }

    public class AdvanceRequestInvoiceQueryHandler : IQueryHandler<AdvanceRequestInvoicePagingQuery, PagedResult<List<AdvanceRequestInvoiceDto>>>
    {
        private readonly IAdvanceRequestInvoiceRepository _repository;
        public AdvanceRequestInvoiceQueryHandler(IAdvanceRequestInvoiceRepository advanceRequestInvoiceRepository)
        {
            _repository = advanceRequestInvoiceRepository;
        }

        public async Task<PagedResult<List<AdvanceRequestInvoiceDto>>> Handle(AdvanceRequestInvoicePagingQuery request, CancellationToken cancellationToken)
        {
            var response = new PagedResult<List<AdvanceRequestInvoiceDto>>();
            var fopRequest = FopExpressionBuilder<AdvanceRequestInvoice>.Build(request.Filter, request.Order, request.PageNumber, request.PageSize);
            var (datas, count) = await _repository.Filter(request.Keyword, fopRequest);
            var data = datas.Select(item =>
            {
                return new AdvanceRequestInvoiceDto()
                {
                    Id = item.Id,
                    AdvanceRequestId = item.AdvanceRequestId,
                    AdvanceRequestCode = item.AdvanceRequestCode,
                    VoucherTypeId = item.VoucherTypeId,
                    VoucherTypeCode = item.VoucherTypeCode,
                    VoucherTypeName = item.VoucherTypeName,
                    InvoiceNumber = item.InvoiceNumber,
                    InvoiceDate = item.InvoiceDate,
                    TotalValueImport = item.TotalValueImport,
                    TotalAmountInvoice = item.TotalAmountInvoice,
                    CurrencyCode = item.CurrencyCode,
                    CurrencyName = item.CurrencyName,
                    TotalValueRequest = item.TotalValueRequest,
                    TotalAmountRequest = item.TotalAmountRequest,
                    Note = item.Note,
                    SortOrder = item.SortOrder
                };
            }).ToList();
            response.Items = data;
            response.TotalCount = count;
            response.PageNumber = request.PageNumber;
            response.PageSize = request.PageSize;
            return response;
        }
    }
}
