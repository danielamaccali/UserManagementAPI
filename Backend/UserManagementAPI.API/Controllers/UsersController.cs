using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Domain.DTO;
using UserManagementAPI.Domain.Entities;
using UserManagementAPI.Infrastructure.Data;

namespace UserManagementAPI.API.Controllers;

[ApiController]
[Route("[controller]")]
public class UsersController : ControllerBase
{

    private readonly AppDbContext _context;

    public UsersController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult GetAllUsers ()
    {
        var users = _context.Users.ToList();
        return Ok (users);
    }

    [HttpGet("{id}")]
    public IActionResult GetUser(int id)
    {
        var user = _context.Users.Find(id);

        if (user == null)
        {
            return NotFound("Usuário não encontrado.");
        }
        
        return Ok(user);
    }

    [HttpPost]
    public IActionResult CreateUser([FromBody] UserCreateDTO model)
    {
        if (model == null)
        {
            return BadRequest("Dados do usuário não informados.");
        }

        var newUser = new Users
        {
            Name = model.Name,
            MobilePhone = model.MobilePhone,
            Type = model.Type
        };

        _context.Users.Add(newUser);
        _context.SaveChanges();

        var response = new UserResponseDTO
        {
            Id = newUser.Id,
            Name = newUser.Name,
            MobilePhone = newUser.MobilePhone,
            TypeDescription = newUser.Type.ToString()
        };

        return Ok(new
        {
            message = "Usuário criado com sucesso!",
            data = response
        });
    }

    [HttpDelete]
    public IActionResult DeleteUser([FromBody] UserDeleteDTO model)
    {
        if (model == null)
        {
            return BadRequest("Dados do usuário não informados.");
        }

        var user = _context.Users.Find(model.Id);

        if (user == null)
        {
            return NotFound("Usuário não encontrado.");
        }
        
        _context.Users.Remove(user);
        _context.SaveChanges();

        return Ok(new
        {
            message = "Usuário excluído com sucesso!",
        });
    }

    [HttpPut]
    public IActionResult UpdateUser([FromBody] UserUpdateDTO model)
    {
        if (model == null)
        {
            return BadRequest("Dados do usuário não informados.");
        }

        var user = _context.Users.Find(model.Id);

        if (user == null)
        {
            return NotFound("Usuário não encontrado.");
        }

        user.Name = model.Name;
        user.MobilePhone = model.MobilePhone;
        user.Type = model.Type;
        
        _context.Users.Update(user);
        _context.SaveChanges();

        return Ok(new
        {
            message = "Usuário atualizado com sucesso!",
        });
    }
}
