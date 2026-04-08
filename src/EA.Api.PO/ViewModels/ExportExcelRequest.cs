using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace EA.Api.PO.ViewModels
{
    public class CellReference
    {
        public string ColumnCharacter { get; set; }
        public UInt32 RowIndex { get; set; }
        public UInt32 StyleIndex { get; set; }
        public string Name { get; set; }
        public string Text { get; set; }
        public string? PropertyName { get; set; }
        public string? TextCopy { get; set; }
    }
}
