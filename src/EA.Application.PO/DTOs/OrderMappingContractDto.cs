

namespace EA.Application.PO.DTOs
{
    public class OrderMappingContractDto
    {
        public Guid? Id { get; set; }
        public Guid? ContractId { get; set; }
        public string? ContractCode { get; set; }
        public Guid? OrderId { get; set; }
        public string? OrderCode { get; set; }
        public int? Type { get; set; }
        public string? Detail { get; set; }
        public List<ListDetailOrderMappingContractDto>? ListDetail { get; set; }
    }
}
