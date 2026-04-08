using DynamicExpresso;
using EA.NetDevPack.Filter;
using EA.NetDevPack.Queries;
using EA.NetDevPack.Strategies;
using System.Linq.Dynamic.Core;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

namespace EA.NetDevPack.Exceptions
{
    public static class Extensions
    {
        private static readonly Dictionary<FilterDataTypes, IFilterDataTypeStrategy> DataTypeStrategies =
            new Dictionary<FilterDataTypes, IFilterDataTypeStrategy>();

        static Extensions()
        {
            DataTypeStrategies.Add(FilterDataTypes.Int, new IntDataTypeStrategy());
            DataTypeStrategies.Add(FilterDataTypes.Float, new FloatDataTypeStrategy());
            DataTypeStrategies.Add(FilterDataTypes.Double, new DoubleDataTypeStrategy());
            DataTypeStrategies.Add(FilterDataTypes.Long, new LongDataTypeStrategy());
            DataTypeStrategies.Add(FilterDataTypes.Decimal, new DecimalDataTypeStrategy());
            DataTypeStrategies.Add(FilterDataTypes.String, new StringDataTypeStrategy());
            DataTypeStrategies.Add(FilterDataTypes.Char, new CharDataTypeStrategy());
            DataTypeStrategies.Add(FilterDataTypes.DateTime, new DateTimeDataTypeStrategy());
            DataTypeStrategies.Add(FilterDataTypes.Boolean, new BooleanDataTypeStrategy());
            DataTypeStrategies.Add(FilterDataTypes.Enum, new EnumDataTypeStrategy());
            DataTypeStrategies.Add(FilterDataTypes.Guid, new GuidTypeStrategy());
            DataTypeStrategies.Add(FilterDataTypes.TimeSpan, new TimeSpanDataTypeStrategy());
            
        }

        public static (IQueryable<T>, int) ApplyFop<T>(this IQueryable<T> source, IFopRequest request)
        {
            int totalRowsAfterFiltering = source.Count();

            // Filter
            if (request.FilterList != null && request.FilterList.Any())
            {
                var whereExpression = string.Empty;
                var enumTypes = new List<KeyValuePair<string, string>>();

                for (var i = 0; i < request.FilterList.Count(); i++)
                {
                    var filterList = request.FilterList.ToArray()[i];

                    (string generatedWhereExpression, List<KeyValuePair<string, string>> generatedEnumTypes) = GenerateDynamicWhereExpression(source, filterList);
                    whereExpression += generatedWhereExpression;
                    enumTypes.AddRange(generatedEnumTypes);

                    if (i < request.FilterList.Count() - 1)
                    {
                        //whereExpression += ConvertLogicSyntax(filterList.Logic);
                        whereExpression += ConvertLogicSyntax(FilterLogic.And);
                        
                    }
                }

                var interpreter = new Interpreter().EnableAssignment(AssignmentOperators.None);
                foreach (var enumType in enumTypes)
                {
                    var t = Type.GetType($"{enumType.Key}, {enumType.Value}");
                    interpreter.Reference(t);
                }
                var expression = interpreter.ParseAsExpression<Func<T, bool>>(whereExpression, typeof(T).Name);
                source = source.Where(expression);

                totalRowsAfterFiltering = source.Count();
            }

            // Order
            if (!string.IsNullOrEmpty(request.OrderBy))
            {
                source = source.OrderBy(request.OrderBy + " " + request.Direction);
            }
            if (request.ListOrderBy?.Count > 0)
            {
                switch (request.ListOrderBy.Count)
                {
                    case 1:
                        source = source.OrderBy(request.ListOrderBy[0] + " " + request.ListDirection[0]);
                        break;
                    case 2:
                        source = source.OrderBy(request.ListOrderBy[0] + " " + request.ListDirection[0])
                            .ThenBy(request.ListOrderBy[1] + " " + request.ListDirection[1]);
                        break;
                    case 3:
                        source = source.OrderBy(request.ListOrderBy[0] + " " + request.ListDirection[0])
                            .ThenBy(request.ListOrderBy[1] + " " + request.ListDirection[1])
                            .ThenBy(request.ListOrderBy[2] + " " + request.ListDirection[2]);
                        break;
                    case 4:
                        source = source.OrderBy(request.ListOrderBy[0] + " " + request.ListDirection[0])
                            .ThenBy(request.ListOrderBy[1] + " " + request.ListDirection[1])
                            .ThenBy(request.ListOrderBy[2] + " " + request.ListDirection[2])
                            .ThenBy(request.ListOrderBy[3] + " " + request.ListDirection[3]);
                        break;
                    case 5:
                        source = source.OrderBy(request.ListOrderBy[0] + " " + request.ListDirection[0])
                            .ThenBy(request.ListOrderBy[1] + " " + request.ListDirection[1])
                            .ThenBy(request.ListOrderBy[2] + " " + request.ListDirection[2])
                            .ThenBy(request.ListOrderBy[3] + " " + request.ListDirection[3])
                            .ThenBy(request.ListOrderBy[4] + " " + request.ListDirection[4]);
                        break;
                }
            }
            // Paging
            if (request.PageNumber > 0 && request.PageSize > 0)
            {
                source = source.Skip(request.PageSize * (request.PageNumber - 1)).Take(request.PageSize);
            }

            return (source, totalRowsAfterFiltering);
        }

        #region Helpers

        private static string MakeStringComparisonsCaseInsensitive(string expression)
        {
            // Dạng method như Contains, StartsWith, EndsWith
            expression = Regex.Replace(expression,
                @"(\w+)\.((Contains|StartsWith|EndsWith))\(""([^""]*)""\)",
                match =>
                {
                    var prop = match.Groups[1].Value;
                    var method = match.Groups[2].Value;
                    var val = match.Groups[4].Value;
                    return $"{prop}.ToLower().{method}(\"{val.ToLower()}\")";
                });

            // Dạng == hoặc != với chuỗi
            expression = Regex.Replace(expression,
                @"(\w+)\s*(==|!=)\s*""([^""]*)""",
                match =>
                {
                    var prop = match.Groups[1].Value;
                    var op = match.Groups[2].Value;
                    var val = match.Groups[3].Value;
                    return $"{prop}.ToLower() {op} \"{val.ToLower()}\"";
                });

            return expression;
        }
        private static (string, List<KeyValuePair<string, string>>) GenerateDynamicWhereExpression<T>(IQueryable<T> source, IFilterList filterList)
        {
            var dynamicExpressoBuilder = new StringBuilder();
            var kvp = new List<KeyValuePair<string, string>>();

            for (var i = 0; i < filterList.Filters.Count(); i++)
            {
                var filter = filterList.Filters.ToArray()[i];

                if (filter.DataType == FilterDataTypes.Enum)
                {
                    kvp.Add(new KeyValuePair<string, string>(filter.Fullname, filter.Assembly));
                }

                var filterExpression = ConvertFilterToText(filter);
                filterExpression = MakeStringComparisonsCaseInsensitive(filterExpression); // ✅ Bổ sung xử lý không phân biệt hoa thường

                dynamicExpressoBuilder.Append(filterExpression);

                if (i < filterList.Filters.Count() - 1)
                {
                    dynamicExpressoBuilder.Append(ConvertLogicSyntax(filterList.Logic));
                }
            }
            return ("(" + dynamicExpressoBuilder + ")", kvp);
        }

        private static string ConvertLogicSyntax(FilterLogic filterListLogic)
        {
            switch (filterListLogic)
            {
                case FilterLogic.And:
                    return " && ";
                case FilterLogic.Or:
                    return " || ";
            }

            throw new ArgumentOutOfRangeException(nameof(filterListLogic), filterListLogic, null);
        }

        public static string ConvertFilterToText(IFilter filter)
        {
            return DataTypeStrategies[filter.DataType].ConvertFilterToText(filter);
        }

        #endregion
    }
}
