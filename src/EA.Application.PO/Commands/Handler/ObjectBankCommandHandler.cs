using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.Infra.PO.Repository;
using EA.NetDevPack.Context;
using EA.NetDevPack.Messaging;
using FluentValidation.Results;
using MediatR;
using System.Net;
using System.Numerics;
using System.Reflection;
using System.Xml.Linq;

namespace EA.Application.PO.Commands
{
    internal class ObjectBankCommandHandler : CommandHandler, IRequestHandler<ObjectBankAddCommand, ValidationResult>, IRequestHandler<ObjectBankDeleteCommand, ValidationResult>, IRequestHandler<EditMultObjectBankCommand, ValidationResult>, IRequestHandler<ObjectBankEditCommand, ValidationResult>
    {
        private readonly IObjectBankRepository _repository;
        private readonly IContextUser _context;

        public ObjectBankCommandHandler(IObjectBankRepository repository, IContextUser contextUser)
        {
            _repository = repository;
            _context = contextUser;
        }
        public void Dispose()
        {
            _repository.Dispose();
        }

        public async Task<ValidationResult> Handle(ObjectBankAddCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidObject(_repository)) return request.ValidationResult;
            var item = new ObjectBank
            {
                Id = request.Id,
                ObjectId = (Guid)request.ObjectId,
                BankId= request.BankId,
                BankCode= request.BankCode,
                Name= request.BankName,
                BankShortName= request.BankShortName,
                BankBranch= request.BankBranch,
                AccountName= request.AccountName,
                AccountNumber= request.AccountNumber,
                Default= request.IsDefault,
                Status= request.Status,
                SortOrder= request.SortOrder,
                CreatedBy = _context.GetUserId(),
                CreatedDate = DateTime.Now,
                CreatedByName = _context.UserClaims.FullName
            };

            _repository.Add(item);
            return await Commit(_repository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(ObjectBankDeleteCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidObject(_repository)) return request.ValidationResult;
            var item = new ObjectBank
            {
                Id = request.Id
            };
            _repository.Remove(item);
            return await Commit(_repository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(ObjectBankEditCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidObject(_repository)) return request.ValidationResult;
            var item = await _repository.GetById(request.Id);
            item.BankId= request.BankId;
            item.BankCode= request.BankCode;
            item.Name= request.BankName;
            item.AccountName= request.AccountName;
            item.AccountNumber= request.AccountNumber;
            item.BankBranch= request.BankBranch;
            item.Default = request.IsDefault;
            item.Status= request.Status;
            item.SortOrder= request.SortOrder;
            item.UpdatedBy = _context.GetUserId();
            item.UpdatedDate = DateTime.Now;
            item.CreatedByName = _context.UserClaims.FullName;
            _repository.Update(item);
            return await Commit(_repository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(EditMultObjectBankCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.GetByObjectId((Guid)request.ObjectId);
            var listUpdate = new List<ObjectBank>();
            var listDelete = new List<ObjectBank>();
            var listAdd = new List<ObjectBank>();
            if (request.ListBank.Any())
            {
                foreach (var element in item)
                {
                    var objectBank = request.ListBank.FirstOrDefault(x => x.Id.Equals(element.Id));
                    if (objectBank != null)
                    {
                        element.Name = objectBank.Name;
                        element.BankBranch = objectBank.BankBranch;
                        element.AccountName = objectBank.AccountName;
                        element.AccountNumber = objectBank.AccountNumber;
                        element.Default = objectBank.Default;
                        element.Status = objectBank.Status;
                        element.SortOrder = objectBank.SortOrder;
                        element.UpdatedBy = _context.GetUserId();
                        element.UpdatedByName = _context.UserClaims.FullName;
                        element.UpdatedDate = DateTime.Now;
                        element.BankId = objectBank.BankId;
                        element.BankCode = objectBank.BankCode;
                        element.SwiftCode = objectBank.SwiftCode;
                        listUpdate.Add(element);
                        request.ListBank.Remove(objectBank);
                    }
                    else
                    {
                        listDelete.Add(element);
                    }
                }
                for (int i = 0; i < request.ListBank.Count; i++)
                {
                    var objectBank = item.FirstOrDefault(x => x.Id.Equals(request.ListBank[i].Id));
                    if (objectBank is null)
                    {
                        listAdd.Add(new ObjectBank()
                        {
                            Id = Guid.NewGuid(),
                            ObjectId = (Guid)request.ObjectId,
                            Name = request.ListBank[i].Name,
                            BankBranch = request.ListBank[i].BankBranch,
                            AccountName = request.ListBank[i].AccountName,
                            AccountNumber = request.ListBank[i].AccountNumber,
                            Default = request.ListBank[i].Default,
                            Status = request.ListBank[i].Status,
                            SortOrder = request.ListBank[i].SortOrder,
                            CreatedBy = _context.GetUserId(),
                            CreatedByName = _context.UserClaims.FullName,
                            CreatedDate = DateTime.Now,
                            BankCode = request.ListBank[i].BankCode,
                            BankId = request.ListBank[i].BankId,
                            SwiftCode = request.ListBank[i].SwiftCode,
                        });

                        request.ListBank.Remove(request.ListBank[i]);
                        i--;
                    }
                }

            }
            _repository.Add(listAdd);
            _repository.Remove(listDelete);
            _repository.Update(listUpdate);
            return await Commit(_repository.UnitOfWork);
        }
    }
}
