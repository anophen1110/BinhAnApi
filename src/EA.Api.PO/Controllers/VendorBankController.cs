using EA.Api.PO.ViewModels;
using EA.Application.PO.Commands;
using EA.Application.PO.DTOs;
using EA.Application.PO.Queries;
using EA.Domain.PO.Models;
using EA.NetDevPack.Context;
using EA.NetDevPack.Mediator;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis;
using Microsoft.IdentityModel.Tokens;
using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Security.Cryptography;

namespace EA.Api.PO.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VendorBankController : ControllerBase
    {
        private readonly IContextUser _context;
        private readonly IMediatorHandler _mediator;
        private readonly ILogger<VendorBankController> _logger;
        public VendorBankController(IMediatorHandler mediator, IContextUser context, ILogger<VendorBankController> logger)
        {
            _mediator = mediator;
            _context = context;
            _logger = logger;
        }

        [HttpGet("get-by-vendor/{id}")]
        public async Task<IActionResult> Get(string id)
        {
            var vendorId = new Guid(id);
            var result = await _mediator.Send(new VendorBankQueryByVendor(vendorId));
            return Ok(result);
        }


        [HttpPost("add")]
        public async Task<IActionResult> Add(AddVendorBankRequest request)
        {
            var result = await _mediator.SendCommand(new VendorBankAddCommand(
                Guid.NewGuid(),
                request.VendorId,
                request.EmployeeId,
                request.BankId,
                request.BankCode,
                request.BankName,
                request.BankShortName,
                request.BankBranch,
                request.AccountName,
                request.AccountNumber,
                request.IsDefault,
                request.Status,
                request.SortOrder
                ));
            return Ok(result);
        }

        [HttpPut("edit")]
        public async Task<IActionResult> Edit(EditVendorBankRequest request)
        {
            var result = await _mediator.SendCommand(new VendorBankEditCommand(
                request.Id,
                request.VendorId,
                request.EmployeeId,
                request.BankId,
                request.BankCode,
                request.BankName,
                request.BankShortName,
                request.BankBranch,
                request.AccountName,
                request.AccountNumber,
                request.IsDefault,
                request.Status,
                request.SortOrder
                ));
            return Ok(result);
        }
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _mediator.SendCommand(new VendorBankDeleteCommand(id));
            return Ok(result);
        }
    }
}
