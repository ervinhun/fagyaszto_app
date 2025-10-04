using api.Dtos.Response;
using dataaccess;
using Microsoft.AspNetCore.Mvc;

namespace api.Controller;

public class FagyasztoController : ControllerBase
{
    [HttpGet(nameof(GetAllItems))]
    public async Task<List<ItemsResponseDto>> GetAllItems()
    {
        throw new NotImplementedException();
    }

    [HttpGet(nameof(GetAllContainers))]
    public async Task<List<ContainersResponseDto>> GetAllContainers()
    {
        throw new NotImplementedException();
    }
}