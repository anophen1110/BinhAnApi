using EA.Domain.PO.Models;
using FluentValidation.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Domain.PO.Interfaces
{
    public interface ISORepository
    {
        Task<ValidationResult> UpdateQuantityPurchased(PurchaseRequestUpdateQuantityRequest t);
    }
}
