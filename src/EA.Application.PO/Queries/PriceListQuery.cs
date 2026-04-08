using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.FopExpression;
using EA.NetDevPack.Queries;
using MassTransit.Initializers;
using EA.NetDevPack.Utilities;
using Newtonsoft.Json;

namespace EA.Application.PO.Queries
{

    public class PriceListQueryAll : IQuery<IEnumerable<PriceListDto>>
    {
        public PriceListQueryAll()
        {
        }
    }

    public class PriceListQueryComboBox : IQuery<IEnumerable<PriceListComboBoxDto>>
    {
        public PriceListQueryComboBox(int? status, Guid? objectId)
        {
            Status = status;
            ObjectId = objectId;
        }
        public int? Status { get; set; }
        public Guid? ObjectId { get; set; }
    }
    public class PriceListQueryCheckCode : IQuery<bool>
    {

        public PriceListQueryCheckCode(string code)
        {
            Code = code;
        }

        public string Code { get; set; }
    }
    public class PriceListQueryById : IQuery<PriceListDto>
    {
        public PriceListQueryById()
        {
        }

        public PriceListQueryById(Guid Id)
        {
            PriceListId = Id;
        }

        public Guid PriceListId { get; set; }
    }

    public class PriceListPagingQuery : FopQuery, IQuery<PagedResult<List<PriceListDto>>>
    {
        public PriceListPagingQuery(string? keyword, string? filter, string? order, bool? getDetail, int pageNumber, int pageSize, DateTime? date)
        {
            Keyword = keyword;
            Filter = filter;
            Order = order;
            PageNumber = pageNumber;
            PageSize = pageSize;
            Date = date;
            GetDetail= getDetail;
        }
        public DateTime? Date { get; set; }
        public string? Keyword { get; set; }
        public string? Filter { get; set; }
        public string? Order { get; set; }
        public bool? GetDetail { get; set; }
    }

    public class PriceListQueryHandler : IQueryHandler<PriceListQueryComboBox, IEnumerable<PriceListComboBoxDto>>,
                                             IQueryHandler<PriceListQueryAll, IEnumerable<PriceListDto>>,
                                             IQueryHandler<PriceListQueryCheckCode, bool>,
                                             IQueryHandler<PriceListQueryById, PriceListDto>,
                                           IQueryHandler<PriceListPagingQuery, PagedResult<List<PriceListDto>>>
    {
        private readonly IPriceListRepository _repository;
        private readonly IObjectRepository _objectRepository;
        private readonly IPriceListDetailRepository _priceListDetailRepository;
        public PriceListQueryHandler(
            IPriceListRepository priceListRespository, 
            IPriceListDetailRepository PriceListDetailRepository,
            IObjectRepository objectRepository)
        {
            _repository = priceListRespository;
            _objectRepository = objectRepository;
            _priceListDetailRepository = PriceListDetailRepository;
        }
        public async Task<bool> Handle(PriceListQueryCheckCode request, CancellationToken cancellationToken)
        {
            var data = await _repository.GetByCode(request.Code);
            if (data is null)
            {
                return false;
            }
            return true;
        }

        public async Task<PriceListDto> Handle(PriceListQueryById request, CancellationToken cancellationToken)
        {
            var data = await _repository.GetById(request.PriceListId);
            var details = await _priceListDetailRepository.GetByPriceListId(request.PriceListId);
            var result = new PriceListDto()
            {
                Id = data.Id,
                Code = data.Code,
                Name = data.Name,
                Description = data.Description,
                Status = data.Status,
                StartDate = data.StartDate,
                EndDate = data.EndDate,
                Currency = data.Currency,
                CurrencyName = data.CurrencyName,
                DisplayOrder = data.DisplayOrder,
                Type = data.Type,
                ObjectGroupId = data.ObjectGroupId,
                ObjectGroupCode = data.ObjectGroupCode,
                ObjectGroupName = data.ObjectGroupName,
                ObjectId = data.ObjectId,
                ObjectCode = data.ObjectCode,
                ObjectName = data.ObjectName,
                ParentId = data.ParentId,
                CreatedDate = data.CreatedDate,
                UpdatedDate = data.UpdatedDate,
                CreatedBy = data.CreatedBy,
                UpdatedBy = data.UpdatedBy,
                CreatedByName = data.CreatedByName,
                UpdatedByName = data.UpdatedByName,
                Files = JsonConvert.DeserializeObject<List<FileDto>>(string.IsNullOrEmpty(data.File) ? "" : data.File),
                DataOption1 = data.DataOption1,
                DataOption2 = data.DataOption2,
                DataOption3 = data.DataOption3,
                DataOption4 = data.DataOption4,
                DataOption5 = data.DataOption5,
                DataOption6 = data.DataOption6,
                DataOption7 = data.DataOption7,
                DataOption8 = data.DataOption8,
                DataOption9 = data.DataOption9,
                DataOption10 = data.DataOption10,
                DataOption11 = data.DataOption11,
                DataOption12 = data.DataOption12,
                DataOption13 = data.DataOption13,
                DataOption14 = data.DataOption14,
                DataOption15 = data.DataOption15,
                DataOption16 = data.DataOption16,
                DataOption17 = data.DataOption17,
                DataOption18 = data.DataOption18,
                DataOption19 = data.DataOption19,
                DataOption20 = data.DataOption20,
                DataOption21 = data.DataOption21,
                DataOption22 = data.DataOption22,
                DataOption23 = data.DataOption23,
                DataOption24 = data.DataOption24,
                DataOption25 = data.DataOption25,
                DataOption26 = data.DataOption26,
                DataOption27 = data.DataOption27,
                DataOption28 = data.DataOption28,
                DataOption29 = data.DataOption29,
                DataOption30 = data.DataOption30,
                Details = details.Select((x, i) => new PriceListDetailDto()
                {
                    Id = x.Id,
                    PriceListId = x.PriceListId,
                    ProductId = x.ProductId,
                    ProductCode = x.ProductCode,
                    ProductName = x.ProductName,
                    UnitType = x.UnitType,
                    UnitCode = x.UnitCode,
                    UnitName = x.UnitName,
                    CurrencyCode = x.CurrencyCode,
                    CurrencyName = x.CurrencyName,
                    QuantityMin = x.QuantityMin,
                    Type = x.Type,
                    FixPrice = x.FixPrice,
                    TypeDiscount = x.TypeDiscount,
                    DiscountRate = x.DiscountRate,
                    DiscountValue = x.DiscountValue,
                    DisplayOrder = x.DisplayOrder,
                    Moq = x.Moq,
                    IsMoq = x.IsMoq,
                    UnitPriceBuy = x.UnitPriceBuy,
                    Ratio = x.Ratio,
                    Note = x.Note,
                    ShippingCostsPercent = x.ShippingCostsPercent,
                    TaxImportPercent = x.TaxImportPercent,
                    TaxTTDBPercent = x.TaxTTDBPercent,
                    TaxBVMTPercent = x.TaxBVMTPercent,
                    TaxOtherPercent1 = x.TaxOtherPercent1,
                    TaxOtherPercent2 = x.TaxOtherPercent2,
                    CreatedDate = x.CreatedDate,
                    UpdatedDate = x.UpdatedDate,
                    CreatedBy = x.CreatedBy,
                    UpdatedBy = x.UpdatedBy,
                    CreatedByName = x.CreatedByName,
                    UpdatedByName = x.UpdatedByName,
                    Price = x.Price,
                }).OrderBy(x => x.DisplayOrder).ToList()
            };
            return result;
        }

        public async Task<PagedResult<List<PriceListDto>>> Handle(PriceListPagingQuery request, CancellationToken cancellationToken)
        {
            var response = new PagedResult<List<PriceListDto>>();
            var fopRequest = FopExpressionBuilder<PriceList>.Build(request.Filter, request.Order, request.PageNumber, request.PageSize);
            var (datas, count) = await _repository.Filter(request.Keyword, request.Date, fopRequest, request.GetDetail);

            var data = datas.Select(item => new PriceListDto()
            {
                Id = item.Id,
                Code = item.Code,
                Name = item.Name,
                Description = item.Description,
                Currency = item.Currency,
                CurrencyName = item.CurrencyName,
                StartDate = item.StartDate,
                EndDate = item.EndDate,
                Status = item.Status,
                CreatedBy = item.CreatedBy,
                CreatedDate = item.CreatedDate,
                UpdatedBy = item.UpdatedBy,
                UpdatedDate = item.UpdatedDate,
                Details = ObjectMapper<PriceListDetail, PriceListDetailDto>.MapToList<PriceListDetailDto>(item.PriceListDetail)

            }).ToList();
            response.Items = data;
            response.TotalCount = count;
            response.PageNumber = request.PageNumber;
            response.PageSize = request.PageSize;
            return response;
        }

        public async Task<IEnumerable<PriceListDto>> Handle(PriceListQueryAll request, CancellationToken cancellationToken)
        {
            var items = await _repository.GetAll();
            var details = await _priceListDetailRepository.GetAll();
            var result = items.Select(item => new PriceListDto()
            {
                //Id = item.Id,
                //Code = item.Code,
                //VendorId = item.VendorId,
                //VendorName = item.VendorName,
                //Note = item.Note,
                //Date = item.Date,
                //StartDate = item.StartDate,
                //EndDate = item.EndDate,
                //PurchaseType = item.PurchaseType,
                //Status = item.Status,
                //CreatedBy = item.CreatedBy,
                //CreatedDate = item.CreatedDate,
                //UpdatedBy = item.UpdatedBy,
                //UpdatedDate = item.UpdatedDate,
                //Details = details.Select(x => new PriceListDetailDto()
                //{
                //    Id= x.Id,
                //    Price = x.Price,
                //    PriceListId= x.PriceListId,
                //    MinQuantity= x.MinQuantity,
                //    ProductId= x.ProductId,
                //    ProductCode= x.ProductCode,
                //    ProductName= x.ProductName,
                //    Note= x.Note,
                //    CurrencyCode= x.CurrencyCode,
                //    TaxCode= x.TaxCode,
                //    CreatedBy= x.CreatedBy,
                //    CreatedDate= x.CreatedDate,
                //    UpdatedBy= x.UpdatedBy,
                //    UpdatedDate = x.UpdatedDate
                //}).ToList()
            });
            return result;
        }

        public async Task<IEnumerable<PriceListComboBoxDto>> Handle(PriceListQueryComboBox request, CancellationToken cancellationToken)
        {

            var PriceLists = await _repository.GetListCbx(request.Status, request.ObjectId);
            var result = PriceLists.Where(x => x.Status == 1).Select(x => new PriceListComboBoxDto()
            {
                Key = x.Code,
                Value = x.Id,
                Label = x.Name,
                ObjectId = x.ObjectId,
                ObjectName = x.ObjectName,
                StartDate = x.StartDate,
            });
            return result;
        }
    }
}
