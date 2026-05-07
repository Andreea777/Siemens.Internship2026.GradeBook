using Microsoft.AspNetCore.Mvc;
using Siemens.Internship2026.GradeBook.Interfaces;

namespace Siemens.Internship2026.GradeBook.Controllers;

// fix violation 1 by not making the controller compute averages or writes
// Console.WriteLine logs. It only handles HTTP routing and delegates everything to the service layer. 

[ApiController]
[Route("api/[controller]")]
public class GradeController : ControllerBase
{
    private readonly IGradeService _gradeService;
    private readonly ILogger<GradeController> _logger;
 
    public GradeController(IGradeService gradeService, ILogger<GradeController> logger)
    {
        _gradeService = gradeService;
        _logger = logger;
    }
 
    // GET api/grade => returns all grades from the data source
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        _logger.LogInformation("GET api/grade called at {Time}", DateTime.UtcNow);
 
        var grades = await _gradeService.GetAllGradesAsync();
        return Ok(grades);
    }
 
    // GET api/grade/{id} => returns a single grade by its ID
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        _logger.LogInformation("GET api/grade/{Id} called at {Time}", id, DateTime.UtcNow);
 
        if (id <= 0)
        {
            _logger.LogWarning("Invalid id received: {Id}", id);
            return BadRequest("Id must be a positive integer.");
        }
 
        var grade = await _gradeService.GetGradeByIdAsync(id);
        if (grade == null)
        {
            _logger.LogWarning("Grade with id {Id} was not found", id);
            return NotFound($"Grade with Id {id} was not found.");
        }
 
        return Ok(grade);
    }
 
    // GET api/grade/passing?n=5
    // returns the first N grades that are active and have a passing score (>= 5)
    // and N is provided by the user as a query parameter
    [HttpGet("passing")]
    public async Task<IActionResult> GetTopPassing([FromQuery] int n)
    {
        _logger.LogInformation("GET api/grade/passing?n={N} called at {Time}", n, DateTime.UtcNow);
 
        if (n <= 0)
        {
            return BadRequest("N must be a positive integer.");
        }
 
        var grades = await _gradeService.GetTopPassingGradesAsync(n);
        return Ok(grades);
    }
}
