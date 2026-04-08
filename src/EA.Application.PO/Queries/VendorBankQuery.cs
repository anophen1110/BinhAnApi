using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.Queries;
using MassTransit.Initializers;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Collections.Generic;
using System.Net;

namespace EA.Application.PO.Queries
{

    public class VendorBankQueryByVendor : IQuery<IEnumerable<VendorBankDto>>
    {
        public VendorBankQueryByVendor()
        {
        }

        public VendorBankQueryByVendor(Guid Id)
        {
            VendorId = Id;
        }

        public Guid VendorId { get; set; }
    }

    public class VendorBankQueryHandler : IQueryHandler<VendorBankQueryByVendor, IEnumerable<VendorBankDto>>
    {
        private readonly IVendorBankRepository _vendorBankRepository;
        public VendorBankQueryHandler(
            IVendorBankRepository vendorBankRespository
            )
        {
            _vendorBankRepository = vendorBankRespository;
        }

        public async Task<IEnumerable<VendorBankDto>> Handle(VendorBankQueryByVendor request, CancellationToken cancellationToken)
        {
            var vendorBanks = await _vendorBankRepository.GetByParentId(request.VendorId);
            var result = vendorBanks.Select(bank => new VendorBankDto()
            {
                Id = bank.Id,
                VendorId = bank.VendorId,
                EmployeeId = bank.EmployeeId,
                AccountName = bank.AccountName,
                AccountNumber = bank.AccountNumber,
                BankBranch = bank.BankBranch,
                IsDefault = bank.IsDefault,
                BankShortName= bank.BankShortName,
                BankName= bank.BankName,
                BankCode= bank.BankCode,
                BankId= bank.BankId,
                Status = bank.Status,
                SortOrder = bank.SortOrder
            }).ToList();
            return result;
        }

    }
}
