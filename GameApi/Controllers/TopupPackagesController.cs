using GameApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace GameApi.Controllers;

[ApiController]
[Route("api/topup-packages")]
public class TopupPackagesController : ControllerBase
{
    readonly TopupService service;

    public TopupPackagesController(TopupService service)
    {
        this.service = service;
    }

    [HttpGet]
    public async Task<IActionResult> Get() => Ok(await service.PackagesAsync());
}
