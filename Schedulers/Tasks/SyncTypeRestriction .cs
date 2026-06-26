using Job.Scheduler.Entities;
using Job.Scheduler.Interfaces;

namespace Job.Scheduler.Schedulers.Tasks
{
    public sealed class SyncTypeRestriction : SchedulerBase<List<EtdmsVaTypeRestriction>>
    {
        private readonly ISourceRepository _source;
        private readonly ITargetRepository _target;
       // public override string TaskCode => SchedulerCode.SyncTypeRestriction;
        protected override int TotalRecord =>
            Data?.Count ?? 0;

        public SyncTypeRestriction(IHistoryRepository history,
            ISourceRepository source,
            ITargetRepository target)
            : base(history)
        {
            _source = source;
            _target = target;
        }

        protected override async Task<List<EtdmsVaTypeRestriction>> ExtractAsync()
        {
            return await _source.GetTypeRestrictionsAsync() ?? [];
        }

        protected override async Task LoadAsync(List<EtdmsVaTypeRestriction> typeRestrictions)
        {
            if (typeRestrictions.Count == 0)
            {
                return;
            }

            await _target.SaveTypeRestrictions(typeRestrictions);
        }
    }
}
