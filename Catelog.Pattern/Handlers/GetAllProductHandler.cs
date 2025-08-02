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
    public class GetAllProductHandler : IRequestHandler<GetAllProductQueries, IList<ProductResponse>>
    {
        private ProductRepo _repo { get; set; }
        public GetAllProductHandler(ProductRepo productRepo)
        {
            _repo = productRepo;
        }
        public async Task<IList<ProductResponse>> Handle(GetAllProductQueries request, CancellationToken cancellationToken)
        {
            var prds= await _repo.GetAllProducts();
            var prodrespoList=ProductMapper.Mapper.Map<IList<ProductResponse>>(prds);
            return prodrespoList;
        }
    }
}
