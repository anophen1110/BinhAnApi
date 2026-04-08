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
    public class ObjectBankController : ControllerBase
    {
        private readonly IMediatorHandler _mediator;
        public ObjectBankController(IMediatorHandler mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("get-by-object/{id}")]
        public async Task<IActionResult> Get(string id)
        {
            var objectId = new Guid(id);
            var result = await _mediator.Send(new ObjectBankQueryByObject(objectId));
            return Ok(result);
        }


        [HttpPost("add")]
        public async Task<IActionResult> Add(AddObjectBankRequest request)
        {
            var result = await _mediator.SendCommand(new ObjectBankAddCommand(
                Guid.NewGuid(),
                request.ObjectId,
                request.BankId,
                request.BankCode,
                request.BankName,
                request.BankShortName,
                request.BankBranch,
                request.AccountName,
                request.AccountNumber,
                request.Default,
                request.Status,
                request.SortOrder
                ));
            return Ok(result);
        }

        [HttpPut("edit")]
        public async Task<IActionResult> Edit(EditObjectBankRequest request)
        {
            var result = await _mediator.SendCommand(new ObjectBankEditCommand(
                request.Id,
                request.ObjectId,
                request.BankId,
                request.BankCode,
                request.BankName,
                request.BankShortName,
                request.BankBranch,
                request.AccountName,
                request.AccountNumber,
                request.Default,
                request.Status,
                request.SortOrder
                ));
            return Ok(result);
        }
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _mediator.SendCommand(new ObjectBankDeleteCommand(id));
            return Ok(result);
        }
        [HttpPut("edit-by-object")]
        public async Task<IActionResult> Put([FromBody] ObjectBankEditByObjectRequest request)
        {
            var objectBank = request.ListBank.Select(x => new ObjectBankDto()
            {
                Id = x.Id ?? Guid.NewGuid(),
                ObjectId = request.ObjectId,
                Name = x.Name,
                BankBranch = x.BankBranch,
                AccountName = x.AccountName,
                AccountNumber = x.AccountNumber,
                Default = x.Default,
                Status = x.Status,
                SortOrder = x.SortOrder,
                BankId = x.BankId,
                BankCode = x.BankCode,
                SwiftCode = x.SwiftCode,
            }).ToList();
            var command = new EditMultObjectBankCommand(request.ObjectId, objectBank);
            var result = await _mediator.SendCommand(command);
            return Ok(result);
        }
    }
}
