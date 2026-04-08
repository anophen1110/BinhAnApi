using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Newtonsoft.Json;
using Syncfusion.EJ2.PdfViewer;
using System.Net;

namespace EA.Api.PO.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PDFViewController : ControllerBase
    {
        private readonly IWebHostEnvironment _environment;
        private IMemoryCache _cache;

        public PDFViewController(IWebHostEnvironment environment, IMemoryCache cache)
        {
            _environment = environment;
            _cache = cache;
        }

       /* private string GetDocumentPath(string document)
        {
            var path = _environment.ContentRootPath;
            string documentPath = string.Empty;
            if (!System.IO.File.Exists(document))
            {
                string basePath = _environment.WebRootPath;
                string dataPath = string.Empty;
                dataPath = basePath + "/";
                if (System.IO.File.Exists(path + "/Print/" + (document)))
                    documentPath = path + "/Print/" + (document);
            }
            else
            {
                documentPath = document;
            }
            return documentPath;
        }*/
        private string GetDocumentPath(string document)
        {
            string documentPath = string.Empty;
            if (!System.IO.File.Exists(document))
            {
                string basePath = _environment.ContentRootPath;
                string dataPath = string.Empty;
                dataPath = basePath + @"Print/";
                if (System.IO.File.Exists(dataPath + document))
                    documentPath = dataPath + document;
            }
            else
            {
                documentPath = document;
            }
            return documentPath;
        }
        [HttpPost("Load")]
        //public IActionResult Load([FromBody] Dictionary<string, object> jsonObject)
        //{
        //    Console.WriteLine("Load called");
        //    //Initialize the PDF viewer object with memory cache object
        //    PdfRenderer pdfviewer = new PdfRenderer(_cache);
        //    PdfRenderer.ReferencePath = _environment.WebRootPath + "/";
        //    MemoryStream stream = new MemoryStream();
        //    object jsonResult = new object();
        //    if (jsonObject != null && jsonObject.ContainsKey("document"))
        //    {
        //        if (bool.Parse((jsonObject["isFileName"].ToString())))
        //        {
        //            string documentPath = GetDocumentPath(jsonObject["document"].ToString());
        //            if (!string.IsNullOrEmpty(documentPath))
        //            {
        //                byte[] bytes = System.IO.File.ReadAllBytes(documentPath);
        //                stream = new MemoryStream(bytes);
        //            }
        //            else
        //            {
        //                return this.Content(jsonObject["document"] + " is not found");
        //            }
        //        }
        //        else
        //        {
        //            byte[] bytes = Convert.FromBase64String(jsonObject["document"].ToString());
        //            stream = new MemoryStream(bytes);
        //        }
        //    }
        //    Dictionary<string, string> dString = jsonObject.ToDictionary(k => k.Key, k => k.Value == null ? "" : k.Value.ToString());
        //    jsonResult = pdfviewer.Load(stream, dString);
        //    return Content(JsonConvert.SerializeObject(jsonResult));
        //}
        public IActionResult Load([FromBody] Dictionary<string, object> jsonObject)
        {
            PdfRenderer pdfviewer = new PdfRenderer(_cache);
            //PdfRenderer.ReferencePath = _environment.WebRootPath + "\\";
            MemoryStream stream = new MemoryStream();
            object jsonResult = new object();
            Dictionary<string, string> dString = jsonObject.ToDictionary(k => k.Key, k => k.Value == null ? "" : k.Value.ToString());
            if (jsonObject != null && jsonObject.ContainsKey("document"))
            {
                if (bool.Parse(dString["isFileName"]))
                {
                    //string documentPath = GetDocumentPath(dString["document"]);
                    //Console.WriteLine(documentPath);
                    //if (!string.IsNullOrEmpty(documentPath))
                    //{
                    //    byte[] bytes = System.IO.File.ReadAllBytes(documentPath);
                    //    Console.WriteLine(bytes.Length);
                    //    stream = new MemoryStream(bytes);
                    //}
                    //else
                    //{
                    //    return this.Content(dString["document"] + " is not found");
                    //}

                    WebClient WebClient = new WebClient();
                    byte[] pdfDoc = WebClient.DownloadData("https://cdn.becoxy.com/1.pdf");
                    Console.WriteLine(pdfDoc.Length);
                    stream = new MemoryStream(pdfDoc);
                }
                else
                {
                    byte[] bytes = Convert.FromBase64String(dString["document"]);
                    stream = new MemoryStream(bytes);
                }
            }

            try
            {
                jsonResult = pdfviewer.Load(stream, dString);
                Console.WriteLine(pdfviewer.PageCount);
                return Content(JsonConvert.SerializeObject(jsonResult));
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return this.StatusCode(StatusCodes.Status500InternalServerError, "Das PDF kann nicht angezeigt werden.");
            }
           
        }
        [HttpPost("RenderPdfPages")]
        public IActionResult RenderPdfPages([FromBody] Dictionary<string, object> jsonObject)
        {
            //Initialize the PDF Viewer object with memory cache object
            PdfRenderer pdfviewer = new PdfRenderer(_cache);
            Dictionary<string, string> dString = jsonObject.ToDictionary(k => k.Key, k => k.Value == null ? "" : k.Value.ToString());
            object jsonResult = pdfviewer.GetPage(dString);
            return Content(JsonConvert.SerializeObject(jsonResult));
        }
        [HttpPost("RenderThumbnailImages")]
        public IActionResult RenderThumbnailImages([FromBody] Dictionary<string, object> jsonObject)
        {
            //Initialize the PDF Viewer object with memory cache object
            PdfRenderer pdfviewer = new PdfRenderer(_cache);
            Dictionary<string, string> dString = jsonObject.ToDictionary(k => k.Key, k => k.Value == null ? "" : k.Value.ToString());
            object result = pdfviewer.GetThumbnailImages(dString);
            return Content(JsonConvert.SerializeObject(result));
        }
        [HttpPost("Bookmarks")]
        public IActionResult Bookmarks([FromBody] Dictionary<string, object> jsonObject)
        {
            //Initialize the PDF Viewer object with memory cache object
            PdfRenderer pdfviewer = new PdfRenderer(_cache);
            Dictionary<string, string> dString = jsonObject.ToDictionary(k => k.Key, k => k.Value == null ? "" : k.Value.ToString());
            object jsonResult = pdfviewer.GetBookmarks(dString);
            return Content(JsonConvert.SerializeObject(jsonResult));
        }
        [HttpPost("RenderAnnotationComments")]
        public IActionResult RenderAnnotationComments([FromBody] Dictionary<string, object> jsonObject)
        {
            //Initialize the PDF Viewer object with memory cache object
            PdfRenderer pdfviewer = new PdfRenderer(_cache);
            Dictionary<string, string> dString = jsonObject.ToDictionary(k => k.Key, k => k.Value == null ? "" : k.Value.ToString());
            object jsonResult = pdfviewer.GetAnnotationComments(dString);
            return Content(JsonConvert.SerializeObject(jsonResult));
        }
        [HttpPost("Unload")]
        public IActionResult Unload([FromBody] Dictionary<string, object> jsonObject)
        {
            //Initialize the PDF Viewer object with memory cache object
            PdfRenderer pdfviewer = new PdfRenderer(_cache);
            Dictionary<string, string> dString = jsonObject.ToDictionary(k => k.Key, k => k.Value == null ? "" : k.Value.ToString());
            pdfviewer.ClearCache(dString);
            return this.Content("Document cache is cleared");
        }
        [HttpPost("PrintImages")]
        public IActionResult PrintImages([FromBody] Dictionary<string, object> jsonObject)
        {
            //Initialize the PDF Viewer object with memory cache object
            PdfRenderer pdfviewer = new PdfRenderer(_cache);
            Dictionary<string, string> dString = jsonObject.ToDictionary(k => k.Key, k => k.Value == null ? "" : k.Value.ToString());
            object pageImage = pdfviewer.GetPrintImage(dString);
            return Content(JsonConvert.SerializeObject(pageImage));
        }
        [HttpPost("Download")]
        public IActionResult Download([FromBody] Dictionary<string, object> jsonObject)
        {
            //Initialize the PDF Viewer object with memory cache object
            PdfRenderer pdfviewer = new PdfRenderer(_cache);
            Dictionary<string, string> dString = jsonObject.ToDictionary(k => k.Key, k => k.Value == null ? "" : k.Value.ToString());
            string documentBase = pdfviewer.GetDocumentAsBase64(dString);
            return Content(documentBase);
        }
    }
}
