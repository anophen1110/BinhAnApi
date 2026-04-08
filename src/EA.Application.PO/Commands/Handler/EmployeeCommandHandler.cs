using EA.Application.PO.DTOs;
using EA.Application.PO.Queries;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.Context;
using EA.NetDevPack.Messaging;
using FluentValidation.Results;
using MediatR;
using System;
using System.Collections.Generic;

namespace EA.Application.PO.Commands
{
    internal class EmployeeCommandHandler : CommandHandler, IRequestHandler<EmployeeAddCommand, ValidationResult>, IRequestHandler<EmployeeDeleteCommand, ValidationResult>, IRequestHandler<EmployeeEditCommand, ValidationResult>
    {
        private readonly IEmployeeRepository _repository;
        private readonly IGroupEmployeeMappingRepository _groupEmpRepository;
        private readonly IContextUser _context;
        private readonly IVendorRepository _vendorRepository;
        private readonly IVendorAddressRepository _vendorAddressRepository;
        private readonly IVendorContactRepository _vendorContactRepository;
        private readonly IVendorBankRepository _vendorBankRepository;

        public EmployeeCommandHandler(
            IEmployeeRepository repository,
            IGroupEmployeeMappingRepository groupEmpRepository,
            IContextUser contextUser,
            IVendorRepository VendorRepository,
            IVendorAddressRepository vendorAddressRepository,
            IVendorContactRepository vendorContactRepository,
            IVendorBankRepository vendorBankRepository
            )
        {
            _repository = repository;
            _groupEmpRepository = groupEmpRepository;
            _context = contextUser;
            _vendorRepository = VendorRepository;
            _vendorAddressRepository = vendorAddressRepository;
            _vendorContactRepository = vendorContactRepository;
            _vendorBankRepository = vendorBankRepository;
        }
        public void Dispose()
        {
            _repository.Dispose();
        }

        public async Task<ValidationResult> Handle(EmployeeAddCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValid(_repository)) return request.ValidationResult;
            var createName = _context.UserClaims.FullName;
            var createdBy = _context.GetUserId();
            var createdDate = DateTime.Now;
            var Employee = new Employee
            {
                Id = request.Id,
                IsVendor = request.IsVendor,
                Code = request.Code,
                AccountId = request.AccountId,
                AccountName = request.AccountName,
                Email = request.Email,
                Name = request.Name,
                Image = request.Image,
                Phone = request.Phone,
                Country = request.Country,
                Province = request.Province,
                District = request.District,
                Ward = request.Ward,
                Address = request.Address,
                Gender = request.Gender,
                Year = request.Year,
                Month = request.Month,
                Day = request.Day,
                TaxCode = request.TaxCode,
                GroupEmployee = request.GroupEmployee,
                Status = request.Status,
                Description = request.Description,
                VendorAddress = request.ListAddress?.Select(x => new VendorAddress()
                {
                    Id = x.Id,
                    VendorId = request.IsVendor == true ? request.Id : null,
                    EmployeeId = request.Id,
                    Name = x.Name,
                    Country = x.Country,
                    Province = x.Province,
                    District = x.District,
                    Ward = x.Ward,
                    Address = x.Address,
                    BillingDefault = x.BillingDefault,
                    ShippingDefault = x.ShippingDefault,
                    Email = x.Email,
                    Phone = x.Phone,
                    ZipCode = x.ZipCode,
                    Note = x.Note,
                    DisplayOrder = x.DisplayOrder,
                    Status = x.Status ?? 1
                }).ToList(),
                VendorBank = request.ListBank?.Select(x => new VendorBank()
                {
                    Id = x.Id,
                    VendorId = request.IsVendor == true ? request.Id : null,
                    EmployeeId = request.Id,
                    BankId = x.BankId,
                    BankCode = x.BankCode,
                    BankName = x.BankName,
                    BankShortName = x.BankShortName,
                    BankBranch = x.BankBranch,
                    AccountName = x.AccountName,
                    AccountNumber = x.AccountNumber,
                    IsDefault = x.IsDefault,
                    Status = x.Status ?? 1,
                    SortOrder = x.SortOrder
                }).ToList(),
                VendorContact = request.ListContact?.Select(x => new VendorContact()
                {
                    Id = x.Id,
                    VendorId = request.IsVendor == true ? request.Id : null,
                    EmployeeId = request.Id,
                    Gender = x.Gender,
                    Facebook = x.Facebook,
                    Tags = x.Tags,
                    Address = x.Address,
                    Name = x.Name,
                    JobTitle = x.JobTitle,
                    Phone = x.Phone,
                    Email = x.Email,
                    Note = x.Note,
                    Status = x.Status ?? 1,
                    DisplayOrder = x.DisplayOrder
                }).ToList(),
                CreatedBy = createdBy,
                CreatedDate = createdDate,
                CreatedByName = createName,
            };
            _repository.Add(Employee);

            List<GroupEmployeeMapping> list = new List<GroupEmployeeMapping>();
            if (request.Group?.Count > 0)
            {
                foreach (var u in request.Group)
                {
                    list.Add(new GroupEmployeeMapping()
                    {
                        Id = Guid.NewGuid(),
                        EmployeeId = request.Id,
                        GroupEmployeeId = u.GroupEmployeeId,
                        IsLeader = u.IsLeader
                    });
                }
                _groupEmpRepository.Add(list);
            }
            return await Commit(_repository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(EmployeeDeleteCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValid(_repository)) return request.ValidationResult;
            var Employee = new Employee
            {
                Id = request.Id
            };

            _repository.Remove(Employee);
            return await Commit(_repository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(EmployeeEditCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValid(_repository)) return request.ValidationResult;
            var obj = await _repository.GetById(request.Id);
            var employeeAddress = await _vendorAddressRepository.GetByParentId(request.Id);
            var employeeContact = await _vendorContactRepository.GetByParentId(request.Id);
            var employeeBank = await _vendorBankRepository.GetByParentId(request.Id);

            if (obj is null)
            {
                return new ValidationResult() { Errors = new List<ValidationFailure>() { new ValidationFailure("id", "Employee is not exist") } };
            }
            var updateName = _context.UserClaims.FullName;
            var updatedBy = _context.GetUserId();
            var updatedDate = DateTime.Now;
         
            if (request.ListBank.Any())
            {
                var listUpdate = new List<VendorBank>();
                var listDelete = new List<VendorBank>();
                foreach (var element in employeeBank)
                {
                    var objectBank = request.ListBank.FirstOrDefault(x => x.Id.Equals(element.Id));
                    if (objectBank != null)
                    {
                        element.BankBranch = objectBank.BankBranch;
                        element.AccountName = objectBank.AccountName;
                        element.AccountNumber = objectBank.AccountNumber;
                        element.IsDefault = objectBank.IsDefault;
                        element.Status = objectBank.Status;
                        element.SortOrder = objectBank.SortOrder;
                        element.UpdatedBy = updatedBy;
                        element.UpdatedByName = updateName;
                        element.UpdatedDate = updatedDate;

                        listUpdate.Add(element);
                        request.ListBank.Remove(objectBank);
                    }
                    else
                    {
                        listDelete.Add(element);
                    }
                }

                var listAdd = new List<VendorBank>();
                for (int i = 0; i < request.ListBank.Count; i++)
                {
                    var objectBank = employeeBank.FirstOrDefault(x => x.Id.Equals(request.ListBank[i].Id));
                    if (objectBank is null)
                    {
                        listAdd.Add(new VendorBank()
                        {
                            Id = Guid.NewGuid(),
                            VendorId = request.IsVendor == true ? request.Id : null,
                            EmployeeId = request.Id,
                            BankId = request.ListBank[i].BankId,
                            BankCode = request.ListBank[i].BankCode,
                            BankName = request.ListBank[i].BankName,
                            BankShortName = request.ListBank[i].BankShortName,
                            BankBranch = request.ListBank[i].BankBranch,
                            AccountName = request.ListBank[i].AccountName,
                            AccountNumber = request.ListBank[i].AccountNumber,
                            IsDefault = request.ListBank[i].IsDefault,
                            Status = request.ListBank[i].Status,
                            SortOrder = request.ListBank[i].SortOrder,
                            CreatedBy = updatedBy,
                            CreatedByName = updateName,
                            CreatedDate = updatedDate,
                        });

                        request.ListBank.Remove(request.ListBank[i]);
                        i--;
                    }
                }

                obj.VendorBank = listUpdate;
                _vendorBankRepository.Add(listAdd);
                _vendorBankRepository.Remove(listDelete);
            }
            else
            {
                _vendorBankRepository.Remove(employeeBank);
            }

            if (request.ListAddress.Any())
            {
                var listUpdate = new List<VendorAddress>();
                var listDelete = new List<VendorAddress>();
                foreach (var element in employeeAddress)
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
                        element.ShippingDefault = objectAddress.ShippingDefault;
                        element.BillingDefault = objectAddress.BillingDefault;
                        element.Note = objectAddress.Note;
                        element.Status = objectAddress.Status;
                        element.DisplayOrder = objectAddress.DisplayOrder;
                        element.UpdatedBy = updatedBy;
                        element.UpdatedByName = updateName;
                        element.UpdatedDate = updatedDate;

                        listUpdate.Add(element);
                        request.ListAddress.Remove(objectAddress);
                    }
                    else
                    {
                        listDelete.Add(element);
                    }
                }

                var listAdd = new List<VendorAddress>();
                for (int i = 0; i < request.ListAddress.Count; i++)
                {
                    var objectAddress = employeeAddress.FirstOrDefault(x => x.Id.Equals(request.ListAddress[i].Id));
                    if (objectAddress is null)
                    {
                        listAdd.Add(new VendorAddress()
                        {
                            Id = Guid.NewGuid(),
                            VendorId = request.IsVendor == true ? request.Id : null,
                            EmployeeId = request.Id,
                            Name = request.ListAddress[i].Name,
                            Country = request.ListAddress[i].Country,
                            Province = request.ListAddress[i].Province,
                            District = request.ListAddress[i].District,
                            Ward = request.ListAddress[i].Ward,
                            Address = request.ListAddress[i].Address,
                            Phone = request.ListAddress[i].Phone,
                            Email = String.Join(",", request.ListAddress[i].Email),
                            ShippingDefault = request.ListAddress[i].ShippingDefault,
                            BillingDefault = request.ListAddress[i].BillingDefault,
                            Note = request.ListAddress[i].Note,
                            Status = request.ListAddress[i].Status,
                            DisplayOrder = request.ListAddress[i].DisplayOrder,
                            CreatedBy = updatedBy,
                            CreatedByName = updateName,
                            CreatedDate = updatedDate,
                        });

                        request.ListAddress.Remove(request.ListAddress[i]);
                        i--;
                    }
                }

                obj.VendorAddress = listUpdate;
                _vendorAddressRepository.Add(listAdd);
                _vendorAddressRepository.Remove(listDelete);
            }
            else
            {
                _vendorAddressRepository.Remove(employeeAddress);
            }

            if (request.ListContact.Any())
            {
                var listUpdate = new List<VendorContact>();
                var listDelete = new List<VendorContact>();
                foreach (var element in employeeContact)
                {
                    var objectContact = request.ListContact.FirstOrDefault(x => x.Id.Equals(element.Id));
                    if (objectContact != null)
                    {
                        element.Gender = objectContact.Gender;
                        element.Facebook = objectContact.Facebook;
                        element.Tags = objectContact.Tags;
                        element.Address = objectContact.Address;
                        element.Name = objectContact.Name;
                        element.JobTitle = objectContact.JobTitle;
                        element.Phone = objectContact.Phone;
                        element.Email = String.Join(",", objectContact.Email);
                        element.Note = objectContact.Note;
                        element.Status = objectContact.Status;
                        element.DisplayOrder = objectContact.DisplayOrder;
                        element.UpdatedBy = updatedBy;
                        element.UpdatedDate = updatedDate;

                        listUpdate.Add(element);
                        request.ListContact.Remove(objectContact);
                    }
                    else
                    {
                        listDelete.Add(element);
                    }
                }

                var listAdd = new List<VendorContact>();
                for (int i = 0; i < request.ListContact.Count; i++)
                {
                    var objectContact = employeeContact.FirstOrDefault(x => x.Id.Equals(request.ListAddress[i].Id));
                    if (objectContact is null)
                    {
                        listAdd.Add(new VendorContact()
                        {
                            Id = request.ListContact[i].Id,
                            VendorId = request.IsVendor == true ? request.Id : null,
                            EmployeeId = request.Id,
                            Gender = request.ListContact[i].Gender,
                            Facebook = request.ListContact[i].Facebook,
                            Tags = request.ListContact[i].Tags,
                            Address = request.ListContact[i].Address,
                            Name = request.ListContact[i].Name,
                            JobTitle = request.ListContact[i].JobTitle,
                            Phone = request.ListContact[i].Phone,
                            Email = request.ListContact[i].Email,
                            Note = request.ListContact[i].Note,
                            Status = request.ListContact[i].Status ?? 1,
                            DisplayOrder = request.ListContact[i].DisplayOrder,
                            CreatedBy = updatedBy,
                            CreatedDate = updatedDate
                        });

                        request.ListContact.Remove(request.ListContact[i]);
                        i--;
                    }
                }

                obj.VendorContact = listUpdate;
                _vendorContactRepository.Add(listAdd);
                _vendorContactRepository.Remove(listDelete);
            }
            else
            {
                _vendorContactRepository.Remove(employeeContact);
            }

            obj.IsVendor = request.IsVendor;
            obj.AccountId = request.AccountId;
            obj.AccountName = request.AccountName;
            obj.Email = request.Email;
            obj.Name = request.Name;
            obj.Image = request.Image;
            obj.Phone = request.Phone;
            obj.Country = request.Country;
            obj.Province = request.Province;
            obj.District = request.District;
            obj.Ward = request.Ward;
            obj.Address = request.Address;
            obj.Gender = request.Gender;
            obj.Year = request.Year;
            obj.Month = request.Month;
            obj.Day = request.Day;
            obj.TaxCode = request.TaxCode;
            obj.GroupEmployee = request.GroupEmployee;
            obj.Description = request.Description;
            obj.Status = request.Status;
            obj.UpdatedBy = updatedBy;
            obj.UpdatedDate = updatedDate;
            obj.UpdatedByName = updateName;

            _repository.Update(obj);
            if (request.Delete?.Count > 0)
            {
                foreach (var d in request.Delete)
                {
                    var item = await _groupEmpRepository.GetById(d.Id);
                    if (item is not null)
                    {
                        _groupEmpRepository.Remove(item);
                    }
                }
            }

            if (request.Group?.Count > 0)
            {
                List<GroupEmployeeMapping> listAdd = new List<GroupEmployeeMapping>();
                List<GroupEmployeeMapping> listUpdate = new List<GroupEmployeeMapping>();
                var i = 1;
                foreach (var u in request.Group)
                {
                    var item = await _groupEmpRepository.GetById((Guid)u.Id);
                    if (item is not null)
                    {
                        item.Id = (Guid)u.Id;
                        item.EmployeeId = request.Id;
                        item.GroupEmployeeId = u.GroupEmployeeId;
                        item.IsLeader = u.IsLeader;
                        listUpdate.Add(item);
                    }
                    else
                    {
                        listAdd.Add(new GroupEmployeeMapping()
                        {
                            Id = Guid.NewGuid(),
                            EmployeeId = request.Id,
                            GroupEmployeeId = u.GroupEmployeeId,
                            IsLeader = u.IsLeader
                        });
                    }
                    i++;
                }
                if (listAdd.Count > 0)
                {
                    _groupEmpRepository.Add(listAdd);
                }
                if (listUpdate.Count > 0)
                {
                    _groupEmpRepository.Update(listUpdate);
                }
            }
            return await Commit(_repository.UnitOfWork);
        }
    }
}
