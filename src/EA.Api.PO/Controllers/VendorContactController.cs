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
    public class VendorContactController : ControllerBase
    {
        private readonly IContextUser _context;
        private readonly IMediatorHandler _mediator;
        private readonly ILogger<VendorContactController> _logger;
        public VendorContactController(IMediatorHandler mediator, IContextUser context, ILogger<VendorContactController> logger)
        {
            _mediator = mediator;
            _context = context;
            _logger = logger;
        }

        [HttpPost("add")]
        public async Task<IActionResult> Add(AddVendorContactRequest request)
        {
            var result = await _mediator.SendCommand(new VendorContactAddCommand(
                Guid.NewGuid(),
                request.VendorId,
                request.EmployeeId,
                request.Gender,
                request.Facebook,
                request.Tags,
                request.Address,
                request.Name,
                request.JobTitle,
                request.Email,
                request.Phone,
                request.Note,
                request.Status,
                request.DisplayOrder
                ));
            return Ok(result);
        }

        [HttpPut("edit")]
        public async Task<IActionResult> Edit(EditVendorContactRequest request)
        {
            var result = await _mediator.SendCommand(new VendorContactEditCommand(
                request.Id,
                request.VendorId,
                request.EmployeeId,
                request.Gender,
                request.Facebook,
                request.Tags,
                request.Address,
                request.Name,
                request.JobTitle,
                request.Email,
                request.Phone,
                request.Note,
                request.Status,
                request.DisplayOrder
                ));
            return Ok(result);
        }
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _mediator.SendCommand(new VendorContactDeleteCommand(id));
            return Ok(result);
        }
    }
}
