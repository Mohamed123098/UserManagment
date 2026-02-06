using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UserManagment.Contracts.Repository;
using UserManagment.DTO;
using UserManagment.Models;

namespace UserManagment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IRepository<User> repository;

        public UserController(IRepository<User> repository)
        {
            this.repository = repository;
        }

        //CRUD --> stands for c-->create ,R-->Read ,U --> update,D -->Delete
        //http verbs ==> httpget -->for read ,httpdelete-->for delete , httppost-->for create ,httpput-->for update 
        [HttpPost]
        public IActionResult Create (UserDTO userDTO)
        {
            if (userDTO != null)
            {
                //mapping -->AutoMapper
                User user = new();
                user.Name = userDTO.Name;
                user.Age = userDTO.Age;
                user.Address = userDTO.Address;
                repository.Create(user);
                repository.Save();
                return Created();
            }
            return BadRequest("User data is not vaild");
        }

        //   /segment/
        //send id or any data as a segment
        [HttpGet(("/api/user/{id:int}"))] //url  https://localhost:7156/api/user
        public IActionResult GetById(int id)
        {
            User user = repository.GetById(id);
            if (user != null)
            {
                return Ok(user);

            }
            return NotFound("User is not found");
        }

        [HttpGet]  //url https://localhost:7156/api/user
        public IActionResult GeAll(int page,int pageSize)
        {
            List<User> users = repository.GetAll(page, pageSize);
            if(users.Count!=0)
            {
                return Ok(users);
            }
            return NotFound("the list is an empty");
        }

        [HttpDelete]
        public IActionResult Delete(int id)
        {
            repository.Delete(id);
            repository.Save();
           return Ok( );
        }

        [HttpPut]
        public IActionResult Update(User user)
        {
            if(user!=null)
            {
                repository.Upadte(user);
                repository.Save();
                return Ok();
            }
            return BadRequest("User data is not vaild");
            
        }
    }
}
