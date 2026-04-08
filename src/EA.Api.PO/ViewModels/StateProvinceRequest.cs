namespace EA.Api.PO.ViewModels
{
 public class AddStateProvinceRequest
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string? ShortName { get; set; }
        public string CountryId { get; set; }
        public string? Note { get; set; }
    }
    public class EditStateProvinceRequest : AddStateProvinceRequest
    {
        public string Id { get; set; }
        public int Status { get; set; }
    }

}
