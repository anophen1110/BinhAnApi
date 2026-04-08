using EA.NetDevPack.Exceptions;

namespace EA.NetDevPack.Exceptions
{
    public class FloatDataTypeNotSupportedException : FopException
    {
        public FloatDataTypeNotSupportedException(string message) : base(message) { }
    }
}
