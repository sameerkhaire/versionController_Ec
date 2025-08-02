

using Catelog.Core.Enitites;
using MongoDB.Driver;

namespace Catelog.Infrastructure
{
    public interface ICatelogContext
    {
        IMongoCollection<Product> products { get; }
        IMongoCollection<ProductBrands> brands { get; }
        IMongoCollection<ProductTypes> types { get; }
    }
}
