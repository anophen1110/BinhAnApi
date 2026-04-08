using EA.NetDevPack.Exceptions;
using EA.NetDevPack.Filter;

namespace EA.NetDevPack.Strategies
{
    public class DateTimeDataTypeStrategy : IFilterDataTypeStrategy
    {
        public string ConvertFilterToText(IFilter filter)
        {
            if (filter.Value == "null")
            {
                return filter.Key + " == null";
            }
            switch (filter.Operator)
            {
                case FilterOperators.Equal:
                    return filter.Key + " == Convert.ToDateTime(\"" + filter.Value + "\")";
                case FilterOperators.NotEqual:
                    return filter.Key + " != Convert.ToDateTime(\"" + filter.Value + "\")";
                case FilterOperators.GreaterThan:
                    return filter.Key + " > Convert.ToDateTime(\"" + filter.Value + "\")";
                case FilterOperators.GreaterOrEqualThan:
                    return filter.Key + " >= Convert.ToDateTime(\"" + filter.Value + "\")";
                case FilterOperators.LessThan:
                    return filter.Key + " < Convert.ToDateTime(\"" + filter.Value + "\")";
                case FilterOperators.LessOrEqualThan:
                    return filter.Key + " <= Convert.ToDateTime(\"" + filter.Value + "\")";
                case FilterOperators.Contains:
                case FilterOperators.NotContains:
                case FilterOperators.StartsWith:
                case FilterOperators.NotStartsWith:
                case FilterOperators.EndsWith:
                case FilterOperators.NotEndsWith:
                default:
                    throw new DateTimeDataTypeNotSupportedException($"String filter does not support {filter.Operator}");

            }
        }
    }
}

  