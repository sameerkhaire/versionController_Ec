using AutoMapper;
using Catelog.Core.Enitites;
using Catelog.Pattern.Command;
using Catelog.Pattern.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Catelog.Pattern.Mappers
{
    public class ProductMappingProfile:Profile
    {
        public ProductMappingProfile()
        {
            CreateMap<ProductBrands,BrandResponse>().ReverseMap();
            CreateMap<Product,ProductResponse>().ReverseMap();
            CreateMap<ProductTypes,ProductResponse>().ReverseMap();
            CreateMap<Product,CreateProductCommand>().ReverseMap();
        }
    }
}
