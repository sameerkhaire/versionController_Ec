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
    public class ProductContextSeed
    {
        public static void SeedData(IMongoCollection<Product> productsCollection)
        {
            bool checkproducts = productsCollection.Find(x => true).Any();
            string path = Path.Combine("Data", "product.json");
            if (!checkproducts)
            {
                var productAllData = File.ReadAllText(path);
                var products = JsonSerializer.Deserialize<List<Product>>(productAllData);
                if (products != null)
                {
                    foreach (var prd in products)
                    {
                        productsCollection.InsertOneAsync(prd);
                    }
                }
            }
        }
    }
}
