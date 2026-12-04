using System.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using StudentDataService.Data;
using StudentDataService.Models;

namespace StudentDataService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private const string AllStudentsCacheKey = "students_all";
    private readonly IStudentRepository _repository;
    private readonly IMemoryCache _cache;
    private readonly int _cacheMinutes;

    public StudentsController(IStudentRepository repository, IMemoryCache cache, IConfiguration configuration)
    {
        _repository = repository;
        _cache = cache;
        _cacheMinutes = Math.Clamp(configuration.GetValue<int?>("CacheSettings:ExpirationMinutes") ?? 5, 1, 60);
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Student>>> GetAll(CancellationToken cancellationToken)
    {
        if (!_cache.TryGetValue(AllStudentsCacheKey, out IReadOnlyList<Student>? students))
        {
            students = await _repository.GetAllAsync(cancellationToken);
            _cache.Set(AllStudentsCacheKey, students,
                new MemoryCacheEntryOptions().SetAbsoluteExpiration(TimeSpan.FromMinutes(_cacheMinutes)));
        }
        return Ok(students);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Student>> GetById(int id, CancellationToken cancellationToken)
    {
        var student = await _repository.GetByIdAsync(id, cancellationToken);
        return student is null ? NotFound(new { message = "Student not found." }) : Ok(student);
    }

    [HttpGet("disconnected")]
    public async Task<IActionResult> GetDisconnected(CancellationToken cancellationToken)
    {
        DataTable table = await _repository.GetAllAsDataTableAsync(cancellationToken);
        var rows = table.Rows.Cast<DataRow>().Select(row =>
            table.Columns.Cast<DataColumn>().ToDictionary(
                column => column.ColumnName,
                column => row[column] == DBNull.Value ? null : row[column]));
        return Ok(rows);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateStudentRequest request, CancellationToken cancellationToken)
    {
        int id = await _repository.CreateAsync(request, cancellationToken);
        _cache.Remove(AllStudentsCacheKey);
        var created = await _repository.GetByIdAsync(id, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, CreateStudentRequest request, CancellationToken cancellationToken)
    {
        bool updated = await _repository.UpdateAsync(id, request, cancellationToken);
        if (!updated) return NotFound(new { message = "Student not found." });
        _cache.Remove(AllStudentsCacheKey);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        bool deleted = await _repository.DeleteAsync(id, cancellationToken);
        if (!deleted) return NotFound(new { message = "Student not found." });
        _cache.Remove(AllStudentsCacheKey);
        return NoContent();
    }
}
