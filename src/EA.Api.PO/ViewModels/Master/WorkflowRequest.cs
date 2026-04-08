using DocumentFormat.OpenXml.Wordprocessing;
using EA.Application.PO.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace EA.Api.PO.ViewModels
{
    public class WorkflowRequest
    {
        /// <summary>
        /// Chuyển xử lý quy trình
        /// </summary>
        public Boolean? IsTransferProcess { get; set; }
        public Boolean? HasWorkflow { get; set; }
    }
}
