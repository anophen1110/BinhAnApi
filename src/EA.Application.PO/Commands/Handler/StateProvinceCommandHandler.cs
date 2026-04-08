using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.Infra.PO.Repository;
using EA.NetDevPack.Messaging;
using FluentValidation.Results;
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
    internal class StateProvinceCommandHandler : CommandHandler, IRequestHandler<StateProvinceAddCommand, ValidationResult>, IRequestHandler<StateProvinceDeleteCommand, ValidationResult>, IRequestHandler<StateProvinceEditCommand, ValidationResult>
    {
        private readonly IStateProvinceRepository _stateProvinceRepository;

        public StateProvinceCommandHandler(IStateProvinceRepository stateProvinceRepository)
        {
            _stateProvinceRepository = stateProvinceRepository;
        }
        public void Dispose()
        {
            _stateProvinceRepository.Dispose();
        }

        public async Task<ValidationResult> Handle(StateProvinceAddCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValid()) return request.ValidationResult;
            var stateProvince = new StateProvince
            {
                Id = request.Id,
                Code = request.Code,
                Name = request.Name,
                ShortName = request.ShortName,
                CountryId = request.CountryId,
                Note = request.Note,
                Status = request.Status,
                CreatedBy = request.CreatedBy,
                CreatedDate = request.CreatedDate
            };

            //add domain event
            //stateProvince.AddDomainEvent(new UserAddEvent(user.Id, user.LoginId, user.FullName));

            _stateProvinceRepository.Add(stateProvince);
            return await Commit(_stateProvinceRepository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(StateProvinceDeleteCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValid()) return request.ValidationResult;
            var stateProvince = new StateProvince
            {
                Id = request.Id
            };

            //add domain event
            //stateProvince.AddDomainEvent(new UserAddEvent(user.Id, user.LoginId, user.FullName));

            _stateProvinceRepository.Remove(stateProvince);
            return await Commit(_stateProvinceRepository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(StateProvinceEditCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValid()) return request.ValidationResult;
            var stateProvince = new StateProvince
            {
                Id = request.Id,
                Code = request.Code,
                Name = request.Name,
                ShortName = request.ShortName,
                CountryId = request.CountryId,
                Note = request.Note,
                Status = request.Status,
                CreatedBy = request.CreatedBy,
                CreatedDate = request.CreatedDate,
                UpdatedBy = request.UpdatedBy,
                UpdatedDate = request.UpdatedDate
            };

            //add domain event
            //stateProvince.AddDomainEvent(new UserAddEvent(user.Id, user.LoginId, user.FullName));

            _stateProvinceRepository.Update(stateProvince);
            return await Commit(_stateProvinceRepository.UnitOfWork);
        }
    }
}
