using Catelog.Core.Repositories;
using Catelog.Pattern.Mappers;
using Catelog.Pattern.Queries;
using Catelog.Pattern.Responses;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Catelog.Pattern.Handlers
{
    public class GetProductByNameHandler : IRequestHandler<GetProductByNameQuery, IList<ProductResponse>>
    {
        private ProductRepo _productRepo { get; set; }
        public GetProductByNameHandler(ProductRepo productRepo) { _productRepo = productRepo; }

        public async Task<IList<ProductResponse>> Handle(GetProductByNameQuery request, CancellationToken cancellationToken)
        {
            var prdName = await _productRepo.GetProductByName(request.Name);
            var namerespo=ProductMapper.Mapper.Map<IList<ProductResponse>>(prdName);
            return namerespo;
        }
    }
}
