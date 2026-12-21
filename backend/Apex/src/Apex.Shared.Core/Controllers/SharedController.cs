using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;

namespace Apex.Shared.Core.Controllers;

[ApiController]
[Route("api/v1")]
public abstract class SharedController : ControllerBase
{
    protected string UserId => User.FindFirstValue("sub")!;
}
