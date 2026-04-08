
using EA.Domain.PO.MasterModels;
using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.Queries;
using FluentValidation.Results;

namespace EA.Domain.PO.Interfaces
{
    public interface IWorkflowRepository
    {
        Task<List<WorkflowDefinition>> GetWorkflowDefinitionPaging(string keyword, string filter, string order, int pageNumber, int pageSize);
        Task<List<WorkflowProcess>> PostWorkflowProcessPaging(string keyword, string filter, string order, int pageNumber, int pageSize);
        Task<ValidationResult> InitWorkflowProcess(WorkflowProcess data);
        Task<ValidationResult> ApproveWorkflowProcess(WorkflowProcess data);
        Task<ValidationResult> DeleteWorkflowProcess(Guid id);
    }
}
