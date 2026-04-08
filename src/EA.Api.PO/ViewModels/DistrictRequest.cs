namespace EA.Api.PO.ViewModels
{
  public class AddDistrictRequest
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string? ShortName { get; set; }
        public string StateProvinceId { get; set; }
        public string? Note { get; set; }
    }
    public class EditDistrictRequest : AddDistrictRequest
    {
        public string Id { get; set; }
        public int Status { get; set; }
    }

}
