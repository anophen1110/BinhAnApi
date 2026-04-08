using Consul;
using EA.Application.PO.Commands.Validations;
using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Application.PO.Commands
{
    public class SyntaxCodeCommand : Command
    { 
    }
      
    public class UseCodeCommand : SyntaxCodeCommand
    {
            public string Syntax { get; set; }
            public string Code { get; set; }

        public UseCodeCommand(string syntax, string code)
        {
            Syntax = syntax;
            Code = code;
        }
    }
}
