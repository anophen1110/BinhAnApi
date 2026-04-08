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
    public class ObjectAddressController : ControllerBase
    {
        private readonly IMediatorHandler _mediator;
        public ObjectAddressController(IMediatorHandler mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("get-by-object/{id}")]
        public async Task<IActionResult> Get(string id)
        {
            var objectId = new Guid(id);
            var result = await _mediator.Send(new ObjectAddressQueryByObject(objectId));
            return Ok(result);
        }
        
        [HttpPost("add")]
        public async Task<IActionResult> Add(AddObjectAddressRequest request)
        {
            var result = await _mediator.SendCommand(new ObjectAddressAddCommand(
                Guid.NewGuid(),
                request.ObjectId,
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
        public async Task<IActionResult> Edit(EditObjectAddressRequest request)
        {
            var result = await _mediator.SendCommand(new ObjectAddressEditCommand(
                request.Id,
                request.ObjectId,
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
            var result = await _mediator.SendCommand(new ObjectAddressDeleteCommand(id));
            return Ok(result);
        }
        [HttpPut("edit-by-object")]
        public async Task<IActionResult> Put([FromBody] ObjectAddressEditByObjectRequest request)
        {
            var objectAddress = request.ListAddress.Select(x => new ObjectAddressDto()
            {
                Id = x.Id ?? Guid.NewGuid(),
                ObjectId = request.ObjectId,
                Name = x.Name,
                Country = x.Country,
                Province = x.Province,
                District = x.District,
                Ward = x.Ward,
                Address = x.Address,
                Phone = x.Phone,
                Email = x.Email,
                ShippingDefault = x.ShippingDefault,
                BillingDefault = x.BillingDefault,
                Note = x.Note,
                Status = x.Status,
                SortOrder = x.DisplayOrder
            }).ToList();
            var command = new EditMultObjectAddressCommand(request.ObjectId, objectAddress);
            var result = await _mediator.SendCommand(command);
            return Ok(result);
        }
    }
}
