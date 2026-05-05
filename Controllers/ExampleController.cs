using BasicAPI.Models;
using BasicAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace BasicAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExampleController(IExampleService exampleService) : ControllerBase
{
    [HttpGet]
    public IActionResult GetAll() =>
        Ok(exampleService.GetAll());

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var item = exampleService.GetById(id);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public IActionResult Create([FromBody] ExampleItem item)
    {
        var created = exampleService.Create(item);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id) =>
        exampleService.Delete(id) ? NoContent() : NotFound();
}
