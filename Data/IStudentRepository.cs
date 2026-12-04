using System.Data;
using StudentDataService.Models;

namespace StudentDataService.Data;

public interface IStudentRepository
{
    Task<IReadOnlyList<Student>> GetAllAsync(CancellationToken cancellationToken);
    Task<Student?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<int> CreateAsync(CreateStudentRequest request, CancellationToken cancellationToken);
    Task<bool> UpdateAsync(int id, CreateStudentRequest request, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
    Task<DataTable> GetAllAsDataTableAsync(CancellationToken cancellationToken);
}
