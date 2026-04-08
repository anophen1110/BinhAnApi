using EA.NetDevPack.Domain;
using EA.Domain.PO.Models;
using System.Data;
namespace EA.Domain.PO.Interfaces
{
    public interface IPOContextProcedures
    {
        Task<string> SP_GET_DATA_DASHBOARD(string para,OutputParameter<int> returnValue = null, CancellationToken cancellationToken = default);
        Task<List<SP_COUNT_VENDOR>> SP_COUNT_VENDOR_Async(Guid? OrganizationId,OutputParameter<int> returnValue = null, CancellationToken cancellationToken = default);
        Task<List<SP_COUNT_VENDOR>> SP_COUNT_PRODUCT_WATING_PURCHASE_Async(Guid? OrganizationId,OutputParameter<int> returnValue = null, CancellationToken cancellationToken = default);
        Task<List<SP_COUNT_VENDOR>> SP_COUNT_OVERVIEW_Async(Guid? OrganizationId, DateTime? StartDate, DateTime? EndDate, OutputParameter<int> returnValue = null, CancellationToken cancellationToken = default);
        Task<List<SP_COUNT_PURCHASEVALUE>> SP_COUNT_ORDER_BY_TYPE_Async(Guid? OrganizationId, DateTime? StartDate, DateTime? EndDate, OutputParameter<int> returnValue = null, CancellationToken cancellationToken = default);
        Task<List<SP_COUNT_PURCHASEVALUE>> SP_COUNT_PURCHASEFORM_BY_TYPE(Guid? OrganizationId, DateTime? StartDate, DateTime? EndDate, OutputParameter<int> returnValue = null, CancellationToken cancellationToken = default);
        Task<List<SP_COUNT_PURCHASEVALUE>> SP_COUNT_CONTRACT_BY_TYPE_Async(DateTime? StartDate, DateTime? EndDate, OutputParameter<int> returnValue = null, CancellationToken cancellationToken = default);
        Task<List<SP_PURCHARSEORDER_TEN_DAY>> SP_PURCHARSEORDER_TEN_DAY( Guid? OrganizationId, OutputParameter<int> returnValue = null, CancellationToken cancellationToken = default);
        Task<List<SP_VENDOR_TEN_DAY>> SP_VENDOR_TEN_DAY( Guid? OrganizationId, DateTime? StartDate, DateTime? EndDate, OutputParameter<int> returnValue = null, CancellationToken cancellationToken = default);
        Task<List<SP_SUPPLIERREVIEW>> SP_SUPPLIERREVIEW( Guid? OrganizationId, int? evaluationsType, int? Month, int? Quarter, int? Year, OutputParameter<int> returnValue = null, CancellationToken cancellationToken = default);
        Task<List<SP_TOP_PRODUCT_HIGHEST_PURCHASE_QTY>> SP_TOP_PRODUCT_HIGHEST_PURCHASE_QTY_Async(DateTime? StartDate, DateTime? EndDate, OutputParameter<int> returnValue = null, CancellationToken cancellationToken = default);
        Task<List<SP_TOP_VENDOR>> SP_TOP_VENDOR_RETURN_VALUE_Async(Guid? OrganizationId, DateTime? StartDate, DateTime? EndDate, string? CurrencyCode, OutputParameter<int> returnValue = null, CancellationToken cancellationToken = default);
        Task<List<SP_COUNT_PURCHASEVALUE>> SP_COUNT_PURCHASEVALUE_Async(Guid? OrganizationId, string? CurrencyCode, int? Year, OutputParameter<int> returnValue = null, CancellationToken cancellationToken = default);
        Task<List<SP_GET_VALUE_PURCHASE_PER_MONTH>> SP_GET_VALUE_PURCHASE_PER_MONTH_Async(Guid? OrganizationId, int Month, int Yeare, string CurrencyCode, OutputParameter<int> returnValue = null, CancellationToken cancellationToken = default);
        Task<List<SP_SITUATION_PAYMENT_TOP_HIGHEST_VALUE_PO>> SP_SITUATION_PAYMENT_TOP_HIGHEST_VALUE_PO_Async(int Month, int Year, string CurrencyCode, OutputParameter<int> returnValue = null, CancellationToken cancellationToken = default);
        Task<List<SpPurchaseOrderGetData>> spPurchaseOrderGetData(string JData, OutputParameter<string> returnValue = null, CancellationToken cancellationToken = default);
        Task<List<ConfigOption>> SYS_SP_GET_Option_Fixed(string data, OutputParameter<string> returnValue = null, CancellationToken cancellationToken = default);
        Task<string> Get_Code(string data, OutputParameter<string> returnValue = null, CancellationToken cancellationToken = default);
        Task<string> SP_GET_DATA_STORE(string data, string nameStore, string Option, NetDevPack.Domain.OutputParameter<string> returnValue = null, CancellationToken cancellationToken = default);
        Task<List<SYS_SP_GET_Table_DataViewsResult>> SYS_SP_GET_Table_ColumnsAsync(string jsonInput, OutputParameter<int> returnValue = null, CancellationToken cancellationToken = default);
        Task<List<SYS_SP_GET_Table_DataViewsResult>> SYS_SP_GET_OptionConfigsAsync(string jsonInput, OutputParameter<int> returnValue = null, CancellationToken cancellationToken = default);
        Task<List<SYS_SP_GET_Table_DataViewsResult>> SYS_SP_GET_Table_DataViewsAsync(string jsonInput, OutputParameter<int> returnValue = null, CancellationToken cancellationToken = default);
        Task<List<SP_GET_COUNT_RECORD_MENU>> SP_GET_COUNT_RECORD_MENU(string jsonInput, OutputParameter<int> returnValue = null, CancellationToken cancellationToken = default);
        Task<int> spUpdateAction(string Action, string Screen, string JData, string JDetail, OutputParameter<string> Error, OutputParameter<string> returnValue = null, CancellationToken cancellationToken = default);
        Task<int> RequestEditCancelAction(string Action, string JData, OutputParameter<string> Error, OutputParameter<string> returnValue = null, CancellationToken cancellationToken = default);
        Task<int> sys_tableconfig_Insert_Update_DeleteAsync(string Action, string JData, string JDetail, OutputParameter<string> Error, OutputParameter<string> returnValue = null, CancellationToken cancellationToken = default);
        Task<int> sys_optionconfig_Insert_Update_DeleteAsync(string Action, string JData, OutputParameter<string> Error, OutputParameter<string> returnValue = null, CancellationToken cancellationToken = default);
        Task<int> ImportWarehouseAction(string Action, string JData, string JDetails, OutputParameter<string> Error, OutputParameter<string> returnValue = null, CancellationToken cancellationToken = default);
        Task<int> ReportStoreLoadNowAsync(string? Data, string storeName, NetDevPack.Domain.OutputParameter<int> returnValue = null, CancellationToken cancellationToken = default);
        Task<List<SYS_SETTING_DYNAMIC_COLUMN_GETSResult>> SYS_SETTING_DYNAMIC_COLUMN_GETSAsync(string StateId, Guid? OrganizationGuid, OutputParameter<int> returnValue = null, CancellationToken cancellationToken = default);
        Task<int> SYS_SETTING_DYNAMIC_COLUMN_INOUTAsync(DataTable TableColumn, Guid? CreatedBy, string CreatedByName, DateTime? CreatedDate, Guid? OrganizationGuid, string Type, OutputParameter<int> returnValue = null, CancellationToken cancellationToken = default);
        Task<List<SYS_SP_GET_Table_DataViewsResult>> spPurchaseOrderGetDataJson(string JData, OutputParameter<string> returnValue = null, CancellationToken cancellationToken = default);
        Task<int> SYS_SETTING_HELP_ADDAsync(DataTable TableColumn, Guid? CreatedBy, string CreatedByName, DateTime? CreatedDate, Guid? OrganizationGuid, OutputParameter<int> returnValue = null, CancellationToken cancellationToken = default);
        Task<int> SYS_SETTING_HELP_DELETEAsync(Guid? Id, Guid? UpdatedBy, string UpdatedByName, DateTime? UpdatedDate, Guid? OrganizationGuid, OutputParameter<int> returnValue = null, CancellationToken cancellationToken = default);
        Task<List<SYS_SETTING_HELP_GETSResult>> SYS_SETTING_HELP_GETSAsync(string StateId, Guid? OrganizationGuid, string Version, string ModuleCode, string Code, string Action, string Type, OutputParameter<int> returnValue = null, CancellationToken cancellationToken = default);
        Task<int> SYS_SETTING_HELP_UPDATEAsync(DataTable TableColumn, Guid? UpdatedBy, string UpdatedByName, DateTime? UpdatedDate, Guid? OrganizationGuid, OutputParameter<int> returnValue = null, CancellationToken cancellationToken = default);
        /// <summary>
        /// Lấy danh sách dữ liệu cấu hình cho giao diện theo nhóm
        /// </summary>
        /// <param name="Error"></param>
        /// <param name="returnValue"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task<string> SYS_SETTING_GROUP_GETS(OutputParameter<string> returnValue = null, CancellationToken cancellationToken = default);
        /// <summary>
        /// Lấy danh sách dữ liệu cấu hình cho chi tiết từ nhóm được chọn
        /// </summary>
        /// <param name="GroupId"></param>
        /// <param name="returnValue"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task<string> SYS_SETTING_CONFIG_BY_GROUP_GETS(Guid GroupId, OutputParameter<string> returnValue = null, CancellationToken cancellationToken = default);
        /// <summary>
        /// Lấy danh sách dữ liệu cấu hình
        /// </summary>
        /// <param name="GroupId"></param>
        /// <param name="returnValue"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task<string> SYS_SETTING_CONFIG_GETS(OutputParameter<string> returnValue = null, CancellationToken cancellationToken = default);
        Task<int>spAction_Add_Edit_Del(string Screen, string Action, string JData, string JListPurchaseProduct, string ListRequestMappingOrder, string ListExpectedDelivery, string ListInvoice, string ListPaymentPlan, string ListPurchaseCost, string ListReceiptGood, OutputParameter<string> Error, OutputParameter<string> returnValue = null, CancellationToken cancellationToken = default);
        Task<string> SP_GET_Reference_PurchaseOrderAsync(string JData, OutputParameter<string> DataResult, OutputParameter<int> returnValue = null, CancellationToken cancellationToken = default);
        Task<List<SYS_SETTING_DYNAMIC_CHECK_DATA_OPTION_COLUMNResult>> SYS_SETTING_DYNAMIC_CHECK_DATA_OPTION_COLUMN_FIRSTAsync(string StateId, OutputParameter<int> returnValue = null, CancellationToken cancellationToken = default);
        Task<List<SYS_SETTING_DYNAMIC_GENERATE_DATA_OPTION_COLUMNResult>> SYS_SETTING_DYNAMIC_GENERATE_DATA_OPTION_COLUMNAsync(string StateId, OutputParameter<int> returnValue = null, CancellationToken cancellationToken = default);
        Task<int> SYS_SETTING_DYNAMIC_COLUMN_SYNC_JSONAsync(string JData, Guid? CreatedBy, string CreatedByName, DateTime? CreatedDate, Guid? OrganizationGuid, string StateId, OutputParameter<int> returnValue = null, CancellationToken cancellationToken = default);
        Task<List<SYS_API_SOURCE_GET_COMBOBOXResult>> SYS_API_SOURCE_GET_COMBOBOXAsync(OutputParameter<int> returnValue = null, CancellationToken cancellationToken = default);
        #region Base
        Task<JsonResult> JsonResultAsync(string procedureName, string jsonInput, CancellationToken cancellationToken = default);
        Task<OperationResult> ExecuteTrackingAsync(string jsonInput, CancellationToken cancellationToken = default);
        #endregion
    }
}
