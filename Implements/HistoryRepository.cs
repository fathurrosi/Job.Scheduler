using Job.Scheduler.Interfaces;

namespace Job.Scheduler.Implements
{
    public sealed class HistoryRepository
        : IHistoryRepository
    {
        private readonly ISourceExecutor _executor;

        public HistoryRepository(ISourceExecutor executor)
        {
            _executor = executor;
        }

        public Task<long> StartAsync(
            string taskCode,
            CancellationToken cancellationToken = default)
        {
            return _executor.ExecuteScalarAsync<long>(
                "sp_StartScheduler",
                new
                {
                    Code = taskCode,
                    ExecutionId = Guid.NewGuid(),
                    ServerName = Environment.MachineName,
                    MachineName = Environment.MachineName
                });
        }

        public Task SetInProgressAsync(
            long historyId,
            CancellationToken cancellationToken = default)
        {
            return UpdateStatusAsync(
                historyId,
                "InProgress",
                cancellationToken);
        }

        public Task SetSuccessAsync(
            long historyId,
            int? totalRecord = null,
            int? successRecord = null,
            int? failedRecord = null,
            CancellationToken cancellationToken = default)
        {
            return _executor.ExecuteNonQueryAsync(
                "sp_SuccessScheduler",
                new
                {
                    HistoryId = historyId,
                    TotalRecord = totalRecord,
                    SuccessRecord = successRecord,
                    FailedRecord = failedRecord
                });
        }

        public Task SetFailedAsync(
            long historyId,
            string errorMessage,
            int? totalRecord = null,
            int? successRecord = null,
            int? failedRecord = null,
            CancellationToken cancellationToken = default)
        {
            return _executor.ExecuteNonQueryAsync(
                "sp_FailedScheduler",
                new
                {
                    HistoryId = historyId,
                    ErrorMessage = errorMessage,
                    TotalRecord = totalRecord,
                    SuccessRecord = successRecord,
                    FailedRecord = failedRecord
                });
        }

        public Task<bool> IsRunningAsync(
            string taskCode,
            CancellationToken cancellationToken = default)
        {
            return _executor.ExecuteScalarAsync<bool>(
                "sp_CheckSchedulerIsRunning",
                new
                {
                    Code = taskCode
                });
        }

        //public Task AddLogAsync(
        //    long historyId,
        //    string level,
        //    string message,
        //    CancellationToken cancellationToken = default)
        //{
        //    return _executor.ExecuteNonQueryAsync(
        //        "sp_AddSchedulerLog",
        //        new
        //        {
        //            HistoryId = historyId,
        //            LogLevel = level,
        //            Message = message
        //        });
        //}

        private Task UpdateStatusAsync(
            long historyId,
            string status,
            CancellationToken cancellationToken = default)
        {
            return _executor.ExecuteNonQueryAsync(
                "sp_UpdateStatusScheduler",
                new
                {
                    HistoryId = historyId,
                    Status = status
                });
        }
    }
} 