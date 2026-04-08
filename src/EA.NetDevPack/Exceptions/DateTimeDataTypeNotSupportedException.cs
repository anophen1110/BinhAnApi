using EA.NetDevPack.Exceptions;

namespace EA.NetDevPack.Exceptions
{
    public class DateTimeDataTypeNotSupportedException : FopException
    {
        public DateTimeDataTypeNotSupportedException(string message) : base(message) { }

    }
}
