using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.FopExpression;
using EA.NetDevPack.Queries;
using EA.NetDevPack.Utilities;
using MassTransit.Initializers;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Newtonsoft.Json;
using System.Data;
using System.Net;

namespace EA.Application.PO.Queries
{

    public class PaymentRequestDetailPagingQuery : FopQuery, IQuery<PagedResult<List<PaymentRequestDetailDto>>>
    {
        public PaymentRequestDetailPagingQuery(string? keyword, string? filter, string? order, int pageNumber, int pageSize)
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
    public class PaymentRequestDetailQueryHandler : IQueryHandler<PaymentRequestDetailPagingQuery, PagedResult<List<PaymentRequestDetailDto>>>
    {
        private readonly IPaymentRequestDetailRepository _repository;

        public PaymentRequestDetailQueryHandler(IPaymentRequestDetailRepository paymentRequestRepository)
        {
            _repository = paymentRequestRepository;
        }

        public async Task<PagedResult<List<PaymentRequestDetailDto>>> Handle(PaymentRequestDetailPagingQuery request, CancellationToken cancellationToken)
        {
            var response = new PagedResult<List<PaymentRequestDetailDto>>();
            var fopRequest = FopExpressionBuilder<PaymentRequestDetail>.Build(request.Filter, request.Order, request.PageNumber, request.PageSize);
            var (datas, count) = await _repository.Filter(request.Keyword, fopRequest);
            var data = datas.Select((x, i) =>
            {
                var exchangeRateCalc = x.ExchangeRate == null ? 1 : (x.Calculation == "/" ? 1 / x.ExchangeRate : x.ExchangeRate);
                var paymentExchangeRateCalc = x.PaymentRequest.ExchangeRate == null ? 1 : (x.PaymentRequest.Calculation == "/" ? 1 / x.PaymentRequest.ExchangeRate : x.PaymentRequest.ExchangeRate);
                return new PaymentRequestDetailDto()
                {
                    Id = x.Id,
                    PaymentRequestId = x.PaymentRequestId,
                    PurchaseOrderId = x.PurchaseOrderId,
                    PurchaseOrderCode = x.PurchaseOrderCode,
                    PurchaseDate = x.PurchaseDate,
                    TotalAmount = x.TotalAmount,
                    TotalAmountExchange = x.TotalAmount * exchangeRateCalc,
                    RequestAmount = x.RequestAmount,
                    RequestAmountExchange = x.RequestAmount * paymentExchangeRateCalc,
                    AmountPaid = x.AmountPaid,
                    AmountPaidExchange = x.AmountPaid * exchangeRateCalc,
                    RequestType = x.RequestType,
                    RequestPercent = x.RequestPercent,
                    ExchangeRate = (x.ExchangeRate ?? 1),
                    Calculation= x.Calculation,
                    CurrencyCode = x.CurrencyCode,
                    DisplayOrder = x.DisplayOrder,
                    Note = x.Note,
                    STT = i + 1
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
