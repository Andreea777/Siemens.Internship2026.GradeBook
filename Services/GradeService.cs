using Siemens.Internship2026.GradeBook.Interfaces;
using Siemens.Internship2026.GradeBook.Models;

namespace Siemens.Internship2026.GradeBook.Services;

// fixed violation 1: business logic (filtering, statistics) now is implemented here, not in the controller
// the controller will only call this service and return results
public sealed class GradeService : IGradeService
{
    private const decimal PassingScore = 5;

    private readonly IGradeRepository _repository;

    public GradeService(IGradeRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<Grade>> GetAllGradesAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<Grade?> GetGradeByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }

    // returns the first N grades that are both passing (Score >= 5) and active (IsActive == true)
    // N is provided by the caller (the controller, which got it from the user)
    public async Task<IEnumerable<Grade>> GetTopPassingGradesAsync(int n)
    {
        var grades = await _repository.GetAllAsync();

        return grades
            .Where(g => g.IsActive && g.Value >= PassingScore)
            .Take(n);
    }
}