using EA.Domain.po.Interfaces;
using EA.Infra.po.Repository;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Application.po.Commands.Validations
{
    public abstract class PurchaseRecommendValidation<T> : AbstractValidator<T> where T : PurchaseRecommendCommand
    {
        protected readonly IPurchaseRecommendRepository _context;
        private Guid Id;
        public PurchaseRecommendValidation(IPurchaseRecommendRepository context)
        {
            _context = context;
        }
        public PurchaseRecommendValidation(IPurchaseRecommendRepository context, Guid id)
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
    public class PurchaseRecommendAddCommandValidation : PurchaseRecommendValidation<PurchaseRecommendAddCommand>
    {
        public PurchaseRecommendAddCommandValidation(IPurchaseRecommendRepository context) : base(context)
        {
            ValidateId();
            //ValidateAddCodeUnique();
            //ValidateCode();
            //ValidateName();
        }
    }
    public class PurchaseRecommendEditCommandValidation : PurchaseRecommendValidation<PurchaseRecommendEditCommand>
    {
        public PurchaseRecommendEditCommandValidation(IPurchaseRecommendRepository context) : base(context)
        {
            ValidateId();
            //ValidateAddCodeUnique();
            //ValidateCode();
            //ValidateName();
            //IsEditUnique();
        }
    }
    public class PurchaseRecommendDeleteCommandValidation : PurchaseRecommendValidation<PurchaseRecommendDeleteCommand>
    {
        public PurchaseRecommendDeleteCommandValidation(IPurchaseRecommendRepository context) : base(context)
        {
            ValidateId();
        }
    }
}
