using System.Text.Json;
using System.Text.Json.Serialization;
using Siemens.Internship2026.GradeBook.Interfaces;
using Siemens.Internship2026.GradeBook.Models;

namespace Siemens.Internship2026.GradeBook.Repositories;

// fixed violation 2 by removing _nextId. The ids come from teh external data source. 
// fixed violation 3 by making the class sealed, so it doesn't allow for inheritance. 
// extension happens by creating a new class implementing IGradeRepository, not by overriding this one.
// fixed violation 4 and 6 by renaming from ItemRepository to GradeRepository.
public sealed class GradeRepository : IGradeRepository
{
    private const string GradesUrl = "https://gist.githubusercontent.com/ArdeleanTudor/8ea407832cd9794960e0e6bbd1319f6e/raw/145b121103dd1ef3258bb5a0cf38673745e74b7d/grades.json";
    private readonly HttpClient _httpClient;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };
    
    public GradeRepository(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<Grade?> GetByIdAsync(int id)
    {
        var grades = await FetchGradesAsync();
        return grades.FirstOrDefault(g => g.Id == id);
    }

    public async Task<IEnumerable<Grade>> GetAllAsync()
    {
        return await FetchGradesAsync();
    }

    // helper to fetch grades from the external source
    private async Task<IEnumerable<Grade>> FetchGradesAsync()
    {
        var response = await _httpClient.GetAsync(GradesUrl);
        response.EnsureSuccessStatusCode();
 
        var json = await response.Content.ReadAsStringAsync();
        var grades = JsonSerializer.Deserialize<IEnumerable<Grade>>(json, JsonOptions);
 
        return grades ?? Enumerable.Empty<Grade>();
    }
    
}
