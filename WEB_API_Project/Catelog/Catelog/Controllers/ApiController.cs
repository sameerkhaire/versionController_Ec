using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;

namespace Catelog.Controllers
{
    [ApiVersion("1")]
    [Route("api/v{version:apiVersion}/{Controller}")]
    [ApiController]
    public class ApiController:ControllerBase
    {
    }
}
