using Job.Scheduler.Entities;
using Job.Scheduler.Interfaces; 

namespace Job.Scheduler.Schedulers.Tasks
{
    public sealed class SyncMddm : SchedulerBase<List<EtdmsMddm>>
    {
        private readonly ISourceRepository _source;
        private readonly ITargetRepository _target;
        //public override string TaskCode => SchedulerCode.SyncMddm;
        protected override int TotalRecord =>
            Data?.Count ?? 0;

        public SyncMddm(IHistoryRepository history,
            ISourceRepository source,
            ITargetRepository target)
            : base(history)
        {
            _source = source;
            _target = target;
        }

        protected override async Task<List<EtdmsMddm>> ExtractAsync()
        {
            return await _source.GetMddmsAsync() ?? [];
        }

        protected override async Task LoadAsync(List<EtdmsMddm> mddms)
        {
            if (mddms.Count == 0)
            {
                return;
            }

            await _target.SaveMddms(mddms);
        }
    }
}
