using EA.NetDevPack.Exceptions;

namespace EA.NetDevPack.Exceptions
{
    public class DecimalDataTypeNotSupportedException : FopException
    {
        public DecimalDataTypeNotSupportedException(string message) : base(message) { }
    }
}
