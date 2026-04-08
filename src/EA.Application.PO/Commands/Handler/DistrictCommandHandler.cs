using Consul;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.Infra.PO.Repository;
using EA.NetDevPack.Messaging;
using FluentValidation.Results;
using MassTransit.Components;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace EA.Application.PO.Commands
{
    internal class DistrictCommandHandler : CommandHandler, IRequestHandler<DistrictAddCommand, ValidationResult>, IRequestHandler<DistrictDeleteCommand, ValidationResult>, IRequestHandler<DistrictEditCommand, ValidationResult>
    {
        private readonly IDistrictRepository _districtRepository;

        public DistrictCommandHandler(IDistrictRepository districtRepository)
        {
            _districtRepository = districtRepository;
        }
        public void Dispose()
        {
            _districtRepository.Dispose();
        }

        public async Task<ValidationResult> Handle(DistrictAddCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValid()) return request.ValidationResult;
            var country = new District
            {
                Id = request.Id,
                Code = request.Code,
                Name = request.Name,
                ShortName = request.ShortName,
                StateProvinceId = request.StateProvinceId,
                Note = request.Note,
                Status = request.Status,
                CreatedBy = request.CreatedBy,
                CreatedDate = request.CreatedDate
            };

        //add domain event
        //country.AddDomainEvent(new UserAddEvent(user.Id, user.LoginId, user.FullName));

        _districtRepository.Add(country);
            return await Commit(_districtRepository.UnitOfWork);
    }

    public async Task<ValidationResult> Handle(DistrictDeleteCommand request, CancellationToken cancellationToken)
    {
        if (!request.IsValid()) return request.ValidationResult;
        var country = new District
        {
            Id = request.Id
        };

        //add domain event
        //country.AddDomainEvent(new UserAddEvent(user.Id, user.LoginId, user.FullName));

        _districtRepository.Remove(country);
        return await Commit(_districtRepository.UnitOfWork);
    }

    public async Task<ValidationResult> Handle(DistrictEditCommand request, CancellationToken cancellationToken)
    {
        if (!request.IsValid()) return request.ValidationResult;
        var country = new District
        {
            Id = request.Id,
            Code = request.Code,
            Name = request.Name,
            ShortName = request.ShortName,
            StateProvinceId = request.StateProvinceId,
            Note = request.Note,
            Status = request.Status,
            CreatedBy = request.CreatedBy,
            CreatedDate = request.CreatedDate,
            UpdatedBy = request.UpdatedBy,
            UpdatedDate = request.UpdatedDate
    };

    //add domain event
    //country.AddDomainEvent(new UserAddEvent(user.Id, user.LoginId, user.FullName));

    _districtRepository.Update(country);
            return await Commit(_districtRepository.UnitOfWork);
}
    }
}
