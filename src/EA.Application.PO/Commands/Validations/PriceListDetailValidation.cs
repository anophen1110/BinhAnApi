using EA.Domain.PO.Interfaces;
using FluentValidation;

namespace EA.Application.PO.Commands.Validations
{
    public abstract class PriceListDetailValidation<T> : AbstractValidator<T> where T : PriceListDetailCommand

    {
        protected readonly IPriceListDetailRepository _context;
        private Guid Id;

        public PriceListDetailValidation(IPriceListDetailRepository context)
        {
            _context = context;
        }
        public PriceListDetailValidation(IPriceListDetailRepository context, Guid id)
        {
            _context = context;
            Id = id;
        }

        private bool IsAddUnique(string item)
        {
            //var model = _context.GetByCode(item).Result;

            //if (model == null)
            //{
            //    return true;
            //}
            var _item = item;
            return true;
        }
        private bool IsEditUnique(string item)
        {
            //var model = _context.GetByCode(item).Result;

            //if (model == null || model.Id == Id)
            //{
            //    return true;
            //}

            var _item = item;
            return true;
        }

        protected void ValidateId()
        {
            RuleFor(c => c.Id)
                .NotEqual(Guid.Empty);
        }
    }
    //public class PriceListDetailAddCommandValidation : PriceListDetailValidation<PriceListDetailAddCommand>
    //{
    //    public PriceListDetailAddCommandValidation(IPriceListDetailRepository context) : base(context)
    //    {
    //        ValidateId();
    //        ValidateAddCodeUnique();
    //        ValidateCode();
    //    }
    //}
    //public class PriceListDetailEditCommandValidation : PriceListDetailValidation<PriceListDetailEditCommand>
    //{
    //    public PriceListDetailEditCommandValidation(IPriceListDetailRepository context, Guid id) : base(context, id)
    //    {
    //        ValidateId();
    //        ValidateEditCodeUnique();
    //        ValidateCode();
    //    }
    //}

    //public class PriceListDetailDeleteCommandValidation : PriceListDetailValidation<PriceListDetailDeleteCommand>
    //{
    //    public PriceListDetailDeleteCommandValidation(IPriceListDetailRepository context) : base(context)
    //    {
    //        ValidateId();
    //    }
    //}

}
