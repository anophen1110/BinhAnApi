using EA.Domain.PO.Interfaces;
using EA.Infra.PO.Context;
using EA.NetDevPack.Context;
using Flurl.Http;
using Flurl.Http.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation.Results;
using Newtonsoft.Json;
using EA.Domain.PO.MasterModels;
using static MassTransit.ValidationResultExtensions;

namespace EA.Infra.PO.Repository
{
    public class WorkflowRepository : IWorkflowRepository
    {
        private readonly MasterApiContext _apiContext;
        private readonly string PATH_POST_PAGING_WORKFLOWPROCESS = "/api/workflowprocess/paging";
        private readonly string PATH_WORKFLOWDEFINITION_LISTBOX = "/api/workflowdefinition/paging";
        private readonly string PATH_INIT_WORKFLOWPROCESS = "/api/workflowprocess/init-process-data";
        private readonly string PATH_APPROVE_WORKFLOWPROCESS = "/api/workflowprocess/approve-process";
        private readonly string PATH_DELETE_WORKFLOWPROCESS = "/api/workflowprocess/delete-process-data";

        private readonly IContextUser _context;
        private readonly ITokenService _tokenService;
        public WorkflowRepository(MasterApiContext apiContext, IContextUser context, ITokenService tokenService)
        {
            _apiContext = apiContext;
            _context = context;
            _tokenService = tokenService;
        }

        public async Task<List<WorkflowDefinition>> GetWorkflowDefinitionPaging(string keyword, string filter, string order, int pageNumber, int pageSize)
        {
            _apiContext.Token = _context.GetToken();
            try
            {
                var encodedOrder = !string.IsNullOrEmpty(order) ? System.Net.WebUtility.UrlEncode(order) : null;
                var encodedFilter = !string.IsNullOrEmpty(filter) ? System.Net.WebUtility.UrlEncode(filter) : null;

                var queryString = $"?PageNumber={pageNumber}&PageSize={pageSize}";
                if (encodedOrder != null)
                {
                    queryString += $"&Order={encodedOrder}";
                }
                if (encodedFilter != null)
                {
                    queryString += $"&Filter={encodedFilter}";
                }

                var requestPath = $"{PATH_WORKFLOWDEFINITION_LISTBOX}{queryString}";

                var jsonString = _apiContext.Client.Request(requestPath)
                          .GetStringAsync().Result;

                var jsonObject = JsonConvert.DeserializeObject<dynamic>(jsonString);
                var items = jsonObject?.items ?? new List<WorkflowDefinition>();

                var WorkflowDefinitions = new List<WorkflowDefinition>();

                foreach (var item in items)
                {
                    var a = item?.id;
                    var b = item?.name;
                    var w = new WorkflowDefinition
                    {
                        Id = item?.id != null ? Guid.Parse(item?.id.ToString()) : null,
                        Name = item?.name?.ToString(),
                        Code = item?.code?.ToString() ?? "",
                        Status = Convert.ToInt32(item?.status),
                        DataTable = item?.dataTable.ToString(),
                        Product = item?.product.ToString()
                    };

                    WorkflowDefinitions.Add(w);
                }

                return WorkflowDefinitions;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<ValidationResult> InitWorkflowProcess(WorkflowProcess data)
        {
            _apiContext.Token = _context.GetToken();

            var result = await _apiContext.Client.Request(PATH_INIT_WORKFLOWPROCESS).PostJsonAsync(data);
            var responseContent = await result.ResponseMessage.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<ValidationResult>(responseContent) ?? new ValidationResult() { Errors = new List<ValidationFailure>() { new ValidationFailure("Id", "error") } };
        }

        public async Task<ValidationResult> ApproveWorkflowProcess(WorkflowProcess data)
        {
            _apiContext.Token = _context.GetToken();

            var result = await _apiContext.Client.Request(PATH_APPROVE_WORKFLOWPROCESS).PostJsonAsync(data);
            var responseContent = await result.ResponseMessage.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<ValidationResult>(responseContent) ?? new ValidationResult() { Errors = new List<ValidationFailure>() { new ValidationFailure("Id", "error") } };
        }

        public async Task<List<WorkflowProcess>> PostWorkflowProcessPaging(string keyword, string filter, string order, int pageNumber, int pageSize)
        {
            _apiContext.Token = _context.GetToken();
            try
            {
                var param = new
                {
                    Keyword = keyword,
                    Filter = filter,
                    Order = order,
                    PageNumber = pageNumber,
                    PageSize = pageSize
                };

                var response = await _apiContext.Client.Request(PATH_POST_PAGING_WORKFLOWPROCESS).PostJsonAsync(param);

                var responseContent = await response.ResponseMessage.Content.ReadAsStringAsync();
                var jsonObject = JsonConvert.DeserializeObject<dynamic>(responseContent);
                var items = jsonObject?.items ?? new List<WorkflowProcess>();

                var listWorkflowProcess = new List<WorkflowProcess>();

                if (items is not null)
                    foreach (var item in items)
                    {
                        var data = new WorkflowProcess
                        {
                            Id = Guid.TryParse(item?.id?.ToString(), out Guid id) ? id : Guid.Empty,
                            TicketId = Guid.TryParse(item?.ticketId?.ToString(), out Guid ticketId) ? ticketId : Guid.Empty,
                            WorkflowStateCode = item?.workflowStateCode?.ToString(),
                            WorkflowStateName = item?.workflowStateName?.ToString(),
                            Status = int.TryParse(item?.status?.ToString(), out int status) ? status : 0,
                            ProcessStatus = item?.processStatus?.ToString(),
                            Duration = double.TryParse(item?.duration?.ToString(), out double duration) ? duration : 0,
                            DurationUnit = item?.durationUnit?.ToString(),
                            DeadlineStatus = item?.deadlineStatus?.ToString(),
                            TimeLeft = double.TryParse(item?.timeLeft?.ToString(), out double timeLeft) ? timeLeft : 0,
                            ApproverId = item?.approverId?.ToString(),
                            ApproverName = item?.approverName?.ToString(),
                            WatcherId = item?.watcherId?.ToString(),
                            NumberOfComments = int.TryParse(item?.numberOfComments?.ToString(), out int numberOfComments) ? numberOfComments : 0
                        };

                        listWorkflowProcess.Add(data);
                    }

                return listWorkflowProcess;
            }
            catch (Exception ex)
            {
                return new List<WorkflowProcess>();
            }
        }

        public async Task<ValidationResult> DeleteWorkflowProcess(Guid id)
        {
            _apiContext.Token = _context.GetToken();

            var result = await _apiContext.Client.Request(PATH_DELETE_WORKFLOWPROCESS + "/" + id).DeleteAsync();
            var responseContent = await result.ResponseMessage.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<ValidationResult>(responseContent) ?? new ValidationResult() { Errors = new List<ValidationFailure>() { new ValidationFailure("Id", "error") } };
        }
    }
}
