using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class MedicineController : ControllerBase
{
    private readonly IMedicineService _s;
    public MedicineController(IMedicineService s){_s=s;}

    [HttpGet]
    public IActionResult Get([FromQuery] string? search = null)
        => Ok(_s.GetAll(search));

    [HttpPost]
    public IActionResult Post([FromBody] MedicineDto dto)
        => Ok(_s.Add(dto));

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var r=_s.Delete(id);
        if(!r) return NotFound();
        return Ok();
    }
}
