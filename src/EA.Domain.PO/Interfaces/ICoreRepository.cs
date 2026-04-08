
using EA.Domain.PO.MasterModels;
using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.Queries;
using FluentValidation.Results;

namespace EA.Domain.PO.Interfaces
{
    public interface ICoreRepository
    {
        Task<string> GetViewPermission(string productCode, string code, string OrganizationId, string Action);
    }
}
