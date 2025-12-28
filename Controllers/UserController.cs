using AutoMapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using UserCrudApi.Data;
using UserCrudApi.Data.Repository;
using UserCrudApi.Models;
using System.Net;

namespace UserCrudApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    [Authorize(AuthenticationSchemes = "LoginForLocalUsers" , Roles = "Admin,Superadmin")]
    public class UsersController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly IUserRepository _userRepository;
        private APIResponse _apiResponse;
        public UsersController(IMapper mapper , IUserRepository userRepository)
        {
            _mapper = mapper;
            _userRepository = userRepository;
            _apiResponse = new APIResponse();
        }

        // GET: api/users/GetAllUsers
        [HttpGet]
        [Route("GetAllUsers")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<APIResponse>> GetAllAsync()
        {
            try
            {
                var users = await _userRepository.GetAllsAsync();
                _apiResponse.Data = _mapper.Map<List<UserDTO>>(users);
                _apiResponse.Status = true;
                _apiResponse.StatusCode = HttpStatusCode.OK;
                return _apiResponse;
            }
            catch ( Exception ex )
            {
                return Problem(title: "Failed to load users" , detail: ex.Message , statusCode: 500);
            }
        }

        // GET: api/users/{id}
        [HttpGet("{id}" , Name = "GetUserById")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<APIResponse>> GetAsync(int id)
        {
            try
            {
                if ( id <= 0 )
                    return BadRequest("Id must be greater than 0.");

                var usr = await _userRepository.GetAsync(user => user.Id == id);
                if ( usr == null )
                    return NotFound("User not found.");

                _apiResponse.Data = _mapper.Map<UserDTO>(usr);
                _apiResponse.Status = true;
                _apiResponse.StatusCode = HttpStatusCode.OK;
                return _apiResponse;
            }
            catch ( Exception ex )
            {
                return Problem(title: "Failed to get user by id" , detail: ex.Message , statusCode: 500);
            }
        }

        // GET: api/users/GetUserByName?name=abc
        [HttpGet]
        [Route("GetUserByName")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<APIResponse>> GetByNameAsync([FromQuery] string name)
        {
            try
            {
                if ( string.IsNullOrWhiteSpace(name) )
                    return BadRequest("Name is required.");

                var lowered = name.Trim().ToLower();

                var usr = await _userRepository.GetAsync(user =>
                    user.Name != null && user.Name.ToLower().Contains(lowered));

                if ( usr == null )
                    return NotFound("User not found.");

                _apiResponse.Data = _mapper.Map<UserDTO>(usr);
                _apiResponse.Status = true;
                _apiResponse.StatusCode = HttpStatusCode.OK;
                return _apiResponse;
            }
            catch ( Exception ex )
            {
                return Problem(title: "Failed to search user by name" , detail: ex.Message , statusCode: 500);
            }
        }

        // POST: api/users
        [HttpPost]
        //[Route("Create")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<APIResponse>> CreateAsync([FromBody] UserDTO model)
        {
            try
            {
                if ( model == null )
                    return BadRequest("User payload is required.");

                // Optional: basic validation (DTO validation is better with [Required] attributes)
                if ( string.IsNullOrWhiteSpace(model.Name) )
                    return BadRequest("Name is required.");
                if ( string.IsNullOrWhiteSpace(model.Email) )
                    return BadRequest("Email is required.");
                if ( string.IsNullOrWhiteSpace(model.Address) )
                    return BadRequest("Address is required.");

                var user = _mapper.Map<User>(model);

                await _userRepository.CreateAsync(user);

                // make sure returned DTO includes generated id
                model.Id = user.Id;
                _apiResponse.Data = model;
                _apiResponse.Status = true;
                _apiResponse.StatusCode = HttpStatusCode.OK;
                return CreatedAtRoute(
                    "GetUserById" ,
                    new { id = user.Id } ,
                    model
                );
            }
            catch ( Exception ex )
            {
                _apiResponse.Errors.Add(ex.Message);
                _apiResponse.StatusCode = HttpStatusCode.InternalServerError;
                _apiResponse.Status = false;
                return _apiResponse;
            }
        }

        // PUT: api/users/UpdateUser
        [HttpPut]
        [Route("UpdateUser")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult> UpdateAsync([FromBody] UserDTO model)
        {
            try
            {
                if ( model == null )
                    return BadRequest("User payload is required.");

                if ( model.Id <= 0 )
                    return BadRequest("Valid user id is required.");

                var existingUser = await _userRepository.GetAsync(user => user.Id == model.Id);
                if ( existingUser == null )
                    return NotFound("User not found.");

                _mapper.Map(model , existingUser);
                await _userRepository.UpdateAsync(existingUser);

                return NoContent();
            }
            catch ( Exception ex )
            {
                return Problem(title: "Failed to update user" , detail: ex.Message , statusCode: 500);
            }
        }

        // PATCH: api/users/{id}/UpdateUserPartial
        [HttpPatch]
        [Route("{id:int}/UpdateUserPartial")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult> UpdatePartialAsync(int id , [FromBody] JsonPatchDocument<UserDTO> patchDocument)
        {
            try
            {
                if ( id <= 0 )
                    return BadRequest("Id must be greater than 0.");

                if ( patchDocument == null )
                    return BadRequest("Patch document is required.");

                var existingUser = await _userRepository.GetAsync(user => user.Id == id);
                if ( existingUser == null )
                    return NotFound("User not found.");

                var userDto = _mapper.Map<UserDTO>(existingUser);

                patchDocument.ApplyTo(userDto , ModelState);
                if ( !ModelState.IsValid )
                    return BadRequest(ModelState);

                _mapper.Map(userDto , existingUser);
                await _userRepository.UpdateAsync(existingUser);

                return NoContent();
            }
            catch ( Exception ex )
            {
                return Problem(title: "Failed to patch user" , detail: ex.Message , statusCode: 500);
            }
        }

        // DELETE: api/users/DeleteUserByID?id=123
        [HttpDelete("DeleteUserByID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<APIResponse>> DeleteAsync([FromQuery] int id)
        {
            try
            {
                if ( id <= 0 )
                    return BadRequest("Id must be greater than 0.");

                var usr = await _userRepository.GetAsync(user => user.Id == id);
                if ( usr == null )
                    return NotFound("User not found.");

                await _userRepository.DeleteAsync(usr);
                _apiResponse.Data = true;
                _apiResponse.Status = true;
                _apiResponse.StatusCode = HttpStatusCode.OK;
                return _apiResponse;
            }
            catch ( Exception ex )
            {
                _apiResponse.Errors.Add(ex.Message);
                _apiResponse.StatusCode = HttpStatusCode.InternalServerError;
                _apiResponse.Status = false;
                return _apiResponse;
            }
        }
    }
}
