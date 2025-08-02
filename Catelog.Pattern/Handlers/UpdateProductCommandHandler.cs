using Catelog.Core.Enitites;
using Catelog.Core.Repositories;
using Catelog.Pattern.Command;
using Catelog.Pattern.Mappers;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Catelog.Pattern.Handlers
{
    internal class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, bool>
    {
        private ProductRepo _respo{ get; set; }
        public UpdateProductCommandHandler(ProductRepo productRepo)
        {
            _respo = productRepo;
        }
        public async Task<bool> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
        {
            var prdEntity = ProductMapper.Mapper.Map<Product>(request);
            var prds = await _respo.UpdateProduct(prdEntity);
            return ProductMapper.Mapper.Map<bool>(prdEntity);
            
        }
    }
}
