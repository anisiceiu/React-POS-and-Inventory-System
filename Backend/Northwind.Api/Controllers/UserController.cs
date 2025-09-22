using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Northwind.Application.DTOs;
using Northwind.Application.Interfaces;

namespace Northwind.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly IUserService  _Userervice;

        public UsersController(IUserService Userervice)
        {
            _Userervice = Userervice;
        }

        // GET: api/Category
        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserDto>>> GetAll()
        {
            var User = await _Userervice.GetAllAsync();
            return Ok(User);
        }

        // GET: api/Category/5
        [HttpGet("{id}")]
        public async Task<ActionResult<UserDto>> GetById(int id)
        {
            var Territory = await _Userervice.GetByIdAsync(id);
            if (Territory == null) return NotFound();
            return Ok(Territory);
        }

        // POST: api/Territory
        [HttpPost]
        public async Task<ActionResult<UserDto>> Create(UserDto UserDto)
        {
            var created = await _Userervice.CreateAsync(UserDto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        // PUT: api/Territory/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UserDto UserDto)
        {
            if (id != UserDto.Id) return BadRequest("Id mismatch");

            var updated = await _Userervice.UpdateAsync(UserDto);
            if (!updated) return NotFound();

            return NoContent();
        }

        // DELETE: api/Territory/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _Userervice.DeleteAsync(id);
            if (!deleted) return NotFound();

            return NoContent();
        }
    }
}
