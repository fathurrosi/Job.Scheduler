using System.Data;

namespace Job.Scheduler.Interfaces
{
    public interface ISourceExecutor
    {
        Task<int> ExecuteNonQueryAsync(
           string query, CommandType cmdType,
           object? parameters = null);
        Task<int> ExecuteNonQueryAsync(string storedProcedure, object? parameters = null);

        Task<T?> ExecuteScalarAsync<T>(string storedProcedure, object? parameters = null);

        Task<List<T>> ExecuteListAsync<T>(string storedProcedure, object? parameters = null);

        Task<T?> ExecuteSingleAsync<T>(string storedProcedure, object? parameters = null);
    }

    public interface ITargetExecutor
    {
        Task<int> ExecuteNonQueryAsync(string storedProcedure, object? parameters = null);

        Task<T?> ExecuteScalarAsync<T>(string storedProcedure, object? parameters = null);

        Task<List<T>> ExecuteListAsync<T>(string storedProcedure, object? parameters = null);

        Task<T?> ExecuteSingleAsync<T>(string storedProcedure, object? parameters = null);
    }
}
