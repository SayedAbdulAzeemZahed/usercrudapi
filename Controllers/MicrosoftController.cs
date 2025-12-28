using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace UserCrudApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = "MicrosoftOnly" , Roles = "Superadmin,Admin")]
    public class MicrosoftController : ControllerBase
    {
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public ActionResult Get()
        {
            try
            {
                return Ok("this is microsoft");
            }
            catch ( Exception ex )
            {
                return Problem(title: "Microsoft endpoint failed" , detail: ex.Message , statusCode: 500);
            }
        }
    }
}
