using Job.Scheduler.Entities;
using Job.Scheduler.Interfaces;

namespace Job.Scheduler.Schedulers.Tasks
{
    public sealed class SyncUnit : SchedulerBase<List<EtdmsVaUnit>>
    {
        private readonly ISourceRepository _source;
        private readonly ITargetRepository _target;
        //public override string TaskCode => SchedulerCode.SyncUnit;
        protected override int TotalRecord =>
            Data?.Count ?? 0;

        public SyncUnit(IHistoryRepository history,
            ISourceRepository source,
            ITargetRepository target)
            : base(history)
        {
            _source = source;
            _target = target;
        }

        protected override async Task<List<EtdmsVaUnit>> ExtractAsync()
        {
            return await _source.GetUnitsAsync() ?? [];
        }

        protected override async Task LoadAsync(List<EtdmsVaUnit> units)
        {
            if (units.Count == 0)
            {
                return;
            }

            await _target.SaveUnits(units);
        }
    }
}
