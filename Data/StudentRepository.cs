using System.Data;
using Microsoft.Data.SqlClient;
using StudentDataService.Models;

namespace StudentDataService.Data;

public class StudentRepository : IStudentRepository
{
    private readonly string _connectionString;

    public StudentRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("DefaultConnection is missing.");
    }

    public async Task<IReadOnlyList<Student>> GetAllAsync(CancellationToken cancellationToken)
    {
        var students = new List<Student>();
        const string sql = @"SELECT StudentId, FullName, Email, Course, CreatedAt
                             FROM dbo.Students ORDER BY StudentId DESC;";

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        await connection.OpenAsync(cancellationToken);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
            students.Add(MapStudent(reader));

        return students;
    }

    public async Task<Student?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        const string sql = @"SELECT StudentId, FullName, Email, Course, CreatedAt
                             FROM dbo.Students WHERE StudentId = @StudentId;";
        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@StudentId", SqlDbType.Int).Value = id;

        await connection.OpenAsync(cancellationToken);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken) ? MapStudent(reader) : null;
    }

    public async Task<int> CreateAsync(CreateStudentRequest request, CancellationToken cancellationToken)
    {
        const string insertStudent = @"
            INSERT INTO dbo.Students (FullName, Email, Course)
            OUTPUT INSERTED.StudentId
            VALUES (@FullName, @Email, @Course);";
        const string insertActivity = @"
            INSERT INTO dbo.StudentActivities (StudentId, Activity)
            VALUES (@StudentId, @Activity);";

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(cancellationToken);

        try
        {
            int newId;
            await using (var command = new SqlCommand(insertStudent, connection, transaction))
            {
                AddStudentParameters(command, request);
                newId = Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken));
            }

            await using (var audit = new SqlCommand(insertActivity, connection, transaction))
            {
                audit.Parameters.Add("@StudentId", SqlDbType.Int).Value = newId;
                audit.Parameters.Add("@Activity", SqlDbType.NVarChar, 200).Value = "Student record created";
                await audit.ExecuteNonQueryAsync(cancellationToken);
            }

            await transaction.CommitAsync(cancellationToken);
            return newId;
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task<bool> UpdateAsync(int id, CreateStudentRequest request, CancellationToken cancellationToken)
    {
        const string sql = @"UPDATE dbo.Students
                             SET FullName = @FullName, Email = @Email, Course = @Course
                             WHERE StudentId = @StudentId;";
        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@StudentId", SqlDbType.Int).Value = id;
        AddStudentParameters(command, request);
        await connection.OpenAsync(cancellationToken);
        return await command.ExecuteNonQueryAsync(cancellationToken) > 0;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        const string sql = "DELETE FROM dbo.Students WHERE StudentId = @StudentId;";
        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@StudentId", SqlDbType.Int).Value = id;
        await connection.OpenAsync(cancellationToken);
        return await command.ExecuteNonQueryAsync(cancellationToken) > 0;
    }

    public async Task<DataTable> GetAllAsDataTableAsync(CancellationToken cancellationToken)
    {
        const string sql = @"SELECT StudentId, FullName, Email, Course, CreatedAt
                             FROM dbo.Students ORDER BY StudentId DESC;";
        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        using var adapter = new SqlDataAdapter(command);
        var dataSet = new DataSet();
        await connection.OpenAsync(cancellationToken);
        await Task.Run(() => adapter.Fill(dataSet, "Students"), cancellationToken);
        return dataSet.Tables["Students"]!;
    }

    private static void AddStudentParameters(SqlCommand command, CreateStudentRequest request)
    {
        command.Parameters.Add("@FullName", SqlDbType.NVarChar, 100).Value = request.FullName;
        command.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = request.Email;
        command.Parameters.Add("@Course", SqlDbType.NVarChar, 50).Value = request.Course;
    }

    private static Student MapStudent(SqlDataReader reader) => new()
    {
        StudentId = reader.GetInt32(reader.GetOrdinal("StudentId")),
        FullName = reader.GetString(reader.GetOrdinal("FullName")),
        Email = reader.GetString(reader.GetOrdinal("Email")),
        Course = reader.GetString(reader.GetOrdinal("Course")),
        CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt"))
    };
}
