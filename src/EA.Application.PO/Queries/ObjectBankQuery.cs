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

    public class ObjectBankQueryByObject : IQuery<IEnumerable<ObjectBankDto>>
    {
        public ObjectBankQueryByObject()
        {
        }

        public ObjectBankQueryByObject(Guid Id)
        {
            ObjectId = Id;
        }

        public Guid ObjectId { get; set; }
    }

    public class ObjectBankQueryHandler : IQueryHandler<ObjectBankQueryByObject, IEnumerable<ObjectBankDto>>
    {
        private readonly IObjectBankRepository _repository;
        public ObjectBankQueryHandler(
            IObjectBankRepository repository
            )
        {
            _repository = repository;
        }

        public async Task<IEnumerable<ObjectBankDto>> Handle(ObjectBankQueryByObject request, CancellationToken cancellationToken)
        {
            var vendorBanks = await _repository.GetByParentId(request.ObjectId);
            var result = vendorBanks.Select(bank => new ObjectBankDto()
            {
                Id = bank.Id,
                ObjectId = bank.ObjectId,
                AccountName = bank.AccountName,
                AccountNumber = bank.AccountNumber,
                BankBranch = bank.BankBranch,
                Default = bank.Default,
                BankName= bank.Name,
                BankCode= bank.BankCode,
                BankId= bank.BankId,
                Status = bank.Status,
                SortOrder = bank.SortOrder
            }).ToList();
            return result;
        }

    }
}
