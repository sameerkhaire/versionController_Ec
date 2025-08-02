

using Catelog.Core.Enitites;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;
using MediatR;
using Catelog.Pattern.Responses;

namespace Catelog.Pattern.Command
{
    public class CreateProductCommand:IRequest<ProductResponse>
    {
        public string Name { get; set; }
        public string Summary { get; set; }
        public string Description { get; set; }
        public string ImageFile { get; set; }
        public ProductBrands Brands { get; set; }
        public ProductTypes Types { get; set; }
        public decimal price { get; set; }
    }
}
