using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class SalesController : ControllerBase
{
    private readonly ISalesService _s;
    public SalesController(ISalesService s){_s=s;}

    [HttpPost]
    public IActionResult Sell([FromQuery] int id, [FromQuery] int qty)
    {
        var r=_s.Sell(id,qty);
        if(r!="Success") return BadRequest(r);
        return Ok(r);
    }
}
