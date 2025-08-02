using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Catelog.Core.Enitites
{
    public class CatelogEntity
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }
    }
}
