using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.Infra.PO.Repository;
using EA.NetDevPack.Context;
using EA.NetDevPack.Messaging;
using FluentValidation.Results;
using MediatR;
using System;

namespace EA.Application.PO.Commands
{
    internal class CatalogCommandHandler : CommandHandler, 
        IRequestHandler<CatalogAddCommand, ValidationResult>, 
        IRequestHandler<CatalogDeleteCommand, ValidationResult>, 
        IRequestHandler<CatalogEditCommand, ValidationResult>
    {
        private readonly ICatalogRepository _CatalogRepository;
        private readonly ISyntaxCodeRepository _syntaxCodeRepository;
        private readonly IContextUser _context;

        public CatalogCommandHandler(
            ICatalogRepository CatalogRepository,
            IContextUser contextUser,
            ISyntaxCodeRepository syntaxCodeRepository)
        {
            _CatalogRepository = CatalogRepository;
            _context = contextUser;
            _syntaxCodeRepository=syntaxCodeRepository;
        }
        public void Dispose()
        {
            _CatalogRepository.Dispose();
        }

        public async Task<ValidationResult> Handle(CatalogAddCommand request, CancellationToken cancellationToken)
        {
            var actionBy = _context.GetUserId();
            var actionByName = _context.UserClaims.FullName;
            var actionDate = DateTime.Now;
            var organizationId = await _syntaxCodeRepository.GetOrganization();
            if (!request.IsValid(_CatalogRepository)) return request.ValidationResult;
            var item = new Catalog
            {
                Id = request.Id,
                OrganizationId = organizationId,
                Code = request.Code,
                Name= request.Name,
                Status= request.Status,
                CheckBoxA= request.CheckBoxA,
                CheckBoxB = request.CheckBoxB,
                Type= request.Type,
                Description = request.Description,
                CreatedBy = actionBy,
                CreatedDate = actionDate,
                CreatedByName = actionByName
            };
            _CatalogRepository.Add(item);

            return await Commit(_CatalogRepository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(CatalogDeleteCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValid(_CatalogRepository)) return request.ValidationResult;
            var Pallet = new Catalog
            {
                Id = request.Id
            };

            //add domain event
            //Pallet.AddDomainEvent(new UserAddEvent(user.Id, user.LoginId, user.FullName));

            _CatalogRepository.Remove(Pallet);
            return await Commit(_CatalogRepository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(CatalogEditCommand request, CancellationToken cancellationToken)
        {
            var actionBy = _context.GetUserId();
            var actionDate = DateTime.Now;
            var actionByName = _context.UserClaims.FullName;

            if (!request.IsValid(_CatalogRepository)) return request.ValidationResult;
            var item = await _CatalogRepository.GetById(request.Id);
            if (item != null)
            {
                item.Code= request.Code;
                item.Name = request.Name;
                item.Status= request.Status;
                item.CheckBoxA = request.CheckBoxA;
                item.CheckBoxB = request.CheckBoxB;
                item.Description = request.Description;
                item.UpdatedBy = actionBy;
                item.UpdatedDate = actionDate;
                item.UpdatedByName = actionByName;
                _CatalogRepository.Update(item);
            }

            return await Commit(_CatalogRepository.UnitOfWork);
        }
    }
}
