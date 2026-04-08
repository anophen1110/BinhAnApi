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
    public class VendorAddressController : ControllerBase
    {
        private readonly IContextUser _context;
        private readonly IMediatorHandler _mediator;
        private readonly ILogger<VendorAddressController> _logger;
        public VendorAddressController(IMediatorHandler mediator, IContextUser context, ILogger<VendorAddressController> logger)
        {
            _mediator = mediator;
            _context = context;
            _logger = logger;
        }

        [HttpGet("get-by-vendor/{id}")]
        public async Task<IActionResult> Get(string id)
        {
            var VendorId = new Guid(id);
            var result = await _mediator.Send(new VendorAddressQueryByVendor(VendorId));
            return Ok(result);
        }
        
        [HttpPost("add")]
        public async Task<IActionResult> Add(AddVendorAddressRequest request)
        {
            var result = await _mediator.SendCommand(new VendorAddressAddCommand(
                Guid.NewGuid(),
                request.VendorId,
                request.EmployeeId,
                request.Name,
                request.Country,
                request.Province,
                request.District,
                request.Ward,
                request.Address,
                request.Email,
                request.Phone,
                request.BillingDefault,
                request.ShippingDefault,
                request.Note,
                request.Status,
                request.DisplayOrder
                ));
            return Ok(result);
        }

        [HttpPut("edit")]
        public async Task<IActionResult> Edit(EditVendorAddressRequest request)
        {
            var result = await _mediator.SendCommand(new VendorAddressEditCommand(
                request.Id,
                request.VendorId,
                request.EmployeeId,
                request.Name,
                request.Country,
                request.Province,
                request.District,
                request.Ward,
                request.Address,
                request.Email,
                request.Phone,
                request.BillingDefault,
                request.ShippingDefault,
                request.Note,
                request.Status,
                request.DisplayOrder
                ));
            return Ok(result);
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _mediator.SendCommand(new VendorAddressDeleteCommand(id));
            return Ok(result);
        }
    }
}
