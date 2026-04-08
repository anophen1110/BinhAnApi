using EA.NetDevPack.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.Data.SqlClient;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using EA.Domain.PO.Models;
using Newtonsoft.Json;
using EA.Application.PO.Utilities;
using EA.Infra.PO.Repository;
using EA.NetDevPack.Context;

namespace EA.Application.PO.Queries
{
    public class AdvanceReimbursementQueryAll : IQuery<IEnumerable<AdvanceReimbursementDto>>
    {
        public AdvanceReimbursementQueryAll()
        {
        }
    }
    public class AdvanceReimbursementQueryListBox : IQuery<IEnumerable<ComboBoxDto>>
    {
        public AdvanceReimbursementQueryListBox(int? status, string? keyword)
        {
            Status = status;
            Keyword = keyword;
        }
        public int? Status { get; set; }
        public string? Keyword { get; set; }
    }
    public class AdvanceReimbursementQueryById : IQuery<AdvanceReimbursementDto>
    {
        public AdvanceReimbursementQueryById()
        {
        }

        public AdvanceReimbursementQueryById(Guid id)
        {
            Id = id;
        }

        public Guid Id { get; set; }
    }
    public class AdvanceReimbursementQueryHandler :
        IQueryHandler<AdvanceReimbursementQueryAll,IEnumerable<AdvanceReimbursementDto>>,
        IQueryHandler<AdvanceReimbursementQueryListBox, IEnumerable<ComboBoxDto>>,
        IQueryHandler<AdvanceReimbursementQueryById,AdvanceReimbursementDto>
    {
        private readonly IAdvanceReimbursementRepository _AdvanceReimbursementRepository;
        private readonly IHrmRepository _hrmRepository;
        private readonly IContextUser _context;
        private readonly IWorkflowRepository _workflowRepository;
        public AdvanceReimbursementQueryHandler(IAdvanceReimbursementRepository groupCategoryRespository,
             IHrmRepository hrmRepository,
             IContextUser context,
             IWorkflowRepository workflowRepository
            )
        {
            _AdvanceReimbursementRepository = groupCategoryRespository;
            _hrmRepository = hrmRepository;
            _context = context;
            _workflowRepository = workflowRepository;
        }

        public async Task<IEnumerable<AdvanceReimbursementDto>> Handle(AdvanceReimbursementQueryAll request, CancellationToken cancellationToken)
        {
            var AdvanceReimbursement = await _AdvanceReimbursementRepository.GetAll();
            var result = AdvanceReimbursement.Select(x => new AdvanceReimbursementDto()
            {
                Id = x.Id,
                OrganizationId = x.OrganizationId,
                Code = x.Code,
                EmployeeId = x.EmployeeId,
                EmployeeCode = x.EmployeeCode,
                EmployeeName = x.EmployeeName,
                CurrencyCode = x.CurrencyCode,
                ExchangeRate = x.ExchangeRate,
                Calculation = x.Calculation,
                AmountAdvance = x.AmountAdvance,
                Date = x.Date,
                Amount = x.Amount,
                Description = x.Description,
                Note = x.Note,
                Status = x.Status,
                CreatedBy = x.CreatedBy,
                CreatedDate = x.CreatedDate,
                CreatedByName = x.CreatedByName,
                UpdatedBy = x.UpdatedBy,
                UpdatedDate = x.UpdatedDate,
                UpdatedByName = x.UpdatedByName,
                File = x.File,
                Files = JsonConvert.DeserializeObject<List<FileDto>>(string.IsNullOrEmpty(x.File) ? "" : x.File),
                CurrentProcessCode = x.CurrentProcessCode,
                CurrentProcessName = x.CurrentProcessName,
                Approver = x.Approver,
                ApproverId = x.ApproverId,
                WatcherId = x.WatcherId,
                TextField1 = x.TextField1,
                TextField2 = x.TextField2,
                TextField3 = x.TextField3,
                TextField4 = x.TextField4,
                TextField5 = x.TextField5,
                TextField6 = x.TextField6,
                TextField7 = x.TextField7,
                TextField8 = x.TextField8,
                TextField9 = x.TextField9,
                TextField10 = x.TextField10,
                DecimalField1 = x.DecimalField1,
                DecimalField2 = x.DecimalField2,
                DecimalField3 = x.DecimalField3,
                DecimalField4 = x.DecimalField4,
                DecimalField5 = x.DecimalField5,
                IntField1 = x.IntField1,
                IntField2 = x.IntField2,
                IntField3 = x.IntField3,
                BitField1 = x.BitField1,
                BitField2 = x.BitField2,
                BitField3 = x.BitField3
            });
            return result;
        }

        public async Task<IEnumerable<ComboBoxDto>> Handle(AdvanceReimbursementQueryListBox request, CancellationToken cancellationToken)
        {
            var groupCategorys = await _AdvanceReimbursementRepository.GetListListBox(request.Status, request.Keyword);
            var result = groupCategorys.Select(x => new ComboBoxDto()
            {
                Key = x.Code,
                Value = x.Id,
                Label = x.Code
            });
            return result;
        }

        public async Task<AdvanceReimbursementDto> Handle(AdvanceReimbursementQueryById request, CancellationToken cancellationToken)
        {
            var obj = await _AdvanceReimbursementRepository.GetById(request.Id);
            var em = await _hrmRepository.GetEmployeeById((Guid)obj.EmployeeId);
            var result = new AdvanceReimbursementDto()
            {
                Id = obj.Id,
                OrganizationId = obj.OrganizationId,
                Code = obj.Code,
                EmployeeId = obj.EmployeeId,
                EmployeeCode = obj.EmployeeCode,
                EmployeeName = obj.EmployeeName,
                DepartmentName = em?.DepartmentName,
                CurrencyCode = obj.CurrencyCode,
                ExchangeRate = obj.ExchangeRate,
                Calculation = obj.Calculation,
                AmountAdvance = obj.AmountAdvance,
                Date = obj.Date,
                Amount = obj.Amount,
                Description = obj.Description,
                Note = obj.Note,
                Status = obj.Status,
                CreatedBy = obj.CreatedBy,
                CreatedDate = obj.CreatedDate,
                CreatedByName = obj.CreatedByName,
                UpdatedBy = obj.UpdatedBy,
                UpdatedDate = obj.UpdatedDate,
                UpdatedByName = obj.UpdatedByName,
                File = obj.File,
                Files = JsonConvert.DeserializeObject<List<FileDto>>(string.IsNullOrEmpty(obj.File) ? "" : obj.File),
                CurrentProcessCode = obj.CurrentProcessCode,
                CurrentProcessName = obj.CurrentProcessName,
                Approver = obj.Approver,
                ApproverId = obj.ApproverId,
                WatcherId = obj.WatcherId,
                TextField1 = obj.TextField1,
                TextField2 = obj.TextField2,
                TextField3 = obj.TextField3,
                TextField4 = obj.TextField4,
                TextField5 = obj.TextField5,
                TextField6 = obj.TextField6,
                TextField7 = obj.TextField7,
                TextField8 = obj.TextField8,
                TextField9 = obj.TextField9,
                TextField10 = obj.TextField10,
                DecimalField1 = obj.DecimalField1,
                DecimalField2 = obj.DecimalField2,
                DecimalField3 = obj.DecimalField3,
                DecimalField4 = obj.DecimalField4,
                DecimalField5 = obj.DecimalField5,
                IntField1 = obj.IntField1,
                IntField2 = obj.IntField2,
                IntField3 = obj.IntField3,
                BitField1 = obj.BitField1,
                BitField2 = obj.BitField2,
                BitField3 = obj.BitField3,
                Detail = obj.AdvanceReimbursementDetails.Select(x => new AdvanceReimbursementDetailDto()
                {
                    Id = x.Id,
                    AdvanceReimbursementId = x.AdvanceReimbursementId,
                    AdvanceRequestId = x.AdvanceRequestId,
                    AdvanceRequestCode = x.AdvanceRequestCode,
                    VendorId = x.VendorId,
                    VendorCode = x.VendorCode,
                    VendorName = x.VendorName,
                    BankId = x.BankId,
                    BankCode = x.BankCode,
                    BankName = x.BankName,
                    AccountNumber = x.AccountNumber,
                    AccountName = x.AccountName,
                    PaymentMethodId = x.PaymentMethodId,
                    PaymentMethodName = x.PaymentMethodName,
                    PurchaseOrderCode = x.PurchaseOrderCode,
                    InvoiceNumber = x.InvoiceNumber,
                    InvoiceDate = x.InvoiceDate,
                    Description = x.Description,
                    AmountAdvance = x.AmountAdvance,
                    Amount = x.Amount,
                    AmountVariance = x.AmountVariance,
                    Note = x.Note,
                    CreatedBy = x.CreatedBy,
                    CreatedByName = x.CreatedByName,
                    CreatedDate = x.CreatedDate,
                    UpdatedBy = x.UpdatedBy,
                    UpdatedByName = x.UpdatedByName,
                    UpdatedDate = x.UpdatedDate,
                    TextField1 = x.TextField1,
                    TextField2 = x.TextField2,
                    TextField3 = x.TextField3,
                    TextField4 = x.TextField4,
                    TextField5 = x.TextField5,
                    TextField6 = x.TextField6,
                    TextField7 = x.TextField7,
                    TextField8 = x.TextField8,
                    TextField9 = x.TextField9,
                    TextField10 = x.TextField10,
                    DecimalField1 = x.DecimalField1,
                    DecimalField2 = x.DecimalField2,
                    DecimalField3 = x.DecimalField3,
                    DecimalField4 = x.DecimalField4,
                    DecimalField5 = x.DecimalField5,
                    IntField1 = x.IntField1,
                    IntField2 = x.IntField2,
                    IntField3 = x.IntField3,
                    DisplayOrder = x.DisplayOrder
                }).OrderBy(x => x.DisplayOrder).ToList()
            };
            return await WorkflowUtilities.GetAndMapWorkflowProcess(result, _context.UserId, _workflowRepository);
        }
    }
}