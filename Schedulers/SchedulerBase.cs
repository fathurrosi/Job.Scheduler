using Job.Scheduler.Interfaces;
using Quartz;

namespace Job.Scheduler.Schedulers
{

    public abstract class SchedulerBase<TEntity> : IJob
    {
        protected readonly IHistoryRepository
            HistoryRepository;

        protected TEntity Data = default!;

        protected SchedulerBase(
            IHistoryRepository historyRepository)
        {
            HistoryRepository = historyRepository;
        }

        //public abstract string TaskCode { get; }

        protected virtual int TotalRecord => 0;
        protected virtual int SuccessRecord => TotalRecord;
        protected virtual int FailedRecord => 0;

        public async Task Execute(IJobExecutionContext context)
        {
            long historyId = 0;
            try
            {
                string TaskCode = context.JobDetail.Key.Name;
                if (await HistoryRepository.IsRunningAsync(TaskCode))
                {
                    return;
                }

                historyId = await HistoryRepository.StartAsync(TaskCode);

                await HistoryRepository.SetInProgressAsync(historyId);

                Data = await ExtractAsync();
                await TransformAsync(Data);
                await LoadAsync(Data);

                await HistoryRepository.SetSuccessAsync(historyId, TotalRecord, SuccessRecord, FailedRecord);
            }
            catch (Exception ex)
            {
                if (historyId > 0)
                {
                    await HistoryRepository.SetFailedAsync(historyId, ex.ToString(), TotalRecord, SuccessRecord, FailedRecord);
                }
                throw;
            }
        }

        protected abstract Task<TEntity> ExtractAsync();
        protected virtual Task TransformAsync(TEntity data) { return Task.CompletedTask; }
        protected abstract Task LoadAsync(TEntity data);


    }

}
