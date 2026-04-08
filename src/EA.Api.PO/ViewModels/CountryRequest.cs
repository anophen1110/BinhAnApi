namespace EA.Api.PO.ViewModels
{
  public class AddCountryRequest
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string? ShortName { get; set; }
        public string LocalName { get; set; }
        public string? Note { get; set; }
        public int DisplayOrder { get; set; }
    }
    public class EditCountryRequest : AddCountryRequest
    {
        public string Id { get; set; }
        public int Status { get; set; }
    }

}
