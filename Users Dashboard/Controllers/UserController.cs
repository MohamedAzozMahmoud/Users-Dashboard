using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Users_Dashboard.DTOs;
using Users_Dashboard.Interfaces;
using Users_Dashboard.Models;

namespace Users_Dashboard.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUser Iuser;

        public UserController(IUser _Iuser)
        {
            Iuser = _Iuser;
        }
        [HttpPost]
        public IActionResult Add(UserDTO userDto)
        {
            var user =new User() { Age = userDto.Age, Email=userDto.Email, Name=userDto.Name, Password= userDto.Password };
            Iuser.Add(user);
            return Ok(Iuser.Save() != 0);
        }
        [HttpPut]
        public IActionResult Update(User user)
        {
            Iuser.Update(user);
            return Ok(Iuser.Save()!=0);
        }

        [HttpGet]
        public IActionResult GetAllUser()
        {
            var users=Iuser.GetAllUsers();
            return Ok(users);
        }
        [HttpGet("{id}")]
        public IActionResult GetUserById(int id)
        {
            var user=Iuser.GetUserById(id);
            return Ok(user);
        }
    }
}
