using EA.NetDevPack.Exceptions;

namespace EA.NetDevPack.Exceptions
{
    public class IntDataTypeNotSupportedException : FopException
    {
        public IntDataTypeNotSupportedException(string message) : base(message) { }
    }
}
