using EA.Application.PO.Events;
using EA.NetDevPack.Mediator;
using Newtonsoft.Json.Serialization;
using Newtonsoft.Json;
using System.Text.RegularExpressions;
using System.Threading;
using EA.NetDevPack.Context;
using Microsoft.CSharp.RuntimeBinder;
using EA.Infra.PO.Bus;
using System.Reflection;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.MasterModels;
using EA.Infra.PO.Repository;

namespace EA.Application.PO.Utilities
{
    public static class WorkflowUtilities
    {
        public static async Task Initialize<T>(
            T data,
            string functionCode,
            bool? isTransferProcess,
            IContextUser context,
            IWorkflowRepository workflowRepository,
            string? approverId = null,
            string? approverName = null
            )
        {

            ArgumentNullException.ThrowIfNull(data, nameof(data));
            ArgumentNullException.ThrowIfNull(functionCode, nameof(functionCode));
            ArgumentNullException.ThrowIfNull(context, nameof(context));
            ArgumentNullException.ThrowIfNull(workflowRepository, nameof(workflowRepository));

            try
            {
                var settings = new JsonSerializerSettings
                {
                    ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
                    ContractResolver = new CamelCasePropertyNamesContractResolver()
                };
                string jsonData;
                try
                {
                    jsonData = JsonConvert.SerializeObject(data, settings);
                }
                catch (JsonException jsonEx)
                {
                    throw new ArgumentException("Không thể serialize data thành JSON", nameof(data), jsonEx);
                }

                var ticketId = GetPropertyValue<Guid>(data, "Id");
                if (ticketId == Guid.Empty)
                {
                    throw new ArgumentException("Id không được để trống", nameof(data));
                }

                Guid? organizationId = GetPropertyValue<Guid?>(data, "OrganizationId", null);
                string? jsonFile = GetPropertyValue<string>(data, "File", "[]");

                //var initWorkflowProcessEvent = new InitWorkflowProcessEvent()
                //{
                //    TicketId = ticketId,
                //    TicketInfo = jsonData,
                //    WorkflowDefinitionCode = functionCode,
                //    OrganizationId = organizationId,
                //    IsTransferProcess = isTransferProcess ?? false,
                //    Files = jsonFile,
                //    UserId = approverId,
                //    UserName = approverName,
                //    CreatedBy = context.UserId,
                //    CreatedByName = context.FullName,
                //    Product = context.Product,
                //    AggregateId = context.UserId,
                //    Tenant = context.Tenant,
                //    Data = context.Data,
                //    Data_Zone = context.Data_Zone,
                //};

                var item = new WorkflowProcess()
                {
                    TicketId = ticketId,
                    TicketInfo = jsonData,
                    WorkflowDefinitionCode = functionCode,
                    IsTransferProcess = isTransferProcess ?? false,
                    Files = jsonFile,
                    //ListTicket = msg.ListTicket,
                    OrganizationId = organizationId,
                    UserId = approverId,
                    UserName = approverName,
                    CreatedBy = context.UserId,
                    CreatedByName = context.FullName,
                    //IsInitMultiProcess = false,
                    Tenant = context.Tenant,
                    Product = context.Product
                };

                try
                {
                    _ = await workflowRepository.InitWorkflowProcess(item);
                    //_ = mediatorHandler.PublishEvent(initWorkflowProcessEvent, PublishStrategy.ParallelNoWait, cancellationToken);
                }
                catch (OperationCanceledException)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException("Quy trình", ex);
                    //throw new InvalidOperationException("Không thể publish event", ex);
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public static async Task Approve<T>(
            T data,
            IContextUser context,
            IWorkflowRepository workflowRepository,
            string? approverId = null,
            string? approverName = null
            )
        {

            ArgumentNullException.ThrowIfNull(data, nameof(data));
            ArgumentNullException.ThrowIfNull(context, nameof(context));
            ArgumentNullException.ThrowIfNull(workflowRepository, nameof(workflowRepository));

            try
            {
                var settings = new JsonSerializerSettings
                {
                    ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
                    ContractResolver = new CamelCasePropertyNamesContractResolver()
                };
                string jsonData;
                try
                {
                    jsonData = JsonConvert.SerializeObject(data, settings);
                }
                catch (JsonException jsonEx)
                {
                    throw new ArgumentException("Không thể serialize data thành JSON", nameof(data), jsonEx);
                }

                var ticketId = GetPropertyValue<Guid>(data, "Id");
                if (ticketId == Guid.Empty)
                {
                    throw new ArgumentException("Id không được để trống", nameof(data));
                }

                string? jsonFile = GetPropertyValue<string>(data, "File", "[]");

                //var approveWorkflowProcessEvent = new ApproveWorkflowProcessEvent()
                //{
                //    TicketId = ticketId,
                //    TicketInfo = jsonData,
                //    Files = jsonFile,
                //    UserId = approverId,
                //    UserName = approverName,
                //    CreatedBy = context.UserId,
                //    CreatedByName = context.FullName,
                //    Product = context.Product,
                //    AggregateId = context.UserId,
                //    Tenant = context.Tenant,
                //    Data = context.Data,
                //    Data_Zone = context.Data_Zone,
                //};

                var item = new WorkflowProcess()
                {
                    TicketId = ticketId,
                    TicketInfo = jsonData,
                    Files = jsonFile,
                    UserId = approverId,
                    UserName = approverName,
                    CreatedBy = context.UserId,
                    CreatedByName = context.FullName,
                    Tenant = context.Tenant,
                    Product = context.Product,
                };

                try
                {
                    await workflowRepository.ApproveWorkflowProcess(item);
                    //_ = mediatorHandler.PublishEvent(approveWorkflowProcessEvent, PublishStrategy.ParallelNoWait, cancellationToken);
                }
                catch (OperationCanceledException)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException("Quy trình", ex);
                    //throw new InvalidOperationException("Không thể publish event", ex);
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public static async Task<T> GetAndMapWorkflowProcess<T>(
            T data,
            Guid userId,
            IWorkflowRepository workflowRepository
            ) where T : class
        {
            ArgumentNullException.ThrowIfNull(data, nameof(data));
            ArgumentNullException.ThrowIfNull(workflowRepository, nameof(workflowRepository));
            ArgumentNullException.ThrowIfNull(userId, nameof(userId));

            var ticketId = GetPropertyValue<Guid>(data, "Id");
            if (ticketId == Guid.Empty)
            {
                throw new ArgumentException("Id không được để trống", nameof(data));
            }

            WorkflowProcess? currentProcess = (await workflowRepository.PostWorkflowProcessPaging("", $"status==0;ticketId=={ticketId}", "", 1, 1))
                ?.FirstOrDefault(y => y.TicketId == ticketId);

            return MapWorkflowProcess(data, userId, currentProcess);
        }

        /// <summary>
        /// Gán các thuộc tính cần thiết của quy trình.
        /// </summary>
        /// <typeparam name="T">Kiểu dữ liệu của đối tượng, phải là class.</typeparam>
        /// <param name="data">Đối tượng cần gán thuộc tính.</param>
        /// <param name="workflowRepository">Repository để truy vấn workflow.</param>
        /// <param name="userId">ID của người dùng hiện tại.</param>
        /// <returns>Đối tượng đã được gán các thuộc tính của quy trình.</returns>
        public static T MapWorkflowProcess<T>(
            T data,
            Guid userId,
            WorkflowProcess? currentProcess = null
            ) where T : class
        {
            if (currentProcess == null) { return data; }

            ArgumentNullException.ThrowIfNull(data, nameof(data));
            ArgumentNullException.ThrowIfNull(userId, nameof(userId));

            if (data != null)
            {
                var properties = typeof(T).GetProperties();

                var propertyDict = properties.DistinctBy(x => x.Name).ToDictionary(p => p.Name, p => p);

                SetPropertyValue(propertyDict, data, "CurrentProcessCode", currentProcess?.WorkflowStateCode);
                SetPropertyValue(propertyDict, data, "CurrentProcess", currentProcess?.ProcessStatus ?? "Unknown");
                SetPropertyValue(propertyDict, data, "ApproverId", currentProcess?.ApproverId);
                SetPropertyValue(propertyDict, data, "Approver", currentProcess?.ApproverName);
                SetPropertyValue(propertyDict, data, "DeadlineStatus", currentProcess?.DeadlineStatus);
                SetPropertyValue(propertyDict, data, "TimeLeft", currentProcess?.TimeLeft);
                SetPropertyValue(propertyDict, data, "DurationUnit", currentProcess?.DurationUnit);
                SetPropertyValue(propertyDict, data, "HasPermissionApprove",
                    currentProcess?.ApproverId?.Contains(userId.ToString()) ?? false);
                SetPropertyValue(propertyDict, data, "NumberOfComments", currentProcess?.NumberOfComments);
            }

            return data;
        }

        public static async Task<Dictionary<Guid, WorkflowProcess>> GetWorkflowProcessDictionary(
            IEnumerable<object> datas,
            IWorkflowRepository workflowRepository
            )
        {
            if (datas?.Any() != true)
            {
                return new Dictionary<Guid, WorkflowProcess>();
            }
            try
            {
                var listId = datas.Select(item => GetPropertyValue<Guid>(item, "Id")).ToList();

                string filter = $"status==0;and$" + string.Join(";", listId.Select(id => $"ticketId=={id}")) + ";or";

                var listWorkflowProcess = await workflowRepository.PostWorkflowProcessPaging("", filter, "", 1, datas.Count());

                return listWorkflowProcess.DistinctBy(x => x.TicketId).ToDictionary(p => p.TicketId, p => p) ?? new Dictionary<Guid, WorkflowProcess>();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private static void SetPropertyValue<TValue>(
            Dictionary<string, PropertyInfo> propertyDict,
            object obj,
            string propertyName,
            TValue value)
        {
            if (propertyDict.TryGetValue(propertyName, out var property) && property.CanWrite)
            {
                property.SetValue(obj, value);
            }
        }

        private static T? GetPropertyValue<T>(object data, string propertyName, T? defaultValue = default)
        {
            try
            {
                if (data == null) return defaultValue;

                var type = data.GetType();

                var prop = type.GetProperty(propertyName, BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);
                if (prop == null) return defaultValue;

                var value = prop.GetValue(data);
                if (value == null) return defaultValue;

                return typeof(T) switch
                {
                    _ when typeof(T) == typeof(string) => (T)(object)value.ToString()!,
                    _ when typeof(T) == typeof(Guid) => Guid.TryParse(value.ToString(), out Guid guid) ? (T)(object)guid : defaultValue,
                    _ when typeof(T) == typeof(Guid?) => Guid.TryParse(value.ToString(), out Guid guid) ? (T)(object)(Guid?)guid : defaultValue,
                    _ when typeof(T) == typeof(bool) => (T)(object)Convert.ToBoolean(value),
                    _ when typeof(T) == typeof(int) => int.TryParse(value.ToString(), out int intValue) ? (T)(object)intValue : defaultValue,
                    _ when typeof(T) == typeof(double) => double.TryParse(value.ToString(), out double doubleValue) ? (T)(object)doubleValue : defaultValue,
                    _ when typeof(T) == typeof(object) => (T)value,
                    _ => throw new NotSupportedException($"Type {typeof(T).Name} is not supported")
                };
            }
            catch (Exception)
            {
                return defaultValue;
            }
        }

        public static string MergeAndRemoveDuplicates(params string[] inputs)
        {
            var uniqueList = new HashSet<string>(inputs
                .Where(input => !string.IsNullOrWhiteSpace(input))
                .SelectMany(input => input.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                          .Select(g => g.Trim()))
            );

            return string.Join(",", uniqueList);
        }
    }
}
