using EA.Domain.HRM.Models;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.Infra.WMS.Context;
using EA.NetDevPack.Context;
using Flurl.Http;
using Flurl.Http.Configuration;
using Newtonsoft.Json;

namespace EA.Infra.PO.Repository
{
    public class HrmRepository : IHrmRepository
    {

        private readonly HrmApiContext _apiContext;
        private readonly string Path_Get_Employee_By_Id = "api/employee/getById";
        private readonly string Path_Get_Employee_By_UserId = "api/employee/get-employee-by-userId";
        private readonly IContextUser _context;
        public HrmRepository(HrmApiContext apiContext, IFlurlClientFactory flurlClientFac, IContextUser context)
        {
            _apiContext = apiContext; _context = context;
        }

        public async Task<EmployeeHrm> GetEmployeeById(Guid id)
        {
            _apiContext.Token = _context.GetToken();
            try
            {
                var t = _apiContext.Client.Request(Path_Get_Employee_By_Id + "/" + id)
                     .GetJsonAsync<EmployeeHrm>().Result;
                return await Task.FromResult(t);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<EmployeeHrm> GetEmployeeByUserId(Guid id)
        {
            _apiContext.Token = _context.GetToken();
            try
            {
                var t = _apiContext.Client.Request(Path_Get_Employee_By_UserId + "/" + id).GetJsonAsync<EmployeeHrm>().Result;
                return await Task.FromResult(t);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

    }
}
