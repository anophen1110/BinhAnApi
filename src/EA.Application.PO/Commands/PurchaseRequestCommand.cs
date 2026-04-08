using EA.Application.PO.Commands.Validations;
using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.NetDevPack.Messaging;

namespace EA.Application.PO.Commands
{
    public class DynamicObjectCommand: Command {
        public string? DataOption1 { get; set; }
        public string? DataOption2 { get; set; }
        public string? DataOption3 { get; set; }
        public string? DataOption4 { get; set; }
        public string? DataOption5 { get; set; }
        public string? DataOption6 { get; set; }
        public string? DataOption7 { get; set; }
        public string? DataOption8 { get; set; }
        public string? DataOption9 { get; set; }
        public string? DataOption10 { get; set; }
        public string? DataOption11 { get; set; }
        public string? DataOption12 { get; set; }
        public string? DataOption13 { get; set; }
        public string? DataOption14 { get; set; }
        public string? DataOption15 { get; set; }
        public string? DataOption16 { get; set; }
        public string? DataOption17 { get; set; }
        public string? DataOption18 { get; set; }
        public string? DataOption19 { get; set; }
        public string? DataOption20 { get; set; }
        public string? DataOption21 { get; set; }
        public string? DataOption22 { get; set; }
        public string? DataOption23 { get; set; }
        public string? DataOption24 { get; set; }
        public string? DataOption25 { get; set; }
        public string? DataOption26 { get; set; }
        public string? DataOption27 { get; set; }
        public string? DataOption28 { get; set; }
        public string? DataOption29 { get; set; }
        public string? DataOption30 { get; set; }
        public string? DataOption31 { get; set; }
        public string? DataOption32 { get; set; }
        public string? DataOption33 { get; set; }
        public string? DataOption34 { get; set; }
        public string? DataOption35 { get; set; }
        public string? DataOption36 { get; set; }
        public string? DataOption37 { get; set; }
        public string? DataOption38 { get; set; }
        public string? DataOption39 { get; set; }
        public string? DataOption40 { get; set; }
        public string? DataOption41 { get; set; }
        public string? DataOption42 { get; set; }
        public string? DataOption43 { get; set; }
        public string? DataOption44 { get; set; }
        public string? DataOption45 { get; set; }
        public string? DataOption46 { get; set; }
        public string? DataOption47 { get; set; }
        public string? DataOption48 { get; set; }
        public string? DataOption49 { get; set; }
        public string? DataOption50 { get; set; }
        public string? DataOption51 { get; set; }
        public string? DataOption52 { get; set; }
        public string? DataOption53 { get; set; }
        public string? DataOption54 { get; set; }
        public string? DataOption55 { get; set; }
        public string? DataOption56 { get; set; }
        public string? DataOption57 { get; set; }
        public string? DataOption58 { get; set; }
        public string? DataOption59 { get; set; }
        public string? DataOption60 { get; set; }
        public string? DataOption61 { get; set; }
        public string? DataOption62 { get; set; }
        public string? DataOption63 { get; set; }
        public string? DataOption64 { get; set; }
        public string? DataOption65 { get; set; }
        public string? DataOption66 { get; set; }
        public string? DataOption67 { get; set; }
        public string? DataOption68 { get; set; }
        public string? DataOption69 { get; set; }
        public string? DataOption70 { get; set; }
        public string? DataOption71 { get; set; }
        public string? DataOption72 { get; set; }
        public string? DataOption73 { get; set; }
        public string? DataOption74 { get; set; }
        public string? DataOption75 { get; set; }
        public string? DataOption76 { get; set; }
        public string? DataOption77 { get; set; }
        public string? DataOption78 { get; set; }
        public string? DataOption79 { get; set; }
        public string? DataOption80 { get; set; }
        public string? DataOption81 { get; set; }
        public string? DataOption82 { get; set; }
        public string? DataOption83 { get; set; }
        public string? DataOption84 { get; set; }
        public string? DataOption85 { get; set; }
        public string? DataOption86 { get; set; }
        public string? DataOption87 { get; set; }
        public string? DataOption88 { get; set; }
        public string? DataOption89 { get; set; }
        public string? DataOption90 { get; set; }
        public string? DataOption91 { get; set; }
        public string? DataOption92 { get; set; }
        public string? DataOption93 { get; set; }
        public string? DataOption94 { get; set; }
        public string? DataOption95 { get; set; }
        public string? DataOption96 { get; set; }
        public string? DataOption97 { get; set; }
        public string? DataOption98 { get; set; }
        public string? DataOption99 { get; set; }
        public string? DataOption100 { get; set; }
    }
    public class PurchaseRequestCommand : DynamicObjectCommand
    {
        public Guid Id { get; set; }
        public Guid OrganizationId { get; set; }
        public string Code { get; set; } = null!;
        public string? SourceType { get; set; }
        public Guid? RequestBy { get; set; }
        public string? RequestByName { get; set; }
        public string? RequestByEmail { get; set; }
        public string? RequestByPhone { get; set; }
        public Guid? EmployeeId { get; set; }
        public string? EmployeeCode { get; set; }
        public string? EmployeeName { get; set; }
        public DateTime? RequestDate { get; set; }
        public string? CurrencyCode { get; set; }
        public string? CurrencyName { get; set; }
        public decimal? ExchangeRate { get; set; }
        public string? Calculation { get; set; }
        public string? Proposal { get; set; }
        public string? Note { get; set; }
        public string? Project { get; set; }
        public bool? DepartmentPurchaseConfirm { get; set; }
        public Guid? PurchaseTypeId { get; set; }
        public string? PurchaseType { get; set; }
        public Guid? PurchaseContentId { get; set; }
        public string? PurchaseContent { get; set; }
        public string? ObjectDeclareTax { get; set; }
        public Guid? DepartmentUseId { get; set; }
        public string? DepartmentUseCode { get; set; }
        public string? DepartmentUseName { get; set; }
        public Guid? DepartmentId { get; set; }
        public string? DepartmentCode { get; set; }
        public string? DepartmentName { get; set; }
        public int? SoStatus { get; set; }
        public string? Socode { get; set; }
        public int? StatusPurchase { get; set; }
        public decimal? QuantityPurchase { get; set; }
        public decimal? QuantityPurchased { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? QuantityApproved { get; set; }
        public int? Status { get; set; }
        public bool? IsTransferProcess { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? CreatedByName { get; set; }
        public string? UpdatedByName { get; set; }
        public string? ModuleCode { get; set; }
        public string? File { get; set; }
        public string? DateCancel { get; set; }
        public Guid? UserIdCancel { get; set; }
        public string? UserNameCancel { get; set; }
        public Guid? DepartmentIdCancel { get; set; }
        public string? DepartmentNameCancel { get; set; }
        public int? StatusCancel { get; set; }
        public int? IsStatusCancel { get; set; }
        public string? Reason { get; set; }
        public string? ContentCancel { get; set; }
        public string? CommentCancel { get; set; }
        public Boolean? IsUploadFile { get; set; }
        public int? TypeWorkflow { get; set; }
        public bool? HasWorkflow { get; set; }
        public List<PurchaseRequestDetailDto>? ListPurchaseRequestDetail { get; set; }
    }

    public class PurchaseRequestUploadFileCommand : PurchaseRequestCommand
    {
        public PurchaseRequestUploadFileCommand (
         Guid id,
         string? file
        )
        {
            Id = id;
            File = file;
        }
        public bool IsValidPurchaseRequest ( IPurchaseRequestRepository _context )
        {
            ValidationResult = new PurchaseRequestUploadFileCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }


    public class PurchaseRequestAddCommand : PurchaseRequestCommand
    {
        public PurchaseRequestAddCommand (
            Guid id,
            string code,
            Guid organizationId,
            string? sourceType,
            Guid? requestBy,
            string? requestByName,
            string? requestByEmail,
            Guid? employeeId,
            string? employeeCode,
            string? employeeName,
            DateTime? requestDate,
            string? currencyCode,
            string? currencyName,
            decimal? exchangeRate,
            string? calculation,
            string? proposal,
            string? note,
            Guid? purchaseTypeId,
            string? purchaseType,
            Guid? purchaseContentId,
            string? purchaseContent,
            string? objectDeclareTax,
            Guid? departmentUseId,
            string? departmentUseCode,
            string? departmentUseName,
            Guid? departmentId,
            string? departmentCode,
            string? departmentName,
            int? soStatus,
            string? socode,
            int? status,
            decimal? quantityRequest,
            decimal? quantityApproved,
            Guid? createdBy,
            DateTime? createdDate,
            string? createdByName,
            string? file,
            int? typeWorkflow,
            bool? isTransferProcess,
            bool? hasWorkflow,
            string? requestByPhone,
            string? project,
            bool? departmentPurchaseConfirm,
            List<PurchaseRequestDetailDto>? listPurchaseRequestDetail,
            string? dataOption1,
            string? dataOption2,
            string? dataOption3,
            string? dataOption4,
            string? dataOption5,
            string? dataOption6,
            string? dataOption7,
            string? dataOption8,
            string? dataOption9,
            string? dataOption10,
            string? dataOption11,
            string? dataOption12,
            string? dataOption13,
            string? dataOption14,
            string? dataOption15,
            string? dataOption16,
            string? dataOption17,
            string? dataOption18,
            string? dataOption19,
            string? dataOption20,
            string? dataOption21,
            string? dataOption22,
            string? dataOption23,
            string? dataOption24,
            string? dataOption25,
            string? dataOption26,
            string? dataOption27,
            string? dataOption28,
            string? dataOption29,
            string? dataOption30,
            string? dataOption31,
            string? dataOption32,
            string? dataOption33,
            string? dataOption34,
            string? dataOption35,
            string? dataOption36,
            string? dataOption37,
            string? dataOption38,
            string? dataOption39,
            string? dataOption40,
            string? dataOption41,
            string? dataOption42,
            string? dataOption43,
            string? dataOption44,
            string? dataOption45,
            string? dataOption46,
            string? dataOption47,
            string? dataOption48,
            string? dataOption49,
            string? dataOption50,
            string? dataOption51,
            string? dataOption52,
            string? dataOption53,
            string? dataOption54,
            string? dataOption55,
            string? dataOption56,
            string? dataOption57,
            string? dataOption58,
            string? dataOption59,
            string? dataOption60,
            string? dataOption61,
            string? dataOption62,
            string? dataOption63,
            string? dataOption64,
            string? dataOption65,
            string? dataOption66,
            string? dataOption67,
            string? dataOption68,
            string? dataOption69,
            string? dataOption70,
            string? dataOption71,
            string? dataOption72,
            string? dataOption73,
            string? dataOption74,
            string? dataOption75,
            string? dataOption76,
            string? dataOption77,
            string? dataOption78,
            string? dataOption79,
            string? dataOption80,
            string? dataOption81,
            string? dataOption82,
            string? dataOption83,
            string? dataOption84,
            string? dataOption85,
            string? dataOption86,
            string? dataOption87,
            string? dataOption88,
            string? dataOption89,
            string? dataOption90,
            string? dataOption91,
            string? dataOption92,
            string? dataOption93,
            string? dataOption94,
            string? dataOption95,
            string? dataOption96,
            string? dataOption97,
            string? dataOption98,
            string? dataOption99,
            string? dataOption100)
        {
            Id = id;
            OrganizationId = organizationId;
            Code = code;
            SourceType = sourceType;
            RequestBy = requestBy;
            RequestByName = requestByName;
            RequestByEmail = requestByEmail;
            EmployeeId = employeeId;
            EmployeeCode = employeeCode;
            EmployeeName = employeeName;
            RequestDate = requestDate;
            CurrencyCode = currencyCode;
            CurrencyName = currencyName;
            ExchangeRate = exchangeRate;
            Calculation = calculation;
            Proposal = proposal;
            Note = note;
            PurchaseTypeId = purchaseTypeId;
            PurchaseType = purchaseType;
            PurchaseContentId= purchaseContentId;
            PurchaseContent = purchaseContent;
            ObjectDeclareTax = objectDeclareTax;
            DepartmentUseName = departmentUseName;
            DepartmentUseId= departmentUseId;
            DepartmentUseCode= departmentUseCode;
            DepartmentName = departmentName;
            DepartmentId= departmentId;
            DepartmentCode= departmentCode;
            SoStatus = soStatus;
            Socode = socode;
            Status = status;
            File = file;
            Quantity = quantityRequest;
            QuantityApproved = quantityApproved;
            CreatedBy = createdBy;
            CreatedDate = createdDate;
            CreatedByName = createdByName;
            TypeWorkflow= typeWorkflow;
            ListPurchaseRequestDetail = listPurchaseRequestDetail;
            IsTransferProcess= isTransferProcess;
            HasWorkflow= hasWorkflow;
            RequestByPhone = requestByPhone;
            Project = project;
            DepartmentPurchaseConfirm = departmentPurchaseConfirm;
            DataOption1 = dataOption1;
            DataOption2 = dataOption2;
            DataOption3 = dataOption3;
            DataOption4 = dataOption4;
            DataOption5 = dataOption5;
            DataOption6 = dataOption6;
            DataOption7 = dataOption7;
            DataOption8 = dataOption8;
            DataOption9 = dataOption9;
            DataOption10 = dataOption10;
            DataOption11 = dataOption11;
            DataOption12 = dataOption12;
            DataOption13 = dataOption13;
            DataOption14 = dataOption14;
            DataOption15 = dataOption15;
            DataOption16 = dataOption16;
            DataOption17 = dataOption17;
            DataOption18 = dataOption18;
            DataOption19 = dataOption19;
            DataOption20 = dataOption20;
            DataOption21 = dataOption21;
            DataOption22 = dataOption22;
            DataOption23 = dataOption23;
            DataOption24 = dataOption24;
            DataOption25 = dataOption25;
            DataOption26 = dataOption26;
            DataOption27 = dataOption27;
            DataOption28 = dataOption28;
            DataOption29 = dataOption29;
            DataOption30 = dataOption30;
            DataOption31 = dataOption31;
            DataOption32 = dataOption32;
            DataOption33 = dataOption33;
            DataOption34 = dataOption34;
            DataOption35 = dataOption35;
            DataOption36 = dataOption36;
            DataOption37 = dataOption37;
            DataOption38 = dataOption38;
            DataOption39 = dataOption39;
            DataOption40 = dataOption40;
            DataOption41 = dataOption41;
            DataOption42 = dataOption42;
            DataOption43 = dataOption43;
            DataOption44 = dataOption44;
            DataOption45 = dataOption45;
            DataOption46 = dataOption46;
            DataOption47 = dataOption47;
            DataOption48 = dataOption48;
            DataOption49 = dataOption49;
            DataOption50 = dataOption50;
            DataOption51 = dataOption51;
            DataOption52 = dataOption52;
            DataOption53 = dataOption53;
            DataOption54 = dataOption54;
            DataOption55 = dataOption55;
            DataOption56 = dataOption56;
            DataOption57 = dataOption57;
            DataOption58 = dataOption58;
            DataOption59 = dataOption59;
            DataOption60 = dataOption60;
            DataOption61 = dataOption61;
            DataOption62 = dataOption62;
            DataOption63 = dataOption63;
            DataOption64 = dataOption64;
            DataOption65 = dataOption65;
            DataOption66 = dataOption66;
            DataOption67 = dataOption67;
            DataOption68 = dataOption68;
            DataOption69 = dataOption69;
            DataOption70 = dataOption70;
            DataOption71 = dataOption71;
            DataOption72 = dataOption72;
            DataOption73 = dataOption73;
            DataOption74 = dataOption74;
            DataOption75 = dataOption75;
            DataOption76 = dataOption76;
            DataOption77 = dataOption77;
            DataOption78 = dataOption78;
            DataOption79 = dataOption79;
            DataOption80 = dataOption80;
            DataOption81 = dataOption81;
            DataOption82 = dataOption82;
            DataOption83 = dataOption83;
            DataOption84 = dataOption84;
            DataOption85 = dataOption85;
            DataOption86 = dataOption86;
            DataOption87 = dataOption87;
            DataOption88 = dataOption88;
            DataOption89 = dataOption89;
            DataOption90 = dataOption90;
            DataOption91 = dataOption91;
            DataOption92 = dataOption92;
            DataOption93 = dataOption93;
            DataOption94 = dataOption94;
            DataOption95 = dataOption95;
            DataOption96 = dataOption96;
            DataOption97 = dataOption97;
            DataOption98 = dataOption98;
            DataOption99 = dataOption99;
            DataOption100 = dataOption100;
        }
        public bool IsValidPurchaseRequest ( IPurchaseRequestRepository _context )
        {
            ValidationResult = new PurchaseRequestAddCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class PurchaseRequestDuplicateCommand : PurchaseRequestCommand
    {
        public Guid PurchaseRequestId { get; set; }
        public PurchaseRequestDuplicateCommand (
            Guid id,
            Guid purchaseRequestId,
            string code )
        {
            Id = id;
            Code = code;
            PurchaseRequestId = purchaseRequestId;
        }
        public bool IsValidPurchaseRequest ( IPurchaseRequestRepository _context )
        {
            ValidationResult = new PurchaseRequestDuplicateCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class PurchaseRequestEditCommand : PurchaseRequestCommand
    {
        public PurchaseRequestEditCommand (
            Guid id,
            string code,
            Guid organizationId,
            string? sourceType,
            Guid? requestBy,
            string? requestByName,
            string? requestByEmail,
            Guid? employeeId,
            string? employeeCode,
            string? employeeName,
            DateTime? requestDate,
            string? currencyCode,
            string? currencyName,
            decimal? exchangeRate,
            string? calculation,
            string? proposal,
            string? note,
            Guid? purchaseTypeId,
            string? purchaseType,
            Guid? purchaseContentId,
            string? purchaseContent,
            string? objectDeclareTax,
            Guid? departmentUseId,
            string? departmentUseCode,
            string? departmentUseName,
            Guid? departmentId,
            string? departmentCode,
            string? departmentName,
            string? socode,
            int? status,
            decimal? quantityRequest,
            decimal? quantityApproved,
             Guid? createdBy,
            DateTime? createdDate,
            Guid? updatedBy,
            DateTime? updatedDate,
            string? updatedByName,
            string? file,
            int? typeWorkflow,
            bool? isTransferProcess,
            bool? hasWorkflow,
            string? requestByPhone,
            string? project,
            bool? departmentPurchaseConfirm,
            List<PurchaseRequestDetailDto>? listPurchaseRequestDetail,
            string? dataOption1,
            string? dataOption2,
            string? dataOption3,
            string? dataOption4,
            string? dataOption5,
            string? dataOption6,
            string? dataOption7,
            string? dataOption8,
            string? dataOption9,
            string? dataOption10,
            string? dataOption11,
            string? dataOption12,
            string? dataOption13,
            string? dataOption14,
            string? dataOption15,
            string? dataOption16,
            string? dataOption17,
            string? dataOption18,
            string? dataOption19,
            string? dataOption20,
            string? dataOption21,
            string? dataOption22,
            string? dataOption23,
            string? dataOption24,
            string? dataOption25,
            string? dataOption26,
            string? dataOption27,
            string? dataOption28,
            string? dataOption29,
            string? dataOption30,
            string? dataOption31,
            string? dataOption32,
            string? dataOption33,
            string? dataOption34,
            string? dataOption35,
            string? dataOption36,
            string? dataOption37,
            string? dataOption38,
            string? dataOption39,
            string? dataOption40,
            string? dataOption41,
            string? dataOption42,
            string? dataOption43,
            string? dataOption44,
            string? dataOption45,
            string? dataOption46,
            string? dataOption47,
            string? dataOption48,
            string? dataOption49,
            string? dataOption50,
            string? dataOption51,
            string? dataOption52,
            string? dataOption53,
            string? dataOption54,
            string? dataOption55,
            string? dataOption56,
            string? dataOption57,
            string? dataOption58,
            string? dataOption59,
            string? dataOption60,
            string? dataOption61,
            string? dataOption62,
            string? dataOption63,
            string? dataOption64,
            string? dataOption65,
            string? dataOption66,
            string? dataOption67,
            string? dataOption68,
            string? dataOption69,
            string? dataOption70,
            string? dataOption71,
            string? dataOption72,
            string? dataOption73,
            string? dataOption74,
            string? dataOption75,
            string? dataOption76,
            string? dataOption77,
            string? dataOption78,
            string? dataOption79,
            string? dataOption80,
            string? dataOption81,
            string? dataOption82,
            string? dataOption83,
            string? dataOption84,
            string? dataOption85,
            string? dataOption86,
            string? dataOption87,
            string? dataOption88,
            string? dataOption89,
            string? dataOption90,
            string? dataOption91,
            string? dataOption92,
            string? dataOption93,
            string? dataOption94,
            string? dataOption95,
            string? dataOption96,
            string? dataOption97,
            string? dataOption98,
            string? dataOption99,
            string? dataOption100
         )
        {
            Id = id;
            Code = code;
            OrganizationId = organizationId;
            SourceType = sourceType;
            RequestBy = requestBy;
            RequestByName = requestByName;
            RequestByEmail = requestByEmail;
            EmployeeId = employeeId;
            EmployeeCode = employeeCode;
            EmployeeName = employeeName;
            RequestDate = requestDate;
            CurrencyCode = currencyCode;
            CurrencyName = currencyName;
            ExchangeRate = exchangeRate;
            Calculation = calculation;
            Proposal = proposal;
            Note = note;
            PurchaseTypeId = purchaseTypeId;
            PurchaseType = purchaseType;
            PurchaseContentId= purchaseContentId;
            PurchaseContent = purchaseContent;
            ObjectDeclareTax = objectDeclareTax;
            DepartmentUseName = departmentUseName;
            DepartmentUseId= departmentUseId;
            DepartmentUseCode= departmentUseCode;
            DepartmentName = departmentName;
            DepartmentId= departmentId;
            DepartmentCode= departmentCode;
            Socode = socode;
            Status = status;
            File = file;
            Quantity = quantityRequest;
            QuantityApproved = quantityApproved;
            CreatedBy = createdBy;
            CreatedDate = createdDate;
            UpdatedBy = updatedBy;
            UpdatedDate = updatedDate;
            UpdatedByName = updatedByName;
            TypeWorkflow= typeWorkflow;
            ListPurchaseRequestDetail = listPurchaseRequestDetail;
            IsTransferProcess = isTransferProcess;
            HasWorkflow= hasWorkflow;
            RequestByPhone = requestByPhone;
            Project = project;
            DepartmentPurchaseConfirm = departmentPurchaseConfirm;
            DataOption1 = dataOption1;
            DataOption2 = dataOption2;
            DataOption3 = dataOption3;
            DataOption4 = dataOption4;
            DataOption5 = dataOption5;
            DataOption6 = dataOption6;
            DataOption7 = dataOption7;
            DataOption8 = dataOption8;
            DataOption9 = dataOption9;
            DataOption10 = dataOption10;
            DataOption11 = dataOption11;
            DataOption12 = dataOption12;
            DataOption13 = dataOption13;
            DataOption14 = dataOption14;
            DataOption15 = dataOption15;
            DataOption16 = dataOption16;
            DataOption17 = dataOption17;
            DataOption18 = dataOption18;
            DataOption19 = dataOption19;
            DataOption20 = dataOption20;
            DataOption21 = dataOption21;
            DataOption22 = dataOption22;
            DataOption23 = dataOption23;
            DataOption24 = dataOption24;
            DataOption25 = dataOption25;
            DataOption26 = dataOption26;
            DataOption27 = dataOption27;
            DataOption28 = dataOption28;
            DataOption29 = dataOption29;
            DataOption30 = dataOption30;
            DataOption31 = dataOption31;
            DataOption32 = dataOption32;
            DataOption33 = dataOption33;
            DataOption34 = dataOption34;
            DataOption35 = dataOption35;
            DataOption36 = dataOption36;
            DataOption37 = dataOption37;
            DataOption38 = dataOption38;
            DataOption39 = dataOption39;
            DataOption40 = dataOption40;
            DataOption41 = dataOption41;
            DataOption42 = dataOption42;
            DataOption43 = dataOption43;
            DataOption44 = dataOption44;
            DataOption45 = dataOption45;
            DataOption46 = dataOption46;
            DataOption47 = dataOption47;
            DataOption48 = dataOption48;
            DataOption49 = dataOption49;
            DataOption50 = dataOption50;
            DataOption51 = dataOption51;
            DataOption52 = dataOption52;
            DataOption53 = dataOption53;
            DataOption54 = dataOption54;
            DataOption55 = dataOption55;
            DataOption56 = dataOption56;
            DataOption57 = dataOption57;
            DataOption58 = dataOption58;
            DataOption59 = dataOption59;
            DataOption60 = dataOption60;
            DataOption61 = dataOption61;
            DataOption62 = dataOption62;
            DataOption63 = dataOption63;
            DataOption64 = dataOption64;
            DataOption65 = dataOption65;
            DataOption66 = dataOption66;
            DataOption67 = dataOption67;
            DataOption68 = dataOption68;
            DataOption69 = dataOption69;
            DataOption70 = dataOption70;
            DataOption71 = dataOption71;
            DataOption72 = dataOption72;
            DataOption73 = dataOption73;
            DataOption74 = dataOption74;
            DataOption75 = dataOption75;
            DataOption76 = dataOption76;
            DataOption77 = dataOption77;
            DataOption78 = dataOption78;
            DataOption79 = dataOption79;
            DataOption80 = dataOption80;
            DataOption81 = dataOption81;
            DataOption82 = dataOption82;
            DataOption83 = dataOption83;
            DataOption84 = dataOption84;
            DataOption85 = dataOption85;
            DataOption86 = dataOption86;
            DataOption87 = dataOption87;
            DataOption88 = dataOption88;
            DataOption89 = dataOption89;
            DataOption90 = dataOption90;
            DataOption91 = dataOption91;
            DataOption92 = dataOption92;
            DataOption93 = dataOption93;
            DataOption94 = dataOption94;
            DataOption95 = dataOption95;
            DataOption96 = dataOption96;
            DataOption97 = dataOption97;
            DataOption98 = dataOption98;
            DataOption99 = dataOption99;
            DataOption100 = dataOption100;
        }
        public bool IsValidPurchaseRequest ( IPurchaseRequestRepository _context )
        {
            ValidationResult = new PurchaseRequestEditCommandValidation(_context, Id).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class PurchaseRequestDeleteCommand : PurchaseRequestCommand
    {
        public PurchaseRequestDeleteCommand ( Guid id )
        {
            Id = id;
        }
        public bool IsValidPurchaseRequest ( IPurchaseRequestRepository _context )
        {
            ValidationResult = new PurchaseRequestDeleteCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }
    public class PurchaseRequestProcessCommand : PurchaseRequestCommand
    {
        public PurchaseRequestProcessCommand (
             Guid id,
             int? type,
             DateTime? actionDate,
             Guid? actionBy,
             string? actionByName,
             string? actionComment,
             string? actionReason,
             int? actionType,
             int? actionStatus,
             int? statusProcess
          )
        {
            Id = id;
            ActionDate = actionDate;
            ActionBy = actionBy;
            ActionByName = actionByName;
            ActionComment = actionComment;
            ActionReason = actionReason;
            ActionType= actionType;
            ActionStatus= actionStatus;
            TypeProcess = type;
        }
       
        public int? TypeProcess { get; set; }
        public int? ActionType { get; set; }
        public int? ActionStatus { get; set; }
        public DateTime? ActionDate { get; set; }
        public Guid? ActionBy { get; set; }
        public string? ActionByName { get; set; }
        public string? ActionComment { get; set; }
        public string? ActionReason { get; set; }
    }
    public class PurchaseRequestApprovalCommand : PurchaseRequestCommand
    {
        public PurchaseRequestApprovalCommand (
             Guid id,
             DateTime? updatedDate,
             Guid? updatedBy,
             string? updatedByName,
              List<PurchaseRequestDetailDto>? listPurchaseRequestDetail
          )
        {
            Id = id;
            UpdatedDate = updatedDate;
            UpdatedBy = updatedBy;
            UpdatedByName = updatedByName;
            ListPurchaseRequestDetail = listPurchaseRequestDetail;
        }
    }

    public class PurchaseRequestAddExtCommand : Command
    {
        public Guid Id { get; set; }
        public string Code { get; set; } = null!;
        public Guid? RequestBy { get; set; }
        public string? RequestByName { get; set; }
        public string? RequestByEmail { get; set; }
        public Guid? EmployeeId { get; set; }
        public DateTime? RequestDate { get; set; }
        public string? CurrencyCode { get; set; }
        public string? CurrencyName { get; set; }
        public decimal? ExchangeRate { get; set; }
        public string? Calculation { get; set; }
        public string? Proposal { get; set; }
        public string? Note { get; set; }
        public Guid? PurchaseTypeId { get; set; }
        public string? PurchaseType { get; set; }
        public int? SoStatus { get; set; }
        public string? Socode { get; set; }
        public int? Status { get; set; }
        public decimal? QuantityRequest { get; set; }
        public decimal? QuantityApproved { get; set; }
        public List<PurchaseRequestDetailDto>? ListPurchaseRequestDetail { get; set; }
        public PurchaseRequestAddExtCommand (
            Guid id,
            string code,
            Guid? requestBy,
            string? requestByName,
            string? requestByEmail,
            Guid? employeeId,
            DateTime? requestDate,
            string? currencyCode,
            string? currencyName,
            decimal? exchangeRate,
            string? calculation,
            string? proposal,
            string? note,
            Guid? purchaseTypeId,
            string? purchaseType,
            int? soStatus,
            string? socode,
            int? status,
            decimal? quantityRequest,
            decimal? quantityApproved,
            List<PurchaseRequestDetailDto>? listPurchaseRequestDetail )
        {
            Id = id;
            Code = code;
            RequestBy = requestBy;
            RequestByName = requestByName;
            RequestByEmail = requestByEmail;
            EmployeeId = employeeId;
            RequestDate = requestDate;
            CurrencyCode = currencyCode;
            CurrencyName = currencyName;
            ExchangeRate = exchangeRate;
            Calculation = calculation;
            Proposal = proposal;
            Note = note;
            PurchaseTypeId = purchaseTypeId;
            PurchaseType = purchaseType;
            SoStatus = soStatus;
            Socode = socode;
            Status = status;
            QuantityRequest = quantityRequest;
            QuantityApproved = quantityApproved;
            ListPurchaseRequestDetail = listPurchaseRequestDetail;
        }
        public bool IsValidPurchaseRequest ( IPurchaseRequestRepository _context )
        {
            ValidationResult = new PurchaseRequestAddExtCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class PPCancelCommand : PurchaseRequestCommand
    {
        public PPCancelCommand(Guid id, int? statusCancel, int? isStatusCancel, string? reason, string? contentCancel, string? commentCancel, Guid? userIdCancel, string? userNameCancel, Guid? departmentIdCancel, string? departmentNameCancel)
        {
            Id = id;
            StatusCancel = statusCancel;
            IsStatusCancel = isStatusCancel;
            Reason = reason;
            ContentCancel = contentCancel;
            CommentCancel = commentCancel;
            UserIdCancel = userIdCancel;
            UserNameCancel = userNameCancel;
            DepartmentIdCancel = departmentIdCancel;
            DepartmentNameCancel = departmentNameCancel;
        }
    }
}
