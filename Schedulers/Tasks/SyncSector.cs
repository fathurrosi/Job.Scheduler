using Job.Scheduler.Entities;
using Job.Scheduler.Interfaces;

namespace Job.Scheduler.Schedulers.Tasks
{
    public sealed class SyncSector : SchedulerBase<List<EtdmsVaSector>>
    {
        private readonly ISourceRepository _source;
        private readonly ITargetRepository _target;
        //public override string TaskCode => SchedulerCode.SyncSector;
        protected override int TotalRecord =>
            Data?.Count ?? 0;

        public SyncSector(IHistoryRepository history,
            ISourceRepository source,
            ITargetRepository target)
            : base(history)
        {
            _source = source;
            _target = target;
        }

        protected override async Task<List<EtdmsVaSector>> ExtractAsync()
        {
            return await _source.GetSectorsAsync() ?? [];
        }

        protected override async Task LoadAsync(List<EtdmsVaSector> Sectors)
        {
            if (Sectors.Count == 0)
            {
                return;
            }

            await _target.SaveSectors(Sectors);
        }
    }
}
