using Job.Scheduler.Entities;
using Job.Scheduler.Interfaces; 

namespace Job.Scheduler.Schedulers.Tasks
{
    public sealed class SyncSystem : SchedulerBase<List<EtdmsVaSystem>>
    {
        private readonly ISourceRepository _source;
        private readonly ITargetRepository _target;
        //public override string TaskCode => SchedulerCode.SyncSystem;
        protected override int TotalRecord =>
            Data?.Count ?? 0;

        public SyncSystem(IHistoryRepository history,
            ISourceRepository source,
            ITargetRepository target)
            : base(history)
        {
            _source = source;
            _target = target;
        }

        protected override async Task<List<EtdmsVaSystem>> ExtractAsync()
        {
            return await _source.GetSystemsAsync() ?? [];
        }

        protected override async Task LoadAsync(List<EtdmsVaSystem> systems)
        {
            if (systems.Count == 0)
            {
                return;
            }

            await _target.SaveSystems(systems);
        }
    }
}
