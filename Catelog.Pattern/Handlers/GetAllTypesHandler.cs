using Catelog.Application.Repositories;
using Catelog.Pattern.Mappers;
using Catelog.Pattern.Queries;
using Catelog.Pattern.Responses;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Catelog.Pattern.Handlers
{
    public class GetAllTypesHandler : IRequestHandler<GetAllTypesQuery, IList<TypesResponse>>
    {
        private TypeRepo _typeRepo { get; set; }
        public GetAllTypesHandler(TypeRepo typeRepo) { _typeRepo = typeRepo; }
        public async Task<IList<TypesResponse>> Handle(GetAllTypesQuery request, CancellationToken cancellationToken)
        {
            var types= await _typeRepo.GetAllProductTypes();
            var typeRepo= ProductMapper.Mapper.Map<IList<TypesResponse>>(types);
            return typeRepo;
        }
    }
}
