using AutoMapper;
using Catelog.Application;
using Catelog.Core.Enitites;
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
    public class GetAllBrandsHandler : IRequestHandler<GetAllBrandQueries, IList<BrandResponse>>
    {
        private BrandRepo _brandRepo { get; set; }
        public GetAllBrandsHandler(BrandRepo brandRepo)
        {
            _brandRepo = brandRepo;
        }
        public async Task<IList<BrandResponse>> Handle(GetAllBrandQueries request, CancellationToken cancellationToken)
        {
            var brandList = await _brandRepo.GetAllProductBrands();
            var brandResponseList= ProductMapper.Mapper.Map<IList<ProductBrands>,IList<BrandResponse>>(brandList.ToList());
            return brandResponseList;
        }
    }
}
