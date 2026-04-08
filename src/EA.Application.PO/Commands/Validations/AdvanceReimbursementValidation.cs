using EA.Domain.PO.Interfaces;
using EA.Infra.PO.Repository;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Application.PO.Commands.Validations
{
    public abstract class AdvanceReimbursementValidation<T> : AbstractValidator<T> where T : AdvanceReimbursementCommand
    {
        protected readonly IAdvanceReimbursementRepository _context;
        private Guid Id;
        public AdvanceReimbursementValidation(IAdvanceReimbursementRepository context)
        {
            _context = context;
        }
        public AdvanceReimbursementValidation(IAdvanceReimbursementRepository context, Guid id)
        {
            _context = context;
            Id = id;
        }

        protected void ValidateId()
        {
            RuleFor(c => c.Id)
                .NotEqual(Guid.Empty);
        }

        //protected void ValidateAddCodeUnique()
        //{
        //    RuleFor(x => new { x.Code, x.Name }) // Kiểm tra cả hai khóa
        //        .Must(keys => IsAddUnique(keys.Code, keys.Name))
        //        .WithMessage("Code already exists");
        //}

        ///// <summary>
        ///// Kiểm tra đã tồn tại cặp khóa này là duy nhất không
        ///// </summary>
        ///// <param name="code"></param>
        ///// <param name="name"></param>
        ///// <returns></returns>
        //private bool IsAddUnique(string code, string name)
        //{
        //    var model = _context.GetByKey(code, name).Result;
        //    if (model == null)
        //    {
        //        return true;
        //    }
        //    return false;
        //}

        //protected void ValidateEditCodeUnique()
        //{
        //    RuleFor(x => new { x.Code, x.Name }) // Kiểm tra cả hai khóa
        //        .Must(keys => IsEditUnique(keys.Code, keys.Name))
        //        .WithMessage("Code already exists");
        //}

        ///// <summary>
        ///// Kiểm tra mã tồn tại chưa và kiểm tra nếu tồn tại thì có trùng với mã cũ không
        ///// </summary>
        ///// <param name="id"></param>
        ///// <returns></returns>
        //private bool IsEditUnique(Guid id)
        //{
        //    var model = _context.GetById(id).Result;
        //    if (model == null || model.Id == id)
        //    {
        //        return true;
        //    }
        //    return false;
        //}

        //protected void ValidateCode()
        //{
        //    RuleFor(c => c.Code)
        //        .NotEmpty()
        //        .WithMessage("Please ensure you have entered the code")
        //        .Length(0, 50)
        //        .WithMessage("The code must have between 0 and 50 characters");
        //}

        //protected void ValidateName()
        //{
        //    RuleFor(c => c.Name)
        //        .Length(0, 500)
        //        .WithMessage("The code must have between 0 and 500 characters");
        //}
    }
    public class AdvanceReimbursementAddCommandValidation : AdvanceReimbursementValidation<AdvanceReimbursementAddCommand>
    {
        public AdvanceReimbursementAddCommandValidation(IAdvanceReimbursementRepository context) : base(context)
        {
            ValidateId();
            //ValidateAddCodeUnique();
            //ValidateCode();
            //ValidateName();
        }
    }
    public class AdvanceReimbursementEditCommandValidation : AdvanceReimbursementValidation<AdvanceReimbursementEditCommand>
    {
        public AdvanceReimbursementEditCommandValidation(IAdvanceReimbursementRepository context) : base(context)
        {
            ValidateId();
            //ValidateAddCodeUnique();
            //ValidateCode();
            //ValidateName();
            //IsEditUnique();
        }
    }
    public class AdvanceReimbursementDeleteCommandValidation : AdvanceReimbursementValidation<AdvanceReimbursementDeleteCommand>
    {
        public AdvanceReimbursementDeleteCommandValidation(IAdvanceReimbursementRepository context) : base(context)
        {
            ValidateId();
        }
    }
}
