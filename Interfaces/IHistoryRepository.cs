using System;
using System.Collections.Generic;
using System.Text;

namespace Job.Scheduler.Interfaces
{
    public interface IHistoryRepository
    {
        Task<long> StartAsync(
            string taskCode,
            CancellationToken cancellationToken = default);

        Task SetInProgressAsync(
            long historyId,
            CancellationToken cancellationToken = default);

        Task SetSuccessAsync(
            long historyId,
            int? totalRecord = null,
            int? successRecord = null,
            int? failedRecord = null,
            CancellationToken cancellationToken = default);

        Task SetFailedAsync(
            long historyId,
            string errorMessage,
            int? totalRecord = null,
            int? successRecord = null,
            int? failedRecord = null,
            CancellationToken cancellationToken = default);

        Task<bool> IsRunningAsync(
            string taskCode,
            CancellationToken cancellationToken = default);


        //Task AddLogAsync(
        //   long historyId,
        //   string level,
        //   string message,
        //   CancellationToken cancellationToken = default);
    }
}
