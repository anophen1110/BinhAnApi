using Consul.Filtering;
using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.FopExpression;
using EA.NetDevPack.Queries;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Newtonsoft.Json;

namespace EA.Application.PO.Queries
{

    public class PaymentInfomationQueryByOrder : IQuery<IEnumerable<PaymentInfomationDto>>
    {
        public PaymentInfomationQueryByOrder(Guid id)
        {
            OrderId= id;
        }
        public Guid OrderId { get; set; }
    }
    public class PaymentInfomationQueryById : IQuery<PaymentInfomationDto>
    {
        public PaymentInfomationQueryById(Guid id)
        {
            Id= id;
        }
        public Guid Id { get; set; }
    }
    public class PaymentInfomationPagedResult
    {
        public List<PaymentInfomationDto> Items { get; set; }
        public AmountPaymentInfomation Items2 { get; set; }
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
    }
    public class PaymentInfomationPagingQuery : FopQuery, IQuery<PaymentInfomationPagedResult>
    {
        public PaymentInfomationPagingQuery(string? keyword, string? filter, string? order, int pageNumber, int pageSize, string? typeSumAmount)
        {
            Keyword = keyword;
            Filter = filter;
            Order = order;
            PageNumber = pageNumber;
            PageSize = pageSize;
            TypeSumAmount=typeSumAmount;
        }
        public string? Keyword { get; set; }
        public string? TypeSumAmount { get; set; }
    }
    
    public class PaymentInfomationQueryHandler : IQueryHandler<PaymentInfomationQueryByOrder,  IEnumerable<PaymentInfomationDto>>,
            IQueryHandler<PaymentInfomationPagingQuery, PaymentInfomationPagedResult>,
            IQueryHandler<PaymentInfomationQueryById, PaymentInfomationDto>
    {
        private readonly IPaymentInfomationRepository _repository;
        public PaymentInfomationQueryHandler(IPaymentInfomationRepository respository)
        {
            _repository = respository;
        }
        public async Task<PaymentInfomationPagedResult> Handle(PaymentInfomationPagingQuery request, CancellationToken cancellationToken)
        {
            var response = new PaymentInfomationPagedResult();
            var fopRequest = FopExpressionBuilder<PaymentInfomation>.Build(request.Filter, request.Order, request.PageNumber, request.PageSize);
            var (datas, count) = await _repository.Filter(request.Keyword, fopRequest);
            AmountPaymentInfomation amount = new AmountPaymentInfomation();
            if (!string.IsNullOrEmpty(request.TypeSumAmount))
            {
                amount = await _repository.GetAmount(request.TypeSumAmount);
            }
            var data = datas.Select(item =>
            {
                return new PaymentInfomationDto()
                {
                    Id = item.Id,
                    RecordCode= item.RecordCode,
                    Amount= item.Amount,
                    UpdatedByName= item.UpdatedByName,
                    UpdatedDate= item.UpdatedDate,
                    UpdatedBy= item.UpdatedBy,
                    AccBankReceiveId= item.AccBankReceiveId,
                    AccBankReceiveName= item.AccBankReceiveName,
                    AccBankReceiveNumber= item.AccBankReceiveNumber,
                    BankCode= item.BankCode,
                    BankBranch = item.BankBranch,
                    BankId= item.BankId,
                    BankName= item.BankName,
                    BankShortName= item.BankShortName,
                    Calculation = item.Calculation,
                    CreatedBy= item.CreatedBy,
                    CreatedDate= item.CreatedDate,
                    CreatedByName= item.CreatedByName,
                    CurrencyCode= item.CurrencyCode,
                    Date= item.Date,
                    EmployeeCode= item.EmployeeCode,
                    EmployeeId= item.EmployeeId,
                    EmployeeName= item.EmployeeName,
                    ExchangeRate= item.ExchangeRate,
                    PaymentMethodId= item.PaymentMethodId,
                    PaymentMethodName= item.PaymentMethodName,
                    PaymentMethodCode= item.PaymentMethodCode,
                    Reason= item.Reason,
                    RecordId= item.RecordId,
                    Status= item.Status,
                    TypeRecord= item.TypeRecord,
                    Type = item.Type,
                    Code= item.Code,
                    VendorCode= item.VendorCode,
                    VendorId= item.VendorId,
                    VendorName= item.VendorName
                };
            }).ToList();

            response.Items = data;
            response.Items2 = amount;
            response.TotalCount = count;
            response.PageNumber = request.PageNumber;
            response.PageSize = request.PageSize;
            return response;
        }

        public async Task<IEnumerable<PaymentInfomationDto>> Handle(PaymentInfomationQueryByOrder request, CancellationToken cancellationToken)
        {
            var items = await _repository.GetByRecordId(request.OrderId);
            var result = items.Select(item => new PaymentInfomationDto()
            {
                Id = item.Id,
                RecordCode= item.RecordCode,
                Amount= item.Amount,
                UpdatedByName= item.UpdatedByName,
                UpdatedDate= item.UpdatedDate,
                UpdatedBy= item.UpdatedBy,
                AccBankReceiveId= item.AccBankReceiveId,
                AccBankReceiveName= item.AccBankReceiveName,
                AccBankReceiveNumber= item.AccBankReceiveNumber,
                BankCode= item.BankCode,
                BankBranch = item.BankBranch,
                BankId= item.BankId,
                BankName= item.BankName,
                BankShortName= item.BankShortName,
                Calculation = item.Calculation,
                CreatedBy= item.CreatedBy,
                CreatedDate= item.CreatedDate,
                CreatedByName= item.CreatedByName,
                CurrencyCode= item.CurrencyCode,
                Date= item.Date,
                EmployeeCode= item.EmployeeCode,
                EmployeeId= item.EmployeeId,
                EmployeeName= item.EmployeeName,
                ExchangeRate= item.ExchangeRate,
                PaymentMethodId= item.PaymentMethodId,
                PaymentMethodCode= item.PaymentMethodCode,
                PaymentMethodName= item.PaymentMethodName,
                Reason= item.Reason,
                RecordId= item.RecordId,
                Status= item.Status,
                TypeRecord= item.TypeRecord,
                Type = item.Type,
                Code= item.Code,
                VendorCode= item.VendorCode,
                VendorId= item.VendorId,
                VendorName= item.VendorName,
            }).OrderBy(x=>x.Date).ToList();
            return result;
        }
        public async Task<PaymentInfomationDto> Handle(PaymentInfomationQueryById request, CancellationToken cancellationToken)
        {
            var item = await _repository.GetById(request.Id);
            var child = await _repository.GetByParentId(request.Id);
            var result = new PaymentInfomationDto()
            {
                Id = item.Id,
                RecordCode= item.RecordCode,
                Amount= item.Amount,
                UpdatedByName= item.UpdatedByName,
                UpdatedDate= item.UpdatedDate,
                UpdatedBy= item.UpdatedBy,
                AccBankReceiveId= item.AccBankReceiveId,
                AccBankReceiveName= item.AccBankReceiveName,
                AccBankReceiveNumber= item.AccBankReceiveNumber,
                BankCode= item.BankCode,
                BankBranch = item.BankBranch,
                BankId= item.BankId,
                BankName= item.BankName,
                BankShortName= item.BankShortName,
                Calculation = item.Calculation,
                CreatedBy= item.CreatedBy,
                CreatedDate= item.CreatedDate,
                CreatedByName= item.CreatedByName,
                CurrencyCode= item.CurrencyCode,
                Date= item.Date,
                EmployeeCode= item.EmployeeCode,
                EmployeeId= item.EmployeeId,
                EmployeeName= item.EmployeeName,
                ExchangeRate= item.ExchangeRate,
                PaymentMethodId= item.PaymentMethodId,
                PaymentMethodCode= item.PaymentMethodCode,
                PaymentMethodName= item.PaymentMethodName,
                Reason= item.Reason,
                RecordId= item.RecordId,
                Status= item.Status,
                TypeRecord= item.TypeRecord,
                Type = item.Type,
                Code= item.Code,
                VendorCode= item.VendorCode,
                VendorId= item.VendorId,
                VendorName= item.VendorName,
                Files = JsonConvert.DeserializeObject<List<FileDto>>(string.IsNullOrEmpty(item.File) ? "" : item.File),
                Child = child.Select(y => new PaymentInfomationDto()
                {
                    Id = y.Id,
                    RecordCode= y.RecordCode,
                    Amount= y.Amount,
                    UpdatedByName= y.UpdatedByName,
                    UpdatedDate= y.UpdatedDate,
                    UpdatedBy= y.UpdatedBy,
                    AccBankReceiveId= y.AccBankReceiveId,
                    AccBankReceiveName= y.AccBankReceiveName,
                    AccBankReceiveNumber= y.AccBankReceiveNumber,
                    BankCode= y.BankCode,
                    BankBranch = y.BankBranch,
                    BankId= y.BankId,
                    BankName= y.BankName,
                    BankShortName= y.BankShortName,
                    Calculation = y.Calculation,
                    CreatedBy= y.CreatedBy,
                    CreatedDate= y.CreatedDate,
                    CreatedByName= y.CreatedByName,
                    CurrencyCode= y.CurrencyCode,
                    Date= y.Date,
                    EmployeeCode= y.EmployeeCode,
                    EmployeeId= y.EmployeeId,
                    EmployeeName= y.EmployeeName,
                    ExchangeRate= y.ExchangeRate,
                    PaymentMethodId= y.PaymentMethodId,
                    PaymentMethodCode= item.PaymentMethodCode,
                    PaymentMethodName= y.PaymentMethodName,
                    Reason= y.Reason,
                    RecordId= y.RecordId,
                    Status= y.Status,
                    TypeRecord= y.TypeRecord,
                    Type = y.Type,
                    Code= y.Code,
                    VendorCode= y.VendorCode,
                    VendorId= y.VendorId,
                    VendorName= y.VendorName,
                }).OrderBy(y => y.Date).ToList()
            };
            return result;
        }

    }
}
