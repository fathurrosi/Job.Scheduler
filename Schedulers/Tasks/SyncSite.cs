using Job.Scheduler.Entities;
using Job.Scheduler.Interfaces;

namespace Job.Scheduler.Schedulers.Tasks
{
    public sealed class SyncSite : SchedulerBase<List<EtdmsVaSite>>
    {
        private readonly ISourceRepository _source;
        private readonly ITargetRepository _target;
        //public override string TaskCode => SchedulerCode.SyncSite;
        protected override int TotalRecord =>
            Data?.Count ?? 0;

        public SyncSite(IHistoryRepository history,
            ISourceRepository source,
            ITargetRepository target)
            : base(history)
        {
            _source = source;
            _target = target;
        }

        protected override async Task<List<EtdmsVaSite>> ExtractAsync()
        {
            return await _source.GetSitesAsync() ?? [];
        }

        protected override async Task LoadAsync(List<EtdmsVaSite> sites)
        {
            if (sites.Count == 0)
            {
                return;
            }

            await _target.SaveSites(sites);
        }
    }
}
