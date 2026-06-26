using Job.Scheduler.Entities;
using Job.Scheduler.Interfaces;

namespace Job.Scheduler.Schedulers.Tasks
{
    public sealed class SyncPhase : SchedulerBase<List<EtdmsVaPhase>>
    {
        private readonly ISourceRepository _source;
        private readonly ITargetRepository _target;
        //public override string TaskCode => SchedulerCode.SyncPhase;
        protected override int TotalRecord =>
            Data?.Count ?? 0;

        public SyncPhase(IHistoryRepository history,
            ISourceRepository source,
            ITargetRepository target)
            : base(history)
        {
            _source = source;
            _target = target;
        }

        protected override async Task<List<EtdmsVaPhase>> ExtractAsync()
        {
            return await _source.GetPhasesAsync() ?? [];
        }

        protected override async Task LoadAsync(List<EtdmsVaPhase> phases)
        {
            if (phases.Count == 0)
            {
                return;
            }

            await _target.SavePhases(phases);
        }
    }
}
