namespace EA.Api.PO.ViewModels
{

    public class GetCodeParam
    {
        public string Data { get; set; }
    }
       
    public class GetOptionParam
    {
        public string? StateId { get; set; }
    }
    public class GetSettingConfigByGroupRequest
    {
        public Guid GroupId { get; set; }
    }
    public class ParaViewObj
    {
        public string ProductCode { get; set; }
        public string Code { get; set; }
        public string OrganizationId { get; set; }
        public string? ViewId { get; set; }
    }
    public class ViewObj
    {
        public string Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
    }
    public class PORuntimeRequest
    {
        public string ParaJson { get; set; }
        public bool? HasWorkflow { get; set; }
        public bool? IsGetView { get; set; }
        public string? ParaView { get; set; }
    }
    public class UpdateActionRequest
    {
        public string Action { get; set; }
        public string Screen { get; set; }
        public string? JData { get; set; }
        public string? JDetail { get; set; }
    }
    public class GetCountMenuRequest
    {
        public Guid? UserId { get; set; }
        public Guid? DepartmentId { get; set; }
        public Guid? OrganizationId { get; set;}
        public string? Product { get; set; }    
        public string? Screen { get; set; }
    }
}
