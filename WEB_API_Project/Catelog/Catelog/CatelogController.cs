using Catelog.Controllers;
using Catelog.Pattern.Queries;
using Catelog.Pattern.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Catelog
{
    public class CatelogController:ApiController
    {
        private readonly IMediator _mediator;
        public CatelogController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpGet("GetProductById/{id}")]
        public async Task<ActionResult<ProductResponse>> GetProductById(string id)
        {
            var query = new GetProductByIdQuery(id);
            var result= await _mediator.Send(query);
            return Ok(result);
        }
        [HttpGet("GetProductByName/{name}")]
        public async Task<ActionResult<ProductResponse>> GetProductByName(string name)
        {
            var query=new GetProductByNameQuery(name);
            var result=await _mediator.Send(query);
            return Ok(result);
        }

        [HttpGet("GetAllProducts")]
        public async Task<ActionResult<List<ProductResponse>>> GetAllProducts()
        {
            var query = new GetAllProductQueries();
            var result= await _mediator.Send(query);
            return Ok(result);
        }
    }
}
