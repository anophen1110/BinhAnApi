using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.Context;
using EA.NetDevPack.Messaging;
using FluentValidation.Results;
using MediatR;

namespace EA.Application.PO.Commands
{
    internal class ExpectedDeliveryCommandHandler : CommandHandler, 
        IRequestHandler<ExpectedDeliveryAddCommand, ValidationResult>, 
        IRequestHandler<ExpectedDeliveryDeleteCommand, ValidationResult>, 
        IRequestHandler<ExpectedDeliveryAddRangeCommand, ValidationResult>, 
        IRequestHandler<ExpectedDeliveryEditCommand, ValidationResult>
    {
        private readonly IExpectedDeliveryRepository _ExpectedDeliveryRepository;
        private readonly IContextUser _contextUser;

        public ExpectedDeliveryCommandHandler(IExpectedDeliveryRepository ExpectedDeliveryRepository, IContextUser contextUser)
        {
            _ExpectedDeliveryRepository = ExpectedDeliveryRepository;
            _contextUser = contextUser;
        }
        public void Dispose()
        {
            _ExpectedDeliveryRepository.Dispose();
        }

        public async Task<ValidationResult> Handle(ExpectedDeliveryAddRangeCommand request, CancellationToken cancellationToken)
        {
            var create = _contextUser.GetUserId();
            var createdDate = DateTime.Now;
            var createName = _contextUser.UserClaims.FullName;
            var list = await _ExpectedDeliveryRepository.GetByPurchaseProductId(request.ListGuidPurchaseProduct);
            List<ExpectedDelivery> listAdd = new List<ExpectedDelivery>();
            List<ExpectedDelivery> listEdit = new List<ExpectedDelivery>();
            List<ExpectedDelivery> listExist = new List<ExpectedDelivery>();
            if (request.List.Count > 0)
            {
                foreach(var item in request.List)
                {
                    var record = list?.Where(x => x.Id == item.Id).FirstOrDefault();
                    if (record is null)
                    {
                        listAdd.Add(new ExpectedDelivery
                        {
                            Id = Guid.NewGuid(),
                            PurchaseProductId= item.PurchaseProductId,
                            ExpectedDate= item.ExpectedDate,
                            QuantityExpected= item.QuantityExpected,
                            Note = item.Note,
                            CreatedBy = create,
                            CreatedDate = createdDate,
                            CreatedByName = createName
                        });
                    } else
                    {
                        record.QuantityExpected = item.QuantityExpected;
                        record.Note = item.Note;
                        record.ExpectedDate= item.ExpectedDate;
                        record.UpdatedBy = create;
                        record.UpdatedDate = createdDate;
                        record.UpdatedByName = createName;
                        if (item.IsChange == true)
                        {
                            listEdit.Add(record);
                        }
                        listExist.Add(record);
                    }
                } 
            }
            
            if (listAdd.Count > 0)
            {
                _ExpectedDeliveryRepository.Add(listAdd);
            }
            if (listEdit.Count > 0)
            {
                _ExpectedDeliveryRepository.Update(listEdit);
            }
            var listDel = list.Where(x => !listExist.Select(l => l.Id).ToList().Contains(x.Id)).ToList();
            if (listDel.Count > 0)
            {
                _ExpectedDeliveryRepository.Remove(listDel);
            }

            return await Commit(_ExpectedDeliveryRepository.UnitOfWork);
        }
        public async Task<ValidationResult> Handle(ExpectedDeliveryAddCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidExpectedDelivery(_ExpectedDeliveryRepository)) return request.ValidationResult;
            var create = _contextUser.GetUserId();
            var createdDate = DateTime.Now;
            var createName = _contextUser.UserClaims.FullName;
            var ExpectedDelivery = new ExpectedDelivery
            {
                Id = request.Id,
                PurchaseProductId= request.PurchaseProductId,
                ExpectedDate= request.ExpectedDate,
                QuantityExpected= request.QuantityExpected,
                Note = request.Note,
                CreatedBy = create,
                CreatedDate = createdDate,
                CreatedByName = createName
            };

            _ExpectedDeliveryRepository.Add(ExpectedDelivery);

            return await Commit(_ExpectedDeliveryRepository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(ExpectedDeliveryDeleteCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidExpectedDelivery(_ExpectedDeliveryRepository)) return request.ValidationResult;
            var ExpectedDelivery = new ExpectedDelivery
            {
                Id = request.Id
            };

            //add domain event
            //ExpectedDelivery.AddDomainEvent(new UserAddEvent(user.Id, user.LoginId, user.FullName));

            _ExpectedDeliveryRepository.Remove(ExpectedDelivery);
            return await Commit(_ExpectedDeliveryRepository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(ExpectedDeliveryEditCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidExpectedDelivery(_ExpectedDeliveryRepository)) return request.ValidationResult;
            var create = _contextUser.GetUserId();
            var createdDate = DateTime.Now;
            var createName = _contextUser.UserClaims.FullName;
            var pc = await _ExpectedDeliveryRepository.GetById(request.Id);
            if (pc != null)
            {
                pc.ExpectedDate= request.ExpectedDate;
                pc.QuantityExpected= request.QuantityExpected;
                pc.Note = request.Note;
                pc.UpdatedBy = create;
                pc.UpdatedDate = createdDate;
                pc.UpdatedByName = createName;
                _ExpectedDeliveryRepository.Update(pc);
            }

            return await Commit(_ExpectedDeliveryRepository.UnitOfWork);
        }
    }
}
