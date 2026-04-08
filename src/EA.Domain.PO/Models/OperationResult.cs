using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Domain.PO.Models
{
    public sealed class OperationResult
    {
        public string? Data { get; set; }
        public string ErrorCode { get; set; }          // "" = Success
        public string ErrorKey { get; set; } = "";  // Key dịch
        public string ErrorMessage { get; set; } = "";  // Fallback / log

        public bool IsSuccess => ErrorCode == "";
    }
}