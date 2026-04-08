using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.Messaging;
using FluentValidation.Results;
using MediatR;

namespace EA.Application.PO.Commands
{
    internal class CountryCommandHandler : CommandHandler, IRequestHandler<CountryAddCommand, ValidationResult>, IRequestHandler<CountryDeleteCommand, ValidationResult>, IRequestHandler<CountryEditCommand, ValidationResult>
    {
        private readonly ICountryRepository _countryRepository;

        public CountryCommandHandler(ICountryRepository countryRepository)
        {
            _countryRepository = countryRepository;
        }
        public void Dispose()
        {
            _countryRepository.Dispose();
        }

        public async Task<ValidationResult> Handle(CountryAddCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValid()) return request.ValidationResult;
            var country = new Country
            {
                Id = request.Id,
                Code = request.Code,
                Name = request.Name,
                ShortName = request.ShortName,
                LocalName = request.LocalName,
                Note = request.Note,
                DisplayOrder = request.DisplayOrder,
                Status = request.Status,
                CreatedBy = request.CreatedBy,
                CreatedDate = request.CreatedDate,
            };

            //add domain event
            //country.AddDomainEvent(new UserAddEvent(user.Id, user.LoginId, user.FullName));

            _countryRepository.Add(country);
            return await Commit(_countryRepository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(CountryDeleteCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValid()) return request.ValidationResult;
            var country = new Country
            {
                Id = request.Id
            };

            //add domain event
            //country.AddDomainEvent(new UserAddEvent(user.Id, user.LoginId, user.FullName));

            _countryRepository.Remove(country);
            return await Commit(_countryRepository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(CountryEditCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValid()) return request.ValidationResult;
            var country = new Country
            {
                Id = request.Id,
                Code = request.Code,
                Name = request.Name,
                ShortName = request.ShortName,
                LocalName = request.LocalName,
                Note = request.Note,
                DisplayOrder = request.DisplayOrder,
                Status = request.Status,
                CreatedBy = request.CreatedBy,
                CreatedDate = request.CreatedDate,
                UpdatedBy = request.UpdatedBy,
                UpdatedDate = request.UpdatedDate
            };

            //add domain event
            //country.AddDomainEvent(new UserAddEvent(user.Id, user.LoginId, user.FullName));

            _countryRepository.Update(country);
            return await Commit(_countryRepository.UnitOfWork);
        }
    }
}