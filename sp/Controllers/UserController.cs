using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using sp.Interface;
using sp.Model;

namespace sp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUser _user;
        public UserController(IUser user)
        {
            _user = user;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var response = await _user.GetAll();
            return Ok(response);
        }
        [HttpPost]
        public async Task<IActionResult>Add(User user)
        {
            var response = await _user.Add(user);
                return Ok(response);

        }
        [HttpDelete]
        public async Task<IActionResult>Delete(Guid Id)
        {
            var response = await _user.Delete(Id);
            return Ok(response);
        }
        [HttpGet("{Id}")]
        public async Task<IActionResult>GetByUserId(Guid Id)
        {
            var response = await _user.GetById(Id);
            return Ok(response);
        }
        [HttpPut]
        public async Task<IActionResult>UpdateUser(User user)
        {
            var respone = await _user.Update(user);
            return Ok(respone);
        }
    }
}
