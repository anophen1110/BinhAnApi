

using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Domain;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace EA.Infra.PO.Context
{

    public partial class POContextProcedures : IPOContextProcedures
    {
        private readonly SqlCoreContext _context;

        public POContextProcedures(SqlCoreContext context)
        {
            _context = context;
        }
        public virtual async Task<string> SP_GET_DATA_DASHBOARD(string para,NetDevPack.Domain.OutputParameter<int> returnValue = null, CancellationToken cancellationToken = default)
        {
            var parameterData = new SqlParameter
            {
                ParameterName = "DataResult",
                Size = int.MaxValue,
                Direction = ParameterDirection.InputOutput,
                Value = "",
                SqlDbType = SqlDbType.NVarChar,
            };
            var parameterreturnValue = new SqlParameter
            {
                ParameterName = "returnValue",
                Direction = System.Data.ParameterDirection.Output,
                SqlDbType = System.Data.SqlDbType.Int,
            };

            var sqlParameters = new[]
            {
                new SqlParameter
                {
                    ParameterName = "JData",
                     Value = para ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.NVarChar
                },
                parameterData,
                parameterreturnValue
            };
            var _ = await _context.Database.ExecuteSqlRawAsync("EXEC @returnValue = [po].[SP_GET_DATA_DASHBOARD] @JData, @DataResult output ", sqlParameters, cancellationToken);

            returnValue?.SetValue(parameterreturnValue.Value);
            return parameterData?.Value?.ToString() ?? "";
        }
        public virtual async Task<List<SP_COUNT_VENDOR>> SP_COUNT_VENDOR_Async(Guid? OrganizationId,NetDevPack.Domain.OutputParameter<int> returnValue = null, CancellationToken cancellationToken = default)
        {
            var parameterreturnValue = new SqlParameter
            {
                ParameterName = "returnValue",
                Direction = System.Data.ParameterDirection.Output,
                SqlDbType = System.Data.SqlDbType.Int,
            };

            var sqlParameters = new[]
            {   new SqlParameter
                {
                    ParameterName = "OrganizationId",
                    Value = OrganizationId ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.UniqueIdentifier
                },
                parameterreturnValue
            };
            var _ = await _context.SqlQueryAsync<SP_COUNT_VENDOR>("EXEC @returnValue = [po].[SP_COUNT_VENDOR]@OrganizationId", sqlParameters, cancellationToken);
            returnValue?.SetValue(parameterreturnValue.Value);
            return _;
        }
        public virtual async Task<List<SP_COUNT_PURCHASEVALUE>> SP_COUNT_ORDER_BY_TYPE_Async(Guid? OrganizationId, DateTime? StartDate, DateTime? EndDate, NetDevPack.Domain.OutputParameter<int> returnValue = null, CancellationToken cancellationToken = default)
        {
            var parameterreturnValue = new SqlParameter
            {
                ParameterName = "returnValue",
                Direction = System.Data.ParameterDirection.Output,
                SqlDbType = System.Data.SqlDbType.Int,
            };

            var sqlParameters = new[]
            {
                new SqlParameter
                {
                    ParameterName = "OrganizationId",
                    Value = OrganizationId ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.UniqueIdentifier
                },
                new SqlParameter
                {
                    ParameterName = "StartDate",
                    Value = StartDate ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.DateTime
                },
                new SqlParameter
                {
                    ParameterName = "EndDate",
                    Value = EndDate ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.DateTime
                },
                parameterreturnValue
            };
            var _ = await _context.SqlQueryAsync<SP_COUNT_PURCHASEVALUE>("EXEC @returnValue = [po].[SP_COUNT_ORDER_BY_TYPE] @OrganizationId,@StartDate, @EndDate", sqlParameters, cancellationToken);
            returnValue?.SetValue(parameterreturnValue.Value);
            return _;
        }
        public virtual async Task<List<SP_COUNT_PURCHASEVALUE>> SP_COUNT_PURCHASEFORM_BY_TYPE(Guid? OrganizationId, DateTime? StartDate, DateTime? EndDate, NetDevPack.Domain.OutputParameter<int> returnValue = null, CancellationToken cancellationToken = default)
        {
            var parameterreturnValue = new SqlParameter
            {
                ParameterName = "returnValue",
                Direction = System.Data.ParameterDirection.Output,
                SqlDbType = System.Data.SqlDbType.Int,
            };

            var sqlParameters = new[]
            {
                new SqlParameter
                {
                    ParameterName = "OrganizationId",
                    Value = OrganizationId ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.UniqueIdentifier
                },
                new SqlParameter
                {
                    ParameterName = "StartDate",
                    Value = StartDate ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.DateTime
                },
                new SqlParameter
                {
                    ParameterName = "EndDate",
                    Value = EndDate ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.DateTime
                },
                parameterreturnValue
            };
            var _ = await _context.SqlQueryAsync<SP_COUNT_PURCHASEVALUE>("EXEC @returnValue = [po].[SP_COUNT_PURCHASEFORM_BY_TYPE] @OrganizationId, @StartDate, @EndDate", sqlParameters, cancellationToken);
            returnValue?.SetValue(parameterreturnValue.Value);
            return _;
        }
        public virtual async Task<List<SP_COUNT_PURCHASEVALUE>> SP_COUNT_CONTRACT_BY_TYPE_Async(DateTime? StartDate, DateTime? EndDate, NetDevPack.Domain.OutputParameter<int> returnValue = null, CancellationToken cancellationToken = default)
        {
            var parameterreturnValue = new SqlParameter
            {
                ParameterName = "returnValue",
                Direction = System.Data.ParameterDirection.Output,
                SqlDbType = System.Data.SqlDbType.Int,
            };

            var sqlParameters = new[]
            {
                new SqlParameter
                {
                    ParameterName = "StartDate",
                    Value = StartDate ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.DateTime
                },
                new SqlParameter
                {
                    ParameterName = "EndDate",
                    Value = EndDate ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.DateTime
                },
                parameterreturnValue
            };
            var _ = await _context.SqlQueryAsync<SP_COUNT_PURCHASEVALUE>("EXEC @returnValue = [po].[SP_COUNT_CONTRACT_BY_TYPE] @StartDate, @EndDate", sqlParameters, cancellationToken);
            returnValue?.SetValue(parameterreturnValue.Value);
            return _;
        }
        public virtual async Task<List<SP_PURCHARSEORDER_TEN_DAY>> SP_PURCHARSEORDER_TEN_DAY(Guid? OrganizationId, NetDevPack.Domain.OutputParameter<int> returnValue = null, CancellationToken cancellationToken = default)
        {
            var parameterreturnValue = new SqlParameter
            {
                ParameterName = "returnValue",
                Direction = System.Data.ParameterDirection.Output,
                SqlDbType = System.Data.SqlDbType.Int,
            };

            var sqlParameters = new[]
            {
                new SqlParameter
                {
                    ParameterName = "OrganizationId",
                    Value = OrganizationId ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.UniqueIdentifier
                },
                parameterreturnValue
            };
            var _ = await _context.SqlQueryAsync<SP_PURCHARSEORDER_TEN_DAY>("EXEC @returnValue = [po].[SP_PURCHARSEORDER_TEN_DAY] @OrganizationId", sqlParameters, cancellationToken);
            returnValue?.SetValue(parameterreturnValue.Value);
            return _;
        }
        public virtual async Task<List<SP_VENDOR_TEN_DAY>> SP_VENDOR_TEN_DAY(Guid? OrganizationId, DateTime? StartDate, DateTime? EndDate, NetDevPack.Domain.OutputParameter<int> returnValue = null, CancellationToken cancellationToken = default)
        {
            var parameterreturnValue = new SqlParameter
            {
                ParameterName = "returnValue",
                Direction = System.Data.ParameterDirection.Output,
                SqlDbType = System.Data.SqlDbType.Int,
            };

            var sqlParameters = new[]
            {   
                new SqlParameter
                {
                ParameterName = "StartDate",
                Value = StartDate ?? Convert.DBNull,
                SqlDbType = System.Data.SqlDbType.DateTime
                },
                new SqlParameter
                {
                ParameterName = "EndDate",
                Value = EndDate ?? Convert.DBNull,
                SqlDbType = System.Data.SqlDbType.DateTime
                },
                new SqlParameter
                {
                    ParameterName = "OrganizationId",
                    Value = OrganizationId ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.UniqueIdentifier
                },
                parameterreturnValue
            };
            var _ = await _context.SqlQueryAsync<SP_VENDOR_TEN_DAY>("EXEC @returnValue = [po].[SP_VENDOR_TEN_DAY] @OrganizationId,@StartDate, @EndDate", sqlParameters, cancellationToken);
            returnValue?.SetValue(parameterreturnValue.Value);
            return _;
        }
        public virtual async Task<List<SP_SUPPLIERREVIEW>> SP_SUPPLIERREVIEW(Guid? OrganizationId, int? evaluationsType, int? Month, int? Quarter, int? Year, NetDevPack.Domain.OutputParameter<int> returnValue = null, CancellationToken cancellationToken = default)
        {
            var parameterreturnValue = new SqlParameter
            {
                ParameterName = "returnValue",
                Direction = System.Data.ParameterDirection.Output,
                SqlDbType = System.Data.SqlDbType.Int,
            };

            var sqlParameters = new[]
            {
                new SqlParameter
                {
                    ParameterName = "OrganizationId",
                    Value = OrganizationId ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.UniqueIdentifier
                },
                new SqlParameter
                {
                    ParameterName = "Type",
                    Value = evaluationsType ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.Int
                },
                new SqlParameter
                {
                ParameterName = "Month",
                Value = Month ?? Convert.DBNull,
                SqlDbType = System.Data.SqlDbType.Int
                },
                new SqlParameter
                {
                ParameterName = "Quarter",
                Value = Quarter ?? Convert.DBNull,
                SqlDbType = System.Data.SqlDbType.Int
                },
                new SqlParameter
                {
                ParameterName = "Year",
                Value = Year ?? Convert.DBNull,
                SqlDbType = System.Data.SqlDbType.Int
                },
                parameterreturnValue
            };
            var _ = await _context.SqlQueryAsync<SP_SUPPLIERREVIEW>("EXEC @returnValue = [po].[SP_SUPPLIERREVIEW] @OrganizationId, @Type ,@Month, @Quarter, @Year", sqlParameters, cancellationToken);
            returnValue?.SetValue(parameterreturnValue.Value);
            return _;
        }
        public virtual async Task<List<SP_COUNT_VENDOR>> SP_COUNT_PRODUCT_WATING_PURCHASE_Async(Guid? OrganizationId,NetDevPack.Domain.OutputParameter<int> returnValue = null, CancellationToken cancellationToken = default)
        {
            var parameterreturnValue = new SqlParameter
            {
                ParameterName = "returnValue",
                Direction = System.Data.ParameterDirection.Output,
                SqlDbType = System.Data.SqlDbType.Int,
            };

            var sqlParameters = new[]
            {
                new SqlParameter
                {
                    ParameterName = "OrganizationId",
                    Value = OrganizationId ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.UniqueIdentifier
                },
                parameterreturnValue
            };
            var _ = await _context.SqlQueryAsync<SP_COUNT_VENDOR>("EXEC @returnValue = [po].[SP_COUNT_PRODUCT_WATING_PURCHASE]@OrganizationId", sqlParameters, cancellationToken);
            returnValue?.SetValue(parameterreturnValue.Value);
            return _;
        }
        public virtual async Task<List<SP_COUNT_VENDOR>> SP_COUNT_OVERVIEW_Async(Guid? OrganizationId,DateTime? StartDate, DateTime? EndDate, NetDevPack.Domain.OutputParameter<int> returnValue = null, CancellationToken cancellationToken = default)
        {
            var parameterreturnValue = new SqlParameter
            {
                ParameterName = "returnValue",
                Direction = System.Data.ParameterDirection.Output,
                SqlDbType = System.Data.SqlDbType.Int,
            };

            var sqlParameters = new[]
            {
                new SqlParameter
                {
                    ParameterName = "OrganizationId",
                    Value = OrganizationId ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.UniqueIdentifier
                },
                new SqlParameter
                {
                    ParameterName = "StartDate",
                    Value = StartDate ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.DateTime
                },
                new SqlParameter
                {
                    ParameterName = "EndDate",
                    Value = EndDate ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.DateTime
                },
                parameterreturnValue
            };
            var _ = await _context.SqlQueryAsync<SP_COUNT_VENDOR>("EXEC @returnValue = [po].[SP_COUNT_OVERVIEW] @OrganizationId,@StartDate, @EndDate", sqlParameters, cancellationToken);
            returnValue?.SetValue(parameterreturnValue.Value);
            return _;
        }
        public virtual async Task<List<SP_TOP_PRODUCT_HIGHEST_PURCHASE_QTY>> SP_TOP_PRODUCT_HIGHEST_PURCHASE_QTY_Async(DateTime? StartDate, DateTime? EndDate, NetDevPack.Domain.OutputParameter<int> returnValue = null, CancellationToken cancellationToken = default)
        {
            var parameterreturnValue = new SqlParameter
            {
                ParameterName = "returnValue",
                Direction = System.Data.ParameterDirection.Output,
                SqlDbType = System.Data.SqlDbType.Int,
            };

            var sqlParameters = new[]
            {
                new SqlParameter
                {
                    ParameterName = "StartDate",
                    Value = StartDate ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.DateTime
                },
                new SqlParameter
                {
                    ParameterName = "EndDate",
                    Value = EndDate ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.DateTime
                },
                parameterreturnValue
            };
            var _ = await _context.SqlQueryAsync<SP_TOP_PRODUCT_HIGHEST_PURCHASE_QTY>("EXEC @returnValue = [po].[SP_TOP_PRODUCT_HIGHEST_PURCHASE_QTY] @StartDate, @EndDate", sqlParameters, cancellationToken);
            returnValue?.SetValue(parameterreturnValue.Value);
            return _;
        }

        public virtual async Task<List<SP_TOP_VENDOR>> SP_TOP_VENDOR_RETURN_VALUE_Async(Guid? OrganizationId, DateTime? StartDate, DateTime? EndDate, string? CurrencyCode, NetDevPack.Domain.OutputParameter<int> returnValue = null, CancellationToken cancellationToken = default)
        {
            var parameterreturnValue = new SqlParameter
            {
                ParameterName = "returnValue",
                Direction = System.Data.ParameterDirection.Output,
                SqlDbType = System.Data.SqlDbType.Int,
            };

            var sqlParameters = new[]
            {
                new SqlParameter
                {
                    ParameterName = "OrganizationId",
                    Value = OrganizationId ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.UniqueIdentifier
                },
                new SqlParameter
                {
                    ParameterName = "StartDate",
                    Value = StartDate ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.DateTime
                },
                new SqlParameter
                {
                    ParameterName = "EndDate",
                    Value = EndDate ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.DateTime
                },
                new SqlParameter
                {
                    ParameterName = "CurrencyCode",
                    Value = CurrencyCode ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.VarChar
                },
                parameterreturnValue
            };
            var _ = await _context.SqlQueryAsync<SP_TOP_VENDOR>("EXEC @returnValue = [po].[SP_TOP_VENDOR_RETURN_VALUE] @OrganizationId, @StartDate, @EndDate, @CurrencyCode", sqlParameters, cancellationToken);
            returnValue?.SetValue(parameterreturnValue.Value);
            return _;
        }
        public virtual async Task<List<SP_GET_VALUE_PURCHASE_PER_MONTH>> SP_GET_VALUE_PURCHASE_PER_MONTH_Async(Guid? OrganizationId,int Month, int Year, string CurrencyCode, NetDevPack.Domain.OutputParameter<int> returnValue = null, CancellationToken cancellationToken = default)
        {
            var parameterreturnValue = new SqlParameter
            {
                ParameterName = "returnValue",
                Direction = System.Data.ParameterDirection.Output,
                SqlDbType = System.Data.SqlDbType.Int,
            };

            var sqlParameters = new[]
            {
                new SqlParameter
                {
                    ParameterName = "OrganizationId",
                    Value = OrganizationId ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.UniqueIdentifier
                },
                new SqlParameter
                {
                    ParameterName = "Month",
                    Value = Month,
                    SqlDbType = System.Data.SqlDbType.Int
                },
                new SqlParameter
                {
                    ParameterName = "Year",
                    Value = Year,
                    SqlDbType = System.Data.SqlDbType.Int
                },
                new SqlParameter
                {
                    ParameterName = "CurrencyCode",
                    Value = CurrencyCode ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.VarChar
                },
                parameterreturnValue
            };
            var _ = await _context.SqlQueryAsync<SP_GET_VALUE_PURCHASE_PER_MONTH>("EXEC @returnValue = [po].[SP_GET_VALUE_PURCHASE_PER_MONTH] @OrganizationId,@Month, @Year, @CurrencyCode", sqlParameters, cancellationToken);
            returnValue?.SetValue(parameterreturnValue.Value);
            return _;
        }
        public virtual async Task<List<SP_SITUATION_PAYMENT_TOP_HIGHEST_VALUE_PO>> SP_SITUATION_PAYMENT_TOP_HIGHEST_VALUE_PO_Async(int Month, int Year, string CurrencyCode, NetDevPack.Domain.OutputParameter<int> returnValue = null, CancellationToken cancellationToken = default)
        {
            var parameterreturnValue = new SqlParameter
            {
                ParameterName = "returnValue",
                Direction = System.Data.ParameterDirection.Output,
                SqlDbType = System.Data.SqlDbType.Int,
            };

            var sqlParameters = new[]
            {
                new SqlParameter
                {
                    ParameterName = "Month",
                    Value = Month,
                    SqlDbType = System.Data.SqlDbType.Int
                },
                new SqlParameter
                {
                    ParameterName = "Year",
                    Value = Year,
                    SqlDbType = System.Data.SqlDbType.Int
                },
                new SqlParameter
                {
                    ParameterName = "CurrencyCode",
                    Value = CurrencyCode ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.VarChar
                },
                parameterreturnValue
            };
            var _ = await _context.SqlQueryAsync<SP_SITUATION_PAYMENT_TOP_HIGHEST_VALUE_PO>("EXEC @returnValue = [po].[SP_SITUATION_PAYMENT_TOP_HIGHEST_VALUE_PO] @Month, @Year, @CurrencyCode", sqlParameters, cancellationToken);
            returnValue?.SetValue(parameterreturnValue.Value);
            return _;
        }
        public virtual async Task<List<SP_COUNT_PURCHASEVALUE>> SP_COUNT_PURCHASEVALUE_Async(Guid? OrganizationId, string? CurrencyCode, int? Year, NetDevPack.Domain.OutputParameter<int> returnValue = null, CancellationToken cancellationToken = default)
        {
            var parameterreturnValue = new SqlParameter
            {
                ParameterName = "returnValue",
                Direction = System.Data.ParameterDirection.Output,
                SqlDbType = System.Data.SqlDbType.Int,
            };

            var sqlParameters = new[]
            {
                new SqlParameter
                {
                    ParameterName = "OrganizationId",
                    Value = OrganizationId ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.UniqueIdentifier
                },
                new SqlParameter
                {
                    ParameterName = "CurrencyCode",
                    Value = CurrencyCode ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.VarChar
                },
                new SqlParameter
                {
                    ParameterName = "Year",
                    Value = Year ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.Int
                },
                parameterreturnValue
            };
            var _ = await _context.SqlQueryAsync<SP_COUNT_PURCHASEVALUE>("EXEC @returnValue = [po].[SP_COUNT_PURCHASEVALUE] @OrganizationId, @CurrencyCode, @Year", sqlParameters, cancellationToken);
            returnValue?.SetValue(parameterreturnValue.Value);
            return _;
        }
        public virtual async Task<List<SpPurchaseOrderGetData>> spPurchaseOrderGetData(string JData, NetDevPack.Domain.OutputParameter<string> returnValue = null, CancellationToken cancellationToken = default)
        {
            var parameterreturnValue = new SqlParameter
            {
                ParameterName = "returnValue",
                Direction = System.Data.ParameterDirection.Output,
                SqlDbType = System.Data.SqlDbType.Int,
            };

            var sqlParameters = new[]
            {
                new SqlParameter
                {
                    ParameterName = "JData",
                     Value = JData ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.NVarChar
                },
                parameterreturnValue
            };
            var _ = await _context.SqlQueryAsync<SpPurchaseOrderGetData>("EXEC @returnValue = [po].[spPurchaseOrderGetData] @JData", sqlParameters, cancellationToken);
            returnValue?.SetValue(parameterreturnValue.Value);
            return _;
        }
        public virtual async Task<List<ConfigOption>> SYS_SP_GET_Option_Fixed(string data, NetDevPack.Domain.OutputParameter<string> returnValue = null, CancellationToken cancellationToken = default)
        {
            var parameterreturnValue = new SqlParameter
            {
                ParameterName = "returnValue",
                Direction = System.Data.ParameterDirection.Output,
                SqlDbType = System.Data.SqlDbType.Int,
            };

            var sqlParameters = new[]
            {
                new SqlParameter
                {
                    ParameterName = "JData",
                     Value = data ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.NVarChar
                },
                parameterreturnValue
            };
            var _ = await _context.SqlQueryAsync<ConfigOption>("EXEC @returnValue = [dbo].[SYS_SP_GET_Option_Fixed] @JData", sqlParameters, cancellationToken);
            returnValue?.SetValue(parameterreturnValue.Value);
            return _;
        }
        public virtual async Task<string> Get_Code(string data, NetDevPack.Domain.OutputParameter<string> returnValue = null, CancellationToken cancellationToken = default)
        {
            var parameterData = new SqlParameter
            {
                ParameterName = "DataResult",
                Size = int.MaxValue,
                Direction = ParameterDirection.InputOutput,
                Value = "",
                SqlDbType = SqlDbType.NVarChar,
            };
            var parameterreturnValue = new SqlParameter
            {
                ParameterName = "returnValue",
                Direction = System.Data.ParameterDirection.Output,
                SqlDbType = System.Data.SqlDbType.Int,
            };

            var sqlParameters = new[]
            {
                new SqlParameter
                {
                    ParameterName = "JData",
                     Value = data ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.NVarChar
                },
                parameterData,
                parameterreturnValue
            };
            var _ = await _context.Database.ExecuteSqlRawAsync("EXEC @returnValue = [po].[Get_Code] @JData, @DataResult output ", sqlParameters, cancellationToken);

            returnValue?.SetValue(parameterreturnValue.Value);
            return parameterData?.Value?.ToString() ?? "";
        }
        public virtual async Task<string> SP_GET_DATA_STORE(string data, string nameStore, string Option, NetDevPack.Domain.OutputParameter<string> returnValue = null, CancellationToken cancellationToken = default)
        {
            var parameterData = new SqlParameter
            {
                ParameterName = "DataResult",
                Size = int.MaxValue,
                Direction = ParameterDirection.InputOutput,
                Value = "",
                SqlDbType = SqlDbType.NVarChar,
            };
            var parameterreturnValue = new SqlParameter
            {
                ParameterName = "returnValue",
                Direction = System.Data.ParameterDirection.Output,
                SqlDbType = System.Data.SqlDbType.Int,
            };

            var sqlParameters = new[]
            {
                new SqlParameter
                {
                    ParameterName = "JData",
                     Value = data ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.NVarChar
                },
                new SqlParameter
                {
                    ParameterName = "JOption",
                    Value = Option ?? Convert.DBNull,
                    SqlDbType = SqlDbType.NVarChar
                },
                parameterData,
                parameterreturnValue
            };
            var _ = await _context.Database.ExecuteSqlRawAsync("EXEC @returnValue = "+nameStore+" @JData, @JOption, @DataResult out ", sqlParameters, cancellationToken);

            returnValue?.SetValue(parameterreturnValue.Value);
            return parameterData?.Value?.ToString() ?? "";
        }
        public virtual async Task<List<SYS_SP_GET_Table_DataViewsResult>> SYS_SP_GET_Table_ColumnsAsync(string jsonInput, NetDevPack.Domain.OutputParameter<int> returnValue = null, CancellationToken cancellationToken = default)
        {
            var parameterreturnValue = new SqlParameter
            {
                ParameterName = "returnValue",
                Direction = System.Data.ParameterDirection.Output,
                SqlDbType = System.Data.SqlDbType.Int,
            };

            var sqlParameters = new[]
            {
                new SqlParameter
                {
                    ParameterName = "jsonInput",
                    Size = int.MaxValue,
                    Value = jsonInput ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.NVarChar,
                },
                parameterreturnValue,
            };
            var _ = await _context.SqlQueryAsync<SYS_SP_GET_Table_DataViewsResult>("EXEC @returnValue = [dbo].[SYS_SP_GET_Table_Columns] @jsonInput = @jsonInput", sqlParameters, cancellationToken);

            returnValue?.SetValue(parameterreturnValue.Value);

            return _;
        }

        public virtual async Task<List<SYS_SP_GET_Table_DataViewsResult>> SYS_SP_GET_OptionConfigsAsync(string jsonInput, NetDevPack.Domain.OutputParameter<int> returnValue = null, CancellationToken cancellationToken = default)
        {
            var parameterreturnValue = new SqlParameter
            {
                ParameterName = "returnValue",
                Direction = System.Data.ParameterDirection.Output,
                SqlDbType = System.Data.SqlDbType.Int,
            };

            var sqlParameters = new[]
            {
                new SqlParameter
                {
                    ParameterName = "jsonInput",
                    Size = int.MaxValue,
                    Value = jsonInput ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.NVarChar,
                },
                parameterreturnValue,
            };
            var _ = await _context.SqlQueryAsync<SYS_SP_GET_Table_DataViewsResult>("EXEC @returnValue = [dbo].[SYS_SP_GET_OptionConfigs] @jsonInput = @jsonInput", sqlParameters, cancellationToken);

            returnValue?.SetValue(parameterreturnValue.Value);

            return _;
        }

        public virtual async Task<List<SYS_SP_GET_Table_DataViewsResult>> SYS_SP_GET_Table_DataViewsAsync(string jsonInput, NetDevPack.Domain.OutputParameter<int> returnValue = null, CancellationToken cancellationToken = default)
        {
            var parameterreturnValue = new SqlParameter
            {
                ParameterName = "returnValue",
                Direction = System.Data.ParameterDirection.Output,
                SqlDbType = System.Data.SqlDbType.Int,
            };

            var sqlParameters = new[]
            {
                new SqlParameter
                {
                    ParameterName = "jsonInput",
                    Size = int.MaxValue,
                    Value = jsonInput ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.NVarChar,
                },
                parameterreturnValue,
            };
            var _ = await _context.SqlQueryAsync<SYS_SP_GET_Table_DataViewsResult>("EXEC @returnValue = [dbo].[SYS_SP_GET_Table_DataViews] @jsonInput = @jsonInput", sqlParameters, cancellationToken);

            returnValue?.SetValue(parameterreturnValue.Value);

            return _;
        }

        public virtual async Task<List<SP_GET_COUNT_RECORD_MENU>> SP_GET_COUNT_RECORD_MENU(string jsonInput, EA.NetDevPack.Domain.OutputParameter<int> returnValue = null, CancellationToken cancellationToken = default)
        {
            var parameterreturnValue = new SqlParameter
            {
                ParameterName = "returnValue",
                Direction = System.Data.ParameterDirection.Output,
                SqlDbType = System.Data.SqlDbType.Int,
            };

            var sqlParameters = new[]
            {
                new SqlParameter
                {
                    ParameterName = "jsonInput",
                    Size = int.MaxValue,
                    Value = jsonInput ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.NVarChar,
                },
                parameterreturnValue,
            };
            var _ = await _context.SqlQueryAsync<SP_GET_COUNT_RECORD_MENU>("EXEC @returnValue = [dbo].[SP_GET_COUNT_RECORD_MENU] @jsonInput = @jsonInput", sqlParameters, cancellationToken);

            returnValue?.SetValue(parameterreturnValue.Value);

            return _;
        }

        public virtual async Task<int> spUpdateAction(string Action, string Screen, string JData, string JDetail, NetDevPack.Domain.OutputParameter<string> Error, NetDevPack.Domain.OutputParameter<string> returnValue = null, CancellationToken cancellationToken = default)
        {
            var parameterError = new SqlParameter
            {
                ParameterName = "Error",
                Size = 500,
                Direction = ParameterDirection.InputOutput,
                Value = Error?._value ?? Convert.DBNull,
                SqlDbType = SqlDbType.NVarChar,
            };
            var parameterreturnValue = new SqlParameter
            {
                ParameterName = "returnValue",
                Direction = System.Data.ParameterDirection.Output,
                SqlDbType = System.Data.SqlDbType.Int,
            };

            var sqlParameters = new[]
            {
                new SqlParameter
                {
                    ParameterName = "Action",
                    Size = 100,
                    Value = Action ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.VarChar,
                },
                new SqlParameter
                {
                    ParameterName = "Screen",
                    Size = 100,
                    Value = Screen ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.VarChar,
                },
                new SqlParameter
                {
                    ParameterName = "JData",
                    Size = -1,
                    Value = JData ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.NVarChar,
                },
                new SqlParameter
                {
                    ParameterName = "JDetail",
                    Size = -1,
                    Value = JDetail ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.NVarChar,
                },
                parameterError,
                parameterreturnValue,
            };
            var _ = await _context.Database.ExecuteSqlRawAsync("EXEC @returnValue = [po].[spUpdateAction] @Action, @Screen, @JData, @JDetail,@Error OUTPUT", sqlParameters, cancellationToken);

            Error.SetValue(parameterError.Value);
            returnValue?.SetValue(parameterreturnValue.Value);

            return _;
        }
        public virtual async Task<int> RequestEditCancelAction(string Action, string JData, NetDevPack.Domain.OutputParameter<string> Error, NetDevPack.Domain.OutputParameter<string> returnValue = null, CancellationToken cancellationToken = default)
        {
            var parameterError = new SqlParameter
            {
                ParameterName = "Error",
                Size = 500,
                Direction = ParameterDirection.InputOutput,
                Value = Error?._value ?? Convert.DBNull,
                SqlDbType = SqlDbType.NVarChar,
            };
            var parameterreturnValue = new SqlParameter
            {
                ParameterName = "returnValue",
                Direction = System.Data.ParameterDirection.Output,
                SqlDbType = System.Data.SqlDbType.Int,
            };

            var sqlParameters = new[]
            {
                new SqlParameter
                {
                    ParameterName = "Action",
                    Size = 10,
                    Value = Action ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.VarChar,
                },
                new SqlParameter
                {
                    ParameterName = "JData",
                    Size = -1,
                    Value = JData ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.NVarChar,
                },
                parameterError,
                parameterreturnValue,
            };
            var _ = await _context.Database.ExecuteSqlRawAsync("EXEC @returnValue = [po].[RequestEditCancelAction] @Action, @JData,@Error OUTPUT", sqlParameters, cancellationToken);

            Error.SetValue(parameterError.Value);
            returnValue?.SetValue(parameterreturnValue.Value);

            return _;
        }

        public virtual async Task<int> sys_tableconfig_Insert_Update_DeleteAsync(string Action, string JData, string JDetail, NetDevPack.Domain.OutputParameter<string> Error, NetDevPack.Domain.OutputParameter<string> returnValue = null, CancellationToken cancellationToken = default)
        {
            var parameterError = new SqlParameter
            {
                ParameterName = "Error",
                Size = 500,
                Direction = ParameterDirection.InputOutput,
                Value = Error?._value ?? Convert.DBNull,
                SqlDbType = SqlDbType.NVarChar,
            };
            var parameterreturnValue = new SqlParameter
            {
                ParameterName = "returnValue",
                Direction = System.Data.ParameterDirection.Output,
                SqlDbType = System.Data.SqlDbType.Int,
            };

            var sqlParameters = new[]
            {
                new SqlParameter
                {
                    ParameterName = "Action",
                    Size = 10,
                    Value = Action ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.VarChar,
                },
                new SqlParameter
                {
                    ParameterName = "JData",
                    Size = -1,
                    Value = JData ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.NVarChar,
                },
                new SqlParameter
                {
                    ParameterName = "JDetail",
                    Value = JDetail ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.NText,
                },
                parameterError,
                parameterreturnValue,
            };
            var _ = await _context.Database.ExecuteSqlRawAsync("EXEC @returnValue = [dbo].[sys_tableconfig_Insert_Update_Delete] @Action, @JData,@JDetail,@Error OUTPUT", sqlParameters, cancellationToken);

            Error.SetValue(parameterError.Value);
            returnValue?.SetValue(parameterreturnValue.Value);

            return _;
        }

        public virtual async Task<int> sys_optionconfig_Insert_Update_DeleteAsync(string Action, string JData, NetDevPack.Domain.OutputParameter<string> Error, NetDevPack.Domain.OutputParameter<string> returnValue = null, CancellationToken cancellationToken = default)
        {
            var parameterError = new SqlParameter
            {
                ParameterName = "Error",
                Size = 500,
                Direction = ParameterDirection.InputOutput,
                Value = Error?._value ?? Convert.DBNull,
                SqlDbType = SqlDbType.NVarChar,
            };
            var parameterreturnValue = new SqlParameter
            {
                ParameterName = "returnValue",
                Direction = System.Data.ParameterDirection.Output,
                SqlDbType = System.Data.SqlDbType.Int,
            };

            var sqlParameters = new[]
            {
                new SqlParameter
                {
                    ParameterName = "Action",
                    Size = 10,
                    Value = Action ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.VarChar,
                },
                new SqlParameter
                {
                    ParameterName = "JData",
                    Size = -1,
                    Value = JData ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.NVarChar,
                },
                parameterError,
                parameterreturnValue,
            };
            var _ = await _context.Database.ExecuteSqlRawAsync("EXEC @returnValue = [dbo].[sys_optionconfig_Insert_Update_Delete] @Action, @JData,@Error OUTPUT", sqlParameters, cancellationToken);

            Error.SetValue(parameterError.Value);
            returnValue?.SetValue(parameterreturnValue.Value);

            return _;
        }
        public virtual async Task<int> ImportWarehouseAction(string Action, string JData, string JDetails, NetDevPack.Domain.OutputParameter<string> Error, NetDevPack.Domain.OutputParameter<string> returnValue = null, CancellationToken cancellationToken = default)
        {
            var parameterError = new SqlParameter
            {
                ParameterName = "Error",
                Size = 500,
                Direction = ParameterDirection.InputOutput,
                Value = Error?._value ?? Convert.DBNull,
                SqlDbType = SqlDbType.NVarChar,
            };
            var parameterreturnValue = new SqlParameter
            {
                ParameterName = "returnValue",
                Direction = System.Data.ParameterDirection.Output,
                SqlDbType = System.Data.SqlDbType.Int,
            };

            var sqlParameters = new[]
            {
                new SqlParameter
                {
                    ParameterName = "Action",
                    Size = 10,
                    Value = Action ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.VarChar,
                },
                new SqlParameter
                {
                    ParameterName = "JData",
                    Size = -1,
                    Value = JData ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.NVarChar,
                },
                new SqlParameter
                {
                    ParameterName = "JDetail",
                    Size = -1,
                    Value = JData ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.NVarChar,
                },
                parameterError,
                parameterreturnValue,
            };
            var _ = await _context.Database.ExecuteSqlRawAsync("EXEC @returnValue = [dbo].[ImportWarehouseAction] @Action, @JData, @JDetail, @Error OUTPUT", sqlParameters, cancellationToken);

            Error.SetValue(parameterError.Value);
            returnValue?.SetValue(parameterreturnValue.Value);

            return _;
        }
        public async Task<int> ReportStoreLoadNowAsync(string? Data, string storeName, NetDevPack.Domain.OutputParameter<int> returnValue = null, CancellationToken cancellationToken = default)
        {
            var parameterreturnValue = new SqlParameter
            {
                ParameterName = "returnValue",
                Direction = ParameterDirection.Output,
                SqlDbType = SqlDbType.Int,
            };
            var sqlParameters = new[]
            {
                new SqlParameter
                {
                    ParameterName = "Data",
                    Value = Data ?? Convert.DBNull,
                    SqlDbType = SqlDbType.NVarChar,
                    Size= 8000,
                },
                parameterreturnValue,
            };
            var _ = await _context.Database.ExecuteSqlRawAsync($"EXEC @returnValue = [po].[{storeName}] @Data", sqlParameters, cancellationToken);
            returnValue?.SetValue(parameterreturnValue.Value);

            return _;
        }

        public virtual async Task<List<SYS_SETTING_DYNAMIC_COLUMN_GETSResult>> SYS_SETTING_DYNAMIC_COLUMN_GETSAsync(string StateId, Guid? OrganizationGuid, NetDevPack.Domain.OutputParameter<int> returnValue = null, CancellationToken cancellationToken = default)
        {
            var parameterreturnValue = new SqlParameter
            {
                ParameterName = "returnValue",
                Direction = System.Data.ParameterDirection.Output,
                SqlDbType = System.Data.SqlDbType.Int,
            };

            var sqlParameters = new[]
            {
                new SqlParameter
                {
                    ParameterName = "StateId",
                    Size = 100,
                    Value = StateId ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.NVarChar,
                },
                new SqlParameter
                {
                    ParameterName = "OrganizationGuid",
                    Value = OrganizationGuid ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.UniqueIdentifier,
                },
                parameterreturnValue,
            };
            var _ = await _context.SqlQueryAsync<SYS_SETTING_DYNAMIC_COLUMN_GETSResult>("EXEC @returnValue = [dbo].[SYS_SETTING_DYNAMIC_COLUMN_GETS] @StateId = @StateId, @OrganizationGuid = @OrganizationGuid", sqlParameters, cancellationToken);

            returnValue?.SetValue(parameterreturnValue.Value);

            return _;
        }

        public virtual async Task<int> SYS_SETTING_DYNAMIC_COLUMN_INOUTAsync(DataTable TableColumn, Guid? CreatedBy, string CreatedByName, DateTime? CreatedDate, Guid? OrganizationGuid, string Type, NetDevPack.Domain.OutputParameter<int> returnValue = null, CancellationToken cancellationToken = default)
        {
            var parameterreturnValue = new SqlParameter
            {
                ParameterName = "returnValue",
                Direction = System.Data.ParameterDirection.Output,
                SqlDbType = System.Data.SqlDbType.Int,
            };

            var sqlParameters = new[]
            {
                new SqlParameter
                {
                    ParameterName = "TableColumn",
                    Value = TableColumn ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.Structured,
                    TypeName = "[dbo].[Type_sys_dynamic_column]",
                },
                new SqlParameter
                {
                    ParameterName = "CreatedBy",
                    Value = CreatedBy ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.UniqueIdentifier,
                },
                new SqlParameter
                {
                    ParameterName = "CreatedByName",
                    Size = 500,
                    Value = CreatedByName ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.NVarChar,
                },
                new SqlParameter
                {
                    ParameterName = "CreatedDate",
                    Value = CreatedDate ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.DateTime,
                },
                new SqlParameter
                {
                    ParameterName = "OrganizationGuid",
                    Value = OrganizationGuid ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.UniqueIdentifier,
                },
                new SqlParameter
                {
                    ParameterName = "Type",
                    Size = 100,
                    Value = Type ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.NVarChar,
                },
                parameterreturnValue,
            };
            var _ = await _context.Database.ExecuteSqlRawAsync("EXEC @returnValue = [dbo].[SYS_SETTING_DYNAMIC_COLUMN_INOUT] @TableColumn = @TableColumn, @CreatedBy = @CreatedBy, @CreatedByName = @CreatedByName, @CreatedDate = @CreatedDate, @OrganizationGuid = @OrganizationGuid, @Type = @Type", sqlParameters, cancellationToken);

            returnValue?.SetValue(parameterreturnValue.Value);

            return _;
        }

        public virtual async Task<List<SYS_SP_GET_Table_DataViewsResult>> spPurchaseOrderGetDataJson(string JData, NetDevPack.Domain.OutputParameter<string> returnValue = null, CancellationToken cancellationToken = default)
        {
            var parameterreturnValue = new SqlParameter
            {
                ParameterName = "returnValue",
                Direction = System.Data.ParameterDirection.Output,
                SqlDbType = System.Data.SqlDbType.Int,
            };

            var sqlParameters = new[]
            {
                new SqlParameter
                {
                    ParameterName = "JData",
                     Value = JData ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.NVarChar
                },
                parameterreturnValue
            };
            var _ = await _context.SqlQueryAsync<SYS_SP_GET_Table_DataViewsResult>("EXEC @returnValue = [po].[spPurchaseOrderGetDataJson] @JData", sqlParameters, cancellationToken);
            returnValue?.SetValue(parameterreturnValue.Value);
            return _;
        }
        public virtual async Task<int> SYS_SETTING_HELP_ADDAsync(DataTable TableColumn, Guid? CreatedBy, string CreatedByName, DateTime? CreatedDate, Guid? OrganizationGuid, NetDevPack.Domain.OutputParameter<int> returnValue = null, CancellationToken cancellationToken = default)
        {
            var parameterreturnValue = new SqlParameter
            {
                ParameterName = "returnValue",
                Direction = System.Data.ParameterDirection.Output,
                SqlDbType = System.Data.SqlDbType.Int,
            };

            var sqlParameters = new[]
            {
                new SqlParameter
                {
                    ParameterName = "TableColumn",
                    Value = TableColumn ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.Structured,
                    TypeName = "[dbo].[Type_sys_help_configs]",
                },
                new SqlParameter
                {
                    ParameterName = "CreatedBy",
                    Value = CreatedBy ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.UniqueIdentifier,
                },
                new SqlParameter
                {
                    ParameterName = "CreatedByName",
                    Size = 500,
                    Value = CreatedByName ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.NVarChar,
                },
                new SqlParameter
                {
                    ParameterName = "CreatedDate",
                    Value = CreatedDate ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.DateTime,
                },
                new SqlParameter
                {
                    ParameterName = "OrganizationGuid",
                    Value = OrganizationGuid ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.UniqueIdentifier,
                },
                parameterreturnValue,
            };
            var _ = await _context.Database.ExecuteSqlRawAsync("EXEC @returnValue = [dbo].[SYS_SETTING_HELP_ADD] @TableColumn = @TableColumn, @CreatedBy = @CreatedBy, @CreatedByName = @CreatedByName, @CreatedDate = @CreatedDate, @OrganizationGuid = @OrganizationGuid", sqlParameters, cancellationToken);

            returnValue?.SetValue(parameterreturnValue.Value);

            return _;
        }

        public virtual async Task<int> SYS_SETTING_HELP_DELETEAsync(Guid? Id, Guid? UpdatedBy, string UpdatedByName, DateTime? UpdatedDate, Guid? OrganizationGuid, NetDevPack.Domain.OutputParameter<int> returnValue = null, CancellationToken cancellationToken = default)
        {
            var parameterreturnValue = new SqlParameter
            {
                ParameterName = "returnValue",
                Direction = System.Data.ParameterDirection.Output,
                SqlDbType = System.Data.SqlDbType.Int,
            };

            var sqlParameters = new[]
            {
                new SqlParameter
                {
                    ParameterName = "Id",
                    Value = Id ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.UniqueIdentifier,
                },
                new SqlParameter
                {
                    ParameterName = "UpdatedBy",
                    Value = UpdatedBy ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.UniqueIdentifier,
                },
                new SqlParameter
                {
                    ParameterName = "UpdatedByName",
                    Size = 500,
                    Value = UpdatedByName ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.NVarChar,
                },
                new SqlParameter
                {
                    ParameterName = "UpdatedDate",
                    Value = UpdatedDate ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.DateTime,
                },
                new SqlParameter
                {
                    ParameterName = "OrganizationGuid",
                    Value = OrganizationGuid ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.UniqueIdentifier,
                },
                parameterreturnValue,
            };
            var _ = await _context.Database.ExecuteSqlRawAsync("EXEC @returnValue = [dbo].[SYS_SETTING_HELP_DELETE] @Id = @Id, @UpdatedBy = @UpdatedBy, @UpdatedByName = @UpdatedByName, @UpdatedDate = @UpdatedDate, @OrganizationGuid = @OrganizationGuid", sqlParameters, cancellationToken);

            returnValue?.SetValue(parameterreturnValue.Value);

            return _;
        }

        public virtual async Task<List<SYS_SETTING_HELP_GETSResult>> SYS_SETTING_HELP_GETSAsync(string StateId, Guid? OrganizationGuid, string Version, string ModuleCode, string Code, string Action, string Type, NetDevPack.Domain.OutputParameter<int> returnValue = null, CancellationToken cancellationToken = default)
        {
            var parameterreturnValue = new SqlParameter
            {
                ParameterName = "returnValue",
                Direction = System.Data.ParameterDirection.Output,
                SqlDbType = System.Data.SqlDbType.Int,
            };

            var sqlParameters = new[]
            {
                new SqlParameter
                {
                    ParameterName = "StateId",
                    Size = 100,
                    Value = StateId ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.NVarChar,
                },
                new SqlParameter
                {
                    ParameterName = "OrganizationGuid",
                    Value = OrganizationGuid ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.UniqueIdentifier,
                },
                new SqlParameter
                {
                    ParameterName = "Version",
                    Size = 100,
                    Value = Version ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.NVarChar,
                },
                new SqlParameter
                {
                    ParameterName = "ModuleCode",
                    Size = 40,
                    Value = ModuleCode ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.NVarChar,
                },
                new SqlParameter
                {
                    ParameterName = "Code",
                    Size = 500,
                    Value = Code ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.NVarChar,
                },
                new SqlParameter
                {
                    ParameterName = "Action",
                    Size = 40,
                    Value = Action ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.NVarChar,
                },
                new SqlParameter
                {
                    ParameterName = "Type",
                    Size = -1,
                    Value = Type ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.NVarChar,
                },
                parameterreturnValue,
            };
            var _ = await _context.SqlQueryAsync<SYS_SETTING_HELP_GETSResult>("EXEC @returnValue = [dbo].[SYS_SETTING_HELP_GETS] @StateId = @StateId, @OrganizationGuid = @OrganizationGuid, @Version = @Version, @ModuleCode = @ModuleCode, @Code = @Code, @Action = @Action, @Type = @Type", sqlParameters, cancellationToken);

            returnValue?.SetValue(parameterreturnValue.Value);

            return _;
        }

        public virtual async Task<int> SYS_SETTING_HELP_UPDATEAsync(DataTable TableColumn, Guid? UpdatedBy, string UpdatedByName, DateTime? UpdatedDate, Guid? OrganizationGuid, NetDevPack.Domain.OutputParameter<int> returnValue = null, CancellationToken cancellationToken = default)
        {
            var parameterreturnValue = new SqlParameter
            {
                ParameterName = "returnValue",
                Direction = System.Data.ParameterDirection.Output,
                SqlDbType = System.Data.SqlDbType.Int,
            };

            var sqlParameters = new[]
            {
                new SqlParameter
                {
                    ParameterName = "TableColumn",
                    Value = TableColumn ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.Structured,
                    TypeName = "[dbo].[Type_sys_help_configs]",
                },
                new SqlParameter
                {
                    ParameterName = "UpdatedBy",
                    Value = UpdatedBy ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.UniqueIdentifier,
                },
                new SqlParameter
                {
                    ParameterName = "UpdatedByName",
                    Size = 500,
                    Value = UpdatedByName ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.NVarChar,
                },
                new SqlParameter
                {
                    ParameterName = "UpdatedDate",
                    Value = UpdatedDate ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.DateTime,
                },
                new SqlParameter
                {
                    ParameterName = "OrganizationGuid",
                    Value = OrganizationGuid ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.UniqueIdentifier,
                },
                parameterreturnValue,
            };
            var _ = await _context.Database.ExecuteSqlRawAsync("EXEC @returnValue = [dbo].[SYS_SETTING_HELP_UPDATE] @TableColumn = @TableColumn, @UpdatedBy = @UpdatedBy, @UpdatedByName = @UpdatedByName, @UpdatedDate = @UpdatedDate, @OrganizationGuid = @OrganizationGuid", sqlParameters, cancellationToken);

            returnValue?.SetValue(parameterreturnValue.Value);

            return _;
        }
        public virtual async Task<string> SYS_SETTING_GROUP_GETS(NetDevPack.Domain.OutputParameter<string> returnValue = null, CancellationToken cancellationToken = default)
        {
            var parameterData = new SqlParameter
            {
                ParameterName = "DataResult",
                Size = int.MaxValue,
                Direction = ParameterDirection.InputOutput,
                Value = "",
                SqlDbType = SqlDbType.NVarChar,
            };

            var parameterreturnValue = new SqlParameter
            {
                ParameterName = "returnValue",
                Direction = System.Data.ParameterDirection.Output,
                SqlDbType = System.Data.SqlDbType.Int,
            };

            var sqlParameters = new[]
            {
          parameterData,
          parameterreturnValue,
      };
            var _ = await _context.Database.ExecuteSqlRawAsync("EXEC @returnValue = [dbo].[SYS_SETTING_GROUP_GETS] @DataResult OUTPUT", sqlParameters, cancellationToken);

            returnValue?.SetValue(parameterreturnValue.Value);

            return parameterData?.Value?.ToString() ?? "";
        }

        public virtual async Task<string> SYS_SETTING_CONFIG_BY_GROUP_GETS(Guid GroupId, NetDevPack.Domain.OutputParameter<string> returnValue = null, CancellationToken cancellationToken = default)
        {
            var parameterDataResult = new SqlParameter
            {
                ParameterName = "DataResult",
                Size = int.MaxValue,
                Direction = ParameterDirection.InputOutput,
                Value = "",
                SqlDbType = SqlDbType.NVarChar,
            };

            var parameterreturnValue = new SqlParameter
            {
                ParameterName = "returnValue",
                Direction = ParameterDirection.Output,
                SqlDbType = SqlDbType.Int,
            };

            var sqlParameters = new[]
            {
                new SqlParameter
                {
                    ParameterName = "GroupId",
                    Value = GroupId,
                    SqlDbType = SqlDbType.UniqueIdentifier,
                },
                parameterDataResult,
                parameterreturnValue,
            };
            var _ = await _context.Database.ExecuteSqlRawAsync("EXEC @returnValue = [dbo].[SYS_SETTING_CONFIG_BY_GROUP_GETS] @GroupId, @DataResult OUTPUT", sqlParameters, cancellationToken);

            returnValue?.SetValue(parameterreturnValue.Value);

            return parameterDataResult?.Value?.ToString() ?? "";
        }
        public virtual async Task<string> SYS_SETTING_CONFIG_GETS(NetDevPack.Domain.OutputParameter<string> returnValue = null, CancellationToken cancellationToken = default)
        {
            var parameterDataResult = new SqlParameter
            {
                ParameterName = "DataResult",
                Size = int.MaxValue,
                Direction = ParameterDirection.InputOutput,
                Value = "",
                SqlDbType = SqlDbType.NVarChar,
            };

            var parameterreturnValue = new SqlParameter
            {
                ParameterName = "returnValue",
                Direction = ParameterDirection.Output,
                SqlDbType = SqlDbType.Int,
            };

            var sqlParameters = new[]
                {
                parameterDataResult,
                parameterreturnValue,
                };
            var _ = await _context.Database.ExecuteSqlRawAsync("EXEC @returnValue = [dbo].[SYS_SETTING_CONFIG_GETS] @DataResult OUTPUT", sqlParameters, cancellationToken);

            returnValue?.SetValue(parameterreturnValue.Value);

            return parameterDataResult?.Value?.ToString() ?? "";
        }

        public virtual async Task<string> SP_GET_Reference_PurchaseOrderAsync(string JData, NetDevPack.Domain.OutputParameter<string> DataResult, NetDevPack.Domain.OutputParameter<int> returnValue = null, CancellationToken cancellationToken = default)
        {
            var parameterDataResult = new SqlParameter
            {
                ParameterName = "DataResult",
                Size = -1,
                Direction = System.Data.ParameterDirection.InputOutput,
                Value = DataResult?._value ?? Convert.DBNull,
                SqlDbType = System.Data.SqlDbType.NVarChar,
            };
            var parameterreturnValue = new SqlParameter
            {
                ParameterName = "returnValue",
                Direction = System.Data.ParameterDirection.Output,
                SqlDbType = System.Data.SqlDbType.Int,
            };

            var sqlParameters = new[]
            {
                new SqlParameter
                {
                    ParameterName = "JData",
                    Size = -1,
                    Value = JData ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.NVarChar,
                },
                parameterDataResult,
                parameterreturnValue,
            };
            var _ = await _context.Database.ExecuteSqlRawAsync("EXEC @returnValue = [po].[SP_GET_Reference_PurchaseOrder] @JData = @JData, @DataResult = @DataResult OUTPUT", sqlParameters, cancellationToken);

            DataResult?.SetValue(parameterDataResult.Value);
            returnValue?.SetValue(parameterreturnValue.Value);
            return parameterDataResult?.Value?.ToString() ?? "";
        }


        public virtual async Task<int> spAction_Add_Edit_Del(string Screen, string Action, string JData, string JListPurchaseProduct, string ListRequestMappingOrder, string ListExpectedDelivery, string ListInvoice, string ListPaymentPlan, string ListPurchaseCost, string ListReceiptGood, NetDevPack.Domain.OutputParameter<string> Error, NetDevPack.Domain.OutputParameter<string> returnValue = null, CancellationToken cancellationToken = default)
        {
            var parameterError = new SqlParameter
            {
                ParameterName = "Error",
                Size = -1,
                Direction = ParameterDirection.InputOutput,
                Value = Error?._value ?? Convert.DBNull,
                SqlDbType = SqlDbType.NVarChar,
            };
            var parameterreturnValue = new SqlParameter
            {
                ParameterName = "returnValue",
                Direction = System.Data.ParameterDirection.Output,
                SqlDbType = System.Data.SqlDbType.Int,
            };

            var sqlParameters = new[]
            {
                new SqlParameter
                {
                    ParameterName = "Screen",
                    Size = 100,
                    Value = Screen ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.VarChar,
                },
                 new SqlParameter
                {
                    ParameterName = "Action",
                    Size = 100,
                    Value = Action ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.VarChar,
                },
                new SqlParameter
                {
                    ParameterName = "JData",
                    Size = -1,
                    Value = JData ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.NVarChar,
                },
                new SqlParameter
                {
                    ParameterName = "JListPurchaseProduct",
                    Size = -1,
                    Value = JListPurchaseProduct ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.NVarChar,
                },
                new SqlParameter
                {
                    ParameterName = "ListRequestMappingOrder",
                    Size = -1,
                    Value = ListRequestMappingOrder ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.NVarChar,
                },
                new SqlParameter
                {
                    ParameterName = "ListExpectedDelivery",
                    Size = -1,
                    Value = ListExpectedDelivery ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.NVarChar,
                },
                new SqlParameter
                {
                    ParameterName = "ListInvoice",
                    Size = -1,
                    Value = ListInvoice ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.NVarChar,
                },
                new SqlParameter
                {
                    ParameterName = "ListPaymentPlan",
                    Size = -1,
                    Value = ListPaymentPlan ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.NVarChar,
                },
                new SqlParameter
                {
                    ParameterName = "ListPurchaseCost",
                    Size = -1,
                    Value = ListPurchaseCost ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.NVarChar,
                },
                new SqlParameter
                {
                    ParameterName = "ListReceiptGood",
                    Size = -1,
                    Value = ListReceiptGood ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.NVarChar,
                },
                parameterError,
                parameterreturnValue,
            };
            var _ = await _context.Database.ExecuteSqlRawAsync("EXEC @returnValue = [po].[spAction_Add_Edit_Del] @Screen, @Action, @JData, @JListPurchaseProduct, @ListRequestMappingOrder, @ListExpectedDelivery, @ListInvoice, @ListPaymentPlan, @ListPurchaseCost, @ListReceiptGood,@Error OUTPUT", sqlParameters, cancellationToken);

            Error.SetValue(parameterError.Value);
            returnValue?.SetValue(parameterreturnValue.Value);

            return _;
        }

        public virtual async Task<List<SYS_SETTING_DYNAMIC_CHECK_DATA_OPTION_COLUMNResult>> SYS_SETTING_DYNAMIC_CHECK_DATA_OPTION_COLUMN_FIRSTAsync(string StateId, NetDevPack.Domain.OutputParameter<int> returnValue = null, CancellationToken cancellationToken = default)
        {
            var parameterreturnValue = new SqlParameter
            {
                ParameterName = "returnValue",
                Direction = System.Data.ParameterDirection.Output,
                SqlDbType = System.Data.SqlDbType.Int,
            };

            var sqlParameters = new[]
            {
                new SqlParameter
                {
                    ParameterName = "StateId",
                    Size = 300,
                    Value = StateId ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.NVarChar,
                },
                parameterreturnValue,
            };

            var _ = await _context.SqlQueryAsync<SYS_SETTING_DYNAMIC_CHECK_DATA_OPTION_COLUMNResult>(
                "EXEC @returnValue = [dbo].[SYS_SETTING_DYNAMIC_CHECK_DATA_OPTION_COLUMN] @StateId = @StateId",
                sqlParameters,
                cancellationToken);

            returnValue?.SetValue(parameterreturnValue.Value);

            return _;
        }

        public virtual async Task<List<SYS_SETTING_DYNAMIC_GENERATE_DATA_OPTION_COLUMNResult>> SYS_SETTING_DYNAMIC_GENERATE_DATA_OPTION_COLUMNAsync(
            string StateId,
            NetDevPack.Domain.OutputParameter<int> returnValue = null,
            CancellationToken cancellationToken = default)
        {
            var parameterreturnValue = new SqlParameter
            {
                ParameterName = "returnValue",
                Direction = System.Data.ParameterDirection.Output,
                SqlDbType = System.Data.SqlDbType.Int,
            };

            var sqlParameters = new[]
            {
                new SqlParameter
                {
                    ParameterName = "StateId",
                    Size = 300,
                    Value = StateId ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.NVarChar,
                },
                parameterreturnValue,
            };

            var _ = await _context.SqlQueryAsync<SYS_SETTING_DYNAMIC_GENERATE_DATA_OPTION_COLUMNResult>(
                "EXEC @returnValue = [dbo].[SYS_SETTING_DYNAMIC_GENERATE_DATA_OPTION_COLUMN] @StateId = @StateId",
                sqlParameters,
                cancellationToken);

            returnValue?.SetValue(parameterreturnValue.Value);

            return _;
        }

        public virtual async Task<int> SYS_SETTING_DYNAMIC_COLUMN_SYNC_JSONAsync(
            string JData,
            Guid? CreatedBy,
            string CreatedByName,
            DateTime? CreatedDate,
            Guid? OrganizationGuid,
            string StateId,
            NetDevPack.Domain.OutputParameter<int> returnValue = null,
            CancellationToken cancellationToken = default)
            {
                var parameterreturnValue = new SqlParameter
                {
                    ParameterName = "returnValue",
                    Direction = System.Data.ParameterDirection.Output,
                    SqlDbType = System.Data.SqlDbType.Int,
                };

                var sqlParameters = new[]
                {
                    new SqlParameter
                    {
                        ParameterName = "JData",
                        Value = string.IsNullOrEmpty(JData) ? Convert.DBNull : JData,
                        SqlDbType = System.Data.SqlDbType.NVarChar,
                        Size = -1 // Tương đương với NVARCHAR(MAX)
                    },
                    new SqlParameter
                    {
                        ParameterName = "CreatedBy",
                        Value = CreatedBy ?? Convert.DBNull,
                        SqlDbType = System.Data.SqlDbType.UniqueIdentifier,
                    },
                    new SqlParameter
                    {
                        ParameterName = "CreatedByName",
                        Size = 500,
                        Value = CreatedByName ?? Convert.DBNull,
                        SqlDbType = System.Data.SqlDbType.NVarChar,
                    },
                    new SqlParameter
                    {
                        ParameterName = "CreatedDate",
                        Value = CreatedDate ?? Convert.DBNull,
                        SqlDbType = System.Data.SqlDbType.DateTime,
                    },
                    new SqlParameter
                    {
                        ParameterName = "OrganizationGuid",
                        Value = OrganizationGuid ?? Convert.DBNull,
                        SqlDbType = System.Data.SqlDbType.UniqueIdentifier,
                    },
                    new SqlParameter
                    {
                        ParameterName = "StateId",
                        Value = StateId ?? Convert.DBNull,
                        SqlDbType = System.Data.SqlDbType.NVarChar,
                    },
                    parameterreturnValue,
                };

            var _ = await _context.Database.ExecuteSqlRawAsync(
                "EXEC @returnValue = [dbo].[SYS_SETTING_DYNAMIC_COLUMN_SYNC_JSON] " +
                "@CreatedBy = @CreatedBy, " +
                "@CreatedByName = @CreatedByName, " +
                "@CreatedDate = @CreatedDate, " +
                "@OrganizationGuid = @OrganizationGuid, " + 
                "@StateId = @StateId, " + 
                "@JData = @JData",
                sqlParameters,
                cancellationToken);

            returnValue?.SetValue(parameterreturnValue.Value);

            return _;
        }

        public virtual async Task<List<SYS_API_SOURCE_GET_COMBOBOXResult>> SYS_API_SOURCE_GET_COMBOBOXAsync(NetDevPack.Domain.OutputParameter<int> returnValue = null, CancellationToken cancellationToken = default)
        {
            var parameterreturnValue = new SqlParameter
            {
                ParameterName = "returnValue",
                Direction = System.Data.ParameterDirection.Output,
                SqlDbType = System.Data.SqlDbType.Int,
            };

            var sqlParameters = new[]
            {
                parameterreturnValue
            };

            // Gọi Store Procedure và map vào class Result
            var _ = await _context.SqlQueryAsync<SYS_API_SOURCE_GET_COMBOBOXResult>(
                "EXEC @returnValue = [dbo].[SYS_API_SOURCE_GET_COMBOBOX]",
                sqlParameters,
                cancellationToken);

            returnValue?.SetValue(parameterreturnValue.Value);

            return _;
        }
        #region Base
        public virtual async Task<JsonResult> JsonResultAsync(string procedureName, string jsonInput, CancellationToken cancellationToken = default)
        {
            await using var conn = _context.Database.GetDbConnection();

            if (conn.State != ConnectionState.Open)
                await conn.OpenAsync(cancellationToken);

            await using var cmd = conn.CreateCommand();

            cmd.CommandText = procedureName;
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@JsonInput", SqlDbType.NVarChar, -1)
            {
                Value = (object?)jsonInput ?? DBNull.Value
            });

            var pJsonOutput = new SqlParameter("@JsonOutput", SqlDbType.NVarChar, -1)
            {
                Direction = ParameterDirection.Output
            };

            var pErrorCode = new SqlParameter("@ErrorCode", SqlDbType.VarChar, 100)
            {
                Direction = ParameterDirection.Output
            };

            var pErrorKey = new SqlParameter("@ErrorKey", SqlDbType.NVarChar, 500)
            {
                Direction = ParameterDirection.Output
            };

            var pErrorMessage = new SqlParameter("@ErrorMessage", SqlDbType.NVarChar, 4000)
            {
                Direction = ParameterDirection.Output
            };

            cmd.Parameters.Add(pJsonOutput);
            cmd.Parameters.Add(pErrorCode);
            cmd.Parameters.Add(pErrorKey);
            cmd.Parameters.Add(pErrorMessage);

            await cmd.ExecuteNonQueryAsync(cancellationToken);

            var jsonData = pJsonOutput.Value?.ToString() ?? "";

            return new JsonResult
            {
                Data = jsonData,
                ErrorCode = pErrorCode.Value?.ToString() ?? "",
                ErrorKey = pErrorKey.Value?.ToString() ?? "",
                ErrorMessage = pErrorMessage.Value?.ToString() ?? ""
            };
        }

        public async Task<OperationResult> ExecuteTrackingAsync(string jsonInput, CancellationToken cancellationToken = default)
        {
            var pJsonInput = new SqlParameter("@JsonInput", SqlDbType.NVarChar, -1)
            {
                Value = (object?)jsonInput ?? DBNull.Value
            };

            var pJsonOutput = new SqlParameter("@JsonOutput", SqlDbType.NVarChar, -1)
            {
                Direction = ParameterDirection.Output
            };

            var pErrorCode = new SqlParameter("@ErrorCode", SqlDbType.VarChar, 100)
            {
                Direction = ParameterDirection.Output
            };

            var pErrorKey = new SqlParameter("@ErrorKey", SqlDbType.NVarChar, 500)
            {
                Direction = ParameterDirection.Output
            };

            var pErrorMessage = new SqlParameter("@ErrorMessage", SqlDbType.NVarChar, 4000)
            {
                Direction = ParameterDirection.Output
            };

            await _context.Database.ExecuteSqlRawAsync(
                "EXEC dbo.SP_ExecutionTracking_Execute @JsonInput, @JsonOutput OUTPUT, @ErrorCode OUTPUT, @ErrorKey OUTPUT, @ErrorMessage OUTPUT",
                new[] { pJsonInput, pJsonOutput, pErrorCode, pErrorKey, pErrorMessage },
                cancellationToken
            );
            var jsonData = pJsonOutput.Value?.ToString() ?? "";

            return new OperationResult
            {
                Data = jsonData,
                ErrorCode = pErrorCode.Value?.ToString() ?? "",
                ErrorKey = pErrorKey.Value?.ToString() ?? string.Empty,
                ErrorMessage = pErrorMessage.Value?.ToString() ?? string.Empty
            };
        }
        #endregion
    }
}
