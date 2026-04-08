using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.Context;
using EA.NetDevPack.Messaging;
using FluentValidation.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Numerics;
using System.Reflection;
using System.Reflection.Emit;
using System.Xml.Linq;

namespace EA.Application.PO.Commands
{
    internal class VendorCommandHandler : CommandHandler,
        IRequestHandler<VendorAddCommand, ValidationResult>,
        IRequestHandler<VendorDeleteCommand, ValidationResult>,
        IRequestHandler<VendorEditCommand, ValidationResult>,
        IRequestHandler<AddVendorManyCommand, ValidationResult>
    {
        private readonly IVendorRepository _vendorRepository;
        private readonly IVendorAddressRepository _vendorAddressRepository;
        private readonly IVendorContactRepository _vendorContactRepository;
        private readonly IVendorBankRepository _vendorBankRepository;
        private readonly IContextUser _context;

        public VendorCommandHandler(
            IVendorRepository vendorRepository,
            IVendorAddressRepository vendorAddressRepository,
            IVendorContactRepository vendorContactRepository,
            IVendorBankRepository vendorBankRepository,
            IContextUser context
            )
        {
            _vendorRepository = vendorRepository;
            _vendorAddressRepository = vendorAddressRepository;
            _vendorContactRepository = vendorContactRepository;
            _vendorBankRepository = vendorBankRepository;
            _context = context;
        }
        public void Dispose()
        {
            _vendorRepository.Dispose();
        }

        public async Task<ValidationResult> Handle(VendorAddCommand request, CancellationToken cancellationToken)
        {
            var action = _context.GetUserId();
            var actionName = _context.UserClaims.FullName;
            var actiondDate = DateTime.Now;
            if (!request.IsValidVendor(_vendorRepository)) return request.ValidationResult;
            var Vendor = new Vendor
            {
                Id = request.Id,
                Type = request.Type,
                IsCustomer = request.IsCustomer,
                Code = request.Code,
                Image = request.Image,
                Name = request.Name,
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
                Currency = request.CurrencyCode,
                CurrencyName = request.CurrencyName,
                PaymentTermId = request.PaymentTermId,
                PaymentTermName = request.PaymentTermName,
                CreatedBy = action,
                CreatedDate = actiondDate,
                CreatedByName = actionName
            };
            _vendorRepository.Add(Vendor);

            List<VendorAddress> listAddress = new List<VendorAddress>();
            if (request.ListAddress?.Count > 0)
            {
                foreach (var x in request.ListAddress)
                {
                    listAddress.Add(new VendorAddress()
                    {
                        Id = x.Id,
                        VendorId = x.VendorId,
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
                        Status = x.Status,
                        CreatedBy = action,
                        CreatedDate = actiondDate,
                        CreatedByName = actionName
                    });
                }
                _vendorAddressRepository.Add(listAddress);
            }

            List<VendorContact> listContact = new List<VendorContact>();
            if (request.ListContact?.Count > 0)
            {
                foreach (var x in request.ListContact)
                {
                    listContact.Add(new VendorContact()
                    {
                        Id = x.Id,
                        VendorId = x.VendorId,
                        Gender = x.Gender,
                        Facebook = x.Facebook,
                        Tags = x.Tags,
                        Address = x.Address,
                        Name = x.Name,
                        JobTitle = x.JobTitle,
                        Phone = x.Phone,
                        Email = x.Email,
                        Note = x.Note,
                        Status = x.Status,
                        DisplayOrder = x.DisplayOrder,
                        CreatedBy = action,
                        CreatedDate = actiondDate
                    });
                }
                _vendorContactRepository.Add(listContact);
            }

            List<VendorBank> banks = new List<VendorBank>();
            if (request.ListBank?.Count > 0)
            {
                foreach (var x in request.ListBank)
                {
                    banks.Add(new VendorBank()
                    {
                        Id = x.Id,
                        VendorId = x.VendorId,
                        BankId = x.BankId,
                        BankCode= x.BankCode,
                        BankName= x.BankName,
                        BankShortName= x.BankShortName,
                        BankBranch = x.BankBranch,
                        AccountName = x.AccountName,
                        AccountNumber = x.AccountNumber,
                        IsDefault = x.IsDefault,
                        SortOrder = x.SortOrder,
                        Status = x.Status,
                        CreatedBy = action,
                        CreatedDate = actiondDate,
                        CreatedByName = actionName
                    });
                }
                _vendorBankRepository.Add(banks);
            }

            return await Commit(_vendorRepository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(VendorDeleteCommand request, CancellationToken cancellationToken)
        {
            _vendorRepository.Remove(new Vendor
            {
                Id = request.Id
            });

            return await Commit(_vendorRepository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(VendorEditCommand request, CancellationToken cancellationToken)
        {
            var action = _context.GetUserId();
            var actionName = _context.UserClaims.FullName;
            var actiondDate = DateTime.Now;
            if (!request.IsValidVendor(_vendorRepository)) return request.ValidationResult;
            var _item = await _vendorRepository.GetById(request.Id);
            _item.Type = request.Type;
            _item.IsCustomer = request.IsCustomer;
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
            _item.Currency = request.CurrencyCode;
            _item.CurrencyName = request.CurrencyName;
            _item.UpdatedBy = action;
            _item.UpdatedDate = actiondDate;
            _item.UpdatedByName = actionName;
            _vendorRepository.Update(_item);

            var listAddress = await _vendorAddressRepository.GetByParentId(request.Id);
            var listContact = await _vendorContactRepository.GetByParentId(request.Id);
            var listBank = await _vendorBankRepository.GetByParentId(request.Id);

            if (request.ListDeleteAddress?.Count > 0)
            {
                List<VendorAddress> list = new List<VendorAddress>();
                foreach (var d in request.ListDeleteAddress)
                {
                    var itemDel = listAddress.Where(x => x.Id == d.Id).FirstOrDefault();
                    if (itemDel is not null)
                    {
                        list.Add(itemDel);
                    }
                }
                if (list.Count > 0)
                {
                    _vendorAddressRepository.Remove(list);
                }
            }
            if (request.ListDeleteContactInfo?.Count > 0)
            {
                List<VendorContact> list = new List<VendorContact>();
                foreach (var d in request.ListDeleteContactInfo)
                {
                    var itemDel = listContact.Where(x => x.Id == d.Id).FirstOrDefault();
                    if (itemDel is not null)
                    {
                        list.Add(itemDel);
                    }
                    if (list.Count > 0)
                    {
                        _vendorContactRepository.Remove(list);
                    }
                }
            }
            if (request.ListDeleteBank?.Count > 0)
            {
                List<VendorBank> list = new List<VendorBank>();
                foreach (var d in request.ListDeleteBank)
                {
                    var itemDel = listBank.Where(x => x.Id == d.Id).FirstOrDefault();
                    if (itemDel is not null)
                    {
                        list.Add(itemDel);
                    }
                    if (list.Count > 0)
                    {
                        _vendorBankRepository.Remove(list);
                    }
                }
            }

            if (request.ListAddress?.Count > 0)
            {
                List<VendorAddress> listAdd = new List<VendorAddress>();
                List<VendorAddress> listEdit = new List<VendorAddress>();

                foreach (var x in request.ListAddress)
                {
                    var item = listAddress.Where(d => d.Id == x.Id).FirstOrDefault();
                    if (item is null)
                    {
                        listAdd.Add(new VendorAddress()
                        {
                            Id = x.Id,
                            VendorId = x.VendorId,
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
                            Status = x.Status,
                            CreatedBy = action,
                            CreatedDate = actiondDate,
                            CreatedByName = actionName
                        });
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
                        item.ZipCode = x.ZipCode;
                        item.Note = x.Note;
                        item.DisplayOrder = x.DisplayOrder;
                        item.Status = x.Status;
                        item.UpdatedBy = action;
                        item.UpdatedDate = actiondDate;
                        item.UpdatedByName = actionName;
                        listEdit.Add(item);
                    }
                }
                if (listAdd.Count > 0)
                {
                    _vendorAddressRepository.Add(listAdd);
                }
                if (listEdit.Count > 0)
                {
                    _vendorAddressRepository.Update(listEdit);
                }
            }
            if (request.ListContact?.Count > 0)
            {
                List<VendorContact> listAdd = new List<VendorContact>();
                List<VendorContact> listEdit = new List<VendorContact>();
                foreach (var x in request.ListContact)
                {
                    var item = listContact.Where(d => d.Id == x.Id).FirstOrDefault();
                    if (item is null)
                    {
                        listAdd.Add(new VendorContact()
                        {
                            Id = x.Id,
                            VendorId = x.VendorId,
                            Gender = x.Gender,
                            Facebook = x.Facebook,
                            Tags = x.Tags,
                            Address = x.Address,
                            Name = x.Name,
                            JobTitle = x.JobTitle,
                            Phone = x.Phone,
                            Email = x.Email,
                            Note = x.Note,
                            Status = x.Status,
                            DisplayOrder = x.DisplayOrder,
                            CreatedBy = action,
                            CreatedDate = actiondDate
                        });
                    }
                    else
                    {
                        item.Gender = x.Gender;
                        item.Facebook = x.Facebook;
                        item.Tags = x.Tags;
                        item.Address = x.Address;
                        item.Name = x.Name;
                        item.JobTitle = x.JobTitle;
                        item.Phone = x.Phone;
                        item.Email = x.Email;
                        item.Note = x.Note;
                        item.Status = x.Status;
                        item.DisplayOrder = x.DisplayOrder;
                        item.UpdatedBy = action;
                        item.UpdatedDate = actiondDate;
                        listEdit.Add(item);
                    }
                }
                if (listAdd.Count > 0)
                {
                    _vendorContactRepository.Add(listAdd);
                }
                if (listEdit.Count > 0)
                {
                    _vendorContactRepository.Update(listEdit);
                }
            }
            if (request.ListBank?.Count > 0)
            {
                List<VendorBank> listAdd = new List<VendorBank>();
                List<VendorBank> listEdit = new List<VendorBank>();
                foreach (var x in request.ListBank)
                {
                    var item = listBank.Where(d => d.Id == x.Id).FirstOrDefault();
                    if (item is null)
                    {
                        listAdd.Add(new VendorBank()
                        {
                            Id = x.Id,
                            VendorId = x.VendorId,
                            BankId = x.BankId,
                            BankCode= x.BankCode,
                            BankShortName= x.BankShortName,
                            BankName= x.BankName,
                            BankBranch = x.BankBranch,
                            AccountName = x.AccountName,
                            AccountNumber = x.AccountNumber,
                            IsDefault = x.IsDefault,
                            Status = x.Status,
                            SortOrder = x.SortOrder,
                            CreatedBy = action,
                            CreatedDate = actiondDate,
                            CreatedByName = actionName
                        });
                    }
                    else
                    {
                        item.BankId = x.BankId;
                        item.BankCode = x.BankCode;
                        item.BankName = x.BankName;
                        item.BankShortName = x.BankShortName;
                        item.BankBranch = x.BankBranch;
                        item.AccountName = x.AccountName;
                        item.AccountNumber = x.AccountNumber;
                        item.IsDefault = x.IsDefault;
                        item.Status = x.Status;
                        item.SortOrder = x.SortOrder;
                        item.UpdatedBy = action;
                        item.UpdatedDate = actiondDate;
                        item.UpdatedByName = actionName;
                        listEdit.Add(item);
                    }
                }
                if (listAdd.Count > 0)
                {
                    _vendorBankRepository.Add(listAdd);
                }
                if (listEdit.Count > 0)
                {
                    _vendorBankRepository.Update(listEdit);
                }
            }
            return await Commit(_vendorRepository.UnitOfWork);
        }
        public async Task<ValidationResult> Handle(AddVendorManyCommand cmd, CancellationToken cancellationToken)
        {

            var listAdd = new List<Vendor>();
            foreach (var request in cmd.Vendor)
            {
                var id = Guid.NewGuid();
                listAdd.Add(new Vendor()
                {
                    Id = id,
                    Type = request.Type,
                    IsCustomer = request.IsCustomer,
                    Code = request.Code,
                    Name = request.Name,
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
                    Currency = request.CurrencyCode,
                    CurrencyName = request.CurrencyName,
                    PaymentTermId = request.PaymentTermId,
                    PaymentTermName = request.PaymentTermName,
                    VendorAddresses = cmd.ListAddress.Select(x => new VendorAddress()
                    {
                        Id = Guid.NewGuid(),
                     
                    }).ToList(),
                    VendorContacts = cmd.ListContact.Select(x => new VendorContact()
                    {
                        Id = Guid.NewGuid(),
               
                    }).ToList(),
                    VendorBanks = cmd.ListBank.Select(x => new VendorBank()
                    {
                        Id = Guid.NewGuid(),
                    }).ToList(),
                    CreatedBy = _context.GetUserId(),
                    CreatedByName = _context.UserName,
                    CreatedDate = DateTime.Now
                });
            }
            _vendorRepository.Add(listAdd);
            return await Commit(_vendorRepository.UnitOfWork);
        }
    }
}
