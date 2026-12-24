using MediatR;
using Microsoft.AspNetCore.Mvc;
using SymplexyMarketplace.Application.ContentSync.Commands;

namespace SymplexyMarketplace.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class ContentSyncController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Sync()
    {
        await mediator.Send(new SyncContentCommand(), HttpContext.RequestAborted);
        return Ok();
    }
}