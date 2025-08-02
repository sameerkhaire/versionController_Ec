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
    public class GetProductByIdHandler : IRequestHandler<GetProductByIdQuery, ProductResponse>
    {
        public  ProductRepo _respo { get; set; }
        public GetProductByIdHandler(ProductRepo productRepo) { _respo = productRepo; }
        public async  Task<ProductResponse> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
        {
           var repo= await _respo.GetProductById(request._Id);
           var prdRespo=ProductMapper.Mapper.Map<ProductResponse>(repo);
            return prdRespo;
        }
    }
}
