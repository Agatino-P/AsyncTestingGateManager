using Microsoft.AspNetCore.Mvc;

namespace GateManager.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class TestController : ControllerBase
{
    private readonly IGateManager _gateManager;
    private readonly ILogger<TestController> _logger;

    public TestController(IGateManager gateManager, ILogger<TestController> logger)
    {
        _gateManager = gateManager;
        _logger = logger;
    }


    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {

   
            await System.IO.File.AppendAllTextAsync(IGateManager.GateLoggingFileName, "Controller - Started\n",
                cancellationToken);

            await _gateManager.GateReached(IGateManager.BeforeDoingWorkGate, cancellationToken);

            await System.IO.File.AppendAllTextAsync(IGateManager.GateLoggingFileName, "Controller - Gate Passed\n",
                cancellationToken);

            return Ok(new { Message = "Work finished" });
   
    }
}