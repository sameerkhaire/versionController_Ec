using MongoDB.Bson.Serialization.Attributes;
namespace Catelog.Core.Enitites
{
    public class ProductBrands: CatelogEntity
    {
        [BsonElement("Name")]
        public string Name { get; set; }
    }
}
