using EA.NetDevPack.Exceptions;

namespace EA.NetDevPack.Exceptions
{
    public class EnumDataTypeNotSupportedException : FopException
    {
        public EnumDataTypeNotSupportedException(string message) : base(message) { }
    }
}
