using Catelog.Core.Enitites;
using Catelog.Core.IRepositories;
using Catelog.Infrastructure;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Catelog.Application
{
    public class BrandRepo:IBrandRepo
    {
        public  CatelogContext _context { get;set; }
        public BrandRepo(CatelogContext catelogContext)
        {
            _context=catelogContext;
        }

        public async Task<IEnumerable<ProductBrands>> GetAllProductBrands()
        {
            return await _context.brands.Find(x=>true).ToListAsync();
        }
    }
}
