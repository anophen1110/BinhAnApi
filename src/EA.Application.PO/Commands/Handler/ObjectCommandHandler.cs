using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using EA.Application.PO.DTOs;
using EA.Application.PO.Queries;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.Context;
using EA.NetDevPack.Mediator;
using EA.NetDevPack.Messaging;
using EA.NetDevPack.Utilities;
using FluentValidation.Results;
using MassTransit.Mediator;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Net;
using System.Numerics;
using System.Reflection;
using System.Reflection.Emit;
using System.Xml.Linq;
using Object = EA.Domain.PO.Models.Object;

namespace EA.Application.PO.Commands
{
    internal class ObjectCommandHandler : CommandHandler,
        IRequestHandler<ObjectAddCommand, ValidationResult>,
        IRequestHandler<ObjectDeleteCommand, ValidationResult>,
        IRequestHandler<ObjectEditCommand, ValidationResult>,
        IRequestHandler<AddObjectManyCommand, ValidationResult>
    {
        private readonly IObjectRepository _repository;
        private readonly IGroupEmployeeMappingRepository _groupEmpRepository;
        private readonly IObjectAddressRepository _addressRepository;
        private readonly IObjectContactRepository _contactRepository;
        private readonly IObjectBankRepository _bankRepository;
        private readonly IContextUser _context;
        private readonly IObjectWorkProcessRepository _objectWorkProcessRepository;
        private readonly IMediatorHandler _mediator;

        public ObjectCommandHandler(
            IObjectRepository repository,
            IGroupEmployeeMappingRepository groupEmpRepository,
            IObjectAddressRepository addressRepository,
            IObjectContactRepository contactRepository,
            IObjectBankRepository bankRepository,
            IContextUser context,
            IObjectWorkProcessRepository objectWorkProcessRepository,
            IMediatorHandler mediator
            )
        {
            _repository = repository;
            _groupEmpRepository = groupEmpRepository;
            _addressRepository = addressRepository;
            _contactRepository = contactRepository;
            _bankRepository = bankRepository;
            _context = context;
            _objectWorkProcessRepository= objectWorkProcessRepository;
            _mediator = mediator;
        }
        public void Dispose()
        {
            _repository.Dispose();
        }

        public async Task<ValidationResult> Handle(ObjectAddCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var updatedBy = _context.GetUserId();
                var updatedByName = _context.UserClaims.FullName;
                var updatedDate = DateTime.Now;
                if (!request.IsValidObject(_repository)) return request.ValidationResult;
                Object item = ObjectMapper<ObjectAddCommand, Object>.MapToObject<Object>(request);
                item.CreatedBy = updatedBy;
                item.CreatedDate = updatedDate;
                item.CreatedByName = updatedByName;
                item.CalculatePayment = 0;

                _repository.Add(item);

                if (request.ListAddress?.Count > 0)
                {
                    List<ObjectAddress> listAddress = request.ListAddress.Select(x =>
                    {
                        var r = ObjectMapper<ObjectAddressDto, ObjectAddress>.MapToObject<ObjectAddress>(x);
                        r.CreatedBy = updatedBy;
                        r.CreatedDate = updatedDate;
                        r.CreatedByName = updatedByName;
                        return r;
                    }).ToList();
                    _addressRepository.Add(listAddress);
                }

                if (request.ListContact?.Count > 0)
                {
                    List<ObjectContact> listContact = request.ListContact.Select(x =>
                    {
                        var r = ObjectMapper<ObjectContactDto, ObjectContact>.MapToObject<ObjectContact>(x);
                        r.CreatedBy = updatedBy;
                        r.CreatedDate = updatedDate;
                        r.CreatedByName = updatedByName;
                        return r;
                    }).ToList();
                    _contactRepository.Add(listContact);
                }

                if (request.ListBank?.Count > 0)
                {
                    List<ObjectBank> banks = request.ListBank.Select(x =>
                    {
                        var r = ObjectMapper<ObjectBankDto, ObjectBank>.MapToObject<ObjectBank>(x);
                        r.CreatedBy = updatedBy;
                        r.CreatedDate = updatedDate;
                        r.CreatedByName = updatedByName;
                        return r;
                    }).ToList();
                    _bankRepository.Add(banks);
                }
                if (request.ListWorkProcess?.Count > 0)
                {
                    List<ObjectWorkProcess> objectWorkProcess = request.ListWorkProcess.Select(x =>
                    {
                        var r = ObjectMapper<ObjectWorkProcessDto, ObjectWorkProcess>.MapToObject<ObjectWorkProcess>(x);
                        r.CreatedBy = updatedBy;
                        r.CreatedDate = updatedDate;
                        r.CreatedByName = updatedByName;
                        return r;
                    }).ToList();
                    _objectWorkProcessRepository.Add(objectWorkProcess);
                }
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
                var rs = await Commit(_repository.UnitOfWork);
                if (rs.IsValid == true)
                {
                    int UsedStatus = 1;
                    var Code = request.Code;
                    if (request.IsAuto == true)
                    {
                        Code = await _mediator.Send(new GetCodeQuery(request.ModuleCode, UsedStatus));
                    }
                    else
                    {
                        var useCodeCommand = new UseCodeCommand(
                            request.ModuleCode,
                            Code
                            );
                        _mediator.SendCommand(useCodeCommand);
                    }
                }
                return rs;
            }
            catch (Exception e)
            {
                return (new FluentValidation.Results.ValidationResult(new List<FluentValidation.Results.ValidationFailure>() { new FluentValidation.Results.ValidationFailure("Error", e.Message) }) { });

            }

        }

        public async Task<ValidationResult> Handle(ObjectDeleteCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidObject(_repository)) return request.ValidationResult;

            var data = new Object
            {
                Id = request.Id
            };
            var _item = await _repository.GetById(request.Id);
            if (_item.IsCustomer==true)
            {
                _item.IsVendor = false;
                _repository.Update(_item);

            }
            else
            {
                _repository.Remove(data);
            }
            return await Commit(_repository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(ObjectEditCommand request, CancellationToken cancellationToken)
        {
            var updatedBy = _context.GetUserId();
            var updatedByName = _context.UserClaims.FullName;
            var updatedDate = DateTime.Now;
            if (!request.IsValidObject(_repository)) return request.ValidationResult;
            var _item = await _repository.GetById(request.Id);

            var listAddress = await _addressRepository.GetByParentId(request.Id);
            var listContact = await _contactRepository.GetByParentId(request.Id);
            var listBank = await _bankRepository.GetByParentId(request.Id);
            var listWorkProcess = await _objectWorkProcessRepository.GetByParentId(request.Id);

            if (request.ListAddress?.Count > 0)
            {
                List<ObjectAddress> listAdd = new List<ObjectAddress>();
                List<ObjectAddress> listEdit = new List<ObjectAddress>();

                foreach (var x in request.ListAddress)
                {
                    var item = listAddress.Where(d => d.Id == x.Id).FirstOrDefault();
                    if (item is null)
                    {
                        var detail = ObjectMapper<ObjectAddressDto, ObjectAddress>.MapToObject<ObjectAddress>(x);
                        detail.CreatedBy = updatedBy;
                        detail.CreatedDate = updatedDate;
                        detail.CreatedByName = updatedByName;
                        listAdd.Add(detail);
                    }
                    else
                    {
                        item.Name = x.Name;
                        item.Country = x.Country;
                        item.Province = x.Province;
                        item.District = x.District;
                        item.Ward = x.Ward;
                        item.Address = x.Address;
                        item.BillingDefault = x.BillingDefault;
                        item.ShippingDefault = x.ShippingDefault;
                        item.Email = x.Email;
                        item.Phone = x.Phone;
                        item.Note = x.Note;
                        item.SortOrder = x.SortOrder;
                        item.Status = x.Status;
                        item.UpdatedBy = updatedBy;
                        item.UpdatedDate = updatedDate;
                        item.UpdatedByName = updatedByName;
                        listEdit.Add(item);
                    }
                }
                if (listAdd.Count > 0)
                {
                    _addressRepository.Add(listAdd);
                }
                if (listEdit.Count > 0)
                {
                    _addressRepository.Update(listEdit);
                }
                var listDelete = listAddress.Where(x => listEdit.Count == 0 || !listEdit.Select(l => l.Id).ToList().Contains(x.Id)).ToList();
                if (listDelete.Count > 0)
                {
                    _addressRepository.Remove(listDelete);
                }
            }
            if (request.ListContact?.Count > 0)
            {
                List<ObjectContact> listAdd = new List<ObjectContact>();
                List<ObjectContact> listEdit = new List<ObjectContact>();
                foreach (var x in request.ListContact)
                {
                    var item = listContact.Where(d => d.Id == x.Id).FirstOrDefault();
                    if (item is null)
                    {
                        var detail = ObjectMapper<ObjectContactDto, ObjectContact>.MapToObject<ObjectContact>(x);
                        detail.CreatedBy = updatedBy;
                        detail.CreatedDate = updatedDate;
                        detail.CreatedByName = updatedByName;
                        listAdd.Add(detail);
                    }
                    else
                    {
                        item.Gender = x.Gender;
                        item.Facebook = x.Facebook;
                        item.Address = x.Address;
                        item.Name = x.Name;
                        item.Phone = x.Phone;
                        item.Email = x.Email;
                        item.Status = x.Status;
                        item.Default = x.Default;
                        item.SortOrder = x.SortOrder;
                        item.Department = x.Department;
                        item.JobTitle= x.JobTitle;
                        item.UpdatedBy = updatedBy;
                        item.UpdatedDate = updatedDate;
                        listEdit.Add(item);
                    }
                }
                if (listAdd.Count > 0)
                {
                    _contactRepository.Add(listAdd);
                }
                if (listEdit.Count > 0)
                {
                    _contactRepository.Update(listEdit);
                }
                var listDelete = listContact.Where(x => listEdit.Count == 0 || !listEdit.Select(l => l.Id).ToList().Contains(x.Id)).ToList();
                if (listDelete.Count > 0)
                {
                    _contactRepository.Remove(listDelete);
                }
            }
            if (request.ListBank?.Count > 0)
            {
                List<ObjectBank> listAdd = new List<ObjectBank>();
                List<ObjectBank> listEdit = new List<ObjectBank>();
                foreach (var x in request.ListBank)
                {
                    var item = listBank.Where(d => d.Id == x.Id).FirstOrDefault();
                    if (item is null)
                    {
                        var detail = ObjectMapper<ObjectBankDto, ObjectBank>.MapToObject<ObjectBank>(x);
                        detail.CreatedBy = updatedBy;
                        detail.CreatedDate = updatedDate;
                        detail.CreatedByName = updatedByName;
                        listAdd.Add(detail);
                    }
                    else
                    {
                        item.BankId = x.BankId;
                        item.BankCode = x.BankCode;
                        item.Name = x.Name;
                        item.BankShortName = x.BankShortName;
                        item.BankBranch = x.BankBranch;
                        item.AccountName = x.AccountName;
                        item.AccountNumber = x.AccountNumber;
                        item.Address = x.Address;
                        item.SwiftCode = x.SwiftCode;
                        item.Default = x.Default;
                        item.Status = x.Status;
                        item.SortOrder = x.SortOrder;
                        item.UpdatedBy = updatedBy;
                        item.UpdatedDate = updatedDate;
                        item.UpdatedByName = updatedByName;
                        listEdit.Add(item);
                    }
                }
                if (listAdd.Count > 0)
                {
                    _bankRepository.Add(listAdd);
                }
                if (listEdit.Count > 0)
                {
                    _bankRepository.Update(listEdit);
                }
                var listDelete = listBank.Where(x => listEdit.Count == 0 || !listEdit.Select(l => l.Id).ToList().Contains(x.Id)).ToList();
                if (listDelete.Count > 0)
                {
                    _bankRepository.Remove(listDelete);
                }
            }
            if (request.ListWorkProcess?.Count > 0)
            {
                List<ObjectWorkProcess> listAdd = new List<ObjectWorkProcess>();
                List<ObjectWorkProcess> listEdit = new List<ObjectWorkProcess>();
                foreach (var x in request.ListWorkProcess)
                {
                    var item = listWorkProcess.Where(d => d.Id == x.Id).FirstOrDefault();
                    if (item is null)
                    {
                        var detail = ObjectMapper<ObjectWorkProcessDto, ObjectWorkProcess>.MapToObject<ObjectWorkProcess>(x);
                        detail.CreatedBy = updatedBy;
                        detail.CreatedDate = updatedDate;
                        detail.CreatedByName = updatedByName;
                        listAdd.Add(detail);
                    }
                    else
                    {
                        item.Title = x.Title;
                        item.Description = x.Description;
                        item.Status = x.Status;
                        item.SortOrder = x.SortOrder;
                        item.UpdatedBy = updatedBy;
                        item.UpdatedDate = updatedDate;
                        item.UpdatedByName = updatedByName;
                        listEdit.Add(item);
                    }
                }
                if (listAdd.Count > 0)
                {
                    _objectWorkProcessRepository.Add(listAdd);
                }
                if (listEdit.Count > 0)
                {
                    _objectWorkProcessRepository.Update(listEdit);
                }
                var listDelete = listWorkProcess.Where(x => listEdit.Count == 0 || !listEdit.Select(l => l.Id).ToList().Contains(x.Id)).ToList();
                if (listDelete.Count > 0)
                {
                    _objectWorkProcessRepository.Remove(listDelete);
                }
            }

            _item.Scope = request.Scope;
            _item.Type = request.Type;
            _item.IsVendor = request.IsVendor;
            _item.IsEmployee = request.IsEmployee;
            _item.IsCustomer = request.IsCustomer;
            _item.ShortName = request.ShortName;
            _item.Name = request.Name;
            _item.Image = request.Image;
            _item.Phone = request.Phone;
            _item.Email = request.Email;
            _item.Fax = request.Fax;
            _item.Country = request.Country;
            _item.Province = request.Province;
            _item.District = request.District;
            _item.Ward = request.Ward;
            _item.Address = request.Address;
            _item.ZipCode = request.ZipCode;
            _item.Website = request.Website;
            _item.PaymentTermId = request.PaymentTermId;
            _item.PaymentTermName = request.PaymentTermName;
            _item.TaxCode = request.TaxCode;
            _item.BusinessSector = request.BusinessSector;
            _item.CompanySize = request.CompanySize;
            _item.Capital = request.Capital;
            _item.EstablishedDate = request.EstablishedDate;
            _item.Tags = request.Tags;
            _item.Status = request.Status;
            _item.GroupVendorId = request.GroupVendorId;
            _item.GroupVendorName = request.GroupVendorName;
            _item.GroupEmployeeId = request.GroupEmployeeId;
            _item.GroupEmployeeName = request.GroupEmployeeName;
            _item.GroupEmployee = request.GroupEmployee;
            _item.Note = request.Note;
            _item.Gender = request.Gender;
            _item.Year = request.Year;
            _item.Month = request.Month;
            _item.Day = request.Day;
            _item.IdNumber = request.IdNumber;
            _item.DateOfIssuanceId = request.DateOfIssuanceId;
            _item.PlaceOfIssuanceId = request.PlaceOfIssuanceId;
            _item.Debt = request.Debt;
            _item.DebtLimit = request.DebtLimit;
            _item.CurrencyCode = request.CurrencyCode;
            _item.CurrencyName = request.CurrencyName;
            _item.AccountId = request.AccountId;
            _item.AccountName = request.AccountName;
            _item.OrganizationId= request.OrganizationId;
            _item.DeliveryConditionId= request.DeliveryConditionId;
            _item.DeliveryDate= request.DeliveryDate;
            _item.DeliveryDateText= request.DeliveryDateText;
            _item.PurchaseEmployeeName = request.PurchaseEmployeeName;
            _item.PurchaseEmployeeCode = request.PurchaseEmployeeCode;
            _item.PurchaseEmployeeId = request.PurchaseEmployeeId;
            _item.MainService= request.MainService;
            _item.IsManufacture= request.IsManufacture;
            _item.IsCustomsAgency= request.IsCustomsAgency;
            _item.IsAgency= request.IsAgency;
            _item.File= request.File;
            _item.OldCustomerCode = request.OldCustomerCode;
            _item.UpdatedBy = updatedBy;
            _item.UpdatedDate = updatedDate;
            _item.UpdatedByName = updatedByName;
            _item.CalculatePayment = 0;

            _repository.Update(_item);

            if (request.Group?.Count > 0)
            {
                List<GroupEmployeeMapping> listAdd = new List<GroupEmployeeMapping>();
                foreach (var u in request.Group)
                {
                    var item = await _groupEmpRepository.GetById((Guid)u.Id);
                    if (item is null)
                    {
                        listAdd.Add(new GroupEmployeeMapping()
                        {
                            Id = Guid.NewGuid(),
                            EmployeeId = request.Id,
                            //ObjectId = request.Id,
                            GroupEmployeeId = u.GroupEmployeeId,
                            IsLeader = u.IsLeader
                        });
                    }
                }
                _groupEmpRepository.Add(listAdd);
            }
            return await Commit(_repository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(AddObjectManyCommand cmd, CancellationToken cancellationToken)
        {

            //if (!cmd.IncrementSupplyDepartment.Any())
            //{
            //    return new ValidationResult(new List<ValidationFailure>() { new ValidationFailure("", "IncrementSupplyDepartment detail must have at least 1 selected product") });
            //}
            //if (!cmd.IncrementSupplyAllocation.Any())
            //{
            //    return new ValidationResult(new List<ValidationFailure>() { new ValidationFailure("", "IncrementSupplyAllocation detail must have at least 1 selected product") });
            //}
            try
            {
                var listAdd = new List<Object>();
                foreach (var request in cmd.Object)
                {
                    var id = Guid.NewGuid();
                    listAdd.Add(new Object()
                    {
                        Id = id,
                        Scope = 1,
                        Type = request.Type,
                        IsCustomer = request.IsCustomer,
                        IsVendor = request.IsVendor,
                        IsEmployee = request.IsEmployee,
                        AccountId = request.AccountId,
                        AccountName = request.AccountName,
                        Code = request.Code,
                        Name = request.Name,
                        ShortName = request.ShortName,
                        Image = request.Image,
                        Phone = request.Phone,
                        Email = request.Email,
                        Fax = request.Fax,
                        Country = request.Country,
                        Province = request.Province,
                        District = request.District,
                        Ward = request.Ward,
                        Address = request.Address,
                        ZipCode = request.ZipCode,
                        Website = request.Website,
                        TaxCode = request.TaxCode,
                        BusinessSector = request.BusinessSector,
                        CompanySize = request.CompanySize,
                        Capital = request.Capital,
                        EstablishedDate = request.EstablishedDate,
                        Tags = request.Tags,
                        Status = request.Status,
                        GroupVendorId = request.GroupVendorId,
                        GroupVendorName = request.GroupVendorName,
                        GroupEmployeeId = request.GroupEmployeeId,
                        GroupEmployeeName = request.GroupEmployeeName,
                        GroupEmployee = request.GroupEmployee,
                        Note = request.Note,
                        Gender = request.Gender,
                        Year = request.Year,
                        Month = request.Month,
                        Day = request.Day,
                        IdNumber = request.IdNumber,
                        DateOfIssuanceId = request.DateOfIssuanceId,
                        PlaceOfIssuanceId = request.PlaceOfIssuanceId,
                        Debt = request.Debt,
                        DebtLimit = request.DebtLimit,
                        CurrencyCode = request.CurrencyCode,
                        CurrencyName = request.CurrencyName,
                        PaymentTermId = request.PaymentTermId,
                        PaymentTermName = request.PaymentTermName,
                        CreatedBy = _context.GetUserId(),
                        CreatedByName = _context.UserName,
                        CreatedDate = DateTime.Now
                    });
                }
                _repository.Add(listAdd);
                return await Commit(_repository.UnitOfWork);
            }
            catch(Exception ex)
            {
                return new ValidationResult();
            }
            
        }
    }
}
