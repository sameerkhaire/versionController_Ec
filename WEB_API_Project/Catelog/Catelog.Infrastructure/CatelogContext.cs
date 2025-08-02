using Catelog.Core.Enitites;
using Microsoft.Extensions.Configuration;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Catelog.Infrastructure
{
    public class CatelogContext : ICatelogContext
    {
        public IMongoCollection<Product> products { get; }

        public IMongoCollection<ProductBrands> brands { get; }

        public IMongoCollection<ProductTypes> types { get; }

        public CatelogContext(IConfiguration configuration)
        {
            var client = new MongoClient(configuration.GetValue<string>("DatabaseSettings:Connectionstring"));
            var database = client.GetDatabase(configuration.GetValue<string>("DatabaseSettings:DatabaseName"));
            brands = database.GetCollection<ProductBrands>(configuration.GetValue<string>("DatabaseSettings:BrandsCollection"));
            types = database.GetCollection<ProductTypes>(configuration.GetValue<string>("DatabaseSettings:TypesCollection"));
            products = database.GetCollection<Product>(configuration.GetValue<string>("DatabaseSettings:CollectionName"));
            BrandContextSeed.SeedData(brands);
            TypesContextSeed.SeedData(types);
            ProductContextSeed.SeedData(products);
        }
    }
}
