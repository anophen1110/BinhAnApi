using EA.NetDevPack.Exceptions;

namespace EA.NetDevPack.Exceptions
{
    public class DoubleDataTypeNotSupportedException : FopException
    {
        public DoubleDataTypeNotSupportedException(string message) : base(message) { }
    }
}
