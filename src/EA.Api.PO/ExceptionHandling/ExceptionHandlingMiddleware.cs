using EA.Domain.PO.Interfaces;
using EA.NetDevPack.Context;
using EA.NetDevPack.Exceptions;
using EA.NetDevPack.Messaging;
using System.Text;
using System.Text.Json;

namespace EA.Api.PO.ExceptionHandling
{
    internal sealed class ExceptionHandlingMiddleware : IMiddleware
    {
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;
        private readonly IEventRepository _eventRepository;
        private readonly IContextUser _contextUser;

        public ExceptionHandlingMiddleware(ILogger<ExceptionHandlingMiddleware> logger, IEventRepository eventRepository, IContextUser contextUser)
        {
            _logger = logger;
            _eventRepository = eventRepository;
            _contextUser = contextUser;
        }

        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            string _g = Guid.NewGuid().ToString();
            string _rs = "success";
            string _module = "PO";
            try
            {
                //Begin event log
                try
                {
                    //Bổ sung biến môi trường bật tắt sử dụng log dữ liệu sau
                    if (context.Request.Path != "/health")
                    {
                        string body = "";
                        string query = "";
                        try
                        {
                            query = context.Request.QueryString.HasValue ? context.Request.QueryString.ToString() : "";
                        }
                        catch
                        { }

                        if (context.Request.HasFormContentType)
                        {
                            var form = await context.Request.ReadFormAsync();
                            var formFields = form.ToDictionary(x => x.Key, x => x.Value.ToString());
                            body = JsonSerializer.Serialize(formFields);
                        }
                        else if (context.Request.ContentLength > 0 &&
                                 (context.Request.ContentType?.Contains("application/json") ?? false))
                        {
                            context.Request.EnableBuffering();
                            using var reader = new StreamReader(context.Request.Body, Encoding.UTF8, leaveOpen: true);
                            body = await reader.ReadToEndAsync();
                            context.Request.Body.Position = 0;
                        }
                        string fullInput = $"{(context.Request.Host.HasValue ? context.Request.Host.Value : "unknown-host")}\n#$$#\n{query}\n#$$#\n{body}";

                        await _eventRepository.AddLog(new ELogWriteQueueEvent()
                        {
                            ModuleId = _module,
                            Key = _g,
                            Action = "begin",
                            Path = context.Request.Path,
                            Type = context.Request.Method,
                            DataInput = fullInput,
                            CreatedBy = _contextUser.UserId,
                            CreatedByName = _contextUser.UserName,
                            CreatedDate = DateTime.Now,
                        });
                    }
                }
                catch
                { }

                await next(context);
            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
                _rs = $"error: {e.Message}";
                await HandleExceptionAsync(context, e);
            }
            finally
            {
                //Event finished log
                try
                {
                    //Bổ sung biến môi trường bật tắt sử dụng log dữ liệu sau
                    if (context.Request.Path != "/health")
                    {
                        await _eventRepository.AddLog(new ELogWriteQueueEvent()
                        {
                            ModuleId = _module,
                            Key = _g,
                            Action = "end",
                            Path = context.Request.Path,
                            DataInput = $"{_rs}",
                            CreatedBy = _contextUser.UserId,
                            CreatedByName = _contextUser.UserName,
                            CreatedDate = DateTime.Now,
                        });
                    }
                }
                catch
                { }
                _logger.LogInformation("Kết thúc xử lý request: {Path}", context.Request.Path);
            }
        }

        private static async Task HandleExceptionAsync(HttpContext httpContext, Exception exception)
        {
            var statusCode = GetStatusCode(exception);

            var response = new
            {
                title = GetTitle(exception),
                status = statusCode,
                detail = exception.Message,
                errors = GetErrors(exception),
            };

            httpContext.Response.ContentType = "application/json";

            httpContext.Response.StatusCode = statusCode;

            await httpContext.Response.WriteAsync(JsonSerializer.Serialize(response));
        }
        private static int GetStatusCode(Exception exception) =>
        exception switch
        {
            IdentityException.TokenException => StatusCodes.Status401Unauthorized,
            UserException.UserPasswordException => StatusCodes.Status401Unauthorized,
            //ProductException.ProductFieldException => StatusCodes.Status406NotAcceptable, // Should be remove later
            BadRequestException => StatusCodes.Status400BadRequest,
            NotFoundException => StatusCodes.Status404NotFound,
            //Application.Exceptions.ValidationException => StatusCodes.Status422UnprocessableEntity,
            //FluentValidation.ValidationException => StatusCodes.Status400BadRequest,
            FormatException => StatusCodes.Status422UnprocessableEntity,
            _ => StatusCodes.Status500InternalServerError
        };

        private static string GetTitle(Exception exception) =>
            exception switch
            {
                NetDevPack.Exceptions.DomainException applicationException => applicationException.Title,
                _ => "Server Error"
            };
        private static IReadOnlyCollection<ValidationError> GetErrors(Exception exception)
        {
            IReadOnlyCollection<ValidationError> errors = null;

            if (exception is ValidationException validationException)
            {
                errors = validationException.Errors;
            }

            return errors;
        }

    }
}
