using EA.NetDevPack.Messaging;
using MediatR;
using EA.NetDevPack.Messaging;
using FluentValidation.Results;
using MediatR;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.Application.PO.DTOs;
using EA.NetDevPack.Context;
using EA.NetDevPack.Utilities;
using EA.Infra.PO.Repository;
using System;
using System.Security.AccessControl;

namespace EA.Application.PO.Commands.Handler
{
    internal class RequestInspectionCommandHandler : CommandHandler,
        IRequestHandler<RequestInspectionAddCommand, ValidationResult>,
        IRequestHandler<RequestInspectionDeleteCommand, ValidationResult>,
        IRequestHandler<RequestInspectionEditCommand, ValidationResult>
    {
        private readonly IRequestInspectionRepository _RequestInspectionRepository;
        private readonly IRequestInspectionDetailRepository _RequestInspectionDetailRepository;
        private readonly IContextUser _contextUser;
        public RequestInspectionCommandHandler(
            IRequestInspectionRepository RequestInspectionRepository,
            IContextUser contextUser,
            IRequestInspectionDetailRepository requestInspectionDetailRepository)
        {
            _RequestInspectionRepository = RequestInspectionRepository;
            _contextUser= contextUser;
            _RequestInspectionDetailRepository=requestInspectionDetailRepository;
        }
        public void Dispose()
        {
            _RequestInspectionRepository.Dispose();
        }
        /// <summary>
        /// Thêm mới
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<ValidationResult> Handle(RequestInspectionAddCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidRequestInspection(_RequestInspectionRepository)) return request.ValidationResult;
            var item = ObjectMapper<RequestInspectionAddCommand, RequestInspection>.MapToObject<RequestInspection>(request);
            item.CreatedBy = _contextUser.GetUserId();
            item.CreatedByName = _contextUser.UserClaims.FullName;
            item.CreatedDate = DateTime.Now;
            item.RequestInspectionDetails = ObjectMapper<RequestInspectionDetailDto, RequestInspectionDetail>.MapToList<RequestInspectionDetail>(request.Details);
            _RequestInspectionRepository.Add(item);
            return await Commit(_RequestInspectionRepository.UnitOfWork);
        }
        /// <summary>
        /// Cập nhật
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<ValidationResult> Handle(RequestInspectionEditCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidRequestInspection(_RequestInspectionRepository, request.Id)) return request.ValidationResult;
            var item = await _RequestInspectionRepository.GetById(request.Id);
            var actionBy = _contextUser.GetUserId();
            var actionByName = _contextUser.UserClaims.FullName;
            var actionDate = DateTime.Now;
            if (request.Details?.Count > 0)
            {
                List<Guid> guids = item.RequestInspectionDetails.Select(x => x.Id).ToList();
                List<RequestInspectionDetail> listAdd = ObjectMapper<RequestInspectionDetailDto, RequestInspectionDetail>.MapToList<RequestInspectionDetail>(request.Details.Where(x => !guids.Contains(x.Id)).ToList())
                    .Select(x =>
                    {
                        x.Id = Guid.NewGuid();
                        return x;
                    }).ToList();
                List<RequestInspectionDetail> listUpdate = ObjectMapper<RequestInspectionDetailDto, RequestInspectionDetail>.MapToList<RequestInspectionDetail>(request.Details.Where(x => guids.Contains(x.Id)).ToList())
                    .Select(x =>
                    {
                        var record = item.RequestInspectionDetails?.FirstOrDefault(a => a.Id == x.Id);
                        record.QuantityRequest = x.QuantityRequest;
                        record.Sonumber = x.Sonumber;
                        record.Ponumber = x.Ponumber;
                        record.ExpectedDeliveryDate = x.ExpectedDeliveryDate;
                        record.ObjectId = x.ObjectId;
                        record.ObjectCode = x.ObjectCode;
                        record.ObjectName = x.ObjectName;
                        record.ExportInvoice = x.ExportInvoice;
                        record.InvoiceNumber = x.InvoiceNumber;
                        record.InvoiceDate = x.InvoiceDate;
                        record.WarehouseId = x.WarehouseId;
                        record.WarehouseCode = x.WarehouseCode;
                        record.WarehouseName = x.WarehouseName;
                        record.QuantityRemaining = x.QuantityRemaining;
                        return record;
                    }).ToList();

                if (listUpdate?.Count > 0)
                {
                    _RequestInspectionDetailRepository.Update(listUpdate);
                }

                var listDelete = item.RequestInspectionDetails.Where(x => listUpdate.Count == 0 || !listUpdate.Select(l => l.Id).ToList().Contains(x.Id)).ToList();
                if (listDelete.Count > 0)
                {
                    _RequestInspectionDetailRepository.Remove(listDelete);
                }

                if (listAdd?.Count > 0)
                {
                    _RequestInspectionDetailRepository.Add(listAdd);
                }
            }
            else
            {
                if (item.RequestInspectionDetails.Count() > 0)
                {
                    _RequestInspectionDetailRepository.Remove(item.RequestInspectionDetails.ToList());
                }
            }
            var RequestInspection = new RequestInspection
            {
                Id = request.Id,
                OrganizationId = request.OrganizationId,
                Code = request.Code,
                PurchaseOrderId = request.PurchaseOrderId,
                Type = request.Type,
                RequestEmployeeId = request.RequestEmployeeId,
                RequestEmployeeCode = request.RequestEmployeeCode,
                RequestEmployeeName = request.RequestEmployeeName,
                ObjectId = request.ObjectId,
                ObjectCode = request.ObjectCode,
                ObjectName = request.ObjectName,
                RequestDate = request.RequestDate,
                Status = request.Status,
                DeliveryEmployee = request.DeliveryEmployee,
                InvoiceNumber = request.InvoiceNumber,
                InvoiceDate = request.InvoiceDate,
                WarehouseId = request.WarehouseId,
                WarehouseCode = request.WarehouseCode,
                WarehouseName = request.WarehouseName,
                CurrencyCode = request.CurrencyCode,
                ExchangeRate = request.ExchangeRate,
                Calculation = request.Calculation,
                DeclarationNumber = request.DeclarationNumber,
                Priority = request.Priority,
                ObjectDeclareTax = request.ObjectDeclareTax,
                Note = request.Note,
                CheckAll = request.CheckAll,
                File = request.File,
                CreatedDate = request.CreatedDate,
                UpdatedDate = request.UpdatedDate,
                CreatedBy = request.CreatedBy,
                UpdatedBy = request.UpdatedBy,
                CreatedByName = request.CreatedByName,
                UpdatedByName = request.UpdatedByName
            };

            //add domain event
            //RequestInspection.AddDomainEvent(new UserAddEvent(user.Id, user.LoginId, user.FullName));

            _RequestInspectionRepository.Update(RequestInspection);
            return await Commit(_RequestInspectionRepository.UnitOfWork);
        }
        /// <summary>
        /// Xóa
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<ValidationResult> Handle(RequestInspectionDeleteCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidRequestInspection(_RequestInspectionRepository)) return request.ValidationResult;
            var RequestInspection = new RequestInspection
            {
                Id = request.Id
            };

            //add domain event
            //RequestInspection.AddDomainEvent(new UserAddEvent(user.Id, user.LoginId, user.FullName));

            _RequestInspectionRepository.Remove(RequestInspection);
            return await Commit(_RequestInspectionRepository.UnitOfWork);
        }
    }
}
