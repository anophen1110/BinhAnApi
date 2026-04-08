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

    public class ObjectAddressQueryByObject : IQuery<IEnumerable<ObjectAddressDto>>
    {
        public ObjectAddressQueryByObject()
        {
        }

        public ObjectAddressQueryByObject(Guid Id)
        {
            ObjectId = Id;
        }

        public Guid ObjectId { get; set; }
    }

    public class ObjectAddressQueryHandler : IQueryHandler<ObjectAddressQueryByObject, IEnumerable<ObjectAddressDto>>
    {
        private readonly IObjectAddressRepository _repository;
        public ObjectAddressQueryHandler(
            IObjectAddressRepository respository
            )
        {
            _repository = respository;
        }

        public async Task<IEnumerable<ObjectAddressDto>> Handle(ObjectAddressQueryByObject request, CancellationToken cancellationToken)
        {
            var vendorAddresses = await _repository.GetByParentId(request.ObjectId);
            var result = vendorAddresses.Select(x => new ObjectAddressDto()
            {
                Id = x.Id,
                ObjectId = x.ObjectId,
                Name = x.Name,
                Address = x.Address,
                Country = x.Country,
                Province = x.Province,
                District = x.District,
                Ward = x.Ward,
                Phone = x.Phone,
                BillingDefault = x.BillingDefault,
                ShippingDefault = x.ShippingDefault,
                Note = x.Note,
            }).ToList();
            return result;
        }

    }
}
