using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.Infra.PO.Repository;
using EA.NetDevPack.Context;
using EA.NetDevPack.Messaging;
using FluentValidation.Results;
using MediatR;

namespace EA.Application.PO.Commands
{
    internal class ObjectAddressCommandHandler : CommandHandler, IRequestHandler<ObjectAddressAddCommand, ValidationResult>, IRequestHandler<ObjectAddressDeleteCommand, ValidationResult>, IRequestHandler<EditMultObjectAddressCommand, ValidationResult>, IRequestHandler<ObjectAddressEditCommand, ValidationResult>
    {
        private readonly IObjectAddressRepository _repository;
        private readonly IContextUser _context;

        public ObjectAddressCommandHandler(IObjectAddressRepository repository, IContextUser contextUser)
        {
            _repository = repository;
            _context = contextUser;
        }
        public void Dispose()
        {
            _repository.Dispose();
        }

        public async Task<ValidationResult> Handle(EditMultObjectAddressCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.GetByObjectId((Guid)request.ObjectId);
            if (request.ListAddress.Any())
            {
                var listUpdate = new List<ObjectAddress>();
                var listDelete = new List<ObjectAddress>();
                foreach (var element in item)
                {
                    var objectAddress = request.ListAddress.FirstOrDefault(x => x.Id.Equals(element.Id));
                    if (objectAddress != null)
                    {
                        element.Name = objectAddress.Name;
                        element.Country = objectAddress.Country;
                        element.Province = objectAddress.Province;
                        element.District = objectAddress.District;
                        element.Ward = objectAddress.Ward;
                        element.Address = objectAddress.Address;
                        element.Phone = objectAddress.Phone;
                        element.Email = String.Join(",", objectAddress.Email);
                        //element.CountryCode = objectAddress.CountryCode;
                        //element.DistrictCode = objectAddress.DistrictCode;
                        //element.ProvinceCode = objectAddress.ProvinceCode;
                        //element.WardCode = objectAddress.WardCode;
                        element.ShippingDefault = objectAddress.ShippingDefault;
                        element.BillingDefault = objectAddress.BillingDefault;
                        element.Note = objectAddress.Note;
                        element.Status = objectAddress.Status;
                        element.SortOrder = objectAddress.SortOrder;
                        element.UpdatedBy = _context.GetUserId();
                        element.UpdatedByName = _context.UserClaims.FullName;
                        element.UpdatedDate = DateTime.Now;

                        listUpdate.Add(element);
                        request.ListAddress.Remove(objectAddress);
                    }
                    else
                    {
                        listDelete.Add(element);
                    }
                }

                var listAdd = new List<ObjectAddress>();
                for (int i = 0; i < request.ListAddress.Count; i++)
                {
                    var objectAddress = item.FirstOrDefault(x => x.Id.Equals(request.ListAddress[i].Id));
                    if (objectAddress is null)
                    {
                        listAdd.Add(new ObjectAddress()
                        {
                            Id = Guid.NewGuid(),
                            ObjectId = (Guid)request.ObjectId,
                            Name = request.ListAddress[i].Name,
                            Country = request.ListAddress[i].Country,
                            Province = request.ListAddress[i].Province,
                            District = request.ListAddress[i].District,
                            Ward = request.ListAddress[i].Ward,
                            Address = request.ListAddress[i].Address,
                            Phone = request.ListAddress[i].Phone,
                            //CountryCode = request.ListAddress[i].CountryCode,
                            //ProvinceCode = request.ListAddress[i].ProvinceCode,
                            //DistrictCode = request.ListAddress[i].DistrictCode,
                            //WardCode = request.ListAddress[i].WardCode,
                            Email = String.Join(",", request.ListAddress[i].Email),
                            ShippingDefault = request.ListAddress[i].ShippingDefault,
                            BillingDefault = request.ListAddress[i].BillingDefault,
                            Note = request.ListAddress[i].Note,
                            Status = request.ListAddress[i].Status,
                            SortOrder = request.ListAddress[i].SortOrder,
                            CreatedBy = _context.GetUserId(),
                            CreatedByName = _context.UserClaims.FullName,
                            CreatedDate = DateTime.Now,
                        });

                        request.ListAddress.Remove(request.ListAddress[i]);
                        i--;
                    }
                }
                _repository.Add(listAdd);
                _repository.Remove(listDelete);
                _repository.Update(listUpdate);
            }

            return await Commit(_repository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(ObjectAddressAddCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidObject(_repository)) return request.ValidationResult;
            var item = new ObjectAddress
            {
                Id = request.Id,
                ObjectId = (Guid)request.ObjectId,
                Name = request.Name,
                Country = request.Country,
                Province= request.Province,
                District= request.District,
                Ward = request.Ward,
                Address= request.Address,
                Email= request.Email,
                Phone= request.Phone,
                BillingDefault= request.BillingDefault,
                ShippingDefault= request.ShippingDefault,
                Note= request.Note,
                Status= request.Status,
                SortOrder= request.SortOrder,
                CreatedBy = _context.GetUserId(),
                CreatedByName = _context.UserClaims.FullName,
                CreatedDate = DateTime.Now
            };

            _repository.Add(item);
            return await Commit(_repository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(ObjectAddressDeleteCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidObject(_repository)) return request.ValidationResult;
            var item = new ObjectAddress
            {
                Id = request.Id
            };
            _repository.Remove(item);
            return await Commit(_repository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(ObjectAddressEditCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidObject(_repository)) return request.ValidationResult;
            var item = await _repository.GetById(request.Id);
            item.Name = request.Name;
            item.Country = request.Country;
            item.Province= request.Province;
            item.District= request.District;
            item.Ward = request.Ward;
            item.Address= request.Address;
            item.Email= request.Email;
            item.Phone= request.Phone;
            item.BillingDefault= request.BillingDefault;
            item.ShippingDefault= request.ShippingDefault;
            item.Note= request.Note;
            item.Status= request.Status;
            item.SortOrder= request.SortOrder;
            item.UpdatedBy = _context.GetUserId();
            item.UpdatedByName = _context.UserClaims.FullName;
            item.UpdatedDate = DateTime.Now;

            _repository.Update(item);
            return await Commit(_repository.UnitOfWork);
        }
    }
}
