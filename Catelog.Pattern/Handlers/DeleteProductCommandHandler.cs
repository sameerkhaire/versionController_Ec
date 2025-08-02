using Catelog.Core.Repositories;
using Catelog.Pattern.Command;
using MediatR;

namespace Catelog.Pattern.Handlers
{
    public class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommand, bool>
    {
        private  ProductRepo _respo { get; set; }
        public DeleteProductCommandHandler(ProductRepo productRepo) { _respo = productRepo; }
        public async Task<bool> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
        {
            return await _respo.DeleteProduct(request._Id);
        }
    }
}
