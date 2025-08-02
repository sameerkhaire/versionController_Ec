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
    public class GetProductBrandByName : IRequestHandler<GetProductByBrandNameQuery, IList<ProductResponse>>
    {
        private ProductRepo _repo { get; set; }
        public GetProductBrandByName(ProductRepo productRepo) { _repo = productRepo; }
        public async Task<IList<ProductResponse>> Handle(GetProductByBrandNameQuery request, CancellationToken cancellationToken)
        {
            var data = await _repo.GetProductByBrand(request.brand);
            var respo = ProductMapper.Mapper.Map<IList<ProductResponse>>(data);
            return respo;
        }
    }
}
