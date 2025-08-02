using Catelog.Core.Enitites;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Catelog.Infrastructure
{
    public static class BrandContextSeed
    {
        public static void SeedData(IMongoCollection<ProductBrands> productBrandsCollection)
        {
            bool checkBrands = productBrandsCollection.Find(x => true).Any();
            string path = Path.Combine("Data","brand.json");
            if (!checkBrands)
            {
                var brandAllData = File.ReadAllText(path);
                var brands = JsonSerializer.Deserialize<List<ProductBrands>>(brandAllData);
                if (brands != null)
                {
                    foreach (var brand in brands)
                    {
                        productBrandsCollection.InsertOneAsync(brand);
                    }
                }
            }
        }
    }
}
