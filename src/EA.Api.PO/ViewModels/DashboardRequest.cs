using EA.Domain.PO.Models;

namespace EA.Api.PO.ViewModels
{
    public class DashboardRequest
    {
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public Guid? OrganizationId { get; set; }
        public string? CurrencyCode { get; set; }
        public int? Year { get; set; }
        public int? Quarter { get; set; }
        public int? Month { get; set; }
        public int? EvaluationsType { get; set; }
        public string? Type { get; set; }
        public string? TypeDashboard { get; set; }
        public string? JData { get; set; }
    }
}
