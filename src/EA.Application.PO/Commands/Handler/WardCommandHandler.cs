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
    internal class WardCommandHandler : CommandHandler, IRequestHandler<WardAddCommand, ValidationResult>, IRequestHandler<WardDeleteCommand, ValidationResult>, IRequestHandler<WardEditCommand, ValidationResult>
    {
        private readonly IWardRepository _wardRepository;

        public WardCommandHandler(IWardRepository wardRepository)
        {
            _wardRepository = wardRepository;
        }
        public void Dispose()
        {
            _wardRepository.Dispose();
        }

        public async Task<ValidationResult> Handle(WardAddCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValid()) return request.ValidationResult;
            var ward = new Ward
            {
                Id = request.Id,
                Code = request.Code,
                Name = request.Name,
                ShortName = request.ShortName,
                DistrictId = request.DistrictId,
                Note = request.Note,
                Status = request.Status,
                CreatedBy = request.CreatedBy,
                CreatedDate = request.CreatedDate
            };

            //add domain event
            //ward.AddDomainEvent(new UserAddEvent(user.Id, user.LoginId, user.FullName));

            _wardRepository.Add(ward);
            return await Commit(_wardRepository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(WardDeleteCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValid()) return request.ValidationResult;
            var ward = new Ward
            {
                Id = request.Id
            };

            //add domain event
            //ward.AddDomainEvent(new UserAddEvent(user.Id, user.LoginId, user.FullName));

            _wardRepository.Remove(ward);
            return await Commit(_wardRepository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(WardEditCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValid()) return request.ValidationResult;
            var ward = new Ward
            {
                Id = request.Id,
                Code = request.Code,
                Name = request.Name,
                ShortName = request.ShortName,
                DistrictId = request.DistrictId,
                Note = request.Note,
                Status = request.Status,
                CreatedBy = request.CreatedBy,
                CreatedDate = request.CreatedDate,
                UpdatedBy = request.UpdatedBy,
                UpdatedDate = request.UpdatedDate
            };

            //add domain event
            //ward.AddDomainEvent(new UserAddEvent(user.Id, user.LoginId, user.FullName));

            _wardRepository.Update(ward);
            return await Commit(_wardRepository.UnitOfWork);
        }
    }
}
