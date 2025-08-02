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
    public class TypesContextSeed
    {
        public static void SeedData(IMongoCollection<ProductTypes> productTypesCollection)
        {
            bool checktypes = productTypesCollection.Find(x => true).Any();
            string path = Path.Combine("Data", "type.json");
            if (!checktypes)
            {
                var brandAllData = File.ReadAllText(path);
                var types = JsonSerializer.Deserialize<List<ProductTypes>>(brandAllData);
                if (types != null)
                {
                    foreach (var type in types)
                    {
                        productTypesCollection.InsertOneAsync(type);
                    }
                }
            }
        }
    }
}

