using EA.Domain.PO.Models;

namespace EA.Api.PO.ViewModels
{
  public class AddGroupEmployeeMappingRequest
    {
        public Guid? EmployeeId { get; set; }
        public Guid? GroupEmployeeId { get; set; }
        public bool? IsLeader { get; set; }
    }
    public class EditGroupEmployeeMappingRequest : AddGroupEmployeeMappingRequest
    {
        public Guid Id { get; set; }
    }

    public class DeleteGroupEmployeeMappingRequest
    {
        public Guid? Id { get; set; }
    }

}
