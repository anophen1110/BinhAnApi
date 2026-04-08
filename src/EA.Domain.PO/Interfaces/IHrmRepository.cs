using EA.Domain.HRM.Models;
using EA.Domain.PO.Models;

namespace EA.Domain.PO.Interfaces
{
    public interface IHrmRepository
    {
        Task<EmployeeHrm> GetEmployeeById( Guid id );
        Task<EmployeeHrm> GetEmployeeByUserId(Guid id);
    }
}
