using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.FopExpression;
using EA.NetDevPack.Queries;
using EA.NetDevPack.Utilities;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Data;

namespace EA.Application.PO.Queries
{
    public class ReportQueryById: IQuery<ReportDto>
    {
        public ReportQueryById(Guid id)
        {
            Id = id;
        }
        public Guid Id { get; set; }
    }
    public class ReportPagingFilterQuery : FopQuery, IQuery<PagedResult<List<ReportDto>>>
    {
        public ReportPagingFilterQuery(string keyword, string filter, string order, int pageNumber, int pageSize)
        {
            Keyword = keyword;
            Filter = filter;
            Order = order;
            PageNumber = pageNumber;
            PageSize = pageSize;
        }
        public string Keyword { get; set; }
    }

    public class RptTheoDoiTienDoTTDHPagingFilterQuery : FopQuery, IQuery<PagedResult<List<RptTheoDoiTienDoTTDHDto>>>
    {
        public RptTheoDoiTienDoTTDHPagingFilterQuery(string keyword, string filter, string order, int pageNumber, int pageSize)
        {
            Keyword = keyword;
            Filter = filter;
            Order = order;
            PageNumber = pageNumber;
            PageSize = pageSize;
        }
        public string Keyword { get; set; }
    }
    public class RP_THMHTMH_PagingFilterQuery : FopQuery, IQuery<PagedResult<List<RptThmhtheoMhDto>>>
    {
        public RP_THMHTMH_PagingFilterQuery(string keyword, string filter, string order, int pageNumber, int pageSize)
        {
            Keyword = keyword;
            Filter = filter;
            Order = order;
            PageNumber = pageNumber;
            PageSize = pageSize;
        }
        public string Keyword { get; set; }
    }
    public class RP_THMHTMHVNCC_PagingFilterQuery : FopQuery, IQuery<PagedResult<List<RptThmhtheoMhvaNccDto>>>
    {
        public RP_THMHTMHVNCC_PagingFilterQuery(string keyword, string filter, string order, int pageNumber, int pageSize)
        {
            Keyword = keyword;
            Filter = filter;
            Order = order;
            PageNumber = pageNumber;
            PageSize = pageSize;
        }
        public string Keyword { get; set; }
    }
    public class RP_THMHTNCC_PagingFilterQuery : FopQuery, IQuery<PagedResult<List<RptThmhtheoNccDto>>>
    {
        public RP_THMHTNCC_PagingFilterQuery(string keyword, string filter, string order, int pageNumber, int pageSize)
        {
            Keyword = keyword;
            Filter = filter;
            Order = order;
            PageNumber = pageNumber;
            PageSize = pageSize;
        }
        public string Keyword { get; set; }
    }
    public class RptThmutheoMhvaNvPagingFilterQuery : FopQuery, IQuery<PagedResult<List<RptThmutheoMhvaNvDto>>>
    {
        public RptThmutheoMhvaNvPagingFilterQuery(string keyword, string filter, string order, int pageNumber, int pageSize)
        {
            Keyword = keyword;
            Filter = filter;
            Order = order;
            PageNumber = pageNumber;
            PageSize = pageSize;
        }
        public string Keyword { get; set; }
    }
    public class RptTinhHinhThucHienDMHPagingFilterQuery : FopQuery, IQuery<PagedResult<List<RptTinhHinhThucHienDMHDto>>>
    {
        public RptTinhHinhThucHienDMHPagingFilterQuery(string keyword, string filter, string order, int pageNumber, int pageSize)
        {
            Keyword = keyword;
            Filter = filter;
            Order = order;
            PageNumber = pageNumber;
            PageSize = pageSize;
        }
        public string Keyword { get; set; }
    }
    public class RP_SCTMH_PagingFilterQuery : FopQuery, IQuery<PagedResult<List<RptSoChiTietMuaHangDto>>>
    {
        public RP_SCTMH_PagingFilterQuery(string keyword, string filter, string order, int pageNumber, int pageSize)
        {
            Keyword = keyword;
            Filter = filter;
            Order = order;
            PageNumber = pageNumber;
            PageSize = pageSize;
        }
        public string Keyword { get; set; }
    }
    public class RptMuaHangTheoLoaiDonPagingFilterQuery : FopQuery, IQuery<PagedResult<List<RptMuaHangTheoLoaiDonDto>>>
    {
        public RptMuaHangTheoLoaiDonPagingFilterQuery(string keyword, string filter, string order, int pageNumber, int pageSize)
        {
            Keyword = keyword;
            Filter = filter;
            Order = order;
            PageNumber = pageNumber;
            PageSize = pageSize;
        }
        public string Keyword { get; set; }
    }
    public class RptTinhHinhThucHienHopDongPagingFilterQuery : FopQuery, IQuery<PagedResult<List<RptTinhHinhThucHienHopDongDto>>>
    {
        public RptTinhHinhThucHienHopDongPagingFilterQuery(string keyword, string filter, string order, int pageNumber, int pageSize)
        {
            Keyword = keyword;
            Filter = filter;
            Order = order;
            PageNumber = pageNumber;
            PageSize = pageSize;
        }
        public string Keyword { get; set; }
    }
    public class RptTongHopDNTUTheoDonHangPagingFilterQuery : FopQuery, IQuery<PagedResult<List<RptTongHopDNTUTheoDonHangDto>>>
    {
        public RptTongHopDNTUTheoDonHangPagingFilterQuery(string keyword, string filter, string order, int pageNumber, int pageSize)
        {
            Keyword = keyword;
            Filter = filter;
            Order = order;
            PageNumber = pageNumber;
            PageSize = pageSize;
        }
        public string Keyword { get; set; }
    }
    public class RptTienDoMuaHangPagingFilterQuery : FopQuery, IQuery<PagedResult<List<RptTienDoMuaHangDto>>>
    {
        public RptTienDoMuaHangPagingFilterQuery(string keyword, string filter, string order, int pageNumber, int pageSize)
        {
            Keyword = keyword;
            Filter = filter;
            Order = order;
            PageNumber = pageNumber;
            PageSize = pageSize;
        }
        public string Keyword { get; set; }
    }
    public class RptTheoDoiMuaHangPagingFilterQuery : FopQuery, IQuery<PagedResult<List<RptTheoDoiMuaHangDto>>>
    {
        public RptTheoDoiMuaHangPagingFilterQuery(string keyword, string filter, string order, int pageNumber, int pageSize)
        {
            Keyword = keyword;
            Filter = filter;
            Order = order;
            PageNumber = pageNumber;
            PageSize = pageSize;
        }
        public string Keyword { get; set; }
    }
    public class Rpt_TDTTTTGPagingFilterQuery : FopQuery, IQuery<PagedResult<List<Rpt_TDTTTTGDto>>>
    {
        public Rpt_TDTTTTGPagingFilterQuery(string keyword, string filter, string order, int pageNumber, int pageSize)
        {
            Keyword = keyword;
            Filter = filter;
            Order = order;
            PageNumber = pageNumber;
            PageSize = pageSize;
        }
        public string Keyword { get; set; }
    }
    public class Rpt_ThongKePheDuyetPagingFilterQuery : FopQuery, IQuery<PagedResult<List<Rpt_ThongKePheDuyetDto>>>
    {
        public Rpt_ThongKePheDuyetPagingFilterQuery(string keyword, string filter, string order, int pageNumber, int pageSize)
        {
            Keyword = keyword;
            Filter = filter;
            Order = order;
            PageNumber = pageNumber;
            PageSize = pageSize;
        }
        public string Keyword { get; set; }
    }
    public class Rpt_ChiTietMuaHangTheoNamPagingFilterQuery : FopQuery, IQuery<PagedResult<List<Rpt_ChiTietMuaHangTheoNamDto>>>
    {
        public Rpt_ChiTietMuaHangTheoNamPagingFilterQuery(string keyword, string filter, string order, int pageNumber, int pageSize)
        {
            Keyword = keyword;
            Filter = filter;
            Order = order;
            PageNumber = pageNumber;
            PageSize = pageSize;
        }
        public string Keyword { get; set; }
    }

    public class ReportQueryHandler : IQueryHandler<ReportPagingFilterQuery, PagedResult<List<ReportDto>>>,
        IQueryHandler<RptTheoDoiTienDoTTDHPagingFilterQuery, PagedResult<List<RptTheoDoiTienDoTTDHDto>>>,
        IQueryHandler<RP_THMHTMH_PagingFilterQuery, PagedResult<List<RptThmhtheoMhDto>>>,
        IQueryHandler<RP_THMHTMHVNCC_PagingFilterQuery, PagedResult<List<RptThmhtheoMhvaNccDto>>>,
        IQueryHandler<RP_THMHTNCC_PagingFilterQuery, PagedResult<List<RptThmhtheoNccDto>>>,
        IQueryHandler<RptThmutheoMhvaNvPagingFilterQuery, PagedResult<List<RptThmutheoMhvaNvDto>>>,
        IQueryHandler<RptTinhHinhThucHienDMHPagingFilterQuery, PagedResult<List<RptTinhHinhThucHienDMHDto>>>,
        IQueryHandler<RP_SCTMH_PagingFilterQuery, PagedResult<List<RptSoChiTietMuaHangDto>>>,
        IQueryHandler<RptMuaHangTheoLoaiDonPagingFilterQuery, PagedResult<List<RptMuaHangTheoLoaiDonDto>>>,
        IQueryHandler<RptTinhHinhThucHienHopDongPagingFilterQuery, PagedResult<List<RptTinhHinhThucHienHopDongDto>>>,
        IQueryHandler<RptTongHopDNTUTheoDonHangPagingFilterQuery, PagedResult<List<RptTongHopDNTUTheoDonHangDto>>>,
        IQueryHandler<RptTheoDoiMuaHangPagingFilterQuery, PagedResult<List<RptTheoDoiMuaHangDto>>>,
        IQueryHandler<RptTienDoMuaHangPagingFilterQuery, PagedResult<List<RptTienDoMuaHangDto>>>,
        IQueryHandler<Rpt_TDTTTTGPagingFilterQuery, PagedResult<List<Rpt_TDTTTTGDto>>>,
        IQueryHandler<Rpt_ThongKePheDuyetPagingFilterQuery, PagedResult<List<Rpt_ThongKePheDuyetDto>>>,
        IQueryHandler<Rpt_ChiTietMuaHangTheoNamPagingFilterQuery, PagedResult<List<Rpt_ChiTietMuaHangTheoNamDto>>>,
        IQueryHandler<ReportQueryById, ReportDto>
    {
        private readonly IReportRepository _reportRepository;
        private readonly IRptTheoDoiTienDoTTDHRepository _RptTheoDoiTienDoTTDHRepository;
        private readonly IRptThmhtheoMhRepository _RptThmhtheoMhRepository;
        private readonly IRptThmhtheoMhvaNccRepository _rptThmhtheoMhvaNccRepository;
        private readonly IRptThmhtheoNccRepository _RptThmhtheoNccRepository;
        private readonly IRptThmutheoMhvaNvRepository _RptThmutheoMhvaNvRepository;
        private readonly IRptTinhHinhThucHienDMHRepository _RptTinhHinhThucHienDMHRepository;
        private readonly IRptSoChiTietMuaHangRepository _rPSCTMHRepository;
        private readonly IRptMuaHangTheoLoaiDonRepository _RptMuaHangTheoLoaiDonRepository;
        private readonly IRptTinhHinhThucHienHopDongRepository _RptTinhHinhThucHienHopDongRepository;
        private readonly IRptTongHopDNTUTheoDonHangRepository _RptTongHopDNTUTheoDonHangRepository;
        private readonly IRptTheoDoiMuaHangRepository _RptTheoDoiMuaHangRepository;
        private readonly IRptTienDoMuaHangRepository _RptTienDoMuaHangRepository;
        private readonly IRpt_TDTTTTGRepository _rpt_TDTTTTGRepository;
        private readonly IRpt_ThongKePheDuyetRepository _rpt_ThongKePheDuyet;
        private readonly IRpt_ChiTietMuaHangTheoNamRepository _rpt_ChiTietMuaHangTheoNamRepository;

        public ReportQueryHandler(
            IReportRepository reportRepository,
            IRptTheoDoiTienDoTTDHRepository rptTheoDoiTienDoTTDHRepository,
            IRptThmhtheoMhRepository rptThmhtheoMhRepository,
            IRptThmhtheoMhvaNccRepository rptThmhtheoMhvaNccRepository,
            IRptThmhtheoNccRepository rptThmhtheoNccRepository,
            IRptThmutheoMhvaNvRepository rptThmutheoMhvaNvRepository,
            IRptTinhHinhThucHienDMHRepository rptTinhHinhThucHienDMHRepository,
            IRptSoChiTietMuaHangRepository rPSCTMHRepository,
            IRptMuaHangTheoLoaiDonRepository rptMuaHangTheoLoaiDonRepository,
            IRptTinhHinhThucHienHopDongRepository rptTinhHinhThucHienHopDongRepository,
            IRptTongHopDNTUTheoDonHangRepository rptTongHopDNTUTheoDonHangRepository,
            IRptTheoDoiMuaHangRepository rptTheoDoiMuaHangRepository,
            IRptTienDoMuaHangRepository rptTienDoMuaHangRepository,
            IRpt_TDTTTTGRepository rpt_TDTTTTGRepository,
            IRpt_ThongKePheDuyetRepository rpt_ThongKePheDuyet,
            IRpt_ChiTietMuaHangTheoNamRepository rpt_ChiTietMuaHangTheoNam)
        {
            _reportRepository=reportRepository;
            _RptTheoDoiTienDoTTDHRepository = rptTheoDoiTienDoTTDHRepository;
            _RptThmhtheoMhRepository=rptThmhtheoMhRepository;
            _rptThmhtheoMhvaNccRepository=rptThmhtheoMhvaNccRepository;
            _RptThmhtheoNccRepository=rptThmhtheoNccRepository;
            _RptThmutheoMhvaNvRepository=rptThmutheoMhvaNvRepository;
            _RptTinhHinhThucHienDMHRepository=rptTinhHinhThucHienDMHRepository;
            _rPSCTMHRepository = rPSCTMHRepository;
            _RptMuaHangTheoLoaiDonRepository = rptMuaHangTheoLoaiDonRepository;
            _RptTinhHinhThucHienHopDongRepository=rptTinhHinhThucHienHopDongRepository;
            _RptTongHopDNTUTheoDonHangRepository=rptTongHopDNTUTheoDonHangRepository;
            _RptTheoDoiMuaHangRepository=rptTheoDoiMuaHangRepository;
            _RptTienDoMuaHangRepository = rptTienDoMuaHangRepository;
            _rpt_TDTTTTGRepository = rpt_TDTTTTGRepository;
            _rpt_ThongKePheDuyet = rpt_ThongKePheDuyet;
            _rpt_ChiTietMuaHangTheoNamRepository = rpt_ChiTietMuaHangTheoNam;
        }
        public async Task<ReportDto> Handle(ReportQueryById request, CancellationToken cancellationToken)
        {
            var item = await _reportRepository.GetById(request.Id);
            if (item != null)
            {
                var result = new ReportDto()
                {
                    Id = request.Id,
                    ReportTypeId=item.ReportTypeId,
                    Name= item.Name,
                    FromDate= item.FromDate,
                    ToDate= item.ToDate,
                    CategoryRootId= item.CategoryRootId,
                    CategoryRootName= item.CategoryRootName,
                    ContractTypeName=item.ContractTypeName,
                    ContractTypeId=item.ContractTypeId,
                    CreatedBy=item.CreatedBy,
                    CreatedByName=item.CreatedByName,
                    CreatedDate=item.CreatedDate,
                    EmployeePurchaseCode=item.EmployeePurchaseCode,
                    EmployeePurchaseId=item.EmployeePurchaseId,
                    EmployeePurchaseName=item.EmployeePurchaseName,
                    LoadDate=item.LoadDate,
                    ProductCode=item.ProductCode,
                    ProductName=item.ProductName,
                    ProductId=item.ProductId,
                    PurchaseTypeName=item.PurchaseTypeName,
                    PurchaseTypeId=item.PurchaseTypeId,
                    Status=item.Status,
                    UpdatedBy=item.UpdatedBy,
                    UpdatedByName=item.UpdatedByName,
                    UpdatedDate=item.UpdatedDate,
                    VendorCode=item.VendorCode,
                    VendorId=item.VendorId,
                    VendorName = item.VendorName,
                    CurrencyCode = item.CurrencyCode,
                };
                return result;
            }
            return null;
        }
        public async Task<PagedResult<List<ReportDto>>> Handle(ReportPagingFilterQuery request, CancellationToken cancellationToken)
        {
            var response = new PagedResult<List<ReportDto>>();
            var fopRequest = FopExpressionBuilder<Report>.Build(request.Filter, request.Order, request.PageNumber, request.PageSize);
            var (datas, count) = await _reportRepository.Filter(request.Keyword, fopRequest);
            var result = datas.Select(item =>
            {
                return new ReportDto()
                {
                    Id = item.Id,
                    ReportTypeId=item.ReportTypeId,
                    Name= item.Name,
                    FromDate= item.FromDate,
                    ToDate= item.ToDate,
                    CategoryRootId= item.CategoryRootId,
                    CategoryRootName= item.CategoryRootName,
                    ContractTypeName=item.ContractTypeName,
                    ContractTypeId=item.ContractTypeId,
                    CreatedBy=item.CreatedBy,
                    CreatedByName=item.CreatedByName,
                    CreatedDate=item.CreatedDate,
                    EmployeePurchaseCode=item.EmployeePurchaseCode,
                    EmployeePurchaseId=item.EmployeePurchaseId,
                    EmployeePurchaseName=item.EmployeePurchaseName,
                    LoadDate=item.LoadDate,
                    ProductCode=item.ProductCode,
                    ProductName=item.ProductName,
                    ProductId=item.ProductId,
                    PurchaseTypeName=item.PurchaseTypeName,
                    PurchaseTypeId=item.PurchaseTypeId,
                    Status=item.Status,
                    UpdatedBy=item.UpdatedBy,
                    UpdatedByName=item.UpdatedByName,
                    UpdatedDate=item.UpdatedDate,
                    VendorCode=item.VendorCode,
                    VendorId=item.VendorId,
                    VendorName = item.VendorName,
                    CurrencyCode=item.CurrencyCode,
                };
            }
            ).ToList();
            response.Items = result;
            response.TotalCount = count;
            response.PageNumber = request.PageNumber;
            response.PageSize = request.PageSize;
            return response;
        }
        public async Task<PagedResult<List<RptTheoDoiTienDoTTDHDto>>> Handle(RptTheoDoiTienDoTTDHPagingFilterQuery request, CancellationToken cancellationToken)
        {
            var response = new PagedResult<List<RptTheoDoiTienDoTTDHDto>>();
            var fopRequest = FopExpressionBuilder<RptTheoDoiTienDoTTDH>.Build(request.Filter, request.Order, request.PageNumber, request.PageSize);

            var (datas, count) = await _RptTheoDoiTienDoTTDHRepository.Filter(request.Keyword, fopRequest);
            var result = datas?.Select(item =>
            {
                return new RptTheoDoiTienDoTTDHDto()
                {
                    Id = item.Id,
                    ReportId= item.ReportId,
                    VendorId= item.VendorId,
                    VendorName= item.VendorName,
                    VendorCode= item.VendorCode,
                    ContractId = item.ContractId,
                    ContractCode = item.ContractCode,
                    DiscountAmount= item.DiscountAmount,
                    PaidAmount= item.PaidAmount,
                    PaymentDate= item.PaymentDate,
                    PurchaseAmount= item.PurchaseAmount,
                    PurchaseOrderId = item.PurchaseOrderId,
                    PurchaseOrderCode = item.PurchaseOrderCode,
                    PurchaseOrderDate= item.PurchaseOrderDate,
                    RefundAmount= item.RefundAmount,
                    RemainingAmount= item.RemainingAmount,
                    RequestAmount= item.RequestAmount,
                    ReturnAmount= item.ReturnAmount,
                    TotalAmount = item.TotalAmount,
                    PaymentStatus= item.PaymentStatus,
                    CurrencyCode = item.CurrencyCode,
                    ExchangeRate = item.ExchangeRate,
                    PurchaseEmployeeCode = item.PurchaseEmployeeCode,
                    PurchaseEmployeeName = item.PurchaseEmployeeName
                };
            }
            ).ToList();
            response.Items = result;
            response.TotalCount = count;
            response.PageNumber = request.PageNumber;
            response.PageSize = request.PageSize;
            return response;
        }
        public async Task<PagedResult<List<Rpt_ThongKePheDuyetDto>>> Handle(Rpt_ThongKePheDuyetPagingFilterQuery request, CancellationToken cancellationToken)
        {
            var response = new PagedResult<List<Rpt_ThongKePheDuyetDto>>();
            var fopRequest = FopExpressionBuilder<Rpt_ThongKePheDuyet>.Build(request.Filter, request.Order, request.PageNumber, request.PageSize);

            var (datas, count) = await _rpt_ThongKePheDuyet.Filter(request.Keyword, fopRequest);
            var result = ObjectMapper<Rpt_ThongKePheDuyet, Rpt_ThongKePheDuyetDto>.MapToList<Rpt_ThongKePheDuyetDto>(datas);

            response.Items = result;
            response.TotalCount = count;
            response.PageNumber = request.PageNumber;
            response.PageSize = request.PageSize;
            return response;
        }
        public async Task<PagedResult<List<Rpt_TDTTTTGDto>>> Handle(Rpt_TDTTTTGPagingFilterQuery request, CancellationToken cancellationToken)
        {
            var response = new PagedResult<List<Rpt_TDTTTTGDto>>();
            var fopRequest = FopExpressionBuilder<Rpt_TDTTTTG>.Build(request.Filter, request.Order, request.PageNumber, request.PageSize);

            var (datas, count) = await _rpt_TDTTTTGRepository.Filter(request.Keyword, fopRequest);
            var result = ObjectMapper<Rpt_TDTTTTG, Rpt_TDTTTTGDto>.MapToList<Rpt_TDTTTTGDto>(datas);

            response.Items = result;
            response.TotalCount = count;
            response.PageNumber = request.PageNumber;
            response.PageSize = request.PageSize;
            return response;
        }
        public async Task<PagedResult<List<RptTheoDoiMuaHangDto>>> Handle(RptTheoDoiMuaHangPagingFilterQuery request, CancellationToken cancellationToken)
        {
            var response = new PagedResult<List<RptTheoDoiMuaHangDto>>();
            var fopRequest = FopExpressionBuilder<RptTheoDoiMuaHang>.Build(request.Filter, request.Order, request.PageNumber, request.PageSize);

            var (datas, count) = await _RptTheoDoiMuaHangRepository.Filter(request.Keyword, fopRequest);
            var result = datas?.Select(item =>
            {
                return new RptTheoDoiMuaHangDto()
                {
                    Id = item.Id,
                    ReportId= item.ReportId,
                    PurchaseProductId= item.PurchaseProductId,
                    ContractCode= item.ContractCode,
                    CurrencyCode= item.CurrencyCode,
                    UnitType= item.UnitType,
                    UnitName= item.UnitName,
                    UnitCode= item.UnitCode,
                    QuantityRequest= item.QuantityRequest,
                    ExpectedDate= item.ExpectedDate,
                    ProductCode= item.ProductCode,
                    ProductName= item.ProductName,
                    PurchaseOrderId = item.PurchaseOrderId,
                    PurchaseOrderCode = item.PurchaseOrderCode,
                    PurchaseOrderDate= item.PurchaseOrderDate,
                    PurchaseTypeId= item.PurchaseTypeId,
                    PurchaseTypeName= item.PurchaseTypeName,
                    Quantity= item.Quantity,
                    QuantityImport= item.QuantityImport,
                    TotalAmount= item.TotalAmount,
                    UnitPrice = item.UnitPrice,
                    ImportDate = item.ImportDate,
                    PaymentStatus = item.PaymentStatus,
                    PurchaseEmployeeCode =item.PurchaseEmployeeCode,
                    PurchaseEmployeeName = item.PurchaseEmployeeName
                };
            }
            ).ToList();
            response.Items = result;
            response.TotalCount = count;
            response.PageNumber = request.PageNumber;
            response.PageSize = request.PageSize;
            return response;
        }
        public async Task<PagedResult<List<RptTienDoMuaHangDto>>> Handle(RptTienDoMuaHangPagingFilterQuery request, CancellationToken cancellationToken)
        {
            var response = new PagedResult<List<RptTienDoMuaHangDto>>();
            var fopRequest = FopExpressionBuilder<RptTienDoMuaHang>.Build(request.Filter, request.Order, request.PageNumber, request.PageSize);

            var (datas, count) = await _RptTienDoMuaHangRepository.Filter(request.Keyword, fopRequest);
            var result = datas?.Select(item =>
            {
                return new RptTienDoMuaHangDto()
                {
                    Id = item.Id,
                    ReportId= item.ReportId,
                    ExpectedDate= item.ExpectedDate,
                    ContractCode= item.ContractCode,
                    CurrencyCode= item.CurrencyCode,
                    ProductCode= item.ProductCode,
                    ProductName= item.ProductName,
                    PurchaseOrderId = item.PurchaseOrderId,
                    PurchaseOrderCode = item.PurchaseOrderCode,
                    PurchaseOrderDate= item.PurchaseOrderDate,
                    PurchaseTypeId= item.PurchaseTypeId,
                    PurchaseTypeName= item.PurchaseTypeName,
                    Quantity= item.Quantity,
                    QuantityImport= item.QuantityImport,
                    QuantityRequest= item.QuantityRequest,
                    UnitCode= item.UnitCode,
                    UnitName= item.UnitName,    
                    UnitType=item.UnitType,
                    ImportDate= item.ImportDate,
                    EmployeeName= item.EmployeeName,
                    EmployeeCode=item.EmployeeCode,
                    ImportStatus = item.ImportStatus
                };
            }
            ).ToList();
            response.Items = result;
            response.TotalCount = count;
            response.PageNumber = request.PageNumber;
            response.PageSize = request.PageSize;
            return response;
        }
        public async Task<PagedResult<List<RptThmhtheoMhDto>>> Handle(RP_THMHTMH_PagingFilterQuery request, CancellationToken cancellationToken)
        {
            var response = new PagedResult<List<RptThmhtheoMhDto>>();
            var fopRequest = FopExpressionBuilder<RptThmhtheoMh>.Build(request.Filter, request.Order, request.PageNumber, request.PageSize);

            var (datas, count) = await _RptThmhtheoMhRepository.Filter(request.Keyword, fopRequest);
            var result = datas?.Select(item =>
            {
                return new RptThmhtheoMhDto()
                {
                    Id = item.Id,
                    ReportId= item.ReportId,
                    ProductCode= item.ProductCode,
                    ProductName= item.ProductName,
                    ProductId= item.ProductId,
                    UnitCode= item.UnitCode,
                    UnitName= item.UnitName,
                    UnitType= item.UnitType,
                    Quantity= item.Quantity,
                    DiscountAmount= item.DiscountAmount,
                    PurchaseAmount= item.PurchaseAmount,
                    TaxAmount= item.TaxAmount,
                    TotalAmountWithTax= item.TotalAmountWithTax,
                    ReturnQuantity= item.ReturnQuantity,
                    ReturnAmountWithTax= item.ReturnAmountWithTax,
                    DiscountAmountWithTax= item.DiscountAmountWithTax,
                    TotalAmount= item.TotalAmount,
                };
            }
            ).ToList();
            response.Items = result;
            response.TotalCount = count;
            response.PageNumber = request.PageNumber;
            response.PageSize = request.PageSize;
            return response;
        }
        public async Task<PagedResult<List<RptThmhtheoMhvaNccDto>>> Handle(RP_THMHTMHVNCC_PagingFilterQuery request, CancellationToken cancellationToken)
        {
            var response = new PagedResult<List<RptThmhtheoMhvaNccDto>>();
            var fopRequest = FopExpressionBuilder<RptThmhtheoMhvaNcc>.Build(request.Filter, request.Order, request.PageNumber, request.PageSize);

            var (datas, count) = await _rptThmhtheoMhvaNccRepository.Filter(request.Keyword, fopRequest);
            var result = datas?.Select(item =>
            {
                return new RptThmhtheoMhvaNccDto()
                {
                    Id = item.Id,
                    ReportId= item.ReportId,
                    ProductId= item.ProductId,
                    ProductCode= item.ProductCode,
                    ProductName= item.ProductName,
                    VendorId = item.VendorId,
                    VendorCode= item.VendorCode,
                    VendorName= item.VendorName,
                    UnitType = item.UnitType,
                    UnitCode= item.UnitCode,
                    UnitName= item.UnitName,
                    Quantity= item.Quantity,
                    PurchaseAmount= item.PurchaseAmount,
                    DiscountAmount= item.DiscountAmount,
                    TaxAmount= item.TaxAmount,
                    TotalAmountWithTax= item.TotalAmountWithTax,
                    ReturnQuantity= item.ReturnQuantity,
                    ReturnAmountWithTax= item.ReturnAmountWithTax,
                    DiscountAmountWithTax= item.DiscountAmountWithTax,
                    TotalAmount= item.TotalAmount
                };
            }
            ).ToList();
            response.Items = result;
            response.TotalCount = count;
            response.PageNumber = request.PageNumber;
            response.PageSize = request.PageSize;
            return response;
        }
        public async Task<PagedResult<List<RptThmhtheoNccDto>>> Handle(RP_THMHTNCC_PagingFilterQuery request, CancellationToken cancellationToken)
        {
            var response = new PagedResult<List<RptThmhtheoNccDto>>();
            var fopRequest = FopExpressionBuilder<RptThmhtheoNcc>.Build(request.Filter, request.Order, request.PageNumber, request.PageSize);

            var (datas, count) = await _RptThmhtheoNccRepository.Filter(request.Keyword, fopRequest);
            var result = datas?.Select(item =>
            {
                return new RptThmhtheoNccDto()
                {
                    Id = item.Id,
                    ReportId= item.ReportId,
                    VendorCode= item.VendorCode,
                    VendorName= item.VendorName,
                    VendorId = item.VendorId,
                    Quantity = item.Quantity,
                    PurchaseAmount = item.PurchaseAmount,
                    DiscountAmount= item.DiscountAmount,
                    TaxAmount= item.TaxAmount,
                    TotalAmountWithTax= item.TotalAmountWithTax,
                    ReturnQuantity= item.ReturnQuantity,
                    ReturnAmountWithTax= item.ReturnAmountWithTax,
                    DiscountAmountWithTax= item.DiscountAmountWithTax,
                    TotalAmount = item.TotalAmount
                };
            }
            ).ToList();
            response.Items = result;
            response.TotalCount = count;
            response.PageNumber = request.PageNumber;
            response.PageSize = request.PageSize;
            return response;
        }
        public async Task<PagedResult<List<RptThmutheoMhvaNvDto>>> Handle(RptThmutheoMhvaNvPagingFilterQuery request, CancellationToken cancellationToken)
        {
            var response = new PagedResult<List<RptThmutheoMhvaNvDto>>();
            var fopRequest = FopExpressionBuilder<RptThmutheoMhvaNv>.Build(request.Filter, request.Order, request.PageNumber, request.PageSize);

            var (datas, count) = await _RptThmutheoMhvaNvRepository.Filter(request.Keyword, fopRequest);
            var result = datas?.Select(item =>
            {
                return new RptThmutheoMhvaNvDto()
                {
                    Id = item.Id,
                    ReportId= item.ReportId,
                    EmployeeCode= item.EmployeeCode,
                    EmployeeId= item.EmployeeId,
                    EmployeeName= item.EmployeeName,
                    ProductCode= item.ProductCode,
                    ProductId= item.ProductId,
                    ProductName= item.ProductName,
                    UnitCode= item.UnitCode,
                    UnitType= item.UnitType,
                    UnitName = item.UnitName,
                    DiscountAmount= item.DiscountAmount,
                    Quantity= item.Quantity,
                    ReturnQuantity= item.ReturnQuantity,
                    PurchaseAmount = item.PurchaseAmount,
                    TaxAmount= item.TaxAmount,
                    TotalAmountWithTax = item.TotalAmountWithTax,
                    DiscountAmountWithTax = item.DiscountAmountWithTax,
                    ReturnAmountWithTax = item.ReturnAmountWithTax,
                    TotalAmount = item.TotalAmount
                };
            }
            ).ToList();
            response.Items = result;
            response.TotalCount = count;
            response.PageNumber = request.PageNumber;
            response.PageSize = request.PageSize;
            return response;
        }
        public async Task<PagedResult<List<RptTinhHinhThucHienDMHDto>>> Handle(RptTinhHinhThucHienDMHPagingFilterQuery request, CancellationToken cancellationToken)
        {
            var response = new PagedResult<List<RptTinhHinhThucHienDMHDto>>();
            var fopRequest = FopExpressionBuilder<RptTinhHinhThucHienDMH>.Build(request.Filter, request.Order, request.PageNumber, request.PageSize);

            var (datas, count) = await _RptTinhHinhThucHienDMHRepository.Filter(request.Keyword, fopRequest);
            var result = datas?.Select(item =>
            {
                return new RptTinhHinhThucHienDMHDto()
                {
                    Id = item.Id,
                    ReportId= item.ReportId,
                    ProductCode= item.ProductCode,
                    ProductName= item.ProductName,
                    ContractCode= item.ContractCode,
                    VendorCode= item.VendorCode,
                    VendorName= item.VendorName,
                    PurchaseOrderId = item.PurchaseOrderId,
                    PurchaseOrderCode = item.PurchaseOrderCode,
                    ProductId= item.ProductId,
                    PurchaseOrderDate= item.PurchaseOrderDate,
                    AmountUnrealizied= item.AmountUnrealizied,
                    AmountRealizied= item.AmountRealizied,
                    Quantity= item.Quantity,
                    QuantityReturn= item.QuantityReturn,
                    QuantityReceive= item.QuantityReceive,
                    QuantityRemaining= item.QuantityRemaining,
                    UnitCode= item.UnitCode,
                    UnitName= item.UnitName,
                    UnitType= item.UnitType,
                    VendorId= item.VendorId,
                    Amount = item.Amount,
                    Calculation = item.Calculation,
                    CurrencyCode = item.CurrencyCode,
                    ExchangeRate = item.ExchangeRate
                };
            }).ToList();
            response.Items = result;
            response.TotalCount = count;
            response.PageNumber = request.PageNumber;
            response.PageSize = request.PageSize;
            return response;
        }
        public async Task<PagedResult<List<RptTinhHinhThucHienHopDongDto>>> Handle(RptTinhHinhThucHienHopDongPagingFilterQuery request, CancellationToken cancellationToken)
        {
            var datenow = DateTime.Now;
            var response = new PagedResult<List<RptTinhHinhThucHienHopDongDto>>();
            var fopRequest = FopExpressionBuilder<RptTinhHinhThucHienHopDongPaging>.Build(request.Filter, request.Order, request.PageNumber, request.PageSize);

            var (datas, count) = await _RptTinhHinhThucHienHopDongRepository.Filter(request.Keyword, fopRequest);
            var result = datas?.Select(item =>
            {
                return new RptTinhHinhThucHienHopDongDto()
                {
                    Id = item.Id,
                    ReportId= item.ReportId,
                    ProductCode= item.ProductCode,
                    ProductName= item.ProductName,
                    ContractId = item.ContractId,
                    ContractCode = item.ContractCode,
                    VendorCode= item.VendorCode,
                    VendorName= item.VendorName,
                    ProductId= item.ProductId,
                    AmountUnrealizied= item.AmountUnrealizied,
                    AmountRealizied= item.AmountRealizied,
                    Quantity= item.Quantity,
                    QuantityReceive= item.QuantityReceive,
                    UnitCode= item.UnitCode,
                    UnitName= item.UnitName,
                    UnitType= item.UnitType,
                    VendorId= item.VendorId,
                    Amount = item.Amount,
                    ContractDate= item.ContractDate,
                    ExpireDate= item.ExpireDate,
                    QuantityOrder = item.QuantityOrder,
                    StartDate= item.StartDate,
                    EndDate=item.EndDate,
                    ValidityStatus = item.ValidityStatus,
                    CurrencyCode = item.CurrencyCode,
                    Calculation = item.Calculation,
                    ExchangeRate = item.ExchangeRate
                };
            }
            ).ToList();
            response.Items = result;
            response.TotalCount = count;
            response.PageNumber = request.PageNumber;
            response.PageSize = request.PageSize;
            return response;
        }
        public async Task<PagedResult<List<RptTongHopDNTUTheoDonHangDto>>> Handle(RptTongHopDNTUTheoDonHangPagingFilterQuery request, CancellationToken cancellationToken)
        {
            var response = new PagedResult<List<RptTongHopDNTUTheoDonHangDto>>();
            var fopRequest = FopExpressionBuilder<RptTongHopDNTUTheoDonHang>.Build(request.Filter, request.Order, request.PageNumber, request.PageSize);

            var (datas, count) = await _RptTongHopDNTUTheoDonHangRepository.Filter(request.Keyword, fopRequest);
            var result = datas?.Select(item =>
            {
                return new RptTongHopDNTUTheoDonHangDto()
                {
                    Id = item.Id,
                    ReportId= item.ReportId,
                    PurchaseOrderId = item.PurchaseOrderId,
                    PurchaseOrderCode = item.PurchaseOrderCode,
                    RequestId = item.RequestId,
                    RequestDate = item.RequestDate,
                    RequestCode = item.RequestCode,
                    ExpireDate = item.ExpireDate,
                    VendorId = item.VendorId,
                    VendorCode = item.VendorCode,
                    VendorName = item.VendorName,
                    OrderAmount = item.OrderAmount,
                    DiscountAmount = item.DiscountAmount,
                    ReturnAmount = item.ReturnAmount,
                    TotalAmount = item.TotalAmount,
                    AdvanceAmount = item.AdvanceAmount,
                    RemainingAmount = item.RemainingAmount,
                };
            }
            ).ToList();
            response.Items = result;
            response.TotalCount = count;
            response.PageNumber = request.PageNumber;
            response.PageSize = request.PageSize;
            return response;
        }
        public async Task<PagedResult<List<RptSoChiTietMuaHangDto>>> Handle(RP_SCTMH_PagingFilterQuery request, CancellationToken cancellationToken)
        {
            var response = new PagedResult<List<RptSoChiTietMuaHangDto>>();
            var fopRequest = FopExpressionBuilder<RptSoChiTietMuaHangPaging>.Build(request.Filter, request.Order, request.PageNumber, request.PageSize);

            var (datas, count) = await _rPSCTMHRepository.Filter(request.Keyword, fopRequest);
            var result = datas?.Select(item =>
            {
                return new RptSoChiTietMuaHangDto()
                {
                    Id = item.Id,
                    ReportId= item.ReportId,
                    ProductCode= item.ProductCode,
                    ProductName= item.ProductName,
                    ContractCode= item.ContractCode,
                    VendorCode= item.VendorCode,
                    VendorName= item.VendorName,
                    DiscountAmount = item.DiscountAmount,
                    PurchaseOrderId = item.PurchaseOrderId,
                    PurchaseOrderCode = item.PurchaseOrderCode,
                    PurchaseOrderDate= item.PurchaseOrderDate,
                    Quantity= item.Quantity,
                    ReturnQuantity= item.ReturnQuantity,
                    ReturnAmount = item.ReturnAmount,
                    UnitCode= item.UnitCode,
                    UnitName= item.UnitName,
                    UnitPrice= item.UnitPrice,
                    TaxRate = item.TaxRate,
                    DiscountValue = item.DiscountValue,
                    TotalAmountNoTax= item.TotalAmountNoTax,
                    Amount = item.Amount,
                    AmountExchange= item.AmountExchange,
                    DiscountAmountExchange= item.DiscountAmountExchange,
                    DiscountValueExchange= item.DiscountValueExchange,
                    AmountTax= item.AmountTax,
                    CurrencyCode= item.CurrencyCode,
                    ReturnAmountExchange= item.ReturnAmountExchange,
                    TotalAmount= item.TotalAmount,
                    TotalPurchaseValue= item.TotalPurchaseValue,
                    TotalPurchaseValueExchange= item.TotalPurchaseValueExchange,
                    UnitPriceExchange= item.UnitPriceExchange,
                    ExchangeRate = item.ExchangeRate,
                    Calculation = item.Calculation,
                    PurchaseEmployeeCode = item.PurchaseEmployeeCode,
                    PurchaseEmployeeName = item.PurchaseEmployeeName
                };
            }
            ).ToList();
            response.Items = result;
            response.TotalCount = count;
            response.PageNumber = request.PageNumber;
            response.PageSize = request.PageSize;
            return response;
        }
        public async Task<PagedResult<List<RptMuaHangTheoLoaiDonDto>>> Handle(RptMuaHangTheoLoaiDonPagingFilterQuery request, CancellationToken cancellationToken)
        {
            var response = new PagedResult<List<RptMuaHangTheoLoaiDonDto>>();
            var fopRequest = FopExpressionBuilder<RptMuaHangTheoLoaiDonPaging>.Build(request.Filter, request.Order, request.PageNumber, request.PageSize);

            var (datas, count) = await _RptMuaHangTheoLoaiDonRepository.Filter(request.Keyword, fopRequest);
            var result = datas?.Select(item =>
            {
                return new RptMuaHangTheoLoaiDonDto()
                {
                    Id = item.Id,
                    ReportId= item.ReportId,
                    ProductCode= item.ProductCode,
                    ProductName= item.ProductName,
                    ContractCode= item.ContractCode,
                    VendorCode= item.VendorCode,
                    VendorName= item.VendorName,
                    DiscountAmount= item.DiscountAmount,
                    PurchaseOrderCode= item.PurchaseOrderCode,
                    PurchaseOrderId=item.PurchaseOrderId,
                    PurchaseOrderDate= item.PurchaseOrderDate,
                    Quantity= item.Quantity,
                    ReturnQuantity= item.ReturnQuantity,
                    ReturnAmountWithTax = item.ReturnAmountWithTax,
                    UnitCode= item.UnitCode,
                    UnitName= item.UnitName,
                    UnitPrice= item.UnitPrice,
                    TaxAmount = item.TaxAmount,
                    ProductId= item.ProductId,
                    PurchaseTypeId= item.PurchaseTypeId,
                    PurchaseTypeName= item.PurchaseTypeName,
                    VendorId = item.VendorId,
                    Amount= item.Amount,
                    DiscountAmountWithTax= item.DiscountAmountWithTax,
                    TotalAmountWithTax = item.TotalAmountWithTax,
                    AmountExchange= item.AmountExchange,
                    Calculation = item.Calculation,
                    ExchangeRate= item.ExchangeRate,
                    CurrencyCode= item.CurrencyCode,
                    PurchaseEmployeeName= item.PurchaseEmployeeName,
                    PurchaseEmployeeCode= item.PurchaseEmployeeCode,
                    DiscountAmountWithTaxExchange= item.DiscountAmountWithTaxExchange,
                    DiscountAmountExchange= item.DiscountAmountExchange,
                    TaxAmountExchange= item.TaxAmountExchange,
                    ReturnAmountWithTaxExchange= item.ReturnAmountWithTaxExchange,
                    TotalAmountExchange= item.TotalAmountExchange,
                    UnitPriceExchange= item.UnitPriceExchange,
                    TotalAmount=item.TotalAmount,
                    TotalAmountWithTaxExchange = item.TotalAmountWithTaxExchange
                };
            }
            ).ToList();
            response.Items = result;
            response.TotalCount = count;
            response.PageNumber = request.PageNumber;
            response.PageSize = request.PageSize;
            return response;
        }
        public async Task<PagedResult<List<Rpt_ChiTietMuaHangTheoNamDto>>> Handle(Rpt_ChiTietMuaHangTheoNamPagingFilterQuery request, CancellationToken cancellationToken)
        {
            var response = new PagedResult<List<Rpt_ChiTietMuaHangTheoNamDto>>();
            var fopRequest = FopExpressionBuilder<Rpt_ChiTietMuaHangTheoNam>.Build(request.Filter, request.Order, request.PageNumber, request.PageSize);

            var (datas, count) = await _rpt_ChiTietMuaHangTheoNamRepository.Filter(request.Keyword, fopRequest);
            var result = ObjectMapper<Rpt_ChiTietMuaHangTheoNam, Rpt_ChiTietMuaHangTheoNamDto>.MapToList<Rpt_ChiTietMuaHangTheoNamDto>(datas);

            response.Items = result;
            response.TotalCount = count;
            response.PageNumber = request.PageNumber;
            response.PageSize = request.PageSize;
            return response;
        }
    }
}
