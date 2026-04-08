using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.Domain.PO.QueryModels;
using EA.NetDevPack.Messaging;
using FluentValidation.Results;
using MediatR;

namespace EA.Application.PO.Commands.Handler
{
    internal class SyntaxCodeCommandHandler : CommandHandler, IRequestHandler<UseCodeCommand, ValidationResult>
    {
        private readonly ISyntaxCodeRepository _syntaxCodeRepository;

        public SyntaxCodeCommandHandler(ISyntaxCodeRepository syntaxCodeRepository)
        {
            _syntaxCodeRepository = syntaxCodeRepository;
        }
        //public void Dispose()
        //{
        //    _syntaxCodeRepository.Dispose();
        //}

        public async Task<ValidationResult> Handle(UseCodeCommand request, CancellationToken cancellationToken)
        {
            _syntaxCodeRepository.UseCode(request.Syntax, request.Code);
            return new ValidationResult();
        }
      
    }
}
