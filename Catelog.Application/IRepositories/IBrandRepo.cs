using Catelog.Core.Enitites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Catelog.Core.IRepositories
{
    public interface IBrandRepo
    {
        Task<IEnumerable<ProductBrands>> GetAllProductBrands();
    }
}
