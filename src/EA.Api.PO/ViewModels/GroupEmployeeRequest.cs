using EA.Domain.PO.Models;

namespace EA.Api.PO.ViewModels
{
    public class GroupEmployeeRequest : FilterQuery
    {
        public int? Status { get; set; }
    }

    public class AddGroupEmployeeRequest
    {
        public string? Code { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public int? Status { get; set; }
    }
    public class EditGroupEmployeeRequest : AddGroupEmployeeRequest
    {
        public Guid Id { get; set; }
    }

}
