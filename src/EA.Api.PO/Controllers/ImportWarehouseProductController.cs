using Aspose.Words;
using Aspose.Words.Reporting;
using AutoMapper.Execution;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using EA.Api.PO.ViewModels;
using EA.Application.PO.Commands;
using EA.Application.PO.DTOs;
using EA.Application.PO.Queries;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.Context;
using EA.NetDevPack.Mediator;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using Syncfusion.EJ2.Linq;
using System;
using System.ComponentModel.DataAnnotations;
using System.Net;

namespace EA.Api.PO.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ImportWarehouseProductController : ControllerBase
    {
        private readonly IContextUser _context;
        private readonly IMediatorHandler _mediator;
        private readonly IImportWarehouseProductRepository _repository;

        public ImportWarehouseProductController(
            IContextUser context,
            IMediatorHandler mediator,
            IImportWarehouseProductRepository repository
        )
        {
            _context = context;
            _mediator = mediator;
            _repository = repository;
        }    

        [HttpGet("paging")]
        public async Task<IActionResult> Pagedresult([FromQuery] FilterQuery request)
        {
            var query = new ImportWarehouseProductPagingQuery(request.Keyword, request.Filter ?? "", request.Order ?? "", request.PageNumber, request.PageSize);
            var result = await _mediator.Send(query);
            return Ok(result);
        }
      
    }
}
