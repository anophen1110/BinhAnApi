using Consul;
using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.Context;
using EA.NetDevPack.Messaging;
using FluentValidation.Results;
using MediatR;
using Microsoft.CodeAnalysis;
using System.Linq;

namespace EA.Application.PO.Commands
{
    internal class ImportWarehouseReceiptCommandHandler : CommandHandler,
        IRequestHandler<ImportWarehouseReceiptAddCommand, ValidationResult>,
        IRequestHandler<ImportWarehouseReceiptDeleteCommand, ValidationResult>,
        IRequestHandler<ImportWarehouseReceiptEditCommand, ValidationResult>

    {
        private readonly IImportWarehouseReceiptRepository _repository;
        private readonly IImportWarehouseReceiptProductRepository _importWarehouseReceiptProductRepository;
        private readonly IImportWarehouseRepository _importWarehouseRepository;
        private readonly IImportWarehouseProductRepository _importWarehouseProductRepository;
        private readonly IPurchaseProductRepository _purchaseProductRepository;
        private readonly IPurchaseOrderRepository _purchaseOrderRepository;
        private readonly IContextUser _context;

        public ImportWarehouseReceiptCommandHandler(
            IImportWarehouseReceiptRepository importWarehouseReceiptRepository,
            IImportWarehouseReceiptProductRepository importWarehouseReceiptProductRepository,
            IPurchaseProductRepository purchaseProductRepository,
            IImportWarehouseRepository importWarehouseRepository,
            IImportWarehouseProductRepository importWarehouseProductRepository,
            IPurchaseOrderRepository purchaseOrderRepository,
            IContextUser context
            )
        {
            _repository = importWarehouseReceiptRepository;
            _importWarehouseReceiptProductRepository = importWarehouseReceiptProductRepository;
            _importWarehouseRepository = importWarehouseRepository;
            _importWarehouseProductRepository = importWarehouseProductRepository;
            _purchaseProductRepository = purchaseProductRepository;
            _purchaseOrderRepository = purchaseOrderRepository;
            _context = context;
        }

        public void Dispose()
        {
            _repository.Dispose();
        }

        public async Task<ValidationResult> Handle(ImportWarehouseReceiptAddCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidImportWarehouseReceipt(_repository)) return request.ValidationResult;
            var createName = _context.UserClaims.FullName;
            var createdBy = _context.GetUserId();
            var createdDate = DateTime.Now;
            var item = new ImportWarehouseReceipt
            {
                Id = request.Id,
                ImportWarehouseId = request.ImportWarehouseId,
                Code = request.Code,
                ImportDate = request.ImportDate,
                EmployeeCode = request.EmployeeCode,
                EmployeeName = request.EmployeeName,
                EmployeeId = request.EmployeeId,
                TotalQuantityImport = request.TotalQuantityImport,
                Note = request.Note,
                Status = request.Status,
                CreatedBy = createdBy,
                CreatedDate = createdDate,
                CreatedByName = createName,
            };
            _repository.Add(item);

            if (request.ListDetail?.Count > 0)
            {
                List<ImportWarehouseReceiptProduct> listAdd = new List<ImportWarehouseReceiptProduct>();
                foreach (var x in request.ListDetail)
                {
                    var detail = new ImportWarehouseReceiptProduct()
                    {
                        Id = x.Id,
                        ImportWarehouseReceiptId = x.ImportWarehouseReceiptId,
                        ImportWarehouseProductId = x.ImportWarehouseProductId,
                        DisplayOrder = x.DisplayOrder,
                        QuantityImport = x.QuantityImport,
                        Note = x.Note
                    };
                    listAdd.Add(detail);
                }
                _importWarehouseReceiptProductRepository.Add(listAdd);
                //Cập nhật số lượng đã nhập kho(thực nhập) của chi tiết đề nghị nhập kho
                if (request.ListDetail.All(x => x.ImportWarehouseProductId != null))
                {
                    List<ImportWarehouseProduct> listUpdate = new List<ImportWarehouseProduct>();
                    foreach (var x in request.ListDetail)
                    {
                        var iwp = await _importWarehouseProductRepository.GetById((Guid)x.ImportWarehouseProductId);
                        if (iwp is not null)
                        {
                            if (request.Status == 1)
                            {
                                iwp.QuantityImported = (iwp.QuantityImported ?? 0) + (x.QuantityImport ?? 0);
                            }
                            iwp.QuantityImportRequest = (iwp.QuantityImportRequest ?? 0) + (x.QuantityImport ?? 0);
                            listUpdate.Add(iwp);
                        }
                    }

                    if (request.Status == 1)
                    {
                        //Cập nhập trạng thái nhập kho của đề nghị nhập kho
                        await UpdateReceiptStatus((Guid)request.ImportWarehouseId, listUpdate);
                        //Cập nhập trạng thái nhập kho của đơn mua hàng
                        await UpdateReceiptStatusPO(listUpdate);
                    }

                    _importWarehouseProductRepository.Update(listUpdate);
                }
            }

            return await Commit(_repository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(ImportWarehouseReceiptDeleteCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidImportWarehouseReceipt(_repository)) return request.ValidationResult;
            var ImportWarehouseReceipt = new ImportWarehouseReceipt
            {
                Id = request.Id
            };
            var item = await _repository.GetById(request.Id);
            var details = await _importWarehouseReceiptProductRepository.GetByParentId(request.Id);
            if (details.All(x => x.ImportWarehouseProductId != null))
            {
                List<ImportWarehouseProduct> listUpdate = new List<ImportWarehouseProduct>();
                foreach (var x in details)
                {
                    var iwp = await _importWarehouseProductRepository.GetById((Guid)x.ImportWarehouseProductId);
                    if (iwp is not null)
                    {
                        if (item.Status == 1)
                        {
                            iwp.QuantityImported = (iwp.QuantityImported ?? 0) - (x.QuantityImport ?? 0);
                        }
                        iwp.QuantityImportRequest = (iwp.QuantityImportRequest ?? 0) - (x.QuantityImport ?? 0);
                        listUpdate.Add(iwp);
                    }
                }

                if (item.Status == 1)
                {
                    //Cập nhập trạng thái nhập kho của đề nghị nhập kho
                    await UpdateReceiptStatus((Guid)item.ImportWarehouseId, listUpdate);
                    //Cập nhập trạng thái nhập kho của đơn mua hàng
                    await UpdateReceiptStatusPO(listUpdate);
                }
                _importWarehouseProductRepository.Update(listUpdate);
            }

            _repository.Remove(ImportWarehouseReceipt);

            return await Commit(_repository.UnitOfWork);
        }

        //Cập nhập trạng thái nhập kho của đề nghị nhập kho
        private async Task<bool> UpdateReceiptStatus(Guid importWarehouseId, List<ImportWarehouseProduct> detail)
        {
            try
            {
                if (importWarehouseId != null && detail.Count > 0)
                {
                    var totalQuantityImported = detail.Sum(x => x.QuantityImported ?? 0);
                    var totalQuantityRequest = detail.Sum(x => x.QuantityRequest ?? 0);

                    var data = await _importWarehouseRepository.GetById(importWarehouseId);
                    if (data is not null)
                    {
                        if (totalQuantityImported == 0)
                        {
                            data.ReceiptStatus = 0;
                        }
                        else if (totalQuantityImported < totalQuantityRequest)
                        {
                            data.ReceiptStatus = 1;
                        }
                        else if (totalQuantityImported == totalQuantityRequest)
                        {
                            data.ReceiptStatus = 2;
                        }
                        _importWarehouseRepository.Update(data);
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }

            return true;
        }

        //Cập nhập trạng thái nhập kho của đơn mua hàng
        private async Task<bool> UpdateReceiptStatusPO(List<ImportWarehouseProduct> detail)
        {
            try
            {
                if (detail.Count > 0)
                {
                    var order = await _purchaseOrderRepository.GetById(detail.Select(x => x.PurchaseOrderId ?? Guid.Empty).First());
                    if (order is not null)
                    {
                        var purchaseProducts = await _purchaseProductRepository.GetByParentId(order.Id);
                        var iwp = await _importWarehouseProductRepository.GetByParentId((Guid)order.Id);
                        //Số lượng đã nhập của đơn ở phiếu nhập kho khác
                        var otherQuantityImported = iwp.Where(x => !detail.Select(x => x.Id).Contains(x.Id)).Sum(x => x.QuantityImported ?? 0);
                        var quantityImported = detail.Where(x => x.PurchaseOrderId == order.Id).Sum(x => x.QuantityImported ?? 0);
                        var totalQuantityImported = quantityImported + otherQuantityImported;
                        var totalQuantity = purchaseProducts.Sum(x => x.Quantity ?? 0);
                        if (totalQuantityImported == 0)
                        {
                            order.ReceiptStatus = 0;
                        }
                        else if (totalQuantityImported < totalQuantity)
                        {
                            order.ReceiptStatus = 1;
                        }
                        else if (totalQuantityImported == totalQuantity)
                        {
                            order.ReceiptStatus = 2;
                        }
                        _purchaseOrderRepository.Update(order);
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }

            return true;
        }

        ////Cập nhật số lượng đã nhập kho(trạng thái là đã xác nhận) của chi tiết đề nghị nhập kho
        //private async Task<bool> UpdateQuantityImported(string action, int status, List<ImportWarehouseReceiptProduct> details)
        //{
        //    try
        //    {
        //        if (details.All(x => x.ImportWarehouseProductId != null) && !string.IsNullOrEmpty(action))
        //        {
        //            List<ImportWarehouseProduct> listUpdate = new List<ImportWarehouseProduct>();
        //            foreach (var x in details)
        //            {
        //                var iwp = await _importWarehouseProductRepository.GetById((Guid)x.ImportWarehouseProductId);
        //                if (iwp is not null)
        //                {
        //                    if (action.Equals("Delete"))
        //                    {
        //                        iwp.QuantityImported = (iwp.QuantityImported ?? 0) - (x.QuantityImport ?? 0);
        //                    }
        //                    else if (action.Equals("Add"))
        //                    {
        //                        iwp.QuantityImported = (iwp.QuantityImported ?? 0) + (x.QuantityImport ?? 0);
        //                    }
        //                    else if (action.Equals("Edit"))
        //                    {
        //                        var importWarehouseReceiptProduct = await _importWarehouseReceiptProductRepository.GetByParentId(details.Select(x => x.ImportWarehouseReceiptId ?? Guid.Empty).First());
        //                        double oldQuantityImport = (double)importWarehouseReceiptProduct.Where(a => a.Id == x.Id).Select(a => a.QuantityImport ?? 0).FirstOrDefault();
        //                        iwp.QuantityImported = (iwp.QuantityImported ?? 0) - (status == 1 ? oldQuantityImport : 0) + (x.QuantityImport ?? 0);
        //                        listUpdate.Add(iwp);
        //                    }
        //                    listUpdate.Add(iwp);
        //                }
        //            }

        //            _importWarehouseProductRepository.Update(listUpdate);
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        return false;
        //    }

        //    return true;
        //}
        public async Task<ValidationResult> Handle(ImportWarehouseReceiptEditCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidImportWarehouseReceipt(_repository)) return request.ValidationResult;
            var updateName = _context.UserClaims.FullName;
            var updatedBy = _context.GetUserId();
            var updatedDate = DateTime.Now;
            var item = await _repository.GetById(request.Id);
            var importWarehouseReceiptProduct = await _importWarehouseReceiptProductRepository.GetByParentId(request.Id);

            item.ImportDate = request.ImportDate;
            item.EmployeeId = request.EmployeeId;
            item.EmployeeCode = request.EmployeeCode;
            item.EmployeeName = request.EmployeeName;
            item.TotalQuantityImport = request.TotalQuantityImport;
            item.Note = request.Note;
            item.UpdatedByName = updateName;
            item.UpdatedBy = updatedBy;
            item.UpdatedDate = updatedDate;

            List<ImportWarehouseProduct> listUpdateIWP = new List<ImportWarehouseProduct>();

            if (request.ListDeleteDetail?.Count > 0)
            {
                List<ImportWarehouseReceiptProduct> listDelete = new List<ImportWarehouseReceiptProduct>();
                foreach (var d in request.ListDeleteDetail)
                {
                    var itemDel = await _importWarehouseReceiptProductRepository.GetById(d.Id);
                    if (itemDel is not null)
                    {
                        listDelete.Add(itemDel);
                        var iwp = await _importWarehouseProductRepository.GetById((Guid)itemDel.ImportWarehouseProductId);
                        if (iwp is not null)
                        {
                            if (item.Status == 1)
                            {
                                iwp.QuantityImported = (iwp.QuantityImported ?? 0) - (itemDel.QuantityImport ?? 0);
                            }
                            iwp.QuantityImportRequest = (iwp.QuantityImportRequest ?? 0) - (itemDel.QuantityImport ?? 0);
                            listUpdateIWP.Add(iwp);
                        }
                    }
                }
                _importWarehouseReceiptProductRepository.Remove(listDelete);
            }

            if (request.ListDetail?.Count > 0)
            {
                List<ImportWarehouseReceiptProduct> listAdd = new List<ImportWarehouseReceiptProduct>();
                List<ImportWarehouseReceiptProduct> listUpdate = new List<ImportWarehouseReceiptProduct>();
                foreach (var x in request.ListDetail)
                {
                    var detail = await _importWarehouseReceiptProductRepository.GetById(x.Id);
                    if (detail is not null)
                    {
                        detail.DisplayOrder = x.DisplayOrder;
                        detail.QuantityImport = x.QuantityImport;
                        detail.Note = x.Note;
                        listUpdate.Add(detail);
                        var iwp = await _importWarehouseProductRepository.GetById((Guid)detail.ImportWarehouseProductId);
                        if (iwp is not null)
                        {
                            decimal oldQuantityImport = importWarehouseReceiptProduct.Where(a => a.Id == x.Id).Select(a => a.QuantityImport ?? 0).FirstOrDefault();
                            if (request.Status == 1)
                            {
                                iwp.QuantityImported = (iwp.QuantityImported ?? 0) - (item.Status == 1 ? oldQuantityImport : 0) + x.QuantityImport;
                            }
                            iwp.QuantityImportRequest = (iwp.QuantityImportRequest ?? 0) - oldQuantityImport + (x.QuantityImport ?? 0);
                            if (request.Status == 0 && request.Status != item.Status)
                            {
                                if (iwp is not null)
                                {
                                    iwp.QuantityImported = (iwp.QuantityImported ?? 0) - oldQuantityImport;
                                }
                            }
                            listUpdateIWP.Add(iwp);
                        }
                    }
                    else
                    {
                        listAdd.Add(new ImportWarehouseReceiptProduct()
                        {
                            Id = x.Id,
                            ImportWarehouseReceiptId = x.ImportWarehouseReceiptId,
                            ImportWarehouseProductId = x.ImportWarehouseProductId,
                            DisplayOrder = x.DisplayOrder,
                            QuantityImport = x.QuantityImport,
                            Note = x.Note
                        });
                        if (x.ImportWarehouseProductId != null)
                        {
                            var iwp = await _importWarehouseProductRepository.GetById((Guid)x.ImportWarehouseProductId);
                            if (iwp is not null)
                            {
                                if (request.Status == 1)
                                {
                                    iwp.QuantityImported = (iwp.QuantityImported ?? 0) + (x.QuantityImport ?? 0);
                                }
                                iwp.QuantityImportRequest = (iwp.QuantityImportRequest ?? 0) + (x.QuantityImport ?? 0);
                                listUpdateIWP.Add(iwp);
                            }
                        }

                    }
                }

                //if (request.Status == 1)
                //{
                //    foreach (var x in listAdd)
                //    {
                //        var iwp = await _importWarehouseProductRepository.GetById((Guid)x.ImportWarehouseProductId);
                //        if (iwp is not null)
                //        {
                //            iwp.QuantityImported += x.QuantityImport ?? 0;
                //            listUpdateIWP.Add(iwp);
                //        }
                //    }
                //    foreach (var x in listUpdate)
                //    {
                //        var iwp = await _importWarehouseProductRepository.GetById((Guid)x.ImportWarehouseProductId);
                //        if (iwp is not null)
                //        {
                //            double oldQuantityImport = (double)importWarehouseReceiptProduct.Where(a => a.Id == x.Id).Select(a => a.QuantityImport ?? 0).FirstOrDefault();
                //            iwp.QuantityImported = (iwp.QuantityImported ?? 0) - (item.Status == 1 ? oldQuantityImport : 0) + x.QuantityImport;
                //            listUpdateIWP.Add(iwp);
                //        }
                //    }
                //}

                //Cập nhập trạng thái nhập kho của đề nghị nhập kho
                await UpdateReceiptStatus((Guid)request.ImportWarehouseId, listUpdateIWP);
                //Cập nhập trạng thái nhập kho của đơn mua hàng
                await UpdateReceiptStatusPO(listUpdateIWP);

                _importWarehouseProductRepository.Update(listUpdateIWP);

                item.Status = request.Status;
                _repository.Update(item);

                if (listAdd.Count > 0)
                {
                    _importWarehouseReceiptProductRepository.Add(listAdd);
                }
                if (listUpdate.Count > 0)
                {
                    _importWarehouseReceiptProductRepository.Update(listUpdate);
                }
            }

            return await Commit(_repository.UnitOfWork);
        }
    }
}

