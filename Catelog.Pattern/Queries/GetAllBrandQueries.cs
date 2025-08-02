using Catelog.Pattern.Responses;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Catelog.Pattern.Queries
{
    public class GetAllBrandQueries:IRequest<IList<BrandResponse>>
    {

    }
}
