using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/tasks")]
public class TaskController : ControllerBase
{
    private readonly ITaskService _service;

    public TaskController(ITaskService service)
    {
        _service = service;
    }

    [Authorize(Roles = "Admin,User")]
    [HttpGet]
    public IActionResult GetAll() => Ok(_service.GetAll());

    [Authorize(Roles = "Admin,User")]
    [HttpGet("{id}")]
    public IActionResult Get(int id)
    {
        var task = _service.Get(id);
        return task == null ? NotFound() : Ok(task);
    }

    [Authorize(Roles = "Admin,User")]
    [HttpPost]
    public IActionResult Create([FromBody] TaskDto dto)
    {
        var task = new TaskItem { Title = dto.Title, Description = dto.Description };
        return Ok(_service.Create(task));
    }

    [Authorize(Roles = "Admin,User")]
    [HttpPut]
    public IActionResult Update([FromBody] TaskItem task)
    {
        var updated = _service.Update(task);
        return updated == null ? NotFound() : Ok(updated);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        return _service.Delete(id) ? NoContent() : NotFound();
    }
}
