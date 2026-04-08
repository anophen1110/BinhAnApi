using Consul;
using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Data;
using EA.NetDevPack.Exceptions;
using EA.NetDevPack.Queries;
using EA.NetDevPack.Utilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Newtonsoft.Json;
using System.Linq;

namespace EA.Domain.PO.Interfaces
{
    public class PurchaseContractRepository : IPurchaseContractRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<PurchaseContract> DbSet;
        protected readonly ISyntaxCodeRepository _syntaxCodeRepository;
        public IUnitOfWork UnitOfWork => Db;
        public PurchaseContractRepository(SqlCoreContext context, ISyntaxCodeRepository syntaxCodeRepository)
        {
            Db = context;
            DbSet = Db.Set<PurchaseContract>();
            _syntaxCodeRepository = syntaxCodeRepository;
        }

        public void Add(PurchaseContract item)
        {
            DbSet.Add(item);
        }

        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<PurchaseContract>> GetAll()
        {
            var organizationId = await _syntaxCodeRepository.GetOrganization();
            return await DbSet.Where(x => x.OrganizationId == organizationId).ToListAsync();
        }

        public async Task<PurchaseContract> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);

        }

        public void Remove(PurchaseContract item)
        {
            DbSet.Remove(item);
        }

        public void Update(PurchaseContract item)
        {
            DbSet.Update(item);
        }

        public async Task<PurchaseContract> GetByCode(string code)
        {
            return await DbSet.FirstOrDefaultAsync(x => x.Code.Equals(code));

        }

        public async Task<IEnumerable<PurchaseContract>> GetByOrderId(Guid orderId)
        {
            var query = DbSet.AsQueryable();
            return await query.Where(x => x.FromOrder.Contains(orderId.ToString())).ToListAsync();
        }

        public async Task<(IEnumerable<PurchaseContractPaging>, int)> Filter(string? keyword, Guid? accountId, IFopRequest request)
        {
            var organizationId = await _syntaxCodeRepository.GetOrganization();
            var datenow = DateTime.Now;
            var query = DbSet.Where(x => x.OrganizationId == organizationId).AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x =>
                    x.Code.Contains(keyword)
                    || x.VendorCode.Contains(keyword)
                    || EF.Functions.Like(x.Name, $"%{keyword}%")
                    || EF.Functions.Like(x.VendorName, $"%{keyword}%")
                    );
            }
            if (accountId != null)
            {
                query = query.Where(x => x.PurchaseEmployeeId.Equals(accountId));
            }
            var newquery = query.Select(a => new PurchaseContractPaging()
            {
                Id = a.Id,
                OrganizationId= organizationId,
                Code = a.Code,
                Name = a.Name,
                AbstractText = a.AbstractText,
                ContractTypeId = a.ContractTypeId,
                ContractTypeCode = a.ContractTypeCode,
                ContractTypeName = a.ContractTypeName,
                SignDate = a.SignDate,
                StartDate = a.StartDate,
                EndDate = a.EndDate,
                PaymentDate = a.PaymentDate,
                DeliveryDate = a.DeliveryDate,
                VendorId = a.VendorId,
                VendorName = a.VendorName,
                VendorCode = a.VendorCode,
                Vendor = a.VendorCode + " " + a.VendorName,
                TaxCode = a.TaxCode,
                VendorAddress = a.VendorAddress,
                VendorAddressId = a.VendorAddressId,
                VendorContactId = a.VendorContactId,
                VendorContactName = a.VendorContactName,
                ExchangeRate = a.ExchangeRate,
                RepresentedPurchase = a.RepresentedPurchase,
                RepresentedPurchaseId = a.RepresentedPurchaseId,
                RepresentedSale = a.RepresentedSale,
                RepresentedSaleId = a.RepresentedSaleId,
                DiscountType = a.DiscountType,
                DiscountPercent = a.DiscountPercent,
                CurrencyCode = a.CurrencyCode,
                CurrencyName = a.CurrencyName,
                GroupEmployeeId = a.GroupEmployeeId,
                GroupEmployeeCode = a.GroupEmployeeCode,
                GroupEmployeeName = a.GroupEmployeeName,
                PurchaseEmployeeId = a.PurchaseEmployeeId,
                PurchaseEmployeeName = a.PurchaseEmployeeName,
                PurchaseEmployeeCode = a.PurchaseEmployeeCode,
                DeliveryAddress = a.DeliveryAddress,
                Note = a.Note,
                Status = a.Status,
                PaymentTermId = a.PaymentTermId,
                PaymentTermName = a.PaymentTermName,
                ContractTermId = a.ContractTermId,
                ContractTermName = a.ContractTermName,
                PaymentMethodId = a.PaymentMethodId,
                PaymentMethodName = a.PaymentMethodName,
                FromOrder = a.FromOrder,
                FromOrderStartDate = a.FromOrderStartDate,
                FromOrderEndDate = a.FromOrderEndDate,
                CreatedBy = a.CreatedBy,
                CreatedDate = a.CreatedDate,
                UpdatedBy = a.UpdatedBy,
                UpdatedDate = a.UpdatedDate,
                CreatedByName = a.CreatedByName,
                UpdatedByName = a.UpdatedByName,
                ValueLiquidation = a.ValueLiquidation,
                LiquidationDate = a.LiquidationDate,
                LiquidationReason = a.LiquidationReason,
                ValuePaid = a.ValuePaid,
                ValueImplemented = a.ValueImplemented,
                IsBeforeUsingSoftware = a.IsBeforeUsingSoftware,
                File = a.File,
                ValidityStatus = ((a.StartDate != null && a.StartDate > datenow) || (a.EndDate != null && a.EndDate < datenow)) ? 0 : 1,
                IsCreatedByPurchaseOrder = a.IsCreatedByPurchaseOrder,
                TotalAmount = a.TotalAmount

            });

            var (filtered, totalCount) = newquery.ApplyFop(request);
            return (await filtered.ToListAsync(), totalCount);
        }


        public async Task<IEnumerable<PurchaseContract>> GetListCbx(int? status)
        {
            var organizationId = await _syntaxCodeRepository.GetOrganization();
            return await DbSet.Where(x => x.OrganizationId == organizationId && (x.Status == status || status == null)).ToListAsync();
        }
        public async Task<IEnumerable<PurchaseContract>> GetByVendor(string code)
        {
            var organizationId = await _syntaxCodeRepository.GetOrganization();
            return await DbSet.Where(x => x.OrganizationId == organizationId && x.VendorCode == code).ToListAsync();
        }
        public async Task<IEnumerable<PurchaseContract>> Filter(Dictionary<string, object> filter, string listReference)
        {
            var organizationId = await _syntaxCodeRepository.GetOrganization();
            var query = DbSet.Where(x => x.OrganizationId == organizationId).AsQueryable();
            string[]? listCurrency = null;
            string[]? listVendor = null;
            string[]? listEmp = null;
            DateTime? fromDate = null;
            DateTime? toDate = null;
            string? status = null;

            foreach (var item in filter)
            {
                if (item.Key.Equals("listVendor") && item.Value != "")
                {
                    listVendor = ((string)item.Value).Split(",");
                }
                else if (item.Key.Equals("listCurrency") && item.Value != "")
                {
                    listCurrency = ((string)item.Value).Split(",");
                }
                else if (item.Key.Equals("listEmp") && item.Value != "")
                {
                    listEmp = ((string)item.Value).Split(",");
                }
                else if (item.Key.Equals("fromDate"))
                {
                    fromDate = Convert.ToDateTime(item.Value).AddHours(0).AddMinutes(0).AddSeconds(0);
                }
                else if (item.Key.Equals("toDate"))
                {
                    toDate = Convert.ToDateTime(item.Value).AddHours(23).AddMinutes(59).AddSeconds(59);
                }
                else if (item.Key.Equals("status"))
                {
                    status = item.Value.ToString();
                }
            }

            query = query.Where(x => (listVendor == null || listVendor.Contains(x.VendorId.ToString()))
                && (listEmp == null || listEmp.Contains(x.PurchaseEmployeeId.ToString()))
                && (listCurrency == null || listCurrency.Contains(x.CurrencyCode.ToString()))
                //&& (x.StartDate == null || x.StartDate <= DateTime.Now)
                //&& (x.EndDate == null || x.EndDate >=DateTime.Now)
                && (x.SignDate != null && (fromDate == null || fromDate <= x.SignDate))
                && (x.SignDate != null && (toDate == null || toDate >= x.SignDate))
                && (status == null || status.Contains(x.Status.ToString()))
            );
            if (listReference.Contains("Order"))
            {
                query = query.Include(x => x.PurchaseOrders).ThenInclude(x => x.PurchaseProducts).ThenInclude(x => x.ImportWarehouseProducts).ThenInclude(x => x.ImportWarehouseReceiptProducts).ThenInclude(x => x.ImportWarehouseReceipt);
            }
            if (listReference.Contains("MappingOrder"))
            {
                query = query.Include(x => x.OrderMappingContracts).ThenInclude(x => x.PurchaseOrder).ThenInclude(x => x.PurchaseProducts).ThenInclude(x => x.ImportWarehouseProducts).ThenInclude(x => x.ImportWarehouseReceiptProducts).ThenInclude(x => x.ImportWarehouseReceipt);
            }
            return await query.ToListAsync();
        }

    }
}
