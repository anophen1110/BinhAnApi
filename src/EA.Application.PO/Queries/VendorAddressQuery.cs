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

    public class VendorAddressQueryByVendor : IQuery<IEnumerable<VendorAddressDto>>
    {
        public VendorAddressQueryByVendor()
        {
        }

        public VendorAddressQueryByVendor(Guid Id)
        {
            VendorId = Id;
        }

        public Guid VendorId { get; set; }
    }

    public class VendorAddressQueryHandler : IQueryHandler<VendorAddressQueryByVendor, IEnumerable<VendorAddressDto>>
    {
        private readonly IVendorAddressRepository _vendorAddressRepository;
        public VendorAddressQueryHandler(
            IVendorAddressRepository vendorAddressRespository
            )
        {
            _vendorAddressRepository = vendorAddressRespository;
        }

        public async Task<IEnumerable<VendorAddressDto>> Handle(VendorAddressQueryByVendor request, CancellationToken cancellationToken)
        {
            var vendorAddresses = await _vendorAddressRepository.GetByParentId(request.VendorId);
            var result = vendorAddresses.Select(x => new VendorAddressDto()
            {
                Id = x.Id,
                VendorId = x.VendorId,
                EmployeeId = x.EmployeeId,
                Name = x.Name,
                Address = x.Address,
                Country = x.Country,
                Province = x.Province,
                District = x.District,
                Ward = x.Ward,
                Phone = x.Phone,
                ZipCode = x.ZipCode,
                BillingDefault = x.BillingDefault,
                ShippingDefault = x.ShippingDefault,
                Note = x.Note,
            }).ToList();
            return result;
        }

    }
}
