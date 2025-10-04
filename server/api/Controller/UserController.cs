using api.Dtos.Response;
using dataaccess;
using Microsoft.AspNetCore.Mvc;

namespace api.Controller;

public class UserController : ControllerBase
{
    [HttpGet(nameof(GetUsers))]
    public async Task<List<UserRepsonseDto>> GetUsers()
    {
        throw new NotImplementedException();
    }

    
}