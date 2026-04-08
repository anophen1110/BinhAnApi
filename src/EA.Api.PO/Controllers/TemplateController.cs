using Aspose.Words.Reporting;
using Aspose.Words;
using Consul;
using EA.Api.PO.ViewModels;
using EA.Application.PO.Commands;
using EA.Application.PO.DTOs;
using EA.Application.PO.Queries;
using EA.Domain.PO.Models;
using EA.NetDevPack.Context;
using EA.NetDevPack.Mediator;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Xml.Linq;

namespace EA.Api.PO.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TemplateController : ControllerBase
    {
        private readonly IMediatorHandler _mediator;
        private readonly IWebHostEnvironment _environment;

        public TemplateController(IMediatorHandler mediator, IWebHostEnvironment environment)
        {
            _mediator = mediator;
            _environment = environment;
        }

        private static readonly Dictionary<string, string> _mimeTypeMap = new Dictionary<string, string>()
    {
        { ".pdf", "application/pdf" },
        { ".doc", "application/msword" },
        { ".docx", "application/vnd.openxmlformats-officedocument.wordprocessingml.document" },
        { ".xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" },
        { ".png", "image/png" },
        { ".jpg", "image/jpeg" },
        // Add more extensions and content types as needed
    };

        public static string GetMimeType(string fileName)
        {
            string extension = Path.GetExtension(fileName);
            if (_mimeTypeMap.ContainsKey(extension))
            {
                return _mimeTypeMap[extension];
            }
            else
            {
                return "application/octet-stream"; // Default content type for unknown extensions
            }
        }

        [HttpGet("get-file-by-name/{name}")]
        public async Task<IActionResult> GetFile(string name)
        {
            try
            {
                var path = _environment.ContentRootPath;
                string contentType = GetMimeType(name);
                string fielPath = path + "/Template/" + name;
                if (!System.IO.File.Exists(fielPath))
                {
                    return NotFound();
                }
                return File(System.IO.File.ReadAllBytes(fielPath), contentType);
            }
            catch (Exception ex)
            {
                return BadRequest(new ValidationResult(ex.Message));
            }
        }

    }
}
