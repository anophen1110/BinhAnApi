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
    public class ObjectContactController : ControllerBase
    {
        private readonly IMediatorHandler _mediator;
        public ObjectContactController(IMediatorHandler mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("add")]
        public async Task<IActionResult> Add(AddObjectContactRequest request)
        {
            var result = await _mediator.SendCommand(new ObjectContactAddCommand(
                Guid.NewGuid(),
                request.ObjectId,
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
        public async Task<IActionResult> Edit(EditObjectContactRequest request)
        {
            var result = await _mediator.SendCommand(new ObjectContactEditCommand(
                request.Id,
                request.ObjectId,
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
            var result = await _mediator.SendCommand(new ObjectContactDeleteCommand(id));
            return Ok(result);
        }
        [HttpPut("edit-by-object")]
        public async Task<IActionResult> Put([FromBody] ObjectContactEditByObjectRequest request)
        {
            var objectContact = request.ListContact.Select(x => new ObjectContactDto()
            {
                Id = x.Id ?? Guid.NewGuid(),
                ObjectId = request.ObjectId,
                Name = x.Name,
                Address = x.Address,
                Gender = x.Gender,
                Phone = x.Phone,
                Facebook = x.Facebook,
                Email = x.Email,
                Default = x.Default,
                Status = x.Status,
                SortOrder = x.DisplayOrder,
                Department = x.Department
            }).ToList();
            var command = new EditMultObjectContactCommand(request.ObjectId, objectContact);
            var result = await _mediator.SendCommand(command);
            return Ok(result);
        }
    }
}
