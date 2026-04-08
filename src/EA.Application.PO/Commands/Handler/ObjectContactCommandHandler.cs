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
    internal class ObjectContactCommandHandler : CommandHandler, IRequestHandler<ObjectContactAddCommand, ValidationResult>, IRequestHandler<ObjectContactDeleteCommand, ValidationResult>, IRequestHandler<EditMultObjectContactCommand, ValidationResult>, IRequestHandler<ObjectContactEditCommand, ValidationResult>
    {
        private readonly IObjectContactRepository _repository;
        private readonly IContextUser _context;

        public ObjectContactCommandHandler(IObjectContactRepository repository, IContextUser contextUser)
        {
            _repository = repository;
            _context = contextUser;
        }
        public void Dispose()
        {
            _repository.Dispose();
        }

        public async Task<ValidationResult> Handle(ObjectContactAddCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidObject(_repository)) return request.ValidationResult;
            var item = new ObjectContact
            {
                Id = request.Id,
                ObjectId = (Guid)request.ObjectId,
                Gender = request.Gender,
                Facebook = request.Facebook,
                Address = request.Address,
                Name = request.Name,
                Email = request.Email,
                Phone = request.Phone,
                Status = request.Status,
                JobTitle = request.JobTitle,
                SortOrder = request.SortOrder,
                CreatedBy = _context.GetUserId(),
                CreatedDate = DateTime.Now
            };

            _repository.Add(item);
            return await Commit(_repository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(ObjectContactDeleteCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidObject(_repository)) return request.ValidationResult;
            var item = new ObjectContact
            {
                Id = request.Id
            };
            _repository.Remove(item);
            return await Commit(_repository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(ObjectContactEditCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidObject(_repository)) return request.ValidationResult;
            var item = await _repository.GetById(request.Id);
            item.Gender = request.Gender;
            item.Facebook = request.Facebook;
            item.Address = request.Address;
            item.Name = request.Name;
            item.Email = request.Email;
            item.Phone = request.Phone;
            item.Status = request.Status;
            item.JobTitle= request.JobTitle;
            item.SortOrder = request.SortOrder;
            item.UpdatedBy = _context.GetUserId();
            item.UpdatedDate = DateTime.Now;

            _repository.Update(item);
            return await Commit(_repository.UnitOfWork);
        }
        public async Task<ValidationResult> Handle(EditMultObjectContactCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.GetByObjectId((Guid)request.ObjectId);
            if (request.ListContact.Any())
            {
                var listUpdate = new List<ObjectContact>();
                var listDelete = new List<ObjectContact>();
                foreach (var element in item)
                {
                    var objectContact = request.ListContact.FirstOrDefault(x => x.Id.Equals(element.Id));
                    if (objectContact != null)
                    {
                        element.Name = objectContact.Name;
                        element.Email = objectContact.Email;
                        element.Address = objectContact.Address;
                        element.Facebook = objectContact.Facebook;
                        element.Gender = objectContact.Gender;
                        element.Phone = objectContact.Phone;
                        element.Default = objectContact.Default;
                        element.Status = objectContact.Status;
                        element.SortOrder = objectContact.SortOrder;
                        element.Department = objectContact.Department;
                        element.UpdatedBy = _context.GetUserId();
                        element.UpdatedByName = _context.UserClaims.FullName;
                        element.UpdatedDate = DateTime.Now;

                        listUpdate.Add(element);
                        request.ListContact.Remove(objectContact);
                    }
                    else
                    {
                        listDelete.Add(element);
                    }
                }

                var listAdd = new List<ObjectContact>();
                for (int i = 0; i < request.ListContact.Count; i++)
                {
                    var objectContact = item.FirstOrDefault(x => x.Id.Equals(request.ListContact[i].Id));
                    if (objectContact is null)
                    {
                        listAdd.Add(new ObjectContact()
                        {
                            Id = Guid.NewGuid(),
                            ObjectId = (Guid)request.ObjectId,
                            Name = request.ListContact[i].Name,
                            Email = request.ListContact[i].Email,
                            Address = request.ListContact[i].Address,
                            Facebook = request.ListContact[i].Facebook,
                            Gender = request.ListContact[i].Gender,
                            Phone = request.ListContact[i].Phone,
                            Default = request.ListContact[i].Default,
                            Status = request.ListContact[i].Status,
                            SortOrder = request.ListContact[i].SortOrder,
                            Department = request.ListContact[i].Department,
                            CreatedBy = _context.GetUserId(),
                            CreatedByName = _context.UserClaims.FullName,
                            CreatedDate = DateTime.Now,
                        });

                        request.ListContact.Remove(request.ListContact[i]);
                        i--;
                    }
                }

                _repository.Add(listAdd);
                _repository.Remove(listDelete);
                _repository.Update(listUpdate);
            }
            return await Commit(_repository.UnitOfWork);
        }
    }
}
