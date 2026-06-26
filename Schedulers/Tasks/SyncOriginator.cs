using Job.Scheduler.Entities;
using Job.Scheduler.Interfaces;

namespace Job.Scheduler.Schedulers.Tasks
{
    public sealed class SyncOriginator : SchedulerBase<List<EtdmsVaOriginator>>
    {
        private readonly ISourceRepository _source;
        private readonly ITargetRepository _target;
        //public override string TaskCode => SchedulerCode.SyncOriginator;
        protected override int TotalRecord =>
            Data?.Count ?? 0;

        public SyncOriginator(IHistoryRepository history,
            ISourceRepository source,
            ITargetRepository target)
            : base(history)
        {
            _source = source;
            _target = target;
        }

        protected override async Task<List<EtdmsVaOriginator>> ExtractAsync()
        {
            return await _source.GetOriginatorsAsync() ?? [];
        }

        protected override async Task LoadAsync(List<EtdmsVaOriginator> originators)
        {
            if (originators.Count == 0)
            {
                return;
            }

            await _target.SaveOriginators(originators);
        }
    }
}
