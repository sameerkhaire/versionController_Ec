using Catelog.Core.Enitites;
using Catelog.Core.Repositories;
using Catelog.Pattern.Command;
using Catelog.Pattern.Mappers;
using Catelog.Pattern.Responses;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Catelog.Pattern.Handlers
{
    public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, ProductResponse>
    {
        private  ProductRepo _respo { get; set; }
        public CreateProductCommandHandler(ProductRepo productRepo) { _respo = productRepo; }
        public async Task<ProductResponse> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            var productEntity = ProductMapper.Mapper.Map<Product>(request);
            if (productEntity == null) { throw new ApplicationException("There is an issue while creating Mapping"); }
            var newprds= await _respo.CreateProduct(productEntity);
            var prdsRespo=ProductMapper.Mapper.Map<ProductResponse>(newprds);
            return prdsRespo;
        }
    }
}
