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

namespace EA.Application.PO.Queries
{
    public class AdvanceReimbursementDetailQueryAll : IQuery<IEnumerable<AdvanceReimbursementDetailDto>>
    {
        public AdvanceReimbursementDetailQueryAll()
        {
        }
    }
    public class AdvanceReimbursementDetailQueryById : IQuery<AdvanceReimbursementDetailDto>
    {
        public AdvanceReimbursementDetailQueryById()
        {
        }

        public AdvanceReimbursementDetailQueryById(Guid id)
        {
            Id = id;
        }

        public Guid Id { get; set; }
    }
    public class AdvanceReimbursementDetailQueryHandler : IQueryHandler<AdvanceReimbursementDetailQueryAll, IEnumerable<AdvanceReimbursementDetailDto>>, IQueryHandler<AdvanceReimbursementDetailQueryById, AdvanceReimbursementDetailDto>
    {
        private readonly IAdvanceReimbursementDetailRepository _AdvanceReimbursementDetailRepository;
        public AdvanceReimbursementDetailQueryHandler(IAdvanceReimbursementDetailRepository groupCategoryRespository)
        {
            _AdvanceReimbursementDetailRepository = groupCategoryRespository;
        }

        public async Task<IEnumerable<AdvanceReimbursementDetailDto>> Handle(AdvanceReimbursementDetailQueryAll request, CancellationToken cancellationToken)
        {
            var AdvanceReimbursementDetail = await _AdvanceReimbursementDetailRepository.GetAll();
            var result = AdvanceReimbursementDetail.Select(x => new AdvanceReimbursementDetailDto()
            {
                AdvanceRequestId = x.AdvanceRequestId,
                AdvanceRequestCode = x.AdvanceRequestCode,
                AdvanceRequestDetailId = x.AdvanceRequestDetailId,
                VendorId = x.VendorId,
                VendorCode = x.VendorCode,
                VendorName = x.VendorName,
                BankId = x.BankId,
                BankCode = x.BankCode,
                BankName = x.BankName,
                AccountNumber = x.AccountNumber,
                AccountName = x.AccountName,
                PaymentMethodId = x.PaymentMethodId,
                PurchaseOrderCode = x.PurchaseOrderCode,
                InvoiceNumber = x.InvoiceNumber,
                InvoiceDate = x.InvoiceDate,
                Description = x.Description,
                AmountAdvance = x.AmountAdvance,
                Amount = x.Amount,
                AmountVariance = x.AmountVariance,
                Note = x.Note,
                CreatedBy = x.CreatedBy,
                CreatedDate = x.CreatedDate,
                CreatedByName = x.CreatedByName,
                UpdatedBy = x.UpdatedBy,
                UpdatedDate = x.UpdatedDate,
                UpdatedByName = x.UpdatedByName,
                TextField1 = x.TextField1,
                TextField2 = x.TextField2,
                TextField3 = x.TextField3,
                TextField4 = x.TextField4,
                TextField5 = x.TextField5,
                TextField6 = x.TextField6,
                TextField7 = x.TextField7,
                TextField8 = x.TextField8,
                TextField9 = x.TextField9,
                TextField10 = x.TextField10,
                DecimalField1 = x.DecimalField1,
                DecimalField2 = x.DecimalField2,
                DecimalField3 = x.DecimalField3,
                DecimalField4 = x.DecimalField4,
                DecimalField5 = x.DecimalField5,
                IntField1 = x.IntField1,
                IntField2 = x.IntField2,
                IntField3 = x.IntField3
            });
            return result;
        }
        public async Task<AdvanceReimbursementDetailDto> Handle(AdvanceReimbursementDetailQueryById request, CancellationToken cancellationToken)
        {
            var AdvanceReimbursementDetail = await _AdvanceReimbursementDetailRepository.GetById(request.Id);
            var result = new AdvanceReimbursementDetailDto()
            {
                AdvanceRequestId = AdvanceReimbursementDetail.AdvanceRequestId,
                AdvanceRequestCode = AdvanceReimbursementDetail.AdvanceRequestCode,
                AdvanceRequestDetailId = AdvanceReimbursementDetail.AdvanceRequestDetailId,
                VendorId = AdvanceReimbursementDetail.VendorId,
                VendorCode = AdvanceReimbursementDetail.VendorCode,
                VendorName = AdvanceReimbursementDetail.VendorName,
                BankId = AdvanceReimbursementDetail.BankId,
                BankCode = AdvanceReimbursementDetail.BankCode,
                BankName = AdvanceReimbursementDetail.BankName,
                AccountNumber = AdvanceReimbursementDetail.AccountNumber,
                AccountName = AdvanceReimbursementDetail.AccountName,
                PaymentMethodId = AdvanceReimbursementDetail.PaymentMethodId,
                PurchaseOrderCode = AdvanceReimbursementDetail.PurchaseOrderCode,
                InvoiceNumber = AdvanceReimbursementDetail.InvoiceNumber,
                InvoiceDate = AdvanceReimbursementDetail.InvoiceDate,
                Description = AdvanceReimbursementDetail.Description,
                AmountAdvance = AdvanceReimbursementDetail.AmountAdvance,
                Amount = AdvanceReimbursementDetail.Amount,
                AmountVariance = AdvanceReimbursementDetail.AmountVariance,
                Note = AdvanceReimbursementDetail.Note,
                CreatedBy = AdvanceReimbursementDetail.CreatedBy,
                CreatedDate = AdvanceReimbursementDetail.CreatedDate,
                CreatedByName = AdvanceReimbursementDetail.CreatedByName,
                UpdatedBy = AdvanceReimbursementDetail.UpdatedBy,
                UpdatedDate = AdvanceReimbursementDetail.UpdatedDate,
                UpdatedByName = AdvanceReimbursementDetail.UpdatedByName,
                TextField1 = AdvanceReimbursementDetail.TextField1,
                TextField2 = AdvanceReimbursementDetail.TextField2,
                TextField3 = AdvanceReimbursementDetail.TextField3,
                TextField4 = AdvanceReimbursementDetail.TextField4,
                TextField5 = AdvanceReimbursementDetail.TextField5,
                TextField6 = AdvanceReimbursementDetail.TextField6,
                TextField7 = AdvanceReimbursementDetail.TextField7,
                TextField8 = AdvanceReimbursementDetail.TextField8,
                TextField9 = AdvanceReimbursementDetail.TextField9,
                TextField10 = AdvanceReimbursementDetail.TextField10,
                DecimalField1 = AdvanceReimbursementDetail.DecimalField1,
                DecimalField2 = AdvanceReimbursementDetail.DecimalField2,
                DecimalField3 = AdvanceReimbursementDetail.DecimalField3,
                DecimalField4 = AdvanceReimbursementDetail.DecimalField4,
                DecimalField5 = AdvanceReimbursementDetail.DecimalField5,
                IntField1 = AdvanceReimbursementDetail.IntField1,
                IntField2 = AdvanceReimbursementDetail.IntField2,
                IntField3 = AdvanceReimbursementDetail.IntField3
            };
            return result;
        }
    }
}