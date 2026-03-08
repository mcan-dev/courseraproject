using Microsoft.AspNetCore.Mvc;
using COURSERAPROJECT.Models;

namespace COURSERAPROJECT.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private static List<User> users = new List<User>
        {
            new User { Id = 1, Name = "Ali", Email = "ali@test.com" },
            new User { Id = 2, Name = "Ayse", Email = "ayse@test.com" }
        };

        [HttpGet]
        public ActionResult<List<User>> GetUsers()
        {
            return Ok(users);
        }

        [HttpGet("{id}")]
        public ActionResult<User> GetUser(int id)
        {
            var user = users.FirstOrDefault(x => x.Id == id);

            if (user == null)
                return NotFound("User not found");

            return Ok(user);
        }

        [HttpPost]
        public IActionResult CreateUser(User user)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                user.Id = users.Count > 0 ? users.Max(x => x.Id) + 1 : 1;
                users.Add(user);

                return CreatedAtAction(nameof(GetUser), new { id = user.Id }, user);
            }
            catch
            {
                return StatusCode(500, "An error occurred while creating the user.");
            }
        }

        [HttpPut("{id}")]
        public IActionResult UpdateUser(int id, User updatedUser)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var user = users.FirstOrDefault(x => x.Id == id);

                if (user == null)
                    return NotFound("User not found");

                user.Name = updatedUser.Name;
                user.Email = updatedUser.Email;

                return Ok(user);
            }
            catch
            {
                return StatusCode(500, "An error occurred while updating the user.");
            }
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteUser(int id)
        {
            try
            {
                var user = users.FirstOrDefault(x => x.Id == id);

                if (user == null)
                    return NotFound("User not found");

                users.Remove(user);

                return Ok("User deleted successfully");
            }
            catch
            {
                return StatusCode(500, "An error occurred while deleting the user.");
            }
        }
    }
}