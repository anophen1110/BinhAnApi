using EA.NetDevPack.Exceptions;

namespace EA.NetDevPack.Exceptions
{
    public class FilterOperatorNotFoundException : FopException
    {
        public FilterOperatorNotFoundException(string message) : base(message)
        {
        }
    }
}
