using Catelog.Core.Enitites;
using Catelog.Core.IRepositories;
using Catelog.Infrastructure;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Catelog.Application.Repositories
{
    public class TypeRepo : ITypeRepo
    {
        public CatelogContext _context { get; set; }
        public TypeRepo(CatelogContext catelogContext)
        {
            _context = catelogContext;
        }
        public async Task<IEnumerable<ProductTypes>> GetAllProductTypes()
        {
            return await _context.types.Find(x => true).ToListAsync();
        }
    }
}
