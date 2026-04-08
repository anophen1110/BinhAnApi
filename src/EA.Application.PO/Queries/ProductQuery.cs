using EA.Domain.PO.Interfaces;
using EA.NetDevPack.Queries;

namespace EA.Application.PO.Queries
{

    public class ProductQueryByCategoryRootId : IQuery<string>
    {
        public ProductQueryByCategoryRootId(Guid id)
        {
            Id= id;
        }
        public Guid Id { get; set; }
    }

    public class ProductQueryHandler : IQueryHandler<ProductQueryByCategoryRootId, string>
    {
        private readonly IProductRepository _productRepository;
        public ProductQueryHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<string> Handle(ProductQueryByCategoryRootId request, CancellationToken cancellationToken)
        {

            var result = await _productRepository.GetByCategoryRootId(request.Id);
            return result;
        }

    }
}
