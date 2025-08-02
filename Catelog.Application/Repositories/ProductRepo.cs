using Catelog.Core.Enitites;
using Catelog.Core.IRepositories;
using Catelog.Infrastructure;
using MongoDB.Driver;
using ZstdSharp.Unsafe;

namespace Catelog.Core.Repositories
{
    public class ProductRepo : IProductRepo
    {
        public CatelogContext _catelog { get; set; }
        public ProductRepo(CatelogContext catelogContext)
        {
            _catelog = catelogContext;
        }
        public async  Task<Product> CreateProduct(Product product)
        {
            if (product == null) return null;
            _catelog.products.InsertOneAsync(product);
            return product;
        }

        public async Task<bool> DeleteProduct(string id)
        {
            var deltedProducts = await _catelog.products.DeleteOneAsync(x => x.Id == id);
            return deltedProducts.IsAcknowledged && deltedProducts.DeletedCount > 0;
        }

        public async Task<IEnumerable<Product>> GetAllProducts()
        {
            return await _catelog.products.Find(p=>true).ToListAsync();
        }

        public async Task<IEnumerable<Product>> GetProductByBrand(string brand)
        {
           return await _catelog.products.Find(x=>x.Brands.Name.ToLower()==brand.ToLower()).ToListAsync();
        }

        public async Task<Product> GetProductById(string id)
        {
           return await _catelog.products.Find(x=>x.Id == id).FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<Product>> GetProductByName(string name)
        {
           return await _catelog.products.Find(x=>x.Name.ToLower()==name.ToLower()).ToListAsync();
        }

        public async Task<bool> UpdateProduct(Product product)
        {
            var updatePrds = await _catelog.products.ReplaceOneAsync(x => x.Id == product.Id, product);
            return updatePrds.IsAcknowledged && updatePrds.ModifiedCount > 0;
        }
    }
}
