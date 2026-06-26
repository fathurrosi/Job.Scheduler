using Dapper;
using Job.Scheduler.Entities;
using Job.Scheduler.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data; 

namespace Job.Scheduler.Implements
{
    public sealed class SourceExecutor : ISourceExecutor
    { 
        private readonly string _connectionString;
        private readonly int _commandTimeout;


        public SourceExecutor(
           IConfiguration configuration)
        {
            _connectionString =
                configuration.GetConnectionString(
                    "SourceConnection")
                ?? throw new InvalidOperationException(
                    "Connection string not found.");

            _commandTimeout = 3600;
        }
        private IDbConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }

        private int GetCommandTimeout()
        {
            return _commandTimeout;
        }

        public async Task<int> ExecuteNonQueryAsync(
            string storedProcedure,
            object? parameters = null)
        {
            using var connection = CreateConnection();

            return await connection.ExecuteAsync(
                storedProcedure,
                parameters,
                commandType: CommandType.StoredProcedure,
                commandTimeout: GetCommandTimeout()
            );
        }

        public async Task<int> ExecuteNonQueryAsync(
           string query, CommandType cmdType,
           object? parameters = null)
        {
            using var connection = CreateConnection();

            return await connection.ExecuteAsync(
                query,
                parameters,
                commandType: cmdType,
                commandTimeout: GetCommandTimeout()
            );
        }

        public async Task<T?> ExecuteScalarAsync<T>(
            string storedProcedure,
            object? parameters = null)
        {
            using var connection = CreateConnection();

            return await connection.ExecuteScalarAsync<T>(
                storedProcedure,
                parameters,
                commandType: CommandType.StoredProcedure,
                commandTimeout: GetCommandTimeout()
            );
        }

        public async Task<List<T>> ExecuteListAsync<T>(
            string storedProcedure,
            object? parameters = null)
        {
            using var connection = CreateConnection();

            var result = await connection.QueryAsync<T>(
                storedProcedure,
                parameters,
                commandType: CommandType.StoredProcedure,
                commandTimeout: GetCommandTimeout()
            );

            return result.ToList();
        }

        public async Task<T?> ExecuteSingleAsync<T>(
            string storedProcedure,
            object? parameters = null)
        {
            using var connection = CreateConnection();

            return await connection.QueryFirstOrDefaultAsync<T>(
                storedProcedure,
                parameters,
                commandType: CommandType.StoredProcedure,
                commandTimeout: GetCommandTimeout()
            );
        }
    }
}
