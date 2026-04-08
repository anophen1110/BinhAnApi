namespace EA.Api.PO.ViewModels
{
public class AddWardRequest
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string? ShortName { get; set; }
        public string DistrictId { get; set; }
        public string? Note { get; set; }
    }
    public class EditWardRequest : AddWardRequest
    {
        public string Id { get; set; }
        public int Status { get; set; }
    }

}
