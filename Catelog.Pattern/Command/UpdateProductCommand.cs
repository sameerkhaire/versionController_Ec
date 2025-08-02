using Catelog.Core.Enitites;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;
using MediatR;

namespace Catelog.Pattern.Command
{
    public class UpdateProductCommand:IRequest<bool>
    {
        [BsonElement("Name")]
        public string Name { get; set; }
        public string Summary { get; set; }
        public string Description { get; set; }
        public string ImageFile { get; set; }
        public ProductBrands Brands { get; set; }
        public ProductTypes Types { get; set; }
        [BsonRepresentation(BsonType.Decimal128)]
        public decimal price { get; set; }
    }
}
