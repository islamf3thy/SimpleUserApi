using Microsoft.AspNetCore.Mvc;
using SimpleUserApi.DTOs;
using SimpleUserApi.Models;
using SimpleUserApi.Services;

namespace SimpleUserApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly UserRepository _repo;

        public UsersController(UserRepository repo)
        {
            _repo = repo;
        }

        // GET: api/users
        [HttpGet]
        public IActionResult GetAll() => Ok(_repo.GetAll());

        // GET: api/users/1
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var user = _repo.GetById(id);
            return user == null ? NotFound() : Ok(user);
        }

        // POST: api/users
        [HttpPost]
        public IActionResult Create(UserDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var user = new User { Name = dto.Name, Email = dto.Email };
            return Ok(_repo.Add(user));
        }

        // PUT: api/users/1
        [HttpPut("{id}")]
        public IActionResult Update(int id, UserDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var success = _repo.Update(id, new User { Name = dto.Name, Email = dto.Email });
            return success ? NoContent() : NotFound();
        }

        // DELETE: api/users/1
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var success = _repo.Delete(id);
            return success ? NoContent() : NotFound();
        }
    }
}
